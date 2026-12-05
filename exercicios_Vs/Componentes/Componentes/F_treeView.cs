using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_treeView : Form
    {
        public F_treeView()
        {
            InitializeComponent();
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (tb_valor.Text == "")
            {
                MessageBox.Show("Escreva um nome para a raiz!");
            }
            else
            {
                tv_valor.Nodes.Add(tb_valor.Text);
            }
        }

        private void btn_remover_Click(object sender, EventArgs e)
        {
            foreach (TreeNode re in tv_valor.Nodes)
            {
                if (re.Checked)
                {
                    tv_valor.Nodes.Remove(re);
                }
            }
        }

        private void btn_adicionarFilho_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                foreach (TreeNode certo in tv_valor.Nodes)
                {
                    if (certo.Checked == true)
                    {
                        certo.Nodes.Add(textBox1.Text);
                    }
                }

            }
            else
            {
                MessageBox.Show("Digite um nome para o filho!");
            }
        }

        private void tv_valor_AfterSelect(object sender, TreeViewEventArgs e)
        {
            foreach (TreeNode no in tv_valor.Nodes)
            {
                no.Checked = false;
            }
            tv_valor.SelectedNode.Checked = true;
        }

        private void btn_removerFilho_Click(object sender, EventArgs e)
        {
            foreach (TreeNode d in tv_valor.Nodes) 
            {
                foreach (TreeNode f in d.Nodes) 
                {
                    if (f.Checked) 
                    {
                        f.Remove();
                    }
                }
            }
        }
    }
}
