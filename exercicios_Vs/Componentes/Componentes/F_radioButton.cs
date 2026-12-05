using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_radioButton : Form
    {
        public F_radioButton()
        {
            InitializeComponent();
        }

        private void btn_selecionado1_Click(object sender, EventArgs e)
        {
            string txt;
            txt = groupBox1.Controls.OfType<RadioButton>().SingleOrDefault(RadioButton => RadioButton.Checked).Text;
            MessageBox.Show(txt);
            tb_nome.Text = txt;
        }

        private void btn_selecionado2_Click(object sender, EventArgs e)
        {
            foreach (RadioButton n in groupBox1.Controls) 
            {
                if (n.Checked) 
                {
                    tb_nome.Text = n.Text;
                }
            }
        }
    }
}
