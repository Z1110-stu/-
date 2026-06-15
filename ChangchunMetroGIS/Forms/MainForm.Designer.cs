namespace ChangchunMetroGIS.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblLine;
        private System.Windows.Forms.ComboBox cboLine;
        private System.Windows.Forms.Label lblNodeType;
        private System.Windows.Forms.ComboBox cboNodeType;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView gridStations;
        private System.Windows.Forms.SplitContainer splitRight;
        private ChangchunMetroGIS.Controls.MetroMapControl metroMap;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblLine = new System.Windows.Forms.Label();
            this.cboLine = new System.Windows.Forms.ComboBox();
            this.lblNodeType = new System.Windows.Forms.Label();
            this.cboNodeType = new System.Windows.Forms.ComboBox();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.gridStations = new System.Windows.Forms.DataGridView();
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.metroMap = new ChangchunMetroGIS.Controls.MetroMapControl();
            this.lblDetail = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabelUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblLine);
            this.panelTop.Controls.Add(this.cboLine);
            this.panelTop.Controls.Add(this.lblNodeType);
            this.panelTop.Controls.Add(this.cboNodeType);
            this.panelTop.Controls.Add(this.lblKeyword);
            this.panelTop.Controls.Add(this.txtKeyword);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Controls.Add(this.btnEdit);
            this.panelTop.Controls.Add(this.btnDelete);
            this.panelTop.Controls.Add(this.btnUsers);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1552, 72);
            this.panelTop.TabIndex = 0;
            // 
            // lblLine
            // 
            this.lblLine.Location = new System.Drawing.Point(16, 24);
            this.lblLine.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(73, 29);
            this.lblLine.TabIndex = 0;
            this.lblLine.Text = "线路：";
            // 
            // cboLine
            // 
            this.cboLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLine.Location = new System.Drawing.Point(83, 19);
            this.cboLine.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboLine.Name = "cboLine";
            this.cboLine.Size = new System.Drawing.Size(172, 23);
            this.cboLine.TabIndex = 1;
            // 
            // lblNodeType
            // 
            this.lblNodeType.Location = new System.Drawing.Point(273, 24);
            this.lblNodeType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNodeType.Name = "lblNodeType";
            this.lblNodeType.Size = new System.Drawing.Size(93, 29);
            this.lblNodeType.TabIndex = 2;
            this.lblNodeType.Text = "节点类型：";
            // 
            // cboNodeType
            // 
            this.cboNodeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNodeType.Location = new System.Drawing.Point(367, 19);
            this.cboNodeType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboNodeType.Name = "cboNodeType";
            this.cboNodeType.Size = new System.Drawing.Size(159, 23);
            this.cboNodeType.TabIndex = 3;
            // 
            // lblKeyword
            // 
            this.lblKeyword.Location = new System.Drawing.Point(547, 24);
            this.lblKeyword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(73, 29);
            this.lblKeyword.TabIndex = 4;
            this.lblKeyword.Text = "关键字：";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(620, 19);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(199, 25);
            this.txtKeyword.TabIndex = 5;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(837, 16);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 29);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "查询";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(949, 16);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(113, 29);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "新增站点";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(1073, 16);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(113, 29);
            this.btnEdit.TabIndex = 8;
            this.btnEdit.Text = "修改站点";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(1197, 16);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(113, 29);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "删除站点";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Location = new System.Drawing.Point(1323, 16);
            this.btnUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(127, 29);
            this.btnUsers.TabIndex = 10;
            this.btnUsers.Text = "用户管理";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 72);
            this.splitMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.gridStations);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.splitRight);
            this.splitMain.Size = new System.Drawing.Size(1552, 853);
            this.splitMain.SplitterDistance = 546;
            this.splitMain.SplitterWidth = 5;
            this.splitMain.TabIndex = 1;
            // 
            // gridStations
            // 
            this.gridStations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStations.Location = new System.Drawing.Point(0, 0);
            this.gridStations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridStations.MultiSelect = false;
            this.gridStations.Name = "gridStations";
            this.gridStations.ReadOnly = true;
            this.gridStations.RowHeadersWidth = 51;
            this.gridStations.RowTemplate.Height = 23;
            this.gridStations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridStations.Size = new System.Drawing.Size(546, 853);
            this.gridStations.TabIndex = 0;
            this.gridStations.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStations_CellDoubleClick);
            // 
            // splitRight
            // 
            this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRight.Location = new System.Drawing.Point(0, 0);
            this.splitRight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitRight.Name = "splitRight";
            this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitRight.Panel1
            // 
            this.splitRight.Panel1.Controls.Add(this.metroMap);
            // 
            // splitRight.Panel2
            // 
            this.splitRight.Panel2.Controls.Add(this.lblDetail);
            this.splitRight.Size = new System.Drawing.Size(1001, 853);
            this.splitRight.SplitterDistance = 593;
            this.splitRight.SplitterWidth = 5;
            this.splitRight.TabIndex = 0;
            // 
            // metroMap
            // 
            this.metroMap.BackColor = System.Drawing.Color.White;
            this.metroMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroMap.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.metroMap.Location = new System.Drawing.Point(0, 0);
            this.metroMap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroMap.Name = "metroMap";
            this.metroMap.Size = new System.Drawing.Size(1001, 593);
            this.metroMap.TabIndex = 0;
            this.metroMap.StationClicked += new System.Action<ChangchunMetroGIS.Models.MetroStation>(this.metroMap_StationClicked);
            // 
            // lblDetail
            // 
            this.lblDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetail.Location = new System.Drawing.Point(0, 0);
            this.lblDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.lblDetail.Size = new System.Drawing.Size(1001, 255);
            this.lblDetail.TabIndex = 0;
            this.lblDetail.Text = "点击地图节点查看详情。";
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelUser});
            this.statusStrip.Location = new System.Drawing.Point(0, 925);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(1552, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip";
            // 
            // toolStripStatusLabelUser
            // 
            this.toolStripStatusLabelUser.Name = "toolStripStatusLabelUser";
            this.toolStripStatusLabelUser.Size = new System.Drawing.Size(84, 20);
            this.toolStripStatusLabelUser.Text = "当前用户：";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1552, 951);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelTop);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "长春市地铁线路信息空间管理系统（测绘）";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStations)).EndInit();
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
