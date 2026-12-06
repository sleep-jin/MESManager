using DataClass;
using MesManger;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MesManger
{
    /// <summary>
    /// MES 管理窗体：管理心跳地址、多条 Address 上传项及全局配置持久化。
    /// </summary>
    public partial class MesManerge : UIForm
    {

        public string HeartbeatUrl
        {
            get { return txtHeartbeatUrl != null ? (txtHeartbeatUrl.Text ?? string.Empty).Trim() : string.Empty; }
            set
            {
                if (txtHeartbeatUrl != null)
                {
                    txtHeartbeatUrl.Text = value ?? string.Empty;
                }
            }
        }

        public MesManerge()
        {
            InitializeComponent();
            /// 加载配置测试
            Core.Load();
        }
        /// <summary>
        /// 加载控件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private  void MesManerge_Load(object sender, EventArgs e)
        {
            if (Core.RulerUrls == null) Core.RulerUrls = new List<RulerUrl>();
            for (int i = 0; i < Core.RulerUrls.Count; i++)
            {
                pnlAddressList.Controls.Add(new Address(i) { URL = Core.RulerUrls[i].Url });
            }
            // 加载心跳地址
            if (Core._HearURL != null)
            {
                txtHeartbeatUrl.Text = Core._HearURL.Url ?? string.Empty;
                uiTextBox1.Text = Core._HearURL.Time.ToString();
            }
        }
        private void btnRemoveAddress_Click(object sender, EventArgs e)
        {
            int count = Core.RulerUrls.Count;
            if (count == 0)
            {
                UIMessageBox.ShowWarning("当前没有可移除的地址项。");
                return;
            }
            Core.RulerUrls.RemoveAt(count - 1); // 移除最后一个上传地址项
            pnlAddressList.Controls.RemoveAt(count - 1); // 移除对应的控件
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            Core.Save();
        }

        /// <summary>
        /// 测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void btnAddAddress_Click(object sender, EventArgs e)
        {
            pnlAddressList.Controls.Add(new Address(Core.RulerUrls.Count));
            Core.RulerUrls.Add(new RulerUrl { Url = string.Empty, Rulee = string.Empty });
        }

        private async void Test_Click(object sender, EventArgs e)
        {
            if (Core.RulerUrls == null || Core.RulerUrls.Count == 0)
            {
                UIMessageBox.ShowWarning("当前没有任何配置，无法测试。");
                return;
            }

            StringBuilder sb = new StringBuilder();
            if (Core._HearURL != null && !string.IsNullOrWhiteSpace(Core._HearURL.Url))
            {
                string heartbeatResult = await Core.GeneratePayloadJsonAsync(Core._HearURL);
                sb.AppendLine("========== 心跳地址 ==========");
                sb.AppendLine(heartbeatResult);
                sb.AppendLine();
            }
            foreach (var item in Core.RulerUrls)
            {
                if (string.IsNullOrWhiteSpace(item.Url))
                    continue;

                sb.AppendLine("========== URL: " + item.Url + " ==========");

                // 一行代码搞定解析和生成，全部交由 Core 处理
                string result = await Core.GeneratePayloadJsonAsync(item);

                sb.AppendLine(result);
                sb.AppendLine();
            }

            // 弹窗展示最终结果
            using (Form resultForm = new Form())
            {
                resultForm.Text = "上传报文预览 (真实数据)";
                resultForm.Size = new System.Drawing.Size(600, 600);
                resultForm.StartPosition = FormStartPosition.CenterParent;

                TextBox txtResult = new TextBox();
                txtResult.Multiline = true;
                txtResult.ScrollBars = ScrollBars.Both;
                txtResult.Dock = DockStyle.Fill;
                txtResult.Font = new System.Drawing.Font("Consolas", 10F);
                txtResult.Text = sb.ToString();
                txtResult.ReadOnly = true;

                resultForm.Controls.Add(txtResult);
                resultForm.ShowDialog(this);
            }
        }
        #region 心跳地址配置
        private void txtHeartbeatUrl_TextChanged(object sender, EventArgs e)
        {
            Core._HearURL.Url = txtHeartbeatUrl.Text.Trim();
        }

        private void uiTextBox1_TextChanged(object sender, EventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                if (int.TryParse(uiTextBox1.Text.Trim(), out int time))
                {
                    Core._HearURL.Time = time;
                }
            });
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            RuleJsonEditorForm jsonEditorForm = new RuleJsonEditorForm(Core._HearURL);
            jsonEditorForm.ShowDialog();
        }
        #endregion
    }
}