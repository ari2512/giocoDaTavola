namespace giocoDaTavola
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_gioca = new System.Windows.Forms.Button();
            this.btnLanciaDado = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_gioca
            // 
            this.btn_gioca.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_gioca.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_gioca.Location = new System.Drawing.Point(509, 378);
            this.btn_gioca.Name = "btn_gioca";
            this.btn_gioca.Size = new System.Drawing.Size(158, 60);
            this.btn_gioca.TabIndex = 1;
            this.btn_gioca.Text = "GIOCA";
            this.btn_gioca.UseVisualStyleBackColor = false;
            this.btn_gioca.Click += new System.EventHandler(this.btn_gioca_Click);
            // 
            // btnLanciaDado
            // 
            this.btnLanciaDado.BackColor = System.Drawing.Color.Olive;
            this.btnLanciaDado.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLanciaDado.Location = new System.Drawing.Point(528, 12);
            this.btnLanciaDado.Name = "btnLanciaDado";
            this.btnLanciaDado.Size = new System.Drawing.Size(149, 58);
            this.btnLanciaDado.TabIndex = 2;
            this.btnLanciaDado.Text = "LANCIA IL DADO";
            this.btnLanciaDado.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::giocoDaTavola.Properties.Resources.pedina_archeologa;
            this.pictureBox2.Location = new System.Drawing.Point(193, 311);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(58, 49);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::giocoDaTavola.Properties.Resources._1146873;
            this.pictureBox1.Location = new System.Drawing.Point(1, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(690, 455);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(689, 450);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnLanciaDado);
            this.Controls.Add(this.btn_gioca);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Jumanji";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_gioca;
        private System.Windows.Forms.Button btnLanciaDado;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

