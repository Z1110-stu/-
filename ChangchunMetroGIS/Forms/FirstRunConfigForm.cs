using System;
using System.IO;
using System.Windows.Forms;
using ChangchunMetroGIS.Services;

namespace ChangchunMetroGIS.Forms
{
    public partial class FirstRunConfigForm : Form
    {
        private readonly ConfigService _configService = new ConfigService();
        private readonly DataImportService _importService = new DataImportService();

        public bool NeedsConfiguration { get; private set; }

        public FirstRunConfigForm()
        {
            InitializeComponent();
            NeedsConfiguration = !_configService.AreTablesAvailable() || !_configService.IsBaseDataImported();
            var defaultDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            txtDataDirectory.Text = Directory.Exists(defaultDir) ? defaultDir : Path.GetFullPath(@"..\Data");
            lblStatus.Text = NeedsConfiguration ? "检测到首次运行或基础数据未导入。" : "配置已完成。";
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择包含 metro_lines.csv 等文件的数据目录";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtDataDirectory.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            lblStatus.Text = _configService.AreTablesAvailable()
                ? "数据库连接成功，核心表已存在。"
                : "数据库未就绪：请执行 Database 目录下的 SQL 脚本并检查 App.config 连接字符串。";
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                var count = _importService.ImportBaseData(txtDataDirectory.Text.Trim());
                lblStatus.Text = "基础数据导入完成，共处理 " + count + " 条记录。";
                NeedsConfiguration = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "导入失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
