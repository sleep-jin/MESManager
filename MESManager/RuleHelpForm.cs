using Sunny.UI;
using System;
using System.Windows.Forms;

namespace MesManger
{
    /// <summary>
    /// 规则编写说明窗体：展示规则 JSON 的结构、取值优先级、字段含义与示例。
    /// </summary>
    public partial class RuleHelpForm : UIForm
    {
        public RuleHelpForm()
        {
            InitializeComponent();
            txtHelp.Select(0, 0);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static string NormalizeLineBreaks(string text)
        {
            return (text ?? string.Empty).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
