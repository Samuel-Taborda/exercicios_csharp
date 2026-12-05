namespace Componentes
{
    partial class F_Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_Principal));
            btn_adicionar = new Button();
            tb_ListaVeiculo = new TextBox();
            lb_text = new Label();
            tb_Veiculo = new TextBox();
            btn_Limpar = new Button();
            btn_Veiculo = new Button();
            btn_mostrar = new Button();
            menuStrip1 = new MenuStrip();
            listaToolStripMenuItem = new ToolStripMenuItem();
            checkBoxToolStripMenuItem = new ToolStripMenuItem();
            checkedListBoxToolStripMenuItem = new ToolStripMenuItem();
            comboBoxToolStripMenuItem = new ToolStripMenuItem();
            dateTimePickerToolStripMenuItem = new ToolStripMenuItem();
            labelToolStripMenuItem = new ToolStripMenuItem();
            listBoxToolStripMenuItem = new ToolStripMenuItem();
            listViewToolStripMenuItem = new ToolStripMenuItem();
            maskedTextBoxToolStripMenuItem = new ToolStripMenuItem();
            monthCalendarToolStripMenuItem = new ToolStripMenuItem();
            numericUpDownToolStripMenuItem = new ToolStripMenuItem();
            pictureBoxERecursosToolStripMenuItem = new ToolStripMenuItem();
            progessbarToolStripMenuItem = new ToolStripMenuItem();
            radioButtonToolStripMenuItem = new ToolStripMenuItem();
            trackBarToolStripMenuItem = new ToolStripMenuItem();
            treeViewToolStripMenuItem = new ToolStripMenuItem();
            webBrowserToolStripMenuItem = new ToolStripMenuItem();
            tabControlToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanelToolStripMenuItem = new ToolStripMenuItem();
            toolStripContainerToolStripMenuItem = new ToolStripMenuItem();
            backGroundWorkerToolStripMenuItem = new ToolStripMenuItem();
            timerToolStripMenuItem = new ToolStripMenuItem();
            menuNotificacoes = new ContextMenuStrip(components);
            tsmi_restaurar = new ToolStripMenuItem();
            tsmi_mensagm = new ToolStripMenuItem();
            tsmi_fechar = new ToolStripMenuItem();
            ni_CFB = new NotifyIcon(components);
            sQLiteToolStripMenuItem = new ToolStripMenuItem();
            sQLiteToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            menuNotificacoes.SuspendLayout();
            SuspendLayout();
            // 
            // btn_adicionar
            // 
            btn_adicionar.Location = new Point(153, 47);
            btn_adicionar.Name = "btn_adicionar";
            btn_adicionar.Size = new Size(75, 23);
            btn_adicionar.TabIndex = 0;
            btn_adicionar.Text = "Adicionar";
            btn_adicionar.UseVisualStyleBackColor = true;
            btn_adicionar.Click += btn_adicionar_Click;
            // 
            // tb_ListaVeiculo
            // 
            tb_ListaVeiculo.Font = new Font("Segoe UI", 12F);
            tb_ListaVeiculo.Location = new Point(12, 76);
            tb_ListaVeiculo.Multiline = true;
            tb_ListaVeiculo.Name = "tb_ListaVeiculo";
            tb_ListaVeiculo.ReadOnly = true;
            tb_ListaVeiculo.Size = new Size(216, 284);
            tb_ListaVeiculo.TabIndex = 1;
            // 
            // lb_text
            // 
            lb_text.AutoSize = true;
            lb_text.Location = new Point(12, 29);
            lb_text.Name = "lb_text";
            lb_text.Size = new Size(100, 15);
            lb_text.TabIndex = 2;
            lb_text.Text = "Digite um Veiculo";
            // 
            // tb_Veiculo
            // 
            tb_Veiculo.Location = new Point(12, 47);
            tb_Veiculo.Name = "tb_Veiculo";
            tb_Veiculo.Size = new Size(135, 23);
            tb_Veiculo.TabIndex = 3;
            // 
            // btn_Limpar
            // 
            btn_Limpar.Location = new Point(12, 366);
            btn_Limpar.Name = "btn_Limpar";
            btn_Limpar.Size = new Size(216, 23);
            btn_Limpar.TabIndex = 4;
            btn_Limpar.Text = "Limpar";
            btn_Limpar.UseVisualStyleBackColor = true;
            btn_Limpar.Click += btn_Limpar_Click;
            // 
            // btn_Veiculo
            // 
            btn_Veiculo.Location = new Point(12, 395);
            btn_Veiculo.Name = "btn_Veiculo";
            btn_Veiculo.Size = new Size(216, 23);
            btn_Veiculo.TabIndex = 5;
            btn_Veiculo.Text = "Mostrar Veiculos";
            btn_Veiculo.UseVisualStyleBackColor = true;
            btn_Veiculo.Click += btn_Veiculo_Click;
            // 
            // btn_mostrar
            // 
            btn_mostrar.Location = new Point(12, 424);
            btn_mostrar.Name = "btn_mostrar";
            btn_mostrar.Size = new Size(216, 23);
            btn_mostrar.TabIndex = 6;
            btn_mostrar.Text = "Mostar valor";
            btn_mostrar.UseVisualStyleBackColor = true;
            btn_mostrar.Click += button1_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { listaToolStripMenuItem, sQLiteToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(254, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // listaToolStripMenuItem
            // 
            listaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { checkBoxToolStripMenuItem, checkedListBoxToolStripMenuItem, comboBoxToolStripMenuItem, dateTimePickerToolStripMenuItem, labelToolStripMenuItem, listBoxToolStripMenuItem, listViewToolStripMenuItem, maskedTextBoxToolStripMenuItem, monthCalendarToolStripMenuItem, numericUpDownToolStripMenuItem, pictureBoxERecursosToolStripMenuItem, progessbarToolStripMenuItem, radioButtonToolStripMenuItem, trackBarToolStripMenuItem, treeViewToolStripMenuItem, webBrowserToolStripMenuItem, tabControlToolStripMenuItem, tableLayoutPanelToolStripMenuItem, toolStripContainerToolStripMenuItem, backGroundWorkerToolStripMenuItem, timerToolStripMenuItem });
            listaToolStripMenuItem.Name = "listaToolStripMenuItem";
            listaToolStripMenuItem.Size = new Size(94, 20);
            listaToolStripMenuItem.Text = "Componentes";
            // 
            // checkBoxToolStripMenuItem
            // 
            checkBoxToolStripMenuItem.Name = "checkBoxToolStripMenuItem";
            checkBoxToolStripMenuItem.Size = new Size(190, 22);
            checkBoxToolStripMenuItem.Text = "CheckBox";
            checkBoxToolStripMenuItem.Click += checkBoxToolStripMenuItem_Click;
            // 
            // checkedListBoxToolStripMenuItem
            // 
            checkedListBoxToolStripMenuItem.Name = "checkedListBoxToolStripMenuItem";
            checkedListBoxToolStripMenuItem.Size = new Size(190, 22);
            checkedListBoxToolStripMenuItem.Text = "CheckedListBox";
            checkedListBoxToolStripMenuItem.Click += checkedListBoxToolStripMenuItem_Click;
            // 
            // comboBoxToolStripMenuItem
            // 
            comboBoxToolStripMenuItem.Name = "comboBoxToolStripMenuItem";
            comboBoxToolStripMenuItem.Size = new Size(190, 22);
            comboBoxToolStripMenuItem.Text = "ComboBox";
            comboBoxToolStripMenuItem.Click += comboBoxToolStripMenuItem_Click;
            // 
            // dateTimePickerToolStripMenuItem
            // 
            dateTimePickerToolStripMenuItem.Name = "dateTimePickerToolStripMenuItem";
            dateTimePickerToolStripMenuItem.Size = new Size(190, 22);
            dateTimePickerToolStripMenuItem.Text = "DateTimePicker";
            dateTimePickerToolStripMenuItem.Click += dateTimePickerToolStripMenuItem_Click;
            // 
            // labelToolStripMenuItem
            // 
            labelToolStripMenuItem.Name = "labelToolStripMenuItem";
            labelToolStripMenuItem.Size = new Size(190, 22);
            labelToolStripMenuItem.Text = "Label | LinkLabel";
            labelToolStripMenuItem.Click += labelToolStripMenuItem_Click;
            // 
            // listBoxToolStripMenuItem
            // 
            listBoxToolStripMenuItem.Name = "listBoxToolStripMenuItem";
            listBoxToolStripMenuItem.Size = new Size(190, 22);
            listBoxToolStripMenuItem.Text = "ListBox";
            listBoxToolStripMenuItem.Click += listBoxToolStripMenuItem_Click;
            // 
            // listViewToolStripMenuItem
            // 
            listViewToolStripMenuItem.Name = "listViewToolStripMenuItem";
            listViewToolStripMenuItem.Size = new Size(190, 22);
            listViewToolStripMenuItem.Text = "ListView";
            listViewToolStripMenuItem.Click += listViewToolStripMenuItem_Click;
            // 
            // maskedTextBoxToolStripMenuItem
            // 
            maskedTextBoxToolStripMenuItem.Name = "maskedTextBoxToolStripMenuItem";
            maskedTextBoxToolStripMenuItem.Size = new Size(190, 22);
            maskedTextBoxToolStripMenuItem.Text = "MaskedTextBox";
            maskedTextBoxToolStripMenuItem.Click += maskedTextBoxToolStripMenuItem_Click;
            // 
            // monthCalendarToolStripMenuItem
            // 
            monthCalendarToolStripMenuItem.Name = "monthCalendarToolStripMenuItem";
            monthCalendarToolStripMenuItem.Size = new Size(190, 22);
            monthCalendarToolStripMenuItem.Text = "MonthCalendar";
            monthCalendarToolStripMenuItem.Click += monthCalendarToolStripMenuItem_Click;
            // 
            // numericUpDownToolStripMenuItem
            // 
            numericUpDownToolStripMenuItem.Name = "numericUpDownToolStripMenuItem";
            numericUpDownToolStripMenuItem.Size = new Size(190, 22);
            numericUpDownToolStripMenuItem.Text = "NumericUpDown";
            numericUpDownToolStripMenuItem.Click += numericUpDownToolStripMenuItem_Click;
            // 
            // pictureBoxERecursosToolStripMenuItem
            // 
            pictureBoxERecursosToolStripMenuItem.Name = "pictureBoxERecursosToolStripMenuItem";
            pictureBoxERecursosToolStripMenuItem.Size = new Size(190, 22);
            pictureBoxERecursosToolStripMenuItem.Text = "PictureBox e Recursos";
            pictureBoxERecursosToolStripMenuItem.Click += pictureBoxERecursosToolStripMenuItem_Click;
            // 
            // progessbarToolStripMenuItem
            // 
            progessbarToolStripMenuItem.Name = "progessbarToolStripMenuItem";
            progessbarToolStripMenuItem.Size = new Size(190, 22);
            progessbarToolStripMenuItem.Text = "Progessbar";
            progessbarToolStripMenuItem.Click += progessbarToolStripMenuItem_Click;
            // 
            // radioButtonToolStripMenuItem
            // 
            radioButtonToolStripMenuItem.Name = "radioButtonToolStripMenuItem";
            radioButtonToolStripMenuItem.Size = new Size(190, 22);
            radioButtonToolStripMenuItem.Text = "RadioButton";
            radioButtonToolStripMenuItem.Click += radioButtonToolStripMenuItem_Click;
            // 
            // trackBarToolStripMenuItem
            // 
            trackBarToolStripMenuItem.Name = "trackBarToolStripMenuItem";
            trackBarToolStripMenuItem.Size = new Size(190, 22);
            trackBarToolStripMenuItem.Text = "TrackBar";
            trackBarToolStripMenuItem.Click += trackBarToolStripMenuItem_Click;
            // 
            // treeViewToolStripMenuItem
            // 
            treeViewToolStripMenuItem.Name = "treeViewToolStripMenuItem";
            treeViewToolStripMenuItem.Size = new Size(190, 22);
            treeViewToolStripMenuItem.Text = "TreeView";
            treeViewToolStripMenuItem.Click += treeViewToolStripMenuItem_Click;
            // 
            // webBrowserToolStripMenuItem
            // 
            webBrowserToolStripMenuItem.Name = "webBrowserToolStripMenuItem";
            webBrowserToolStripMenuItem.Size = new Size(190, 22);
            webBrowserToolStripMenuItem.Text = "SplitContainer";
            webBrowserToolStripMenuItem.Click += webBrowserToolStripMenuItem_Click;
            // 
            // tabControlToolStripMenuItem
            // 
            tabControlToolStripMenuItem.Name = "tabControlToolStripMenuItem";
            tabControlToolStripMenuItem.Size = new Size(190, 22);
            tabControlToolStripMenuItem.Text = "TabControl";
            tabControlToolStripMenuItem.Click += tabControlToolStripMenuItem_Click;
            // 
            // tableLayoutPanelToolStripMenuItem
            // 
            tableLayoutPanelToolStripMenuItem.Name = "tableLayoutPanelToolStripMenuItem";
            tableLayoutPanelToolStripMenuItem.Size = new Size(190, 22);
            tableLayoutPanelToolStripMenuItem.Text = "TableLayoutPanel";
            tableLayoutPanelToolStripMenuItem.Click += tableLayoutPanelToolStripMenuItem_Click;
            // 
            // toolStripContainerToolStripMenuItem
            // 
            toolStripContainerToolStripMenuItem.Name = "toolStripContainerToolStripMenuItem";
            toolStripContainerToolStripMenuItem.Size = new Size(190, 22);
            toolStripContainerToolStripMenuItem.Text = "ToolStripContainer";
            toolStripContainerToolStripMenuItem.Click += toolStripContainerToolStripMenuItem_Click;
            // 
            // backGroundWorkerToolStripMenuItem
            // 
            backGroundWorkerToolStripMenuItem.Name = "backGroundWorkerToolStripMenuItem";
            backGroundWorkerToolStripMenuItem.Size = new Size(190, 22);
            backGroundWorkerToolStripMenuItem.Text = "BackGroundWorker";
            backGroundWorkerToolStripMenuItem.Click += backGroundWorkerToolStripMenuItem_Click;
            // 
            // timerToolStripMenuItem
            // 
            timerToolStripMenuItem.Name = "timerToolStripMenuItem";
            timerToolStripMenuItem.Size = new Size(190, 22);
            timerToolStripMenuItem.Text = "Timer";
            timerToolStripMenuItem.Click += timerToolStripMenuItem_Click;
            // 
            // menuNotificacoes
            // 
            menuNotificacoes.Items.AddRange(new ToolStripItem[] { tsmi_restaurar, tsmi_mensagm, tsmi_fechar });
            menuNotificacoes.Name = "menuNotificacoes";
            menuNotificacoes.Size = new Size(134, 70);
            menuNotificacoes.Text = "Menu ";
            // 
            // tsmi_restaurar
            // 
            tsmi_restaurar.Name = "tsmi_restaurar";
            tsmi_restaurar.Size = new Size(133, 22);
            tsmi_restaurar.Text = "Restaurar";
            tsmi_restaurar.Click += tsmi_restaurar_Click;
            // 
            // tsmi_mensagm
            // 
            tsmi_mensagm.Name = "tsmi_mensagm";
            tsmi_mensagm.Size = new Size(133, 22);
            tsmi_mensagm.Text = "Mensagem";
            tsmi_mensagm.Click += tsmi_mensagm_Click;
            // 
            // tsmi_fechar
            // 
            tsmi_fechar.Name = "tsmi_fechar";
            tsmi_fechar.Size = new Size(133, 22);
            tsmi_fechar.Text = "Fechar";
            tsmi_fechar.Click += tsmi_fechar_Click;
            // 
            // ni_CFB
            // 
            ni_CFB.ContextMenuStrip = menuNotificacoes;
            ni_CFB.Icon = (Icon)resources.GetObject("ni_CFB.Icon");
            ni_CFB.Text = "CFB cursos";
            ni_CFB.Visible = true;
            // 
            // sQLiteToolStripMenuItem
            // 
            sQLiteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sQLiteToolStripMenuItem1 });
            sQLiteToolStripMenuItem.Name = "sQLiteToolStripMenuItem";
            sQLiteToolStripMenuItem.Size = new Size(53, 20);
            sQLiteToolStripMenuItem.Text = "SQLite";
            // 
            // sQLiteToolStripMenuItem1
            // 
            sQLiteToolStripMenuItem1.Name = "sQLiteToolStripMenuItem1";
            sQLiteToolStripMenuItem1.Size = new Size(180, 22);
            sQLiteToolStripMenuItem1.Text = "SQLite";
            sQLiteToolStripMenuItem1.Click += sQLiteToolStripMenuItem1_Click;
            // 
            // F_Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(254, 453);
            Controls.Add(btn_mostrar);
            Controls.Add(btn_Veiculo);
            Controls.Add(btn_Limpar);
            Controls.Add(tb_Veiculo);
            Controls.Add(lb_text);
            Controls.Add(tb_ListaVeiculo);
            Controls.Add(btn_adicionar);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "F_Principal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Componentes - C#";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            menuNotificacoes.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_adicionar;
        private Label lb_text;
        private TextBox tb_Veiculo;
        private Button btn_Limpar;
        private Button btn_Veiculo;
        private Button btn_mostrar;
        public TextBox tb_ListaVeiculo;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem listaToolStripMenuItem;
        private ToolStripMenuItem checkBoxToolStripMenuItem;
        private ToolStripMenuItem checkedListBoxToolStripMenuItem;
        private ToolStripMenuItem comboBoxToolStripMenuItem;
        private ToolStripMenuItem dateTimePickerToolStripMenuItem;
        private ToolStripMenuItem labelToolStripMenuItem;
        private ToolStripMenuItem listBoxToolStripMenuItem;
        private ToolStripMenuItem listViewToolStripMenuItem;
        private ToolStripMenuItem maskedTextBoxToolStripMenuItem;
        private ToolStripMenuItem monthCalendarToolStripMenuItem;
        private ContextMenuStrip menuNotificacoes;
        private NotifyIcon ni_CFB;
        private ToolStripMenuItem tsmi_restaurar;
        private ToolStripMenuItem tsmi_mensagm;
        private ToolStripMenuItem tsmi_fechar;
        private ToolStripMenuItem numericUpDownToolStripMenuItem;
        private ToolStripMenuItem pictureBoxERecursosToolStripMenuItem;
        private ToolStripMenuItem progessbarToolStripMenuItem;
        private ToolStripMenuItem radioButtonToolStripMenuItem;
        private ToolStripMenuItem trackBarToolStripMenuItem;
        private ToolStripMenuItem treeViewToolStripMenuItem;
        private ToolStripMenuItem webBrowserToolStripMenuItem;
        private ToolStripMenuItem tabControlToolStripMenuItem;
        private ToolStripMenuItem tableLayoutPanelToolStripMenuItem;
        private ToolStripMenuItem toolStripContainerToolStripMenuItem;
        private ToolStripMenuItem backGroundWorkerToolStripMenuItem;
        private ToolStripMenuItem timerToolStripMenuItem;
        private ToolStripMenuItem sQLiteToolStripMenuItem;
        private ToolStripMenuItem sQLiteToolStripMenuItem1;
    }
}
