namespace Componentes
{
    partial class F_trackBar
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
            tba_definir = new TrackBar();
            tb_definir = new TextBox();
            lb_definir = new Label();
            btn_definir = new Button();
            ((System.ComponentModel.ISupportInitialize)tba_definir).BeginInit();
            SuspendLayout();
            // 
            // tba_definir
            // 
            tba_definir.Location = new Point(12, 12);
            tba_definir.Name = "tba_definir";
            tba_definir.Size = new Size(213, 45);
            tba_definir.TabIndex = 0;
            tba_definir.Scroll += tba_definir_Scroll;
            // 
            // tb_definir
            // 
            tb_definir.Location = new Point(29, 55);
            tb_definir.Name = "tb_definir";
            tb_definir.Size = new Size(100, 23);
            tb_definir.TabIndex = 1;
            // 
            // lb_definir
            // 
            lb_definir.AutoSize = true;
            lb_definir.Location = new Point(54, 92);
            lb_definir.Name = "lb_definir";
            lb_definir.Size = new Size(38, 15);
            lb_definir.TabIndex = 2;
            lb_definir.Text = "label1";
            lb_definir.Click += lb_definir_Click;
            // 
            // btn_definir
            // 
            btn_definir.Location = new Point(150, 55);
            btn_definir.Name = "btn_definir";
            btn_definir.Size = new Size(75, 23);
            btn_definir.TabIndex = 3;
            btn_definir.Text = "Definir";
            btn_definir.UseVisualStyleBackColor = true;
            btn_definir.Click += button1_Click;
            // 
            // F_trackBar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(246, 144);
            Controls.Add(btn_definir);
            Controls.Add(lb_definir);
            Controls.Add(tb_definir);
            Controls.Add(tba_definir);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_trackBar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TrackBar";
            ((System.ComponentModel.ISupportInitialize)tba_definir).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TrackBar tba_definir;
        private TextBox tb_definir;
        private Label lb_definir;
        private Button btn_definir;
    }
}