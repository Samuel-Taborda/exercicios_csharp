namespace Componentes
{
    partial class F_pictureBox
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
            lb_canal = new Label();
            pb_icone = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pb_icone).BeginInit();
            SuspendLayout();
            // 
            // lb_canal
            // 
            lb_canal.AutoSize = true;
            lb_canal.Location = new Point(280, 25);
            lb_canal.Name = "lb_canal";
            lb_canal.Size = new Size(38, 15);
            lb_canal.TabIndex = 0;
            lb_canal.Text = "label1";
            // 
            // pb_icone
            // 
            pb_icone.Location = new Point(25, 25);
            pb_icone.Name = "pb_icone";
            pb_icone.Size = new Size(169, 166);
            pb_icone.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_icone.TabIndex = 1;
            pb_icone.TabStop = false;
            // 
            // F_pictureBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 450);
            Controls.Add(pb_icone);
            Controls.Add(lb_canal);
            Name = "F_pictureBox";
            Text = "F_pictureBox";
            Load += F_pictureBox_Load;
            ((System.ComponentModel.ISupportInitialize)pb_icone).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_canal;
        private PictureBox pb_icone;
    }
}