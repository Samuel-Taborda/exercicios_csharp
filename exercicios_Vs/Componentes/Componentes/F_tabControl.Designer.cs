namespace Componentes
{
    partial class F_tabControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tc_componentes = new TabControl();
            tp_componentes = new TabPage();
            tabPage2 = new TabPage();
            btn_nova = new Button();
            tb_nome = new TextBox();
            btn_remover = new Button();
            btn_posicionar = new Button();
            nud_posicao = new NumericUpDown();
            tc_componentes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_posicao).BeginInit();
            SuspendLayout();
            // 
            // tc_componentes
            // 
            tc_componentes.Controls.Add(tp_componentes);
            tc_componentes.Controls.Add(tabPage2);
            tc_componentes.Location = new Point(0, 79);
            tc_componentes.Name = "tc_componentes";
            tc_componentes.SelectedIndex = 0;
            tc_componentes.Size = new Size(632, 369);
            tc_componentes.TabIndex = 0;
            // 
            // tp_componentes
            // 
            tp_componentes.Location = new Point(4, 24);
            tp_componentes.Name = "tp_componentes";
            tp_componentes.Padding = new Padding(3);
            tp_componentes.Size = new Size(624, 341);
            tp_componentes.TabIndex = 0;
            tp_componentes.Text = "Componentes";
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(624, 341);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btn_nova
            // 
            btn_nova.BackColor = SystemColors.ActiveCaptionText;
            btn_nova.FlatAppearance.BorderSize = 0;
            btn_nova.FlatStyle = FlatStyle.Flat;
            btn_nova.ForeColor = Color.IndianRed;
            btn_nova.Location = new Point(141, 12);
            btn_nova.Name = "btn_nova";
            btn_nova.Size = new Size(105, 23);
            btn_nova.TabIndex = 1;
            btn_nova.Text = "Nova Tab";
            btn_nova.UseVisualStyleBackColor = false;
            btn_nova.Click += btn_nova_Click;
            // 
            // tb_nome
            // 
            tb_nome.Location = new Point(12, 13);
            tb_nome.Name = "tb_nome";
            tb_nome.PlaceholderText = "Nome:";
            tb_nome.Size = new Size(100, 23);
            tb_nome.TabIndex = 2;
            // 
            // btn_remover
            // 
            btn_remover.Location = new Point(252, 12);
            btn_remover.Name = "btn_remover";
            btn_remover.Size = new Size(175, 23);
            btn_remover.TabIndex = 3;
            btn_remover.Text = "Remover Tab seleciconada";
            btn_remover.UseVisualStyleBackColor = true;
            btn_remover.Click += btn_remover_Click;
            // 
            // btn_posicionar
            // 
            btn_posicionar.Location = new Point(141, 42);
            btn_posicionar.Name = "btn_posicionar";
            btn_posicionar.Size = new Size(107, 23);
            btn_posicionar.TabIndex = 4;
            btn_posicionar.Text = "Posicionar Tab";
            btn_posicionar.UseVisualStyleBackColor = true;
            btn_posicionar.Click += btn_posicionar_Click;
            // 
            // nud_posicao
            // 
            nud_posicao.Location = new Point(12, 42);
            nud_posicao.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            nud_posicao.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nud_posicao.Name = "nud_posicao";
            nud_posicao.Size = new Size(100, 23);
            nud_posicao.TabIndex = 5;
            nud_posicao.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // F_tabControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(635, 450);
            Controls.Add(nud_posicao);
            Controls.Add(btn_posicionar);
            Controls.Add(btn_remover);
            Controls.Add(tb_nome);
            Controls.Add(btn_nova);
            Controls.Add(tc_componentes);
            Name = "F_tabControl";
            Text = "F_tabControl";
            tc_componentes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nud_posicao).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tc_componentes;
        private TabPage tp_componentes;
        private TabPage tabPage2;
        private Button btn_nova;
        private TextBox tb_nome;
        private Button btn_remover;
        private Button btn_posicionar;
        private NumericUpDown nud_posicao;
    }
}