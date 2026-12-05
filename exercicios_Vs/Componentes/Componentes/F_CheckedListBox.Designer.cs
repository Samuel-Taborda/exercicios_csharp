namespace Componentes
{
    partial class F_checkedListBox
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
            clb_transportes = new CheckedListBox();
            btn_transportes = new Button();
            btn_limpar = new Button();
            btn_resetar = new Button();
            btn_add = new Button();
            tb_transporte = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // clb_transportes
            // 
            clb_transportes.FormattingEnabled = true;
            clb_transportes.Items.AddRange(new object[] { "Carro", "Aviao", "Navio", "Onibus", "Trem" });
            clb_transportes.Location = new Point(12, 12);
            clb_transportes.Name = "clb_transportes";
            clb_transportes.Size = new Size(120, 220);
            clb_transportes.TabIndex = 0;
            // 
            // btn_transportes
            // 
            btn_transportes.Location = new Point(138, 12);
            btn_transportes.Name = "btn_transportes";
            btn_transportes.Size = new Size(281, 23);
            btn_transportes.TabIndex = 1;
            btn_transportes.Text = "Transportes";
            btn_transportes.UseVisualStyleBackColor = true;
            btn_transportes.Click += btn_transportes_Click;
            // 
            // btn_limpar
            // 
            btn_limpar.Location = new Point(138, 41);
            btn_limpar.Name = "btn_limpar";
            btn_limpar.Size = new Size(281, 23);
            btn_limpar.TabIndex = 2;
            btn_limpar.Text = "Limpar Lista";
            btn_limpar.UseVisualStyleBackColor = true;
            btn_limpar.Click += btn_limpar_Click;
            // 
            // btn_resetar
            // 
            btn_resetar.Location = new Point(138, 70);
            btn_resetar.Name = "btn_resetar";
            btn_resetar.Size = new Size(281, 23);
            btn_resetar.TabIndex = 3;
            btn_resetar.Text = "Resetar Lista";
            btn_resetar.UseVisualStyleBackColor = true;
            btn_resetar.Click += btn_resetar_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(138, 216);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(281, 23);
            btn_add.TabIndex = 4;
            btn_add.Text = "Adicionar na Lista";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // tb_transporte
            // 
            tb_transporte.Location = new Point(138, 187);
            tb_transporte.Name = "tb_transporte";
            tb_transporte.Size = new Size(120, 23);
            tb_transporte.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(138, 169);
            label1.Name = "label1";
            label1.Size = new Size(135, 15);
            label1.TabIndex = 6;
            label1.Text = "Digite o novo transporte";
            // 
            // F_checkedListBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(431, 285);
            Controls.Add(label1);
            Controls.Add(tb_transporte);
            Controls.Add(btn_add);
            Controls.Add(btn_resetar);
            Controls.Add(btn_limpar);
            Controls.Add(btn_transportes);
            Controls.Add(clb_transportes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_checkedListBox";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_CheckedListBox";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox clb_transportes;
        private Button btn_transportes;
        private Button btn_limpar;
        private Button btn_resetar;
        private Button btn_add;
        private TextBox tb_transporte;
        private Label label1;
    }
}