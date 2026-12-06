namespace MesManger
{
    partial class MesManerge
    {
        private System.ComponentModel.IContainer components = null;

        private Sunny.UI.UIPanel pnlTopConfig;
        private Sunny.UI.UILabel lblHeartbeat;
        private Sunny.UI.UITextBox txtHeartbeatUrl;
        private Sunny.UI.UIButton btnAddAddress;
        private Sunny.UI.UIButton btnRemoveAddress;
        private Sunny.UI.UIButton btnSaveConfig;

        private System.Windows.Forms.FlowLayoutPanel pnlAddressList;

        private Sunny.UI.UIPanel pnlBottomLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopConfig = new Sunny.UI.UIPanel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiTextBox1 = new Sunny.UI.UITextBox();
            this.uiButton1 = new Sunny.UI.UIButton();
            this.lblHeartbeat = new Sunny.UI.UILabel();
            this.txtHeartbeatUrl = new Sunny.UI.UITextBox();
            this.btnAddAddress = new Sunny.UI.UIButton();
            this.btnRemoveAddress = new Sunny.UI.UIButton();
            this.btnSaveConfig = new Sunny.UI.UIButton();
            this.pnlAddressList = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlBottomLog = new Sunny.UI.UIPanel();
            this.Test = new Sunny.UI.UIButton();
            this.pnlTopConfig.SuspendLayout();
            this.pnlBottomLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopConfig
            // 
            this.pnlTopConfig.Controls.Add(this.uiLabel1);
            this.pnlTopConfig.Controls.Add(this.uiTextBox1);
            this.pnlTopConfig.Controls.Add(this.uiButton1);
            this.pnlTopConfig.Controls.Add(this.lblHeartbeat);
            this.pnlTopConfig.Controls.Add(this.txtHeartbeatUrl);
            this.pnlTopConfig.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopConfig.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlTopConfig.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.pnlTopConfig.Location = new System.Drawing.Point(0, 35);
            this.pnlTopConfig.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlTopConfig.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnlTopConfig.Name = "pnlTopConfig";
            this.pnlTopConfig.Radius = 0;
            this.pnlTopConfig.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
            this.pnlTopConfig.Size = new System.Drawing.Size(1419, 52);
            this.pnlTopConfig.TabIndex = 0;
            this.pnlTopConfig.Text = null;
            this.pnlTopConfig.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(1066, 12);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(121, 26);
            this.uiLabel1.TabIndex = 7;
            this.uiLabel1.Text = "间隔时间 ms";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTextBox1
            // 
            this.uiTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiTextBox1.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.uiTextBox1.Location = new System.Drawing.Point(1209, 13);
            this.uiTextBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTextBox1.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiTextBox1.Name = "uiTextBox1";
            this.uiTextBox1.Padding = new System.Windows.Forms.Padding(5);
            this.uiTextBox1.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.uiTextBox1.ShowText = false;
            this.uiTextBox1.Size = new System.Drawing.Size(75, 28);
            this.uiTextBox1.TabIndex = 3;
            this.uiTextBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox1.Watermark = "";
            this.uiTextBox1.TextChanged += new System.EventHandler(this.uiTextBox1_TextChanged);
            // 
            // uiButton1
            // 
            this.uiButton1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uiButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.uiButton1.Location = new System.Drawing.Point(1307, 13);
            this.uiButton1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton1.Name = "uiButton1";
            this.uiButton1.Size = new System.Drawing.Size(94, 30);
            this.uiButton1.TabIndex = 6;
            this.uiButton1.Text = "编辑心跳";
            this.uiButton1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Click += new System.EventHandler(this.uiButton1_Click);
            // 
            // lblHeartbeat
            // 
            this.lblHeartbeat.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.lblHeartbeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lblHeartbeat.Location = new System.Drawing.Point(3, 14);
            this.lblHeartbeat.Name = "lblHeartbeat";
            this.lblHeartbeat.Size = new System.Drawing.Size(97, 26);
            this.lblHeartbeat.TabIndex = 0;
            this.lblHeartbeat.Text = "心跳地址";
            this.lblHeartbeat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtHeartbeatUrl
            // 
            this.txtHeartbeatUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHeartbeatUrl.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHeartbeatUrl.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtHeartbeatUrl.Location = new System.Drawing.Point(98, 12);
            this.txtHeartbeatUrl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtHeartbeatUrl.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtHeartbeatUrl.Name = "txtHeartbeatUrl";
            this.txtHeartbeatUrl.Padding = new System.Windows.Forms.Padding(5);
            this.txtHeartbeatUrl.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.txtHeartbeatUrl.ShowText = false;
            this.txtHeartbeatUrl.Size = new System.Drawing.Size(873, 28);
            this.txtHeartbeatUrl.TabIndex = 1;
            this.txtHeartbeatUrl.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtHeartbeatUrl.Watermark = "";
            this.txtHeartbeatUrl.TextChanged += new System.EventHandler(this.txtHeartbeatUrl_TextChanged);
            // 
            // btnAddAddress
            // 
            this.btnAddAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddAddress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAddress.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(120)))));
            this.btnAddAddress.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(142)))), ((int)(((byte)(104)))));
            this.btnAddAddress.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.btnAddAddress.Location = new System.Drawing.Point(727, 77);
            this.btnAddAddress.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnAddAddress.Name = "btnAddAddress";
            this.btnAddAddress.Size = new System.Drawing.Size(86, 30);
            this.btnAddAddress.TabIndex = 2;
            this.btnAddAddress.Text = "新增地址";
            this.btnAddAddress.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddAddress.Click += new System.EventHandler(this.btnAddAddress_Click);
            // 
            // btnRemoveAddress
            // 
            this.btnRemoveAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveAddress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveAddress.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.btnRemoveAddress.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnRemoveAddress.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.btnRemoveAddress.Location = new System.Drawing.Point(871, 77);
            this.btnRemoveAddress.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnRemoveAddress.Name = "btnRemoveAddress";
            this.btnRemoveAddress.Size = new System.Drawing.Size(86, 30);
            this.btnRemoveAddress.TabIndex = 3;
            this.btnRemoveAddress.Text = "移除末条";
            this.btnRemoveAddress.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRemoveAddress.Click += new System.EventHandler(this.btnRemoveAddress_Click);
            // 
            // btnSaveConfig
            // 
            this.btnSaveConfig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveConfig.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.btnSaveConfig.Location = new System.Drawing.Point(1016, 77);
            this.btnSaveConfig.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Size = new System.Drawing.Size(94, 30);
            this.btnSaveConfig.TabIndex = 4;
            this.btnSaveConfig.Text = "保存配置";
            this.btnSaveConfig.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveConfig.Click += new System.EventHandler(this.btnSaveConfig_Click);
            // 
            // pnlAddressList
            // 
            this.pnlAddressList.AutoScroll = true;
            this.pnlAddressList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(253)))));
            this.pnlAddressList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAddressList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlAddressList.Location = new System.Drawing.Point(0, 87);
            this.pnlAddressList.Name = "pnlAddressList";
            this.pnlAddressList.Padding = new System.Windows.Forms.Padding(8);
            this.pnlAddressList.Size = new System.Drawing.Size(1419, 583);
            this.pnlAddressList.TabIndex = 1;
            this.pnlAddressList.WrapContents = false;
            // 
            // pnlBottomLog
            // 
            this.pnlBottomLog.Controls.Add(this.Test);
            this.pnlBottomLog.Controls.Add(this.btnAddAddress);
            this.pnlBottomLog.Controls.Add(this.btnRemoveAddress);
            this.pnlBottomLog.Controls.Add(this.btnSaveConfig);
            this.pnlBottomLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomLog.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlBottomLog.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.pnlBottomLog.Location = new System.Drawing.Point(0, 670);
            this.pnlBottomLog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlBottomLog.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnlBottomLog.Name = "pnlBottomLog";
            this.pnlBottomLog.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.pnlBottomLog.Radius = 0;
            this.pnlBottomLog.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
            this.pnlBottomLog.Size = new System.Drawing.Size(1419, 121);
            this.pnlBottomLog.TabIndex = 2;
            this.pnlBottomLog.Text = null;
            this.pnlBottomLog.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Test
            // 
            this.Test.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Test.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Test.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.Test.Location = new System.Drawing.Point(1223, 77);
            this.Test.MinimumSize = new System.Drawing.Size(1, 1);
            this.Test.Name = "Test";
            this.Test.Size = new System.Drawing.Size(94, 30);
            this.Test.TabIndex = 5;
            this.Test.Text = "Test";
            this.Test.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Test.Click += new System.EventHandler(this.Test_Click);
            // 
            // MesManerge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1419, 791);
            this.Controls.Add(this.pnlAddressList);
            this.Controls.Add(this.pnlBottomLog);
            this.Controls.Add(this.pnlTopConfig);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(760, 460);
            this.Name = "MesManerge";
            this.Text = "MES 上传配置管理";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 920, 620);
            this.Load += new System.EventHandler(this.MesManerge_Load);
            this.pnlTopConfig.ResumeLayout(false);
            this.pnlBottomLog.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Sunny.UI.UIButton Test;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox uiTextBox1;
    }
}