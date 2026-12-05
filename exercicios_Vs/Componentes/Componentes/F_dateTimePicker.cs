using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_dateTimePicker : Form
    {
        public F_dateTimePicker()
        {
            InitializeComponent();
        }

        private void btn_obter_Click(object sender, EventArgs e)
        {
            tb_data.Text = dtp_data.Text;
            tb_dia.Text = dtp_data.Value.Day.ToString();
            tb_mes.Text = dtp_data.Value.Month.ToString();
            tb_ano.Text = dtp_data.Value.Year.ToString();
        }

        private void btn_setar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime dateTime = new DateTime(int.Parse(tb_ano.Text), int.Parse(tb_mes.Text), int.Parse(tb_dia.Text));
                dtp_data.Value = dateTime;
            }
            catch
            {
                MessageBox.Show("Data Invalida!");
            }
        }

        private void btn_atual_Click(object sender, EventArgs e)
        {
            dtp_data.Value = DateTime.Today;
        }
    }
}
