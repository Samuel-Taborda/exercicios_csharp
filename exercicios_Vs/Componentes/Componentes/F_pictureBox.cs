using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_pictureBox : Form
    {
        public F_pictureBox()
        {
            InitializeComponent();
        }

        private void F_pictureBox_Load(object sender, EventArgs e)
        {
            lb_canal.Text = Properties.Resources.Canal;
            pb_icone.Image = Properties.Resources.imagem;
        }
    }
}
