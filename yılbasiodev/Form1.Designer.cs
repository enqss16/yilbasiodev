namespace yılbasiodev
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buton = new System.Windows.Forms.Button();
            this.agacresmi = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.agacresmi)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Green;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox1.Location = new System.Drawing.Point(414, 108);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(344, 31);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Yeni Yıl Dileğiniz\r\n İçin Tıklayınız";
            // 
            // buton
            // 
            this.buton.BackColor = System.Drawing.Color.Green;
            this.buton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buton.Location = new System.Drawing.Point(530, 145);
            this.buton.Name = "buton";
            this.buton.Size = new System.Drawing.Size(116, 49);
            this.buton.TabIndex = 1;
            this.buton.Text = "DİLEK";
            this.buton.UseVisualStyleBackColor = false;
            this.buton.Click += new System.EventHandler(this.buton_Click);
            // 
            // agacresmi
            // 
            this.agacresmi.BackColor = System.Drawing.Color.Transparent;
            this.agacresmi.Image = ((System.Drawing.Image)(resources.GetObject("agacresmi.Image")));
            this.agacresmi.Location = new System.Drawing.Point(12, 12);
            this.agacresmi.Name = "agacresmi";
            this.agacresmi.Size = new System.Drawing.Size(362, 427);
            this.agacresmi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.agacresmi.TabIndex = 2;
            this.agacresmi.TabStop = false;
            this.agacresmi.Click += new System.EventHandler(this.agacresmi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(803, 461);
            this.Controls.Add(this.agacresmi);
            this.Controls.Add(this.buton);
            this.Controls.Add(this.textBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Yılbaşı Dilekleri";
            ((System.ComponentModel.ISupportInitialize)(this.agacresmi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buton;
        private System.Windows.Forms.PictureBox agacresmi;
    }
}

