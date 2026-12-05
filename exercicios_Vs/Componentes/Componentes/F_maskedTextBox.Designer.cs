namespace Componentes
{
    partial class F_maskedTextBox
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
            mtb_senha = new MaskedTextBox();
            label1 = new Label();
            mtb_cpf = new MaskedTextBox();
            btn_obter = new Button();
            cb_c = new CheckBox();
            SuspendLayout();
            // 
            // mtb_senha
            // 
            mtb_senha.Location = new Point(12, 27);
            mtb_senha.Name = "mtb_senha";
            mtb_senha.PasswordChar = '*';
            mtb_senha.Size = new Size(199, 23);
            mtb_senha.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 1;
            label1.Text = "Senha";
            // 
            // mtb_cpf
            // 
            mtb_cpf.Location = new Point(12, 105);
            mtb_cpf.Mask = "000.000.000.00";
            mtb_cpf.Name = "mtb_cpf";
            mtb_cpf.Size = new Size(199, 23);
            mtb_cpf.TabIndex = 2;
            mtb_cpf.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // btn_obter
            // 
            btn_obter.Location = new Point(350, 104);
            btn_obter.Name = "btn_obter";
            btn_obter.Size = new Size(75, 23);
            btn_obter.TabIndex = 3;
            btn_obter.Text = "Obter";
            btn_obter.UseVisualStyleBackColor = true;
            btn_obter.Click += btn_obter_Click;
            // 
            // cb_c
            // 
            cb_c.AutoSize = true;
            cb_c.Location = new Point(232, 107);
            cb_c.Name = "cb_c";
            cb_c.Size = new Size(97, 19);
            cb_c.TabIndex = 4;
            cb_c.Text = "Com caracter";
            cb_c.UseVisualStyleBackColor = true;
            // 
            // F_maskedTextBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(635, 450);
            Controls.Add(cb_c);
            Controls.Add(btn_obter);
            Controls.Add(mtb_cpf);
            Controls.Add(label1);
            Controls.Add(mtb_senha);
            Name = "F_maskedTextBox";
            Text = "F_maskedTextBox";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox mtb_senha;
        private Label label1;
        private MaskedTextBox mtb_cpf;
        private Button btn_obter;
        private CheckBox cb_c;
    }
}