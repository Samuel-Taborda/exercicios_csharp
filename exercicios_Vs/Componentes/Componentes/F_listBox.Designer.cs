namespace Componentes
{
    partial class F_listBox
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
            lb_carro = new ListBox();
            c = new Label();
            tb_carro = new TextBox();
            btn_adicionar = new Button();
            btn_remover = new Button();
            btn_obter = new Button();
            btn_limpar = new Button();
            SuspendLayout();
            // 
            // lb_carro
            // 
            lb_carro.FormattingEnabled = true;
            lb_carro.Location = new Point(12, 12);
            lb_carro.Name = "lb_carro";
            lb_carro.Size = new Size(120, 154);
            lb_carro.TabIndex = 0;
            // 
            // c
            // 
            c.AutoSize = true;
            c.Location = new Point(138, 12);
            c.Name = "c";
            c.Size = new Size(36, 15);
            c.TabIndex = 1;
            c.Text = "Carro";
            // 
            // tb_carro
            // 
            tb_carro.Location = new Point(138, 30);
            tb_carro.Name = "tb_carro";
            tb_carro.Size = new Size(100, 23);
            tb_carro.TabIndex = 2;
            // 
            // btn_adicionar
            // 
            btn_adicionar.Location = new Point(138, 59);
            btn_adicionar.Name = "btn_adicionar";
            btn_adicionar.Size = new Size(100, 23);
            btn_adicionar.TabIndex = 3;
            btn_adicionar.Text = " Adicionar";
            btn_adicionar.UseVisualStyleBackColor = true;
            btn_adicionar.Click += btn_adicionar_Click;
            // 
            // btn_remover
            // 
            btn_remover.Location = new Point(138, 88);
            btn_remover.Name = "btn_remover";
            btn_remover.Size = new Size(100, 23);
            btn_remover.TabIndex = 4;
            btn_remover.Text = "Remover";
            btn_remover.UseVisualStyleBackColor = true;
            btn_remover.Click += btn_remover_Click;
            // 
            // btn_obter
            // 
            btn_obter.Location = new Point(138, 117);
            btn_obter.Name = "btn_obter";
            btn_obter.Size = new Size(100, 23);
            btn_obter.TabIndex = 5;
            btn_obter.Text = "Obter";
            btn_obter.UseVisualStyleBackColor = true;
            btn_obter.Click += btn_obter_Click;
            // 
            // btn_limpar
            // 
            btn_limpar.Location = new Point(138, 146);
            btn_limpar.Name = "btn_limpar";
            btn_limpar.Size = new Size(100, 23);
            btn_limpar.TabIndex = 6;
            btn_limpar.Text = "Limpar";
            btn_limpar.UseVisualStyleBackColor = true;
            btn_limpar.Click += btn_limpar_Click;
            // 
            // F_listBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 450);
            Controls.Add(btn_limpar);
            Controls.Add(btn_obter);
            Controls.Add(btn_remover);
            Controls.Add(btn_adicionar);
            Controls.Add(tb_carro);
            Controls.Add(c);
            Controls.Add(lb_carro);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_listBox";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_listBox";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lb_carro;
        private Label c;
        private TextBox tb_carro;
        private Button btn_adicionar;
        private Button btn_remover;
        private Button btn_obter;
        private Button btn_limpar;
    }
}