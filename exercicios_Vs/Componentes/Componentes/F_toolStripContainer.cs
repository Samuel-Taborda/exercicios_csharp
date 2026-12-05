using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace Componentes
{
    public partial class F_toolStripContainer : Form
    {
        private int total;
        
        public F_toolStripContainer()
        {
            InitializeComponent();
            
        }

        public void F_toolStripContainer_Load(object sender, EventArgs e)
        {
            int indice = 0;
            List<ToolStrip> bf = new List<ToolStrip>();
            int num = toolStripContainer1.TopToolStripPanel.Controls.Count;
            for (int i = 0; i < num; i++)
            {
                checkedListBox1.Items.Add(toolStripContainer1.TopToolStripPanel.Controls[i].Name);
                indice = checkedListBox1.Items.IndexOf(toolStripContainer1.TopToolStripPanel.Controls[i].Name);
                if (toolStripContainer1.TopToolStripPanel.Controls[i].Visible == false)
                {
                    checkedListBox1.SetItemChecked(indice, false);
                }
                else
                {
                    checkedListBox1.SetItemChecked(indice, true);
                }
            }
            total = checkedListBox1.Items.Count;
        }
         
        

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
                if (e.NewValue == CheckState.Checked)
                {
                    toolStripContainer1.TopToolStripPanel.Controls[e.Index].Visible = true;
                }
                else 
                {
                    toolStripContainer1.TopToolStripPanel.Controls[e.Index].Visible = false;
                }

           
        }
    }
}
