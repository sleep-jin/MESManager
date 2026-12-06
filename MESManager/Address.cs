using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MesManger;

namespace MesManger
{
    /// <summary>
    /// 单条地址显示与操作控件：仅负责 URL 展示以及触发“编辑上传”和“上传”。
    /// </summary>
    public partial class Address : UserControl
    {
        public string URL
        {
            get => txtAddressUrl.Text;
            set => txtAddressUrl.Text = value;
        }
        public int Index { get; set; }
        public Address(int index)
        {
            InitializeComponent();
            Index = index;
        }

        private void btnEditUpload_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(URL))
            {
                MessageBox.Show("请先输入有效的地址 URL。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RuleJsonEditorForm ruleJsonEditor = new RuleJsonEditorForm(Index);
            ruleJsonEditor.Show();
        }

        private void txtAddressUrl_TextChanged(object sender, EventArgs e)
        {
            if (Core.RulerUrls != null && Index >= 0 && Index < Core.RulerUrls.Count)
                Core.RulerUrls[Index].Url = txtAddressUrl.Text;
        }
    }
}