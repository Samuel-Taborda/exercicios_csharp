using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_comboBox : Form
    {
        public F_comboBox()
        {
            InitializeComponent();
        }

        private void btn_mostrar_Click(object sender, EventArgs e)
        {
            string txt = cb_transportes.Text;
            MessageBox.Show(txt);
        }

        private void btn_limpar_Click_1(object sender, EventArgs e)
        {
            cb_transportes.Items.Clear();
            cb_transportes.Text = "";
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (tb_adicionar.Text != "")
            {
                if (cb_transportes.FindString(tb_adicionar.Text) <   0)
                {
                    cb_transportes.Items.Add(tb_adicionar.Text);
                    MessageBox.Show("Item adicionado com sucesso!");
                    cb_transportes.Focus();
                }
                else
                {
                    MessageBox.Show("Ja existe esse item na lsita");
                    tb_adicionar.Focus();
                }
            }
            else 
            {
                MessageBox.Show("ERRO! Nenhum nome para item digitado");
            }
        }

        private void btn_resetar_Click(object sender, EventArgs e)
        {
            cb_transportes.Text = "";
            cb_transportes.Items.Clear();
            cb_transportes.Items.Add("Carro");
            cb_transportes.Items.Add("Aviao");
            cb_transportes.Items.Add("Navio");
            cb_transportes.Items.Add("Onibus");
        }
    }
}
