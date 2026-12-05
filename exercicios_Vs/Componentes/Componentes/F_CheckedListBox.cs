using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_checkedListBox : Form
    {
        public F_checkedListBox()
        {
            InitializeComponent();
        }

        private void btn_transportes_Click(object sender, EventArgs e)
        {
            string txt = "";
            foreach (string n in clb_transportes.CheckedItems)
            {
                txt += n + ", ";
            }
            MessageBox.Show(txt);
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            clb_transportes.Items.Clear();
        }

        private void btn_resetar_Click(object sender, EventArgs e)
        {
            clb_transportes.Items.Clear();
            clb_transportes.Items.Add("Carro", false);
            clb_transportes.Items.Add("Aviao", false);
            clb_transportes.Items.Add("Navio", false);
            clb_transportes.Items.Add("Onibus", false);
            clb_transportes.Items.Add("Trem", false);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (tb_transporte.Text == "") 
            {
                MessageBox.Show("Digite um nome");
                tb_transporte.Focus();
            }
            else 
            {
                clb_transportes.Items.Add(tb_transporte.Text);
            }
        }
    }
}
