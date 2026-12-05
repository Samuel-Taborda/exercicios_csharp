namespace Componentes
{
    partial class F_treeView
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
            TreeNode treeNode7 = new TreeNode("HRV");
            TreeNode treeNode8 = new TreeNode("Fit");
            TreeNode treeNode9 = new TreeNode("Honda", new TreeNode[] { treeNode7, treeNode8 });
            TreeNode treeNode10 = new TreeNode("Golf");
            TreeNode treeNode11 = new TreeNode("Polo");
            TreeNode treeNode12 = new TreeNode("Audi", new TreeNode[] { treeNode10, treeNode11 });
            tv_valor = new TreeView();
            btn_adicionar = new Button();
            btn_remover = new Button();
            tb_valor = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            btn_adicionarFilho = new Button();
            btn_removerFilho = new Button();
            SuspendLayout();
            // 
            // tv_valor
            // 
            tv_valor.HideSelection = false;
            tv_valor.Location = new Point(12, 12);
            tv_valor.Name = "tv_valor";
            treeNode7.Name = "f_hrv";
            treeNode7.Text = "HRV";
            treeNode8.Name = "f_fit";
            treeNode8.Text = "Fit";
            treeNode9.Name = "r_honda";
            treeNode9.Text = "Honda";
            treeNode10.Name = "f_Golf";
            treeNode10.Text = "Golf";
            treeNode11.Name = "f_polo";
            treeNode11.Text = "Polo";
            treeNode12.Name = "r_Audi";
            treeNode12.Text = "Audi";
            tv_valor.Nodes.AddRange(new TreeNode[] { treeNode9, treeNode12 });
            tv_valor.Size = new Size(139, 342);
            tv_valor.TabIndex = 0;
            tv_valor.AfterSelect += tv_valor_AfterSelect;
            // 
            // btn_adicionar
            // 
            btn_adicionar.Location = new Point(171, 44);
            btn_adicionar.Name = "btn_adicionar";
            btn_adicionar.Size = new Size(127, 23);
            btn_adicionar.TabIndex = 1;
            btn_adicionar.Text = "Adicionar";
            btn_adicionar.UseVisualStyleBackColor = true;
            btn_adicionar.Click += btn_adicionar_Click;
            // 
            // btn_remover
            // 
            btn_remover.Location = new Point(304, 44);
            btn_remover.Name = "btn_remover";
            btn_remover.Size = new Size(127, 23);
            btn_remover.TabIndex = 2;
            btn_remover.Text = "Remover";
            btn_remover.UseVisualStyleBackColor = true;
            btn_remover.Click += btn_remover_Click;
            // 
            // tb_valor
            // 
            tb_valor.Location = new Point(171, 12);
            tb_valor.Name = "tb_valor";
            tb_valor.Size = new Size(127, 23);
            tb_valor.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(312, 15);
            label1.Name = "label1";
            label1.Size = new Size(132, 15);
            label1.TabIndex = 4;
            label1.Text = "Configuraçao das raizes";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(171, 99);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(127, 23);
            textBox1.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(312, 102);
            label2.Name = "label2";
            label2.Size = new Size(133, 15);
            label2.TabIndex = 6;
            label2.Text = "Configuraçao dos filhos";
            // 
            // btn_adicionarFilho
            // 
            btn_adicionarFilho.Location = new Point(171, 128);
            btn_adicionarFilho.Name = "btn_adicionarFilho";
            btn_adicionarFilho.Size = new Size(127, 23);
            btn_adicionarFilho.TabIndex = 7;
            btn_adicionarFilho.Text = "Adicionar";
            btn_adicionarFilho.UseVisualStyleBackColor = true;
            btn_adicionarFilho.Click += btn_adicionarFilho_Click;
            // 
            // btn_removerFilho
            // 
            btn_removerFilho.Location = new Point(304, 128);
            btn_removerFilho.Name = "btn_removerFilho";
            btn_removerFilho.Size = new Size(119, 23);
            btn_removerFilho.TabIndex = 8;
            btn_removerFilho.Text = "Remover";
            btn_removerFilho.UseVisualStyleBackColor = true;
            btn_removerFilho.Click += btn_removerFilho_Click;
            // 
            // F_treeView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 450);
            Controls.Add(btn_removerFilho);
            Controls.Add(btn_adicionarFilho);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(tb_valor);
            Controls.Add(btn_remover);
            Controls.Add(btn_adicionar);
            Controls.Add(tv_valor);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "F_treeView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TreeView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView tv_valor;
        private Button btn_adicionar;
        private Button btn_remover;
        private TextBox tb_valor;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private Button btn_adicionarFilho;
        private Button btn_removerFilho;
    }
}