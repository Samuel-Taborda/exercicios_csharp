using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace Componentes
{
    public partial class F_progressBar : Form
    {
        public F_progressBar()
        {
            InitializeComponent();
        }

        private void btn_definir_Click(object sender, EventArgs e)
        {
            pb_progresso.Maximum = int.Parse(tb_valor.Text);
        }

        private void btn_preencher_Click(object sender, EventArgs e)
        {
            pb_progresso.Value = 0;
            for (int i = 0; i <= pb_progresso.Maximum; i++) 
            {
                pb_progresso.Value = i;
                lb_porcentagem.Text = i.ToString() + "%";
                Thread.Sleep(100);
            }
        }
    }
}
