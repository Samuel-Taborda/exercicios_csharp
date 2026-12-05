namespace Componentes
{
    partial class F_comboBox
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
            cb_transportes = new ComboBox();
            btn_mostrar = new Button();
            btn_limpar = new Button();
            btn_adicionar = new Button();
            tb_adicionar = new TextBox();
            btn_resetar = new Button();
            SuspendLayout();
            // 
            // cb_transportes
            // 
            cb_transportes.FormattingEnabled = true;
            cb_transportes.Items.AddRange(new object[] { "Carro", "Aviao", "Navio", "Onibus" });
            cb_transportes.Location = new Point(12, 12);
            cb_transportes.Name = "cb_transportes";
            cb_transportes.Size = new Size(154, 23);
            cb_transportes.TabIndex = 0;
            // 
            // btn_mostrar
            // 
            btn_mostrar.Location = new Point(195, 12);
            btn_mostrar.Name = "btn_mostrar";
            btn_mostrar.Size = new Size(137, 23);
            btn_mostrar.TabIndex = 1;
            btn_mostrar.Text = "Mostrar  Selecionado";
            btn_mostrar.UseVisualStyleBackColor = true;
            btn_mostrar.Click += btn_mostrar_Click;
            // 
            // btn_limpar
            // 
            btn_limpar.Location = new Point(195, 41);
            btn_limpar.Name = "btn_limpar";
            btn_limpar.Size = new Size(137, 23);
            btn_limpar.TabIndex = 2;
            btn_limpar.Text = "Limpar";
            btn_limpar.UseVisualStyleBackColor = true;
            btn_limpar.Click += btn_limpar_Click_1;
            // 
            // btn_adicionar
            // 
            btn_adicionar.Location = new Point(195, 140);
            btn_adicionar.Name = "btn_adicionar";
            btn_adicionar.Size = new Size(137, 23);
            btn_adicionar.TabIndex = 3;
            btn_adicionar.Text = "Adicionar";
            btn_adicionar.UseVisualStyleBackColor = true;
            btn_adicionar.Click += btn_adicionar_Click;
            // 
            // tb_adicionar
            // 
            tb_adicionar.Location = new Point(195, 111);
            tb_adicionar.Name = "tb_adicionar";
            tb_adicionar.Size = new Size(137, 23);
            tb_adicionar.TabIndex = 4;
            // 
            // btn_resetar
            // 
            btn_resetar.Location = new Point(195, 70);
            btn_resetar.Name = "btn_resetar";
            btn_resetar.Size = new Size(137, 23);
            btn_resetar.TabIndex = 5;
            btn_resetar.Text = "Resetar Lista";
            btn_resetar.UseVisualStyleBackColor = true;
            btn_resetar.Click += btn_resetar_Click;
            // 
            // F_comboBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 381);
            Controls.Add(btn_resetar);
            Controls.Add(tb_adicionar);
            Controls.Add(btn_adicionar);
            Controls.Add(btn_limpar);
            Controls.Add(btn_mostrar);
            Controls.Add(cb_transportes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_comboBox";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_comboBox";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cb_transportes;
        private Button btn_mostrar;
        private Button btn_limpar;
        private Button btn_adicionar;
        private TextBox tb_adicionar;
        private Button btn_resetar;
    }
}