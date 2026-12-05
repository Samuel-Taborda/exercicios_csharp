using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_maskedTextBox : Form
    {
        public F_maskedTextBox()
        {
            InitializeComponent();
        }

        private void btn_obter_Click(object sender, EventArgs e)
        {
            if (cb_c.Checked)
            {
                mtb_cpf.TextMaskFormat = MaskFormat.IncludeLiterals;
                MessageBox.Show(mtb_cpf.Text);
            }
            else 
            {
                mtb_cpf.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                MessageBox.Show(mtb_cpf.Text);
            }
        }
    }
}
