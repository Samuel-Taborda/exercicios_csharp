using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_Veiculos : Form
    {
        F_Principal fp;
        public F_Veiculos(string v, F_Principal f)
        {
            InitializeComponent();
            tb_Lista.Text = v;
            fp = f;
        }

        private void F_Veiculos_FormClosed(object sender, FormClosedEventArgs e)
        {
           fp.valor  = tb_Lista.Text;
           fp.tb_ListaVeiculo.Text = tb_Lista.Text;
        }
    }
}
