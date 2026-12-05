using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_CheckBox : Form
    {
        List<CheckBox> transp = new List<CheckBox>();
        private void F_CheckBox_Load(object sender, EventArgs e)
        {

        }
        public F_CheckBox()
        {
            InitializeComponent();
            transp.Add(cb_Carro);
            transp.Add(cb_Aviao);
            transp.Add(cb_Navio);
            transp.Add(cb_Onibus);
        }

        private void btn_transportesMarcados_Click(object sender, EventArgs e)
        {
            string txt = "";
            foreach (CheckBox i in transp)
            {
                if (i.Checked)
                {
                    txt += i.Text + ", ";
                }
            }
            MessageBox.Show(txt);
        }

        private void cb_Navio_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cb_patinete_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_patinete.Checked)
            {
                MessageBox.Show("Patinete marcado");
            }
        }

        private void btn_Check_Click(object sender, EventArgs e)
        {
            F_filhoCheckBox f = new F_filhoCheckBox();
            f.ShowDialog();
        }
    }
}
