namespace Componentes
{
    public partial class F_Principal : Form
    {
        public string valor;
        public F_Principal()
        {
            InitializeComponent();
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (tb_Veiculo.Text == "")
            {
                MessageBox.Show("Digite um Veiculo");
                tb_Veiculo.Focus();
            }
            else
            {
                if (tb_ListaVeiculo.Text == "")
                {
                    tb_ListaVeiculo.Text = ($"{tb_ListaVeiculo.Text + tb_Veiculo.Text}");
                    tb_Veiculo.Text = "";
                    tb_Veiculo.Focus();
                }
                else
                {
                    tb_ListaVeiculo.Text = ($"{tb_ListaVeiculo.Text + ", " + tb_Veiculo.Text}");
                    tb_Veiculo.Text = "";
                    tb_Veiculo.Focus();
                }
            }
        }

        private void btn_Limpar_Click(object sender, EventArgs e)
        {
            tb_ListaVeiculo.Text = "";
            tb_Veiculo.Clear();
            tb_Veiculo.Focus();
        }

        private void btn_Veiculo_Click(object sender, EventArgs e)
        {
            F_Veiculos f2 = new F_Veiculos(tb_ListaVeiculo.Text, this);
            f2.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(valor);
        }

        private void checkBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_CheckBox f_CheckBox = new F_CheckBox();
            f_CheckBox.ShowDialog();
        }

        private void checkedListBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_checkedListBox f_checkedListBox = new F_checkedListBox();
            f_checkedListBox.ShowDialog();
        }

        private void comboBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_comboBox f_comboBox = new F_comboBox();
            f_comboBox.ShowDialog();
        }

        private void dateTimePickerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_dateTimePicker f_dateTimePicker = new F_dateTimePicker();
            f_dateTimePicker.ShowDialog();
        }

        private void labelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_linkLabel f_linkLabel = new F_linkLabel();
            f_linkLabel.ShowDialog();
        }

        private void listBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_listBox f_listBox = new F_listBox();
            f_listBox.ShowDialog();
        }

        private void listViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_listView f_listView = new F_listView();
            f_listView.ShowDialog();
        }

        private void maskedTextBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_maskedTextBox f_maskedTextBox = new F_maskedTextBox();
            f_maskedTextBox.ShowDialog();
        }

        private void monthCalendarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_monthCalendar f_monthCalendar = new F_monthCalendar();
            f_monthCalendar.ShowDialog();
        }

        private void tsmi_restaurar_Click(object sender, EventArgs e)
        {
            this.Refresh();
        }

        private void tsmi_fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsmi_mensagm_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Negro maldito");
        }

        private void numericUpDownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_numericUpDown f_numericUpDown = new F_numericUpDown();
            f_numericUpDown.ShowDialog();
        }

        private void pictureBoxERecursosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_pictureBox f_pictureBox = new F_pictureBox();
            f_pictureBox.ShowDialog();
        }

        private void progessbarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_progressBar f_progressBar = new F_progressBar();
            f_progressBar.ShowDialog();
        }

        private void radioButtonToolStripMenuItem_Click(object sender, EventArgs e)

        {
            F_radioButton f_radioButton = new F_radioButton();
            f_radioButton.ShowDialog();
        }

        private void trackBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_trackBar f_trackBar = new F_trackBar();
            f_trackBar.ShowDialog();
        }

        private void treeViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_treeView f_treeView = new F_treeView();
            f_treeView.ShowDialog();
        }

        private void webBrowserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_splitContainer f_splitContainer = new F_splitContainer();
            f_splitContainer.ShowDialog();
        }

        private void tabControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_tabControl f_tabControl = new F_tabControl();
            f_tabControl.ShowDialog();
        }

        private void tableLayoutPanelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_tableLayoutPanel f_tableLayoutPanel = new F_tableLayoutPanel();
            f_tableLayoutPanel.ShowDialog();
        }

        private void toolStripContainerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_toolStripContainer f_toolStripContainer = new F_toolStripContainer();
            f_toolStripContainer.ShowDialog();
        }

        private void backGroundWorkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_backGroundWorker f_backGroundWorker = new F_backGroundWorker();
            f_backGroundWorker.Show();
        }

        private void timerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_timer f_timer = new F_timer();
            f_timer.ShowDialog();
        }

        private void sQLiteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            F_SQLite f_SQLite = new F_SQLite();
            f_SQLite.Show();
        }
    }
}
