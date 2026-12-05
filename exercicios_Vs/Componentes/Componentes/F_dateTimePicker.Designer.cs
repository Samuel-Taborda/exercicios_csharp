namespace Componentes
{
    partial class F_dateTimePicker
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
            dtp_data = new DateTimePicker();
            btn_obter = new Button();
            tb_data = new TextBox();
            tb_dia = new TextBox();
            tb_mes = new TextBox();
            tb_ano = new TextBox();
            btn_setar = new Button();
            btn_atual = new Button();
            SuspendLayout();
            // 
            // dtp_data
            // 
            dtp_data.Location = new Point(12, 12);
            dtp_data.Name = "dtp_data";
            dtp_data.Size = new Size(300, 23);
            dtp_data.TabIndex = 0;
            // 
            // btn_obter
            // 
            btn_obter.Location = new Point(349, 12);
            btn_obter.Name = "btn_obter";
            btn_obter.Size = new Size(178, 23);
            btn_obter.TabIndex = 1;
            btn_obter.Text = "Obter data";
            btn_obter.UseVisualStyleBackColor = true;
            btn_obter.Click += btn_obter_Click;
            // 
            // tb_data
            // 
            tb_data.Location = new Point(12, 43);
            tb_data.Name = "tb_data";
            tb_data.Size = new Size(300, 23);
            tb_data.TabIndex = 2;
            // 
            // tb_dia
            // 
            tb_dia.Location = new Point(13, 72);
            tb_dia.Name = "tb_dia";
            tb_dia.Size = new Size(84, 23);
            tb_dia.TabIndex = 3;
            // 
            // tb_mes
            // 
            tb_mes.Location = new Point(119, 72);
            tb_mes.Name = "tb_mes";
            tb_mes.Size = new Size(87, 23);
            tb_mes.TabIndex = 4;
            // 
            // tb_ano
            // 
            tb_ano.Location = new Point(225, 72);
            tb_ano.Name = "tb_ano";
            tb_ano.Size = new Size(87, 23);
            tb_ano.TabIndex = 5;
            // 
            // btn_setar
            // 
            btn_setar.Location = new Point(349, 72);
            btn_setar.Name = "btn_setar";
            btn_setar.Size = new Size(178, 23);
            btn_setar.TabIndex = 6;
            btn_setar.Text = "Setar data";
            btn_setar.UseVisualStyleBackColor = true;
            btn_setar.Click += btn_setar_Click;
            // 
            // btn_atual
            // 
            btn_atual.Location = new Point(349, 43);
            btn_atual.Name = "btn_atual";
            btn_atual.Size = new Size(178, 23);
            btn_atual.TabIndex = 7;
            btn_atual.Text = "Obter data atual";
            btn_atual.UseVisualStyleBackColor = true;
            btn_atual.Click += btn_atual_Click;
            // 
            // F_dateTimePicker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(552, 359);
            Controls.Add(btn_atual);
            Controls.Add(btn_setar);
            Controls.Add(tb_ano);
            Controls.Add(tb_mes);
            Controls.Add(tb_dia);
            Controls.Add(tb_data);
            Controls.Add(btn_obter);
            Controls.Add(dtp_data);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_dateTimePicker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_dateTimePicker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtp_data;
        private Button btn_obter;
        private TextBox tb_data;
        private TextBox tb_dia;
        private TextBox tb_mes;
        private TextBox tb_ano;
        private Button btn_setar;
        private Button btn_atual;
    }
}