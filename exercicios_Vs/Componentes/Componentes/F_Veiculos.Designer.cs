namespace Componentes
{
    partial class F_Veiculos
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
            tb_Lista = new TextBox();
            SuspendLayout();
            // 
            // tb_Lista
            // 
            tb_Lista.Location = new Point(12, 12);
            tb_Lista.Multiline = true;
            tb_Lista.Name = "tb_Lista";
            tb_Lista.Size = new Size(451, 477);
            tb_Lista.TabIndex = 0;
            // 
            // F_Veiculos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 501);
            Controls.Add(tb_Lista);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "F_Veiculos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lista de Veiculos";
            FormClosed += F_Veiculos_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_Lista;
    }
}