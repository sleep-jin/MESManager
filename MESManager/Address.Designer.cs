namespace MesManger
{
    partial class Address
    {
        private System.ComponentModel.IContainer components = null;

        private Sunny.UI.UILabel lblAddressUrl;
        private Sunny.UI.UITextBox txtAddressUrl;
        private Sunny.UI.UIButton btnEditUpload;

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
            this.lblAddressUrl = new Sunny.UI.UILabel();
            this.txtAddressUrl = new Sunny.UI.UITextBox();
            this.btnEditUpload = new Sunny.UI.UIButton();
            this.SuspendLayout();
            // 
            // lblAddressUrl
            // 
            this.lblAddressUrl.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAddressUrl.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.lblAddressUrl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lblAddressUrl.Location = new System.Drawing.Point(9, 8);
            this.lblAddressUrl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddressUrl.Name = "lblAddressUrl";
            this.lblAddressUrl.Size = new System.Drawing.Size(111, 39);
            this.lblAddressUrl.TabIndex = 0;
            this.lblAddressUrl.Text = "地址URL";
            this.lblAddressUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAddressUrl
            // 
            this.txtAddressUrl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAddressUrl.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAddressUrl.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtAddressUrl.Location = new System.Drawing.Point(126, 6);
            this.txtAddressUrl.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtAddressUrl.MinimumSize = new System.Drawing.Size(2, 24);
            this.txtAddressUrl.Name = "txtAddressUrl";
            this.txtAddressUrl.Padding = new System.Windows.Forms.Padding(8);
            this.txtAddressUrl.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.txtAddressUrl.ShowText = false;
            this.txtAddressUrl.Size = new System.Drawing.Size(1334, 42);
            this.txtAddressUrl.TabIndex = 1;
            this.txtAddressUrl.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtAddressUrl.Watermark = "";
            this.txtAddressUrl.TextChanged += new System.EventHandler(this.txtAddressUrl_TextChanged);
            // 
            // btnEditUpload
            // 
            this.btnEditUpload.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnEditUpload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditUpload.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(135)))), ((int)(((byte)(185)))));
            this.btnEditUpload.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(118)))), ((int)(((byte)(168)))));
            this.btnEditUpload.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.btnEditUpload.Location = new System.Drawing.Point(1470, 5);
            this.btnEditUpload.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditUpload.MinimumSize = new System.Drawing.Size(2, 2);
            this.btnEditUpload.Name = "btnEditUpload";
            this.btnEditUpload.Size = new System.Drawing.Size(96, 42);
            this.btnEditUpload.TabIndex = 2;
            this.btnEditUpload.Text = "编辑";
            this.btnEditUpload.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEditUpload.Click += new System.EventHandler(this.btnEditUpload_Click);
            // 
            // Address
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.lblAddressUrl);
            this.Controls.Add(this.txtAddressUrl);
            this.Controls.Add(this.btnEditUpload);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Address";
            this.Size = new System.Drawing.Size(1570, 54);
            this.ResumeLayout(false);

        }
    }
}