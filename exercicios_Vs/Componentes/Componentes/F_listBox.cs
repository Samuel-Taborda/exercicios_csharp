using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_listBox : Form
    {
        List<string> carro = new List<string>();
        public F_listBox()
        {
            InitializeComponent();
            carro.Add("HRV");
            carro.Add("Golf");
            carro.Add("Focus");
            lb_carro.DataSource = carro;
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (tb_carro.Text == "")
            {
                MessageBox.Show("Voce nao digitou nada");
            }
            else
            {
                carro.Add(tb_carro.Text);
                lb_carro.DataSource = null;
                lb_carro.DataSource = carro;
                tb_carro.Text = "";
            }
        }

        private void btn_remover_Click(object sender, EventArgs e)
        {
            carro.RemoveAt(lb_carro.SelectedIndex);
            lb_carro.DataSource = null;
            lb_carro.DataSource = carro;
        }

        private void btn_obter_Click(object sender, EventArgs e)
        {
            MessageBox.Show(lb_carro.SelectedItem.ToString());
            tb_carro.Text = lb_carro.SelectedItem.ToString();
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            carro.Clear();
            lb_carro.DataSource = null;
            lb_carro.DataSource = carro;
        }
    }
}
