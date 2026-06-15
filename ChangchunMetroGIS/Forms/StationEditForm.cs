using System;
using System.Linq;
using System.Windows.Forms;
using ChangchunMetroGIS.Models;
using ChangchunMetroGIS.Repositories;

namespace ChangchunMetroGIS.Forms
{
    public partial class StationEditForm : Form
    {
        private readonly StationRepository _repository = new StationRepository();
        private readonly MetroStation _station;

        public StationEditForm(MetroStation station)
        {
            _station = station ?? new MetroStation();
            InitializeComponent();
            Text = station == null ? "新增点状站点信息" : "修改点状站点信息";
        }

        private void StationEditForm_Load(object sender, EventArgs e)
        {
            var types = _repository.GetNodeTypes();
            cboNodeType.DataSource = types;
            cboNodeType.DisplayMember = "TypeName";
            cboNodeType.ValueMember = "NodeTypeId";

            txtName.Text = _station.StationName;
            txtLongitude.Text = _station.Longitude == 0 ? "125.323000" : _station.Longitude.ToString();
            txtLatitude.Text = _station.Latitude == 0 ? "43.880000" : _station.Latitude.ToString();
            txtDistrict.Text = _station.District;
            txtRemark.Text = _station.Remark;
            if (_station.NodeTypeId > 0)
            {
                var selected = types.FirstOrDefault(t => t.NodeTypeId == _station.NodeTypeId);
                if (selected != null) cboNodeType.SelectedItem = selected;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveStation();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SaveStation()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(this, "站点名称不能为空。", "校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtLongitude.Text, out var lng) || !decimal.TryParse(txtLatitude.Text, out var lat))
            {
                MessageBox.Show(this, "经纬度必须为数字。", "校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var type = cboNodeType.SelectedItem as NodeType;
            if (type == null) return;

            _station.StationName = txtName.Text.Trim();
            _station.Longitude = lng;
            _station.Latitude = lat;
            _station.NodeTypeId = type.NodeTypeId;
            _station.District = txtDistrict.Text.Trim();
            _station.Remark = txtRemark.Text.Trim();
            _repository.Save(_station);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
