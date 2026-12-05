namespace WinFormsApp1
{
    partial class Form1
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
            btn_texto = new Button();
            lb_texto = new Label();
            tb_texto = new TextBox();
            SuspendLayout();
            // 
            // btn_texto
            // 
            btn_texto.BackColor = Color.Black;
            btn_texto.Font = new Font("Segoe UI", 20F);
            btn_texto.ForeColor = Color.Red;
            btn_texto.Location = new Point(63, 99);
            btn_texto.Name = "btn_texto";
            btn_texto.Size = new Size(131, 52);
            btn_texto.TabIndex = 0;
            btn_texto.Text = "OK";
            btn_texto.UseVisualStyleBackColor = false;
            btn_texto.Click += btn_texto_Click;
            // 
            // lb_texto
            // 
            lb_texto.AutoSize = true;
            lb_texto.BackColor = Color.Black;
            lb_texto.ForeColor = Color.Gold;
            lb_texto.Location = new Point(106, 154);
            lb_texto.Name = "lb_texto";
            lb_texto.Size = new Size(45, 15);
            lb_texto.TabIndex = 1;
            lb_texto.Text = "SAHUR";
            // 
            // tb_texto
            // 
            tb_texto.Location = new Point(63, 70);
            tb_texto.Name = "tb_texto";
            tb_texto.Size = new Size(131, 23);
            tb_texto.TabIndex = 2;
            tb_texto.TextChanged += tb_texto_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(831, 450);
            Controls.Add(tb_texto);
            Controls.Add(lb_texto);
            Controls.Add(btn_texto);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_texto;
        private Label lb_texto;
        private TextBox tb_texto;
    }
}
