using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_trackBar : Form
    {
        public F_trackBar()
        {
            InitializeComponent();
            tb_definir.Text = "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(tb_definir.Text) < tba_definir.Minimum || int.Parse(tb_definir.Text) > tba_definir.Maximum)
                {
                    MessageBox.Show("ERRO!\nNumero ou esta acima do maximo do Trackbar, ou abaixo do minimo");
                }
                else
                {
                    tba_definir.Value = int.Parse(tb_definir.Text);
                    lb_definir.Text = tb_definir.Text;
                }
            }
            catch 
            {
                MessageBox.Show("Digite um numero!!!");
            }
        }

        private void lb_definir_Click(object sender, EventArgs e)
        {

        }

        private void tba_definir_Scroll(object sender, EventArgs e)
        {
            tb_definir.Text = tba_definir.Value.ToString();
            lb_definir.Text = tba_definir.Value.ToString();
        }
    }
}
