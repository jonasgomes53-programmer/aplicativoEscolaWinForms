namespace CadastrodeUsuarios
{
    partial class Menu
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
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.Aluno = new System.Windows.Forms.MenuStrip();
            this.alunoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.turmaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nomeDoAlunoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.notaDoAlunoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastrarAlunoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblboasvindas = new System.Windows.Forms.Label();
            this.pnlConteudo.SuspendLayout();
            this.Aluno.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlConteudo
            // 
            this.pnlConteudo.BackColor = System.Drawing.Color.DimGray;
            this.pnlConteudo.Controls.Add(this.lblboasvindas);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(0, 24);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Size = new System.Drawing.Size(800, 426);
            this.pnlConteudo.TabIndex = 0;
            // 
            // Aluno
            // 
            this.Aluno.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alunoToolStripMenuItem,
            this.turmaToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.Aluno.Location = new System.Drawing.Point(0, 0);
            this.Aluno.Name = "Aluno";
            this.Aluno.Size = new System.Drawing.Size(800, 24);
            this.Aluno.TabIndex = 1;
            this.Aluno.Text = "menuStrip1";
            // 
            // alunoToolStripMenuItem
            // 
            this.alunoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nomeDoAlunoToolStripMenuItem,
            this.notaDoAlunoToolStripMenuItem,
            this.buscarToolStripMenuItem});
            this.alunoToolStripMenuItem.Name = "alunoToolStripMenuItem";
            this.alunoToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.alunoToolStripMenuItem.Text = "Aluno";
            // 
            // turmaToolStripMenuItem
            // 
            this.turmaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadastrarAlunoToolStripMenuItem,
            this.buscarToolStripMenuItem1});
            this.turmaToolStripMenuItem.Name = "turmaToolStripMenuItem";
            this.turmaToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.turmaToolStripMenuItem.Text = "Turma";
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.sairToolStripMenuItem.Text = "Sair";
            // 
            // nomeDoAlunoToolStripMenuItem
            // 
            this.nomeDoAlunoToolStripMenuItem.Name = "nomeDoAlunoToolStripMenuItem";
            this.nomeDoAlunoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.nomeDoAlunoToolStripMenuItem.Text = "Nome do Aluno";
            // 
            // notaDoAlunoToolStripMenuItem
            // 
            this.notaDoAlunoToolStripMenuItem.Name = "notaDoAlunoToolStripMenuItem";
            this.notaDoAlunoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.notaDoAlunoToolStripMenuItem.Text = "Nota do Aluno";
            // 
            // buscarToolStripMenuItem
            // 
            this.buscarToolStripMenuItem.Name = "buscarToolStripMenuItem";
            this.buscarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.buscarToolStripMenuItem.Text = "Buscar";
            // 
            // cadastrarAlunoToolStripMenuItem
            // 
            this.cadastrarAlunoToolStripMenuItem.Name = "cadastrarAlunoToolStripMenuItem";
            this.cadastrarAlunoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.cadastrarAlunoToolStripMenuItem.Text = "Cadastrar Aluno";
            // 
            // buscarToolStripMenuItem1
            // 
            this.buscarToolStripMenuItem1.Name = "buscarToolStripMenuItem1";
            this.buscarToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.buscarToolStripMenuItem1.Text = "Buscar";
            // 
            // lblboasvindas
            // 
            this.lblboasvindas.AutoSize = true;
            this.lblboasvindas.Font = new System.Drawing.Font("Segoe Print", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblboasvindas.Location = new System.Drawing.Point(472, 0);
            this.lblboasvindas.Name = "lblboasvindas";
            this.lblboasvindas.Size = new System.Drawing.Size(328, 47);
            this.lblboasvindas.TabIndex = 0;
            this.lblboasvindas.Text = "Bem-Vindo, Professor!";
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.Aluno);
            this.MainMenuStrip = this.Aluno;
            this.Name = "Menu";
            this.Text = "Menu";
            this.pnlConteudo.ResumeLayout(false);
            this.pnlConteudo.PerformLayout();
            this.Aluno.ResumeLayout(false);
            this.Aluno.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlConteudo;
        private System.Windows.Forms.MenuStrip Aluno;
        private System.Windows.Forms.ToolStripMenuItem alunoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nomeDoAlunoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem notaDoAlunoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem turmaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cadastrarAlunoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.Label lblboasvindas;
    }
}