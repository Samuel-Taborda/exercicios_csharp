namespace Componentes
{
    partial class F_monthCalendar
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
            mc_data = new MonthCalendar();
            tb_1 = new TextBox();
            tb_2 = new TextBox();
            btn_obter = new Button();
            tb_hoje = new TextBox();
            SuspendLayout();
            // 
            // mc_data
            // 
            mc_data.Location = new Point(18, 18);
            mc_data.MaxSelectionCount = 30;
            mc_data.Name = "mc_data";
            mc_data.TabIndex = 0;
            // 
            // tb_1
            // 
            tb_1.Location = new Point(268, 84);
            tb_1.Name = "tb_1";
            tb_1.Size = new Size(147, 23);
            tb_1.TabIndex = 1;
            tb_1.TextChanged += tb_1_TextChanged;
            // 
            // tb_2
            // 
            tb_2.Location = new Point(268, 113);
            tb_2.Name = "tb_2";
            tb_2.Size = new Size(147, 23);
            tb_2.TabIndex = 2;
            // 
            // btn_obter
            // 
            btn_obter.Location = new Point(268, 55);
            btn_obter.Name = "btn_obter";
            btn_obter.Size = new Size(147, 23);
            btn_obter.TabIndex = 3;
            btn_obter.Text = "Obter";
            btn_obter.UseVisualStyleBackColor = true;
            btn_obter.Click += btn_obter_Click;
            // 
            // tb_hoje
            // 
            tb_hoje.Location = new Point(268, 142);
            tb_hoje.Name = "tb_hoje";
            tb_hoje.Size = new Size(147, 23);
            tb_hoje.TabIndex = 4;
            // 
            // F_monthCalendar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 450);
            Controls.Add(tb_hoje);
            Controls.Add(btn_obter);
            Controls.Add(tb_2);
            Controls.Add(tb_1);
            Controls.Add(mc_data);
            Name = "F_monthCalendar";
            Text = "F_monthCalendar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MonthCalendar mc_data;
        private TextBox tb_1;
        private TextBox tb_2;
        private Button btn_obter;
        private TextBox tb_hoje;
    }
}