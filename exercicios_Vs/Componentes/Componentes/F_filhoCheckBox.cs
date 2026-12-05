using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_filhoCheckBox : Form
    {
        public F_CheckBox f_CheckBox;
        public F_filhoCheckBox()
        {
            InitializeComponent();
            f_CheckBox = Application.OpenForms["F_CheckBox"] as F_CheckBox;
            cb_Carro.Checked = f_CheckBox.cb_Carro.Checked;
            cb_Aviao.Checked = f_CheckBox.cb_Aviao.Checked;
            cb_Navio.Checked = f_CheckBox.cb_Navio.Checked;
            cb_Onibus.Checked = f_CheckBox.cb_Onibus.Checked;
        }

        private void cb_Carro_CheckedChanged(object sender, EventArgs e)
        {
            f_CheckBox.cb_Carro.Checked = cb_Carro.Checked;
        }
        private void cb_Aviao_CheckedChanged(object sender, EventArgs e)
        {
            f_CheckBox.cb_Aviao.Checked = cb_Aviao.Checked;
        }
        private void cb_Navio_CheckedChanged(object sender, EventArgs e)
        {
            f_CheckBox.cb_Navio.Checked = cb_Navio.Checked;
        }
        private void cb_Onibus_CheckedChanged(object sender, EventArgs e)
        {
            f_CheckBox.cb_Onibus.Checked = cb_Onibus.Checked;
        }
    }
}
