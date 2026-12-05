namespace Componentes
{
    partial class F_progressBar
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
            pb_progresso = new ProgressBar();
            tb_valor = new TextBox();
            btn_definir = new Button();
            btn_preencher = new Button();
            lb_porcentagem = new Label();
            SuspendLayout();
            // 
            // pb_progresso
            // 
            pb_progresso.Location = new Point(12, 202);
            pb_progresso.Name = "pb_progresso";
            pb_progresso.Size = new Size(411, 23);
            pb_progresso.TabIndex = 0;
            // 
            // tb_valor
            // 
            tb_valor.Location = new Point(23, 24);
            tb_valor.Name = "tb_valor";
            tb_valor.Size = new Size(100, 23);
            tb_valor.TabIndex = 1;
            tb_valor.Text = "0";
            // 
            // btn_definir
            // 
            btn_definir.Location = new Point(12, 53);
            btn_definir.Name = "btn_definir";
            btn_definir.Size = new Size(134, 23);
            btn_definir.TabIndex = 2;
            btn_definir.Text = "Definir Valor Maximo";
            btn_definir.UseVisualStyleBackColor = true;
            btn_definir.Click += btn_definir_Click;
            // 
            // btn_preencher
            // 
            btn_preencher.Location = new Point(12, 173);
            btn_preencher.Name = "btn_preencher";
            btn_preencher.Size = new Size(75, 23);
            btn_preencher.TabIndex = 3;
            btn_preencher.Text = "Preencher";
            btn_preencher.UseVisualStyleBackColor = true;
            btn_preencher.Click += btn_preencher_Click;
            // 
            // lb_porcentagem
            // 
            lb_porcentagem.AutoSize = true;
            lb_porcentagem.Location = new Point(372, 181);
            lb_porcentagem.Name = "lb_porcentagem";
            lb_porcentagem.Size = new Size(23, 15);
            lb_porcentagem.TabIndex = 4;
            lb_porcentagem.Text = "0%";
            // 
            // F_progressBar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(446, 450);
            Controls.Add(lb_porcentagem);
            Controls.Add(btn_preencher);
            Controls.Add(btn_definir);
            Controls.Add(tb_valor);
            Controls.Add(pb_progresso);
            Name = "F_progressBar";
            Text = "F_progressBar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar pb_progresso;
        private TextBox tb_valor;
        private Button btn_definir;
        private Button btn_preencher;
        private Label lb_porcentagem;
    }
}