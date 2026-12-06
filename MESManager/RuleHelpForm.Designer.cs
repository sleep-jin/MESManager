using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MesManger
{
    partial class RuleHelpForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtHelp;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RuleHelpForm));
            this.txtHelp = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtHelp
            // 
            this.txtHelp.BackColor = System.Drawing.Color.White;
            this.txtHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.txtHelp.Location = new System.Drawing.Point(0, 35);
            this.txtHelp.Multiline = true;
            this.txtHelp.Name = "txtHelp";
            this.txtHelp.ReadOnly = true;
            this.txtHelp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHelp.Size = new System.Drawing.Size(1544, 917);
            this.txtHelp.TabIndex = 0;
            this.txtHelp.Text = resources.GetString("txtHelp.Text");
            // 
            // RuleHelpForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1544, 952);
            this.Controls.Add(this.txtHelp);
            this.MinimumSize = new System.Drawing.Size(560, 360);
            this.Name = "RuleHelpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "规则编写说明";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 760, 610);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
