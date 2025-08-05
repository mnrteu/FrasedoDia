namespace FrasedoDia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblfrase = new System.Windows.Forms.Label();
            this.lblfrasedia = new System.Windows.Forms.Label();
            this.btnGerarFrase = new System.Windows.Forms.Button();
            this.lbldia = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblfrase
            // 
            this.lblfrase.AutoSize = true;
            this.lblfrase.Font = new System.Drawing.Font("Segoe UI Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfrase.Location = new System.Drawing.Point(128, 9);
            this.lblfrase.Name = "lblfrase";
            this.lblfrase.Size = new System.Drawing.Size(123, 30);
            this.lblfrase.TabIndex = 0;
            this.lblfrase.Text = "Frase do Dia";
            // 
            // lblfrasedia
            // 
            this.lblfrasedia.AutoSize = true;
            this.lblfrasedia.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfrasedia.Location = new System.Drawing.Point(12, 56);
            this.lblfrasedia.Name = "lblfrasedia";
            this.lblfrasedia.Size = new System.Drawing.Size(163, 21);
            this.lblfrasedia.TabIndex = 1;
            this.lblfrasedia.Text = "A mensagem do dia é:";
            // 
            // btnGerarFrase
            // 
            this.btnGerarFrase.Location = new System.Drawing.Point(72, 283);
            this.btnGerarFrase.Name = "btnGerarFrase";
            this.btnGerarFrase.Size = new System.Drawing.Size(260, 35);
            this.btnGerarFrase.TabIndex = 2;
            this.btnGerarFrase.Text = "Gerar Frase";
            this.btnGerarFrase.UseVisualStyleBackColor = true;
            this.btnGerarFrase.Click += new System.EventHandler(this.btnGerarFrase_Click);
            // 
            // lbldia
            // 
            this.lbldia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbldia.Font = new System.Drawing.Font("Microsoft PhagsPa", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldia.Location = new System.Drawing.Point(2, 77);
            this.lbldia.Name = "lbldia";
            this.lbldia.Size = new System.Drawing.Size(400, 203);
            this.lbldia.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(405, 330);
            this.Controls.Add(this.lbldia);
            this.Controls.Add(this.btnGerarFrase);
            this.Controls.Add(this.lblfrasedia);
            this.Controls.Add(this.lblfrase);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Frase do dia ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblfrase;
        private System.Windows.Forms.Label lblfrasedia;
        private System.Windows.Forms.Button btnGerarFrase;
        private System.Windows.Forms.Label lbldia;
    }
}


