using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_listView : Form
    {
        public F_listView()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void Limpar()
        {
            tb_id.Clear();
            tb_produto.Clear();
            tb_quantidade.Clear();
            tb_preço.Clear();
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            string[] pr = new string[4];
            pr[0] = tb_id.Text;
            pr[1] = tb_produto.Text;
            pr[2] = tb_quantidade.Text;
            pr[3] = tb_preço.Text;
            ListViewItem l = new ListViewItem(pr);
            lv_produtos.Items.Add(l);
            Limpar();
        }

        private void btn_obter_Click(object sender, EventArgs e)
        {
            tb_id.Text = lv_produtos.SelectedItems[0].SubItems[0].Text;
            tb_produto.Text = lv_produtos.SelectedItems[0].SubItems[1].Text;
            tb_quantidade.Text = lv_produtos.SelectedItems[0].SubItems[2].Text;
            tb_preço.Text = lv_produtos.SelectedItems[0].SubItems[3].Text;
        }

        private void btn_remover_Click(object sender, EventArgs e)
        {
            lv_produtos.Items.Remove(lv_produtos.SelectedItems[0]);
        }

        private void lv_produtos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_produtos.SelectedItems.Count > 0)
            {
                tb_id.Text = lv_produtos.SelectedItems[0].SubItems[0].Text;
                tb_produto.Text = lv_produtos.SelectedItems[0].SubItems[1].Text;
                tb_quantidade.Text = lv_produtos.SelectedItems[0].SubItems[2].Text;
                tb_preço.Text = lv_produtos.SelectedItems[0].SubItems[3].Text;
            }
        }
    }
}
