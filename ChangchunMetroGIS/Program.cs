using System;
using System.Windows.Forms;
using ChangchunMetroGIS.Forms;

namespace ChangchunMetroGIS
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                using (var firstRun = new FirstRunConfigForm())
                {
                    if (firstRun.NeedsConfiguration && firstRun.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        Application.Run(new MainForm(login.CurrentSession));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("程序启动失败：" + ex.Message + "\n请先确认 SQL Server 数据库脚本已执行，连接字符串正确。", "启动错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
