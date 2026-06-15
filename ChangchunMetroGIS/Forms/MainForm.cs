using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ChangchunMetroGIS.Models;
using ChangchunMetroGIS.Repositories;

namespace ChangchunMetroGIS.Forms
{
    public partial class MainForm : Form
    {
        private readonly SessionContext _session;
        private readonly LineRepository _lineRepository = new LineRepository();
        private readonly StationRepository _stationRepository = new StationRepository();

        private List<MetroLine> _lines = new List<MetroLine>();
        private List<NodeType> _nodeTypes = new List<NodeType>();
        private List<MetroStation> _currentStations = new List<MetroStation>();

        public MainForm(SessionContext session)
        {
            _session = session;
            InitializeComponent();
            btnAdd.Enabled = _session.CurrentUser.CanEditMetroData;
            btnEdit.Enabled = _session.CurrentUser.CanEditMetroData;
            btnDelete.Enabled = _session.CurrentUser.CanEditMetroData;
            btnUsers.Enabled = _session.CurrentUser.CanManageUsers;
            toolStripStatusLabelUser.Text = "当前用户：" + _session.CurrentUser.UserName + "（" + _session.CurrentUser.RoleDisplayName + "）";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshStations();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EditStation(null);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedStation();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteSelectedStation();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            new UserManagementForm().ShowDialog(this);
        }

        private void gridStations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            EditSelectedStation();
        }

        private void metroMap_StationClicked(MetroStation station)
        {
            ShowStationDetail(station);
        }

        private void LoadData()
        {
            try
            {
                _lines = _lineRepository.GetAll();
                _nodeTypes = _stationRepository.GetNodeTypes();
                cboLine.Items.Clear();
                cboLine.Items.Add("全部线路");
                foreach (var line in _lines) cboLine.Items.Add(line);
                cboLine.SelectedIndex = 0;

                cboNodeType.Items.Clear();
                cboNodeType.Items.Add("全部类型");
                foreach (var type in _nodeTypes) cboNodeType.Items.Add(type.TypeName);
                cboNodeType.SelectedIndex = 0;
                RefreshStations();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "加载数据失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshStations()
        {
            int? lineId = null;
            if (cboLine.SelectedItem is MetroLine line) lineId = line.LineId;
            var nodeType = cboNodeType.SelectedIndex > 0 ? Convert.ToString(cboNodeType.SelectedItem) : string.Empty;
            _currentStations = _stationRepository.Search(lineId, txtKeyword.Text.Trim(), nodeType);
            gridStations.DataSource = null;
            gridStations.DataSource = _currentStations;
            metroMap.SetStations(_currentStations);
        }

        private MetroStation GetSelectedStation()
        {
            return gridStations.CurrentRow == null ? null : gridStations.CurrentRow.DataBoundItem as MetroStation;
        }

        private void EditSelectedStation()
        {
            var station = GetSelectedStation();
            if (station != null) EditStation(station);
        }

        private void EditStation(MetroStation station)
        {
            if (!_session.CurrentUser.CanEditMetroData) return;
            using (var form = new StationEditForm(station == null ? null : _stationRepository.GetById(station.StationId)))
            {
                if (form.ShowDialog(this) == DialogResult.OK) RefreshStations();
            }
        }

        private void DeleteSelectedStation()
        {
            var station = GetSelectedStation();
            if (station == null) return;
            if (!_stationRepository.CanDelete(station.StationId))
            {
                MessageBox.Show(this, "该站点仍属于线路或连接关系，不能直接删除。请先调整线路站点关系。", "无法删除", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(this, "确认删除站点“" + station.StationName + "”？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _stationRepository.Delete(station.StationId);
                RefreshStations();
            }
        }

        private void ShowStationDetail(MetroStation station)
        {
            lblDetail.Text = string.Format("站点：{0}\n线路：{1}  序号：{2}\n节点类型：{3}\n行政区：{4}\n经纬度：{5}, {6}\n备注：{7}",
                station.StationName, station.LineName, station.SequenceNo, station.NodeType, station.District, station.Longitude, station.Latitude, station.Remark);
        }
    }
}
