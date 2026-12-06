using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MesManger
{
    partial class RuleJsonEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        private SplitContainer mainSplit;
        private Panel leftTop;
        private Label lblTypeHint;
        private Panel leftBottom;
        private Button btnHelp;
        private Button btnSave;
        private TextBox txtJson;

        private Panel rightTop;
        private Label lblRightRed;
        private SplitContainer rightSplit;
        private Label lblPropHeader;
        private DataGridView dgvPropHints;
        private DataGridViewTextBoxColumn colPropExpr;
        private DataGridViewTextBoxColumn colPropRemark;
        private Label lblPlcHeader;
        private DataGridView dgvPlcHints;
        private DataGridViewTextBoxColumn colPlcExpr;
        private DataGridViewTextBoxColumn colPlcRemark;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.txtJson = new System.Windows.Forms.TextBox();
            this.leftTop = new System.Windows.Forms.Panel();
            this.lblTypeHint = new System.Windows.Forms.Label();
            this.leftBottom = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.Save = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.rightSplit = new System.Windows.Forms.SplitContainer();
            this.dgvPropHints = new System.Windows.Forms.DataGridView();
            this.colPropExpr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPropRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPropHeader = new System.Windows.Forms.Label();
            this.dgvPlcHints = new System.Windows.Forms.DataGridView();
            this.colPlcExpr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlcRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPlcHeader = new System.Windows.Forms.Label();
            this.rightTop = new System.Windows.Forms.Panel();
            this.lblRightRed = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.leftTop.SuspendLayout();
            this.leftBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rightSplit)).BeginInit();
            this.rightSplit.Panel1.SuspendLayout();
            this.rightSplit.Panel2.SuspendLayout();
            this.rightSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropHints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlcHints)).BeginInit();
            this.rightTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainSplit
            // 
            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.Location = new System.Drawing.Point(0, 35);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.txtJson);
            this.mainSplit.Panel1.Controls.Add(this.leftTop);
            this.mainSplit.Panel1.Controls.Add(this.leftBottom);
            this.mainSplit.Panel1MinSize = 420;
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.rightSplit);
            this.mainSplit.Panel2.Controls.Add(this.rightTop);
            this.mainSplit.Panel2MinSize = 300;
            this.mainSplit.Size = new System.Drawing.Size(1576, 737);
            this.mainSplit.SplitterDistance = 1093;
            this.mainSplit.TabIndex = 0;
            // 
            // txtJson
            // 
            this.txtJson.AcceptsTab = true;
            this.txtJson.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJson.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJson.Location = new System.Drawing.Point(0, 42);
            this.txtJson.Multiline = true;
            this.txtJson.Name = "txtJson";
            this.txtJson.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtJson.Size = new System.Drawing.Size(1093, 647);
            this.txtJson.TabIndex = 0;
            this.txtJson.WordWrap = false;
            // 
            // leftTop
            // 
            this.leftTop.Controls.Add(this.lblTypeHint);
            this.leftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftTop.Location = new System.Drawing.Point(0, 0);
            this.leftTop.Name = "leftTop";
            this.leftTop.Padding = new System.Windows.Forms.Padding(8, 6, 8, 4);
            this.leftTop.Size = new System.Drawing.Size(1093, 42);
            this.leftTop.TabIndex = 1;
            // 
            // lblTypeHint
            // 
            this.lblTypeHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTypeHint.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTypeHint.Location = new System.Drawing.Point(8, 6);
            this.lblTypeHint.Name = "lblTypeHint";
            this.lblTypeHint.Size = new System.Drawing.Size(1077, 32);
            this.lblTypeHint.TabIndex = 0;
            this.lblTypeHint.Tag = "TargetType: string / int/int16/int32 / double / bool / short";
            this.lblTypeHint.Text = "SourceType: Property / PlcTag / Constant / Expression  |  TargetType: string / in" +
    "t/int16/int32 / double / bool / short";
            this.lblTypeHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // leftBottom
            // 
            this.leftBottom.Controls.Add(this.button1);
            this.leftBottom.Controls.Add(this.Save);
            this.leftBottom.Controls.Add(this.btnHelp);
            this.leftBottom.Controls.Add(this.btnSave);
            this.leftBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.leftBottom.Location = new System.Drawing.Point(0, 689);
            this.leftBottom.Name = "leftBottom";
            this.leftBottom.Padding = new System.Windows.Forms.Padding(8);
            this.leftBottom.Size = new System.Drawing.Size(1093, 48);
            this.leftBottom.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Left;
            this.button1.Location = new System.Drawing.Point(151, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 32);
            this.button1.TabIndex = 7;
            this.button1.Text = "校验规则";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Save
            // 
            this.Save.Dock = System.Windows.Forms.DockStyle.Right;
            this.Save.Location = new System.Drawing.Point(825, 8);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(130, 32);
            this.Save.TabIndex = 6;
            this.Save.Text = "保存表格";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnHelp.Location = new System.Drawing.Point(8, 8);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(143, 32);
            this.btnHelp.TabIndex = 3;
            this.btnHelp.Text = "帮助文档";
            this.btnHelp.UseVisualStyleBackColor = true;
            this.btnHelp.Click += new System.EventHandler(this.BtnHelp_Click);
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSave.Location = new System.Drawing.Point(955, 8);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 32);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "保存规则";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // rightSplit
            // 
            this.rightSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightSplit.Location = new System.Drawing.Point(0, 42);
            this.rightSplit.Name = "rightSplit";
            this.rightSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // rightSplit.Panel1
            // 
            this.rightSplit.Panel1.Controls.Add(this.dgvPropHints);
            this.rightSplit.Panel1.Controls.Add(this.lblPropHeader);
            this.rightSplit.Panel1MinSize = 140;
            // 
            // rightSplit.Panel2
            // 
            this.rightSplit.Panel2.Controls.Add(this.dgvPlcHints);
            this.rightSplit.Panel2.Controls.Add(this.lblPlcHeader);
            this.rightSplit.Panel2MinSize = 140;
            this.rightSplit.Size = new System.Drawing.Size(479, 695);
            this.rightSplit.SplitterDistance = 344;
            this.rightSplit.TabIndex = 1;
            // 
            // dgvPropHints
            // 
            this.dgvPropHints.AllowUserToAddRows = false;
            this.dgvPropHints.AllowUserToDeleteRows = false;
            this.dgvPropHints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPropHints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPropHints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPropExpr,
            this.colPropRemark});
            this.dgvPropHints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPropHints.Location = new System.Drawing.Point(0, 26);
            this.dgvPropHints.Name = "dgvPropHints";
            this.dgvPropHints.RowHeadersVisible = false;
            this.dgvPropHints.RowHeadersWidth = 62;
            this.dgvPropHints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPropHints.Size = new System.Drawing.Size(479, 318);
            this.dgvPropHints.TabIndex = 0;
            // 
            // colPropExpr
            // 
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Red;
            this.colPropExpr.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPropExpr.FillWeight = 48F;
            this.colPropExpr.HeaderText = "属性 / 表达式";
            this.colPropExpr.MinimumWidth = 8;
            this.colPropExpr.Name = "colPropExpr";
            this.colPropExpr.ReadOnly = true;
            // 
            // colPropRemark
            // 
            this.colPropRemark.FillWeight = 52F;
            this.colPropRemark.HeaderText = "备注（可空）";
            this.colPropRemark.MinimumWidth = 8;
            this.colPropRemark.Name = "colPropRemark";
            // 
            // lblPropHeader
            // 
            this.lblPropHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPropHeader.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPropHeader.Location = new System.Drawing.Point(0, 0);
            this.lblPropHeader.Name = "lblPropHeader";
            this.lblPropHeader.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblPropHeader.Size = new System.Drawing.Size(479, 26);
            this.lblPropHeader.TabIndex = 1;
            this.lblPropHeader.Text = "属性备注（Property）";
            this.lblPropHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvPlcHints
            // 
            this.dgvPlcHints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlcHints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlcHints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPlcExpr,
            this.colPlcRemark});
            this.dgvPlcHints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPlcHints.Location = new System.Drawing.Point(0, 26);
            this.dgvPlcHints.Name = "dgvPlcHints";
            this.dgvPlcHints.RowHeadersVisible = false;
            this.dgvPlcHints.RowHeadersWidth = 62;
            this.dgvPlcHints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlcHints.Size = new System.Drawing.Size(479, 321);
            this.dgvPlcHints.TabIndex = 0;
            // 
            // colPlcExpr
            // 
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Red;
            this.colPlcExpr.DefaultCellStyle = dataGridViewCellStyle2;
            this.colPlcExpr.FillWeight = 48F;
            this.colPlcExpr.HeaderText = "PLC 表达式（可编辑）";
            this.colPlcExpr.MinimumWidth = 8;
            this.colPlcExpr.Name = "colPlcExpr";
            // 
            // colPlcRemark
            // 
            this.colPlcRemark.FillWeight = 52F;
            this.colPlcRemark.HeaderText = "备注（可空）";
            this.colPlcRemark.MinimumWidth = 8;
            this.colPlcRemark.Name = "colPlcRemark";
            // 
            // lblPlcHeader
            // 
            this.lblPlcHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPlcHeader.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlcHeader.Location = new System.Drawing.Point(0, 0);
            this.lblPlcHeader.Name = "lblPlcHeader";
            this.lblPlcHeader.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblPlcHeader.Size = new System.Drawing.Size(479, 26);
            this.lblPlcHeader.TabIndex = 1;
            this.lblPlcHeader.Text = "PLC 备注（Read.PLC）";
            this.lblPlcHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rightTop
            // 
            this.rightTop.Controls.Add(this.lblRightRed);
            this.rightTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.rightTop.Location = new System.Drawing.Point(0, 0);
            this.rightTop.Name = "rightTop";
            this.rightTop.Padding = new System.Windows.Forms.Padding(8, 6, 8, 4);
            this.rightTop.Size = new System.Drawing.Size(479, 42);
            this.rightTop.TabIndex = 0;
            // 
            // lblRightRed
            // 
            this.lblRightRed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRightRed.ForeColor = System.Drawing.Color.Red;
            this.lblRightRed.Location = new System.Drawing.Point(8, 6);
            this.lblRightRed.Name = "lblRightRed";
            this.lblRightRed.Size = new System.Drawing.Size(463, 32);
            this.lblRightRed.TabIndex = 0;
            this.lblRightRed.Text = "读取PLC写 PLC(地址, 长度, 数据类型)";
            this.lblRightRed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RuleJsonEditorForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1576, 772);
            this.Controls.Add(this.mainSplit);
            this.MinimumSize = new System.Drawing.Size(920, 520);
            this.Name = "RuleJsonEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "编辑上传规则 (JSON)";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 1104, 621);
            this.Shown += new System.EventHandler(this.RuleJsonEditorForm_Shown);
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel1.PerformLayout();
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.leftTop.ResumeLayout(false);
            this.leftBottom.ResumeLayout(false);
            this.rightSplit.Panel1.ResumeLayout(false);
            this.rightSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rightSplit)).EndInit();
            this.rightSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropHints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlcHints)).EndInit();
            this.rightTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Button Save;
        private Button button1;
    }
}
