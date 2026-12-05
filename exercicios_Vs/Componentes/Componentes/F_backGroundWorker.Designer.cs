namespace Componentes
{
    partial class F_backGroundWorker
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
            btn_iniciar = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            lb_1 = new Label();
            lb_2 = new Label();
            SuspendLayout();
            // 
            // btn_iniciar
            // 
            btn_iniciar.Location = new Point(12, 12);
            btn_iniciar.Name = "btn_iniciar";
            btn_iniciar.Size = new Size(75, 23);
            btn_iniciar.TabIndex = 0;
            btn_iniciar.Text = "Iniciar";
            btn_iniciar.UseVisualStyleBackColor = true;
            btn_iniciar.Click += btn_iniciar_Click;
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.DoWork += backgroundWorker1_DoWork;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
            backgroundWorker1.RunWorkerCompleted += backgroundWorker1_RunWorkerCompleted;
            // 
            // lb_1
            // 
            lb_1.AutoSize = true;
            lb_1.Location = new Point(105, 16);
            lb_1.Name = "lb_1";
            lb_1.Size = new Size(38, 15);
            lb_1.TabIndex = 1;
            lb_1.Text = "label1";
            // 
            // lb_2
            // 
            lb_2.AutoSize = true;
            lb_2.Location = new Point(105, 45);
            lb_2.Name = "lb_2";
            lb_2.Size = new Size(38, 15);
            lb_2.TabIndex = 2;
            lb_2.Text = "label2";
            // 
            // F_backGroundWorker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(489, 450);
            Controls.Add(lb_2);
            Controls.Add(lb_1);
            Controls.Add(btn_iniciar);
            Name = "F_backGroundWorker";
            Text = "F_backGroundWorker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_iniciar;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label lb_1;
        private Label lb_2;
    }
}