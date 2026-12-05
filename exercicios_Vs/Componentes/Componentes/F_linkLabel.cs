using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Componentes
{
    public partial class F_linkLabel : Form
    {
        public F_linkLabel()
        {
            InitializeComponent();
            ll_multiplos.Links.Add(0, 6, "www.google.com.br");
            ll_multiplos.Links.Add(9, 7, "www.youtube.com");
            ll_multiplos.Links.Add(19, 5, "www.youtube.com/cfbcursos");
            tb_nome.Text = "";
        }

        private void ll_canal_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "http://youtube.com/@cfbcursos",
                    UseShellExecute = true
                });
        }

        private void ll_calculadora_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("calc.exe");
        }

        private void ll_multiplos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start
            (
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = e.Link.LinkData.ToString(),
                    UseShellExecute = true
                }
            );
        }
    }
}
