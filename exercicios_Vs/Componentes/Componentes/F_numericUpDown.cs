using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_numericUpDown : Form
    {
        public F_numericUpDown()
        {
            InitializeComponent();
        }

        private void btn_definir_Click(object sender, EventArgs e)
        {
            if (tb_definir.Text == "")
            {
                MessageBox.Show("Nenhum numero digitado");
            }
            else if (int.Parse(tb_definir.Text) > nud_numero.Maximum)
            {
                MessageBox.Show($"Valor alto demais!\nDigite um valor menor que {nud_numero.Maximum}");
            }
            else if (int.Parse(tb_definir.Text) < nud_numero.Minimum)
            {
                MessageBox.Show($"Valor baixo demais!\nDigite um valor maior que {nud_numero.Minimum}");
            }
            else
            {
                try
                {
                    nud_numero.Value = int.Parse(tb_definir.Text);
                }
                catch
                {
                    MessageBox.Show("Digite um numero!");
                }
            }
        }

        private void F_numericUpDown_Load(object sender, EventArgs e)
        {

        }
    }
}
