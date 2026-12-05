using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_monthCalendar : Form
    {
        public F_monthCalendar()
        {
            InitializeComponent();
        }

        private void tb_1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_obter_Click(object sender, EventArgs e)
        {
            tb_1.Text = mc_data.SelectionStart.ToShortDateString();
            if (mc_data.SelectionStart != mc_data.SelectionEnd) 
            {
                tb_2.Text = mc_data.SelectionEnd.ToShortDateString();
            }
            tb_hoje.Text = mc_data.TodayDate.ToShortDateString();
        }
    }
}
