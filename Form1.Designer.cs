namespace Görsel_programlama_ödev_2
{
    partial class FrmMayinTarlasiOyunu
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMayinTarlasiOyunu));
            this.lblSeviyeSeciniz = new System.Windows.Forms.Label();
            this.radiobtnKolay = new System.Windows.Forms.RadioButton();
            this.radiobtnOrta = new System.Windows.Forms.RadioButton();
            this.radiobtnZor = new System.Windows.Forms.RadioButton();
            this.lblİsim = new System.Windows.Forms.Label();
            this.txtboxİsim = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.tmrYakindakiMayinSayisi = new System.Windows.Forms.Timer(this.components);
            this.pctrboxBomba = new System.Windows.Forms.PictureBox();
            this.pctrboxSaat = new System.Windows.Forms.PictureBox();
            this.lblYakindakiMayinSayisi = new System.Windows.Forms.Label();
            this.lblZaman = new System.Windows.Forms.Label();
            this.btnYardım = new System.Windows.Forms.Button();
            this.btnSkorlarıGöster = new System.Windows.Forms.Button();
            this.btnYukari = new System.Windows.Forms.Button();
            this.btnSol = new System.Windows.Forms.Button();
            this.btnSag = new System.Windows.Forms.Button();
            this.btnAsagi = new System.Windows.Forms.Button();
            this.tmrZaman = new System.Windows.Forms.Timer(this.components);
            this.lblYakindakiMayinSayisiGöstergesi = new System.Windows.Forms.Label();
            this.lblZamanGöstergesi = new System.Windows.Forms.Label();
            this.pnlMayinTarlasi = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pctrboxBomba)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctrboxSaat)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSeviyeSeciniz
            // 
            this.lblSeviyeSeciniz.AutoSize = true;
            this.lblSeviyeSeciniz.Location = new System.Drawing.Point(13, 23);
            this.lblSeviyeSeciniz.Name = "lblSeviyeSeciniz";
            this.lblSeviyeSeciniz.Size = new System.Drawing.Size(95, 16);
            this.lblSeviyeSeciniz.TabIndex = 0;
            this.lblSeviyeSeciniz.Text = "Seviye Seçiniz";
            // 
            // radiobtnKolay
            // 
            this.radiobtnKolay.AutoSize = true;
            this.radiobtnKolay.Location = new System.Drawing.Point(16, 67);
            this.radiobtnKolay.Name = "radiobtnKolay";
            this.radiobtnKolay.Size = new System.Drawing.Size(62, 20);
            this.radiobtnKolay.TabIndex = 20;
            this.radiobtnKolay.Text = "Kolay";
            this.radiobtnKolay.UseVisualStyleBackColor = true;
            // 
            // radiobtnOrta
            // 
            this.radiobtnOrta.AutoSize = true;
            this.radiobtnOrta.Location = new System.Drawing.Point(16, 121);
            this.radiobtnOrta.Name = "radiobtnOrta";
            this.radiobtnOrta.Size = new System.Drawing.Size(53, 20);
            this.radiobtnOrta.TabIndex = 21;
            this.radiobtnOrta.Text = "Orta";
            this.radiobtnOrta.UseVisualStyleBackColor = true;
            // 
            // radiobtnZor
            // 
            this.radiobtnZor.AutoSize = true;
            this.radiobtnZor.Location = new System.Drawing.Point(16, 182);
            this.radiobtnZor.Name = "radiobtnZor";
            this.radiobtnZor.Size = new System.Drawing.Size(48, 20);
            this.radiobtnZor.TabIndex = 22;
            this.radiobtnZor.Text = "Zor";
            this.radiobtnZor.UseVisualStyleBackColor = true;
            // 
            // lblİsim
            // 
            this.lblİsim.AutoSize = true;
            this.lblİsim.Location = new System.Drawing.Point(13, 275);
            this.lblİsim.Name = "lblİsim";
            this.lblİsim.Size = new System.Drawing.Size(71, 16);
            this.lblİsim.TabIndex = 4;
            this.lblİsim.Text = "İsim giriniz:";
            // 
            // txtboxİsim
            // 
            this.txtboxİsim.Location = new System.Drawing.Point(16, 294);
            this.txtboxİsim.Name = "txtboxİsim";
            this.txtboxİsim.Size = new System.Drawing.Size(100, 22);
            this.txtboxİsim.TabIndex = 5;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(16, 322);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(100, 29);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Kişiyi Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // pctrboxBomba
            // 
            this.pctrboxBomba.Image = ((System.Drawing.Image)(resources.GetObject("pctrboxBomba.Image")));
            this.pctrboxBomba.Location = new System.Drawing.Point(266, 12);
            this.pctrboxBomba.Name = "pctrboxBomba";
            this.pctrboxBomba.Size = new System.Drawing.Size(44, 36);
            this.pctrboxBomba.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctrboxBomba.TabIndex = 7;
            this.pctrboxBomba.TabStop = false;
            // 
            // pctrboxSaat
            // 
            this.pctrboxSaat.Image = ((System.Drawing.Image)(resources.GetObject("pctrboxSaat.Image")));
            this.pctrboxSaat.Location = new System.Drawing.Point(498, 12);
            this.pctrboxSaat.Name = "pctrboxSaat";
            this.pctrboxSaat.Size = new System.Drawing.Size(46, 36);
            this.pctrboxSaat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctrboxSaat.TabIndex = 8;
            this.pctrboxSaat.TabStop = false;
            // 
            // lblYakindakiMayinSayisi
            // 
            this.lblYakindakiMayinSayisi.AutoSize = true;
            this.lblYakindakiMayinSayisi.Location = new System.Drawing.Point(316, 23);
            this.lblYakindakiMayinSayisi.Name = "lblYakindakiMayinSayisi";
            this.lblYakindakiMayinSayisi.Size = new System.Drawing.Size(146, 16);
            this.lblYakindakiMayinSayisi.TabIndex = 9;
            this.lblYakindakiMayinSayisi.Text = "Yakındaki Mayın Sayısı";
            // 
            // lblZaman
            // 
            this.lblZaman.AutoSize = true;
            this.lblZaman.Location = new System.Drawing.Point(550, 23);
            this.lblZaman.Name = "lblZaman";
            this.lblZaman.Size = new System.Drawing.Size(49, 16);
            this.lblZaman.TabIndex = 10;
            this.lblZaman.Text = "Zaman";
            // 
            // btnYardım
            // 
            this.btnYardım.Location = new System.Drawing.Point(12, 507);
            this.btnYardım.Name = "btnYardım";
            this.btnYardım.Size = new System.Drawing.Size(89, 57);
            this.btnYardım.TabIndex = 11;
            this.btnYardım.Text = "Yardım";
            this.btnYardım.UseVisualStyleBackColor = true;
            this.btnYardım.Click += new System.EventHandler(this.btnYardım_Click);
            // 
            // btnSkorlarıGöster
            // 
            this.btnSkorlarıGöster.Location = new System.Drawing.Point(107, 507);
            this.btnSkorlarıGöster.Name = "btnSkorlarıGöster";
            this.btnSkorlarıGöster.Size = new System.Drawing.Size(144, 57);
            this.btnSkorlarıGöster.TabIndex = 12;
            this.btnSkorlarıGöster.Text = "Skorları Göster";
            this.btnSkorlarıGöster.UseVisualStyleBackColor = true;
            this.btnSkorlarıGöster.Click += new System.EventHandler(this.btnSkorlarıGöster_Click);
            // 
            // btnYukari
            // 
            this.btnYukari.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYukari.Location = new System.Drawing.Point(53, 387);
            this.btnYukari.Name = "btnYukari";
            this.btnYukari.Size = new System.Drawing.Size(31, 33);
            this.btnYukari.TabIndex = 13;
            this.btnYukari.TabStop = false;
            this.btnYukari.Text = "▲";
            this.btnYukari.UseVisualStyleBackColor = true;
            this.btnYukari.Click += new System.EventHandler(this.btnYukari_Click);
            // 
            // btnSol
            // 
            this.btnSol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSol.Location = new System.Drawing.Point(16, 410);
            this.btnSol.Name = "btnSol";
            this.btnSol.Size = new System.Drawing.Size(31, 33);
            this.btnSol.TabIndex = 14;
            this.btnSol.TabStop = false;
            this.btnSol.Text = "◄";
            this.btnSol.UseVisualStyleBackColor = true;
            this.btnSol.Click += new System.EventHandler(this.btnSol_Click);
            // 
            // btnSag
            // 
            this.btnSag.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSag.Location = new System.Drawing.Point(90, 410);
            this.btnSag.Name = "btnSag";
            this.btnSag.Size = new System.Drawing.Size(31, 33);
            this.btnSag.TabIndex = 15;
            this.btnSag.TabStop = false;
            this.btnSag.Text = "►";
            this.btnSag.UseVisualStyleBackColor = true;
            this.btnSag.Click += new System.EventHandler(this.btnSag_Click);
            // 
            // btnAsagi
            // 
            this.btnAsagi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAsagi.Location = new System.Drawing.Point(53, 426);
            this.btnAsagi.Name = "btnAsagi";
            this.btnAsagi.Size = new System.Drawing.Size(31, 33);
            this.btnAsagi.TabIndex = 16;
            this.btnAsagi.TabStop = false;
            this.btnAsagi.Text = "▼";
            this.btnAsagi.UseVisualStyleBackColor = true;
            this.btnAsagi.Click += new System.EventHandler(this.btnAsagi_Click);
            // 
            // tmrZaman
            // 
            this.tmrZaman.Interval = 1000;
            this.tmrZaman.Tick += new System.EventHandler(this.tmrZaman_Tick);
            // 
            // lblYakindakiMayinSayisiGöstergesi
            // 
            this.lblYakindakiMayinSayisiGöstergesi.AutoSize = true;
            this.lblYakindakiMayinSayisiGöstergesi.Location = new System.Drawing.Point(468, 23);
            this.lblYakindakiMayinSayisiGöstergesi.Name = "lblYakindakiMayinSayisiGöstergesi";
            this.lblYakindakiMayinSayisiGöstergesi.Size = new System.Drawing.Size(14, 16);
            this.lblYakindakiMayinSayisiGöstergesi.TabIndex = 17;
            this.lblYakindakiMayinSayisiGöstergesi.Text = "0";
            // 
            // lblZamanGöstergesi
            // 
            this.lblZamanGöstergesi.AutoSize = true;
            this.lblZamanGöstergesi.Location = new System.Drawing.Point(605, 23);
            this.lblZamanGöstergesi.Name = "lblZamanGöstergesi";
            this.lblZamanGöstergesi.Size = new System.Drawing.Size(38, 16);
            this.lblZamanGöstergesi.TabIndex = 18;
            this.lblZamanGöstergesi.Text = "00.00";
            // 
            // pnlMayinTarlasi
            // 
            this.pnlMayinTarlasi.BackColor = System.Drawing.Color.SkyBlue;
            this.pnlMayinTarlasi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.pnlMayinTarlasi.Location = new System.Drawing.Point(266, 67);
            this.pnlMayinTarlasi.Name = "pnlMayinTarlasi";
            this.pnlMayinTarlasi.Size = new System.Drawing.Size(405, 405);
            this.pnlMayinTarlasi.TabIndex = 19;
            // 
            // FrmMayinTarlasiOyunu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 582);
            this.Controls.Add(this.pnlMayinTarlasi);
            this.Controls.Add(this.lblZamanGöstergesi);
            this.Controls.Add(this.lblYakindakiMayinSayisiGöstergesi);
            this.Controls.Add(this.btnAsagi);
            this.Controls.Add(this.btnSag);
            this.Controls.Add(this.btnSol);
            this.Controls.Add(this.btnYukari);
            this.Controls.Add(this.btnSkorlarıGöster);
            this.Controls.Add(this.btnYardım);
            this.Controls.Add(this.lblZaman);
            this.Controls.Add(this.lblYakindakiMayinSayisi);
            this.Controls.Add(this.pctrboxSaat);
            this.Controls.Add(this.pctrboxBomba);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtboxİsim);
            this.Controls.Add(this.lblİsim);
            this.Controls.Add(this.radiobtnZor);
            this.Controls.Add(this.radiobtnOrta);
            this.Controls.Add(this.radiobtnKolay);
            this.Controls.Add(this.lblSeviyeSeciniz);
            this.KeyPreview = true;
            this.Name = "FrmMayinTarlasiOyunu";
            this.Text = "Mayın Tarlası Oyunu";
            this.Load += new System.EventHandler(this.FrmMayinTarlasiOyunu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pctrboxBomba)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctrboxSaat)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSeviyeSeciniz;
        private System.Windows.Forms.RadioButton radiobtnKolay;
        private System.Windows.Forms.RadioButton radiobtnOrta;
        private System.Windows.Forms.RadioButton radiobtnZor;
        private System.Windows.Forms.Label lblİsim;
        private System.Windows.Forms.TextBox txtboxİsim;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Timer tmrYakindakiMayinSayisi;
        private System.Windows.Forms.PictureBox pctrboxBomba;
        private System.Windows.Forms.PictureBox pctrboxSaat;
        private System.Windows.Forms.Label lblYakindakiMayinSayisi;
        private System.Windows.Forms.Label lblZaman;
        private System.Windows.Forms.Button btnYardım;
        private System.Windows.Forms.Button btnSkorlarıGöster;
        private System.Windows.Forms.Button btnYukari;
        private System.Windows.Forms.Button btnSol;
        private System.Windows.Forms.Button btnSag;
        private System.Windows.Forms.Button btnAsagi;
        private System.Windows.Forms.Timer tmrZaman;
        private System.Windows.Forms.Label lblYakindakiMayinSayisiGöstergesi;
        private System.Windows.Forms.Label lblZamanGöstergesi;
        private System.Windows.Forms.Panel pnlMayinTarlasi;
    }
}

