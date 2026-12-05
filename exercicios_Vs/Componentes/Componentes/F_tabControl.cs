using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_tabControl : Form
    {
        public F_tabControl()
        {
            InitializeComponent();
        }

        private void btn_nova_Click(object sender, EventArgs e)
        {
            if (tb_nome.Text == "")
            {
                MessageBox.Show("Digite um nome para a Tab!");
            }
            else
            {
                tc_componentes.TabPages.Add(tb_nome.Text);
                nud_posicao.Maximum = tc_componentes.TabPages.Count;
            }
        }

        private void btn_remover_Click(object sender, EventArgs e)
        {
            try
            {
                tc_componentes.TabPages.Remove(tc_componentes.SelectedTab);
                nud_posicao.Maximum = tc_componentes.TabPages.Count;
            }
            catch
            {
                MessageBox.Show("Selecione uma página!!");
            }
        }

        private void btn_posicionar_Click(object sender, EventArgs e)
        {
            TabPage r = new TabPage();
            r = tc_componentes.SelectedTab;
            tc_componentes.TabPages.Remove(tc_componentes.SelectedTab);
            tc_componentes.TabPages.Insert((int.Parse(nud_posicao.Text) - 1), r.Text);
        }
    }
}
