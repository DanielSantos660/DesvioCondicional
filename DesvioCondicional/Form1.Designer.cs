namespace DesvioCondicional
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.desvioCondicionalSimplesifToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.desvioCondicionalCompostoifElseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.desvioCondicionalSimplesifToolStripMenuItem,
            this.desvioCondicionalCompostoifElseToolStripMenuItem,
            this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(630, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // desvioCondicionalSimplesifToolStripMenuItem
            // 
            this.desvioCondicionalSimplesifToolStripMenuItem.Name = "desvioCondicionalSimplesifToolStripMenuItem";
            this.desvioCondicionalSimplesifToolStripMenuItem.Size = new System.Drawing.Size(181, 20);
            this.desvioCondicionalSimplesifToolStripMenuItem.Text = "Desvio condicional Simples (if)";
            this.desvioCondicionalSimplesifToolStripMenuItem.Click += new System.EventHandler(this.desvioCondicionalSimplesifToolStripMenuItem_Click);
            // 
            // desvioCondicionalCompostoifElseToolStripMenuItem
            // 
            this.desvioCondicionalCompostoifElseToolStripMenuItem.Name = "desvioCondicionalCompostoifElseToolStripMenuItem";
            this.desvioCondicionalCompostoifElseToolStripMenuItem.Size = new System.Drawing.Size(217, 20);
            this.desvioCondicionalCompostoifElseToolStripMenuItem.Text = "Desvio condicional composto (if else)";
            this.desvioCondicionalCompostoifElseToolStripMenuItem.Click += new System.EventHandler(this.desvioCondicionalCompostoifElseToolStripMenuItem_Click);
            // 
            // desvioCondicionalEcadeadoifElseIfToolStripMenuItem
            // 
            this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem.Name = "desvioCondicionalEcadeadoifElseIfToolStripMenuItem";
            this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem.Size = new System.Drawing.Size(224, 20);
            this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem.Text = "Desvio condicional ecadeado (if else if)";
            this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem.Click += new System.EventHandler(this.desvioCondicionalEcadeadoifElseIfToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(267, 415);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "SAIR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem desvioCondicionalSimplesifToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem desvioCondicionalCompostoifElseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem desvioCondicionalEcadeadoifElseIfToolStripMenuItem;
        private System.Windows.Forms.Button button1;
    }
}

