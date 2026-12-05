using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_timer : Form
    {
        public int cont = 0;
        Point pos;
        Point ini;
        public F_timer()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lb_1.Text = cont.ToString();
            cont++;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            cont = 0;
            lb_1.Text = cont.ToString();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (pictureBox1.Location.X == 450)
            {
                timer2.Stop();
                pictureBox1.Location = ini;
            }
            else
            {
                pos = pictureBox1.Location;
                pictureBox1.Location = new Point(pos.X + 1, pos.Y);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer2.Stop();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            timer2.Stop();
            pictureBox1.Location = ini;

        }

        private void F_timer_Load(object sender, EventArgs e)
        {
            ini = new Point(pictureBox1.Location.X, pictureBox1.Location.Y);
        }
    }
}
