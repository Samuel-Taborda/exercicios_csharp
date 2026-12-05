namespace Componentes
{
    partial class F_numericUpDown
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
            nud_numero = new NumericUpDown();
            tb_definir = new TextBox();
            btn_definir = new Button();
            ((System.ComponentModel.ISupportInitialize)nud_numero).BeginInit();
            SuspendLayout();
            // 
            // nud_numero
            // 
            nud_numero.Increment = new decimal(new int[] { 2, 0, 0, 0 });
            nud_numero.Location = new Point(12, 12);
            nud_numero.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nud_numero.Minimum = new decimal(new int[] { 20, 0, 0, int.MinValue });
            nud_numero.Name = "nud_numero";
            nud_numero.Size = new Size(120, 23);
            nud_numero.TabIndex = 0;
            nud_numero.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // tb_definir
            // 
            tb_definir.Location = new Point(177, 11);
            tb_definir.Name = "tb_definir";
            tb_definir.Size = new Size(100, 23);
            tb_definir.TabIndex = 1;
            // 
            // btn_definir
            // 
            btn_definir.Location = new Point(193, 40);
            btn_definir.Name = "btn_definir";
            btn_definir.Size = new Size(75, 23);
            btn_definir.TabIndex = 2;
            btn_definir.Text = "Definir";
            btn_definir.UseVisualStyleBackColor = true;
            btn_definir.Click += btn_definir_Click;
            // 
            // F_numericUpDown
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(332, 394);
            Controls.Add(btn_definir);
            Controls.Add(tb_definir);
            Controls.Add(nud_numero);
            Name = "F_numericUpDown";
            Text = "F_numericUpDown";
            Load += F_numericUpDown_Load;
            ((System.ComponentModel.ISupportInitialize)nud_numero).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nud_numero;
        private TextBox tb_definir;
        private Button btn_definir;
    }
}