namespace Componentes
{
    partial class F_linkLabel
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
            l_nome = new Label();
            ll_canal = new LinkLabel();
            ll_calculadora = new LinkLabel();
            ll_multiplos = new LinkLabel();
            tb_nome = new TextBox();
            SuspendLayout();
            // 
            // l_nome
            // 
            l_nome.AutoSize = true;
            l_nome.Location = new Point(12, 19);
            l_nome.Name = "l_nome";
            l_nome.Size = new Size(93, 15);
            l_nome.TabIndex = 0;
            l_nome.Text = "Digite seu nome";
            // 
            // ll_canal
            // 
            ll_canal.AutoSize = true;
            ll_canal.Location = new Point(21, 177);
            ll_canal.Name = "ll_canal";
            ll_canal.Size = new Size(37, 15);
            ll_canal.TabIndex = 1;
            ll_canal.TabStop = true;
            ll_canal.Text = "Canal";
            ll_canal.LinkClicked += ll_canal_LinkClicked;
            // 
            // ll_calculadora
            // 
            ll_calculadora.AutoSize = true;
            ll_calculadora.Location = new Point(89, 177);
            ll_calculadora.Name = "ll_calculadora";
            ll_calculadora.Size = new Size(70, 15);
            ll_calculadora.TabIndex = 2;
            ll_calculadora.TabStop = true;
            ll_calculadora.Text = "Calculadora";
            ll_calculadora.LinkClicked += ll_calculadora_LinkClicked;
            // 
            // ll_multiplos
            // 
            ll_multiplos.AutoSize = true;
            ll_multiplos.Location = new Point(21, 223);
            ll_multiplos.Name = "ll_multiplos";
            ll_multiplos.Size = new Size(141, 15);
            ll_multiplos.TabIndex = 3;
            ll_multiplos.TabStop = true;
            ll_multiplos.Text = "Google - Youtube - Canal";
            ll_multiplos.LinkClicked += ll_multiplos_LinkClicked;
            // 
            // tb_nome
            // 
            tb_nome.Location = new Point(12, 48);
            tb_nome.Name = "tb_nome";
            tb_nome.Size = new Size(100, 23);
            tb_nome.TabIndex = 4;
            // 
            // F_linkLabel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(331, 450);
            Controls.Add(tb_nome);
            Controls.Add(ll_multiplos);
            Controls.Add(ll_calculadora);
            Controls.Add(ll_canal);
            Controls.Add(l_nome);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_linkLabel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_linkLabel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label l_nome;
        private LinkLabel ll_canal;
        private LinkLabel ll_calculadora;
        private LinkLabel ll_multiplos;
        private TextBox tb_nome;
    }
}