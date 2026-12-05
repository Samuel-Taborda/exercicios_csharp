namespace Componentes
{
    partial class F_CheckBox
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
            cb_Carro = new CheckBox();
            cb_Aviao = new CheckBox();
            cb_Navio = new CheckBox();
            cb_Onibus = new CheckBox();
            btn_transportesMarcados = new Button();
            cb_patinete = new CheckBox();
            btn_Check = new Button();
            SuspendLayout();
            // 
            // cb_Carro
            // 
            cb_Carro.AutoSize = true;
            cb_Carro.Location = new Point(12, 12);
            cb_Carro.Name = "cb_Carro";
            cb_Carro.Size = new Size(55, 19);
            cb_Carro.TabIndex = 0;
            cb_Carro.Text = "Carro";
            cb_Carro.UseVisualStyleBackColor = true;
            // 
            // cb_Aviao
            // 
            cb_Aviao.AutoSize = true;
            cb_Aviao.Location = new Point(12, 37);
            cb_Aviao.Name = "cb_Aviao";
            cb_Aviao.Size = new Size(56, 19);
            cb_Aviao.TabIndex = 1;
            cb_Aviao.Text = "Aviao";
            cb_Aviao.UseVisualStyleBackColor = true;
            // 
            // cb_Navio
            // 
            cb_Navio.AutoSize = true;
            cb_Navio.Location = new Point(11, 63);
            cb_Navio.Name = "cb_Navio";
            cb_Navio.Size = new Size(57, 19);
            cb_Navio.TabIndex = 2;
            cb_Navio.Text = "Navio";
            cb_Navio.UseVisualStyleBackColor = true;
            cb_Navio.CheckedChanged += cb_Navio_CheckedChanged;
            // 
            // cb_Onibus
            // 
            cb_Onibus.AutoSize = true;
            cb_Onibus.Location = new Point(11, 88);
            cb_Onibus.Name = "cb_Onibus";
            cb_Onibus.Size = new Size(64, 19);
            cb_Onibus.TabIndex = 3;
            cb_Onibus.Text = "Onibus";
            cb_Onibus.UseVisualStyleBackColor = true;
            // 
            // btn_transportesMarcados
            // 
            btn_transportesMarcados.Location = new Point(134, 8);
            btn_transportesMarcados.Name = "btn_transportesMarcados";
            btn_transportesMarcados.Size = new Size(200, 23);
            btn_transportesMarcados.TabIndex = 4;
            btn_transportesMarcados.Text = "Transportes Marcados";
            btn_transportesMarcados.UseVisualStyleBackColor = true;
            btn_transportesMarcados.Click += btn_transportesMarcados_Click;
            // 
            // cb_patinete
            // 
            cb_patinete.AutoSize = true;
            cb_patinete.Location = new Point(12, 146);
            cb_patinete.Name = "cb_patinete";
            cb_patinete.Size = new Size(69, 19);
            cb_patinete.TabIndex = 5;
            cb_patinete.Text = "Patinete";
            cb_patinete.UseVisualStyleBackColor = true;
            cb_patinete.CheckedChanged += cb_patinete_CheckedChanged;
            // 
            // btn_Check
            // 
            btn_Check.Location = new Point(134, 48);
            btn_Check.Name = "btn_Check";
            btn_Check.Size = new Size(200, 23);
            btn_Check.TabIndex = 6;
            btn_Check.Text = "Check";
            btn_Check.UseVisualStyleBackColor = true;
            btn_Check.Click += btn_Check_Click;
            // 
            // F_CheckBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 450);
            Controls.Add(btn_Check);
            Controls.Add(cb_patinete);
            Controls.Add(btn_transportesMarcados);
            Controls.Add(cb_Onibus);
            Controls.Add(cb_Navio);
            Controls.Add(cb_Aviao);
            Controls.Add(cb_Carro);
            Name = "F_CheckBox";
            Text = "F_CheckBox";
            Load += F_CheckBox_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_transportesMarcados;
        private CheckBox cb_patinete;
        public CheckBox cb_Carro;
        public CheckBox cb_Aviao;
        public CheckBox cb_Navio;
        public CheckBox cb_Onibus;
        private Button btn_Check;
    }
}