namespace YMH219_KeyEventLogger
{
    partial class KayitFormu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblKayitSuresi = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.lblKayitAyrintisi = new System.Windows.Forms.Label();
            this.lblKayitDurumu = new System.Windows.Forms.Label();
            this.durumLambasi = new YMH219_KeyEventLogger.DurumLambasi();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblDurumMesaji = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblOlaySayisi = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblOdakDurumu = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.pnlFiltreKarti = new System.Windows.Forms.Panel();
            this.btnFiltreKaldir = new System.Windows.Forms.Button();
            this.btnFiltreUygula = new System.Windows.Forms.Button();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.cmbZamanAraligi = new System.Windows.Forms.ComboBox();
            this.lblFiltreBasligi = new System.Windows.Forms.Label();
            this.pnlIstatistikKarti = new System.Windows.Forms.Panel();
            this.cubukGrafik = new YMH219_KeyEventLogger.CubukGrafik();
            this.lblEnSikBasligi = new System.Windows.Forms.Label();
            this.lblKarakterAciklama = new System.Windows.Forms.Label();
            this.lblKarakterSayisi = new System.Windows.Forms.Label();
            this.lblFarkliTusAciklama = new System.Windows.Forms.Label();
            this.lblFarkliTus = new System.Windows.Forms.Label();
            this.lblToplamBasimAciklama = new System.Windows.Forms.Label();
            this.lblToplamBasim = new System.Windows.Forms.Label();
            this.lblIstatistikBasligi = new System.Windows.Forms.Label();
            this.pnlDenemeKarti = new System.Windows.Forms.Panel();
            this.txtDeneme = new System.Windows.Forms.TextBox();
            this.lblDenemeIpucu = new System.Windows.Forms.Label();
            this.lblDenemeBasligi = new System.Windows.Forms.Label();
            this.pnlGunluk = new System.Windows.Forms.Panel();
            this.pnlGunlukKarti = new System.Windows.Forms.Panel();
            this.rtbGunluk = new System.Windows.Forms.RichTextBox();
            this.tsGunluk = new System.Windows.Forms.ToolStrip();
            this.tslGunlukBasligi = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tslGoster = new System.Windows.Forms.ToolStripLabel();
            this.tsbBasildi = new System.Windows.Forms.ToolStripButton();
            this.tsbBirakildi = new System.Windows.Forms.ToolStripButton();
            this.tsbKarakter = new System.Windows.Forms.ToolStripButton();
            this.sureZamanlayicisi = new System.Windows.Forms.Timer(this.components);
            this.pnlUst.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlFiltreKarti.SuspendLayout();
            this.pnlIstatistikKarti.SuspendLayout();
            this.pnlDenemeKarti.SuspendLayout();
            this.pnlGunluk.SuspendLayout();
            this.pnlGunlukKarti.SuspendLayout();
            this.tsGunluk.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlUst
            //
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.pnlUst.Controls.Add(this.lblKayitSuresi);
            this.pnlUst.Controls.Add(this.btnKaydet);
            this.pnlUst.Controls.Add(this.btnTemizle);
            this.pnlUst.Controls.Add(this.btnDurdur);
            this.pnlUst.Controls.Add(this.btnBaslat);
            this.pnlUst.Controls.Add(this.lblKayitAyrintisi);
            this.pnlUst.Controls.Add(this.lblKayitDurumu);
            this.pnlUst.Controls.Add(this.durumLambasi);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1000, 76);
            this.pnlUst.TabIndex = 0;
            //
            // lblKayitSuresi
            //
            this.lblKayitSuresi.AutoSize = true;
            this.lblKayitSuresi.Font = new System.Drawing.Font("Consolas", 18F, System.Drawing.FontStyle.Bold);
            this.lblKayitSuresi.ForeColor = System.Drawing.Color.White;
            this.lblKayitSuresi.Location = new System.Drawing.Point(392, 22);
            this.lblKayitSuresi.Name = "lblKayitSuresi";
            this.lblKayitSuresi.Size = new System.Drawing.Size(77, 28);
            this.lblKayitSuresi.TabIndex = 7;
            this.lblKayitSuresi.Text = "--:--";
            //
            // btnKaydet
            //
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(872, 18);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(110, 40);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.TabStop = false;
            this.btnKaydet.Text = ".txt Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(110)))), ((int)(((byte)(122)))));
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(764, 18);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 40);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.TabStop = false;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // btnDurdur
            //
            this.btnDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDurdur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(57)))), ((int)(((byte)(53)))));
            this.btnDurdur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDurdur.Enabled = false;
            this.btnDurdur.FlatAppearance.BorderSize = 0;
            this.btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurdur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDurdur.ForeColor = System.Drawing.Color.White;
            this.btnDurdur.Location = new System.Drawing.Point(656, 18);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(100, 40);
            this.btnDurdur.TabIndex = 4;
            this.btnDurdur.TabStop = false;
            this.btnDurdur.Text = "■  Durdur";
            this.btnDurdur.UseVisualStyleBackColor = false;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            //
            // btnBaslat
            //
            this.btnBaslat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBaslat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnBaslat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaslat.FlatAppearance.BorderSize = 0;
            this.btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaslat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.ForeColor = System.Drawing.Color.White;
            this.btnBaslat.Location = new System.Drawing.Point(548, 18);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(100, 40);
            this.btnBaslat.TabIndex = 3;
            this.btnBaslat.TabStop = false;
            this.btnBaslat.Text = "▶  Başlat";
            this.btnBaslat.UseVisualStyleBackColor = false;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            //
            // lblKayitAyrintisi
            //
            this.lblKayitAyrintisi.AutoSize = true;
            this.lblKayitAyrintisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.lblKayitAyrintisi.Location = new System.Drawing.Point(64, 46);
            this.lblKayitAyrintisi.Name = "lblKayitAyrintisi";
            this.lblKayitAyrintisi.Size = new System.Drawing.Size(292, 15);
            this.lblKayitAyrintisi.TabIndex = 2;
            this.lblKayitAyrintisi.Text = "Başlat\'a basın, ardından sağdaki deneme alanına yazın.";
            //
            // lblKayitDurumu
            //
            this.lblKayitDurumu.AutoSize = true;
            this.lblKayitDurumu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblKayitDurumu.ForeColor = System.Drawing.Color.White;
            this.lblKayitDurumu.Location = new System.Drawing.Point(62, 12);
            this.lblKayitDurumu.Name = "lblKayitDurumu";
            this.lblKayitDurumu.Size = new System.Drawing.Size(159, 30);
            this.lblKayitDurumu.TabIndex = 1;
            this.lblKayitDurumu.Text = "KAYIT KAPALI";
            //
            // durumLambasi
            //
            this.durumLambasi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.durumLambasi.Location = new System.Drawing.Point(20, 22);
            this.durumLambasi.Name = "durumLambasi";
            this.durumLambasi.Size = new System.Drawing.Size(32, 32);
            this.durumLambasi.TabIndex = 0;
            this.durumLambasi.TabStop = false;
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurumMesaji,
            this.lblOlaySayisi,
            this.lblOdakDurumu});
            this.statusStrip1.Location = new System.Drawing.Point(0, 626);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1000, 24);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            //
            // lblDurumMesaji
            //
            this.lblDurumMesaji.Name = "lblDurumMesaji";
            this.lblDurumMesaji.Size = new System.Drawing.Size(792, 19);
            this.lblDurumMesaji.Spring = true;
            this.lblDurumMesaji.Text = "Hazır";
            this.lblDurumMesaji.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOlaySayisi
            //
            this.lblOlaySayisi.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblOlaySayisi.Name = "lblOlaySayisi";
            this.lblOlaySayisi.Size = new System.Drawing.Size(47, 19);
            this.lblOlaySayisi.Text = "0 olay";
            //
            // lblOdakDurumu
            //
            this.lblOdakDurumu.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblOdakDurumu.Name = "lblOdakDurumu";
            this.lblOdakDurumu.Size = new System.Drawing.Size(92, 19);
            this.lblOdakDurumu.Text = "Pencere odakta";
            //
            // pnlSag
            //
            this.pnlSag.Controls.Add(this.pnlFiltreKarti);
            this.pnlSag.Controls.Add(this.pnlIstatistikKarti);
            this.pnlSag.Controls.Add(this.pnlDenemeKarti);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Location = new System.Drawing.Point(648, 76);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(352, 550);
            this.pnlSag.TabIndex = 2;
            //
            // pnlFiltreKarti
            //
            this.pnlFiltreKarti.BackColor = System.Drawing.Color.White;
            this.pnlFiltreKarti.Controls.Add(this.btnFiltreKaldir);
            this.pnlFiltreKarti.Controls.Add(this.btnFiltreUygula);
            this.pnlFiltreKarti.Controls.Add(this.dtpBitis);
            this.pnlFiltreKarti.Controls.Add(this.lblBitis);
            this.pnlFiltreKarti.Controls.Add(this.dtpBaslangic);
            this.pnlFiltreKarti.Controls.Add(this.lblBaslangic);
            this.pnlFiltreKarti.Controls.Add(this.cmbZamanAraligi);
            this.pnlFiltreKarti.Controls.Add(this.lblFiltreBasligi);
            this.pnlFiltreKarti.Location = new System.Drawing.Point(6, 374);
            this.pnlFiltreKarti.Name = "pnlFiltreKarti";
            this.pnlFiltreKarti.Size = new System.Drawing.Size(332, 164);
            this.pnlFiltreKarti.TabIndex = 2;
            //
            // btnFiltreKaldir
            //
            this.btnFiltreKaldir.Location = new System.Drawing.Point(170, 126);
            this.btnFiltreKaldir.Name = "btnFiltreKaldir";
            this.btnFiltreKaldir.Size = new System.Drawing.Size(150, 28);
            this.btnFiltreKaldir.TabIndex = 7;
            this.btnFiltreKaldir.Text = "Filtreyi Kaldır";
            this.btnFiltreKaldir.UseVisualStyleBackColor = true;
            this.btnFiltreKaldir.Click += new System.EventHandler(this.btnFiltreKaldir_Click);
            //
            // btnFiltreUygula
            //
            this.btnFiltreUygula.Location = new System.Drawing.Point(12, 126);
            this.btnFiltreUygula.Name = "btnFiltreUygula";
            this.btnFiltreUygula.Size = new System.Drawing.Size(150, 28);
            this.btnFiltreUygula.TabIndex = 6;
            this.btnFiltreUygula.Text = "Filtreyi Uygula";
            this.btnFiltreUygula.UseVisualStyleBackColor = true;
            this.btnFiltreUygula.Click += new System.EventHandler(this.btnFiltreUygula_Click);
            //
            // dtpBitis
            //
            this.dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dtpBitis.Enabled = false;
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBitis.Location = new System.Drawing.Point(88, 94);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.ShowUpDown = true;
            this.dtpBitis.Size = new System.Drawing.Size(232, 23);
            this.dtpBitis.TabIndex = 5;
            //
            // lblBitis
            //
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(12, 98);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(34, 15);
            this.lblBitis.TabIndex = 4;
            this.lblBitis.Text = "Bitiş:";
            //
            // dtpBaslangic
            //
            this.dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dtpBaslangic.Enabled = false;
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBaslangic.Location = new System.Drawing.Point(88, 64);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.ShowUpDown = true;
            this.dtpBaslangic.Size = new System.Drawing.Size(232, 23);
            this.dtpBaslangic.TabIndex = 3;
            //
            // lblBaslangic
            //
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(12, 68);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(62, 15);
            this.lblBaslangic.TabIndex = 2;
            this.lblBaslangic.Text = "Başlangıç:";
            //
            // cmbZamanAraligi
            //
            this.cmbZamanAraligi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZamanAraligi.FormattingEnabled = true;
            this.cmbZamanAraligi.Location = new System.Drawing.Point(12, 34);
            this.cmbZamanAraligi.Name = "cmbZamanAraligi";
            this.cmbZamanAraligi.Size = new System.Drawing.Size(308, 23);
            this.cmbZamanAraligi.TabIndex = 1;
            this.cmbZamanAraligi.SelectedIndexChanged += new System.EventHandler(this.cmbZamanAraligi_SelectedIndexChanged);
            //
            // lblFiltreBasligi
            //
            this.lblFiltreBasligi.AutoSize = true;
            this.lblFiltreBasligi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFiltreBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblFiltreBasligi.Location = new System.Drawing.Point(10, 8);
            this.lblFiltreBasligi.Name = "lblFiltreBasligi";
            this.lblFiltreBasligi.Size = new System.Drawing.Size(105, 19);
            this.lblFiltreBasligi.TabIndex = 0;
            this.lblFiltreBasligi.Text = "Zaman Filtresi";
            //
            // pnlIstatistikKarti
            //
            this.pnlIstatistikKarti.BackColor = System.Drawing.Color.White;
            this.pnlIstatistikKarti.Controls.Add(this.cubukGrafik);
            this.pnlIstatistikKarti.Controls.Add(this.lblEnSikBasligi);
            this.pnlIstatistikKarti.Controls.Add(this.lblKarakterAciklama);
            this.pnlIstatistikKarti.Controls.Add(this.lblKarakterSayisi);
            this.pnlIstatistikKarti.Controls.Add(this.lblFarkliTusAciklama);
            this.pnlIstatistikKarti.Controls.Add(this.lblFarkliTus);
            this.pnlIstatistikKarti.Controls.Add(this.lblToplamBasimAciklama);
            this.pnlIstatistikKarti.Controls.Add(this.lblToplamBasim);
            this.pnlIstatistikKarti.Controls.Add(this.lblIstatistikBasligi);
            this.pnlIstatistikKarti.Location = new System.Drawing.Point(6, 152);
            this.pnlIstatistikKarti.Name = "pnlIstatistikKarti";
            this.pnlIstatistikKarti.Size = new System.Drawing.Size(332, 214);
            this.pnlIstatistikKarti.TabIndex = 1;
            //
            // cubukGrafik
            //
            this.cubukGrafik.BackColor = System.Drawing.Color.White;
            this.cubukGrafik.Location = new System.Drawing.Point(12, 108);
            this.cubukGrafik.Name = "cubukGrafik";
            this.cubukGrafik.Size = new System.Drawing.Size(308, 98);
            this.cubukGrafik.TabIndex = 8;
            this.cubukGrafik.TabStop = false;
            //
            // lblEnSikBasligi
            //
            this.lblEnSikBasligi.AutoSize = true;
            this.lblEnSikBasligi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnSikBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(110)))), ((int)(((byte)(122)))));
            this.lblEnSikBasligi.Location = new System.Drawing.Point(12, 88);
            this.lblEnSikBasligi.Name = "lblEnSikBasligi";
            this.lblEnSikBasligi.Size = new System.Drawing.Size(145, 15);
            this.lblEnSikBasligi.TabIndex = 7;
            this.lblEnSikBasligi.Text = "En sık kullanılan 5 tuş";
            //
            // lblKarakterAciklama
            //
            this.lblKarakterAciklama.AutoSize = true;
            this.lblKarakterAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblKarakterAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblKarakterAciklama.Location = new System.Drawing.Point(226, 64);
            this.lblKarakterAciklama.Name = "lblKarakterAciklama";
            this.lblKarakterAciklama.Size = new System.Drawing.Size(48, 13);
            this.lblKarakterAciklama.TabIndex = 6;
            this.lblKarakterAciklama.Text = "karakter";
            //
            // lblKarakterSayisi
            //
            this.lblKarakterSayisi.AutoSize = true;
            this.lblKarakterSayisi.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKarakterSayisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(31)))), ((int)(((byte)(162)))));
            this.lblKarakterSayisi.Location = new System.Drawing.Point(222, 30);
            this.lblKarakterSayisi.Name = "lblKarakterSayisi";
            this.lblKarakterSayisi.Size = new System.Drawing.Size(28, 32);
            this.lblKarakterSayisi.TabIndex = 5;
            this.lblKarakterSayisi.Text = "0";
            //
            // lblFarkliTusAciklama
            //
            this.lblFarkliTusAciklama.AutoSize = true;
            this.lblFarkliTusAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFarkliTusAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblFarkliTusAciklama.Location = new System.Drawing.Point(120, 64);
            this.lblFarkliTusAciklama.Name = "lblFarkliTusAciklama";
            this.lblFarkliTusAciklama.Size = new System.Drawing.Size(52, 13);
            this.lblFarkliTusAciklama.TabIndex = 4;
            this.lblFarkliTusAciklama.Text = "farklı tuş";
            //
            // lblFarkliTus
            //
            this.lblFarkliTus.AutoSize = true;
            this.lblFarkliTus.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblFarkliTus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblFarkliTus.Location = new System.Drawing.Point(116, 30);
            this.lblFarkliTus.Name = "lblFarkliTus";
            this.lblFarkliTus.Size = new System.Drawing.Size(28, 32);
            this.lblFarkliTus.TabIndex = 3;
            this.lblFarkliTus.Text = "0";
            //
            // lblToplamBasimAciklama
            //
            this.lblToplamBasimAciklama.AutoSize = true;
            this.lblToplamBasimAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblToplamBasimAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblToplamBasimAciklama.Location = new System.Drawing.Point(14, 64);
            this.lblToplamBasimAciklama.Name = "lblToplamBasimAciklama";
            this.lblToplamBasimAciklama.Size = new System.Drawing.Size(54, 13);
            this.lblToplamBasimAciklama.TabIndex = 2;
            this.lblToplamBasimAciklama.Text = "tuş basışı";
            //
            // lblToplamBasim
            //
            this.lblToplamBasim.AutoSize = true;
            this.lblToplamBasim.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblToplamBasim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblToplamBasim.Location = new System.Drawing.Point(10, 30);
            this.lblToplamBasim.Name = "lblToplamBasim";
            this.lblToplamBasim.Size = new System.Drawing.Size(28, 32);
            this.lblToplamBasim.TabIndex = 1;
            this.lblToplamBasim.Text = "0";
            //
            // lblIstatistikBasligi
            //
            this.lblIstatistikBasligi.AutoSize = true;
            this.lblIstatistikBasligi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIstatistikBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblIstatistikBasligi.Location = new System.Drawing.Point(10, 8);
            this.lblIstatistikBasligi.Name = "lblIstatistikBasligi";
            this.lblIstatistikBasligi.Size = new System.Drawing.Size(67, 19);
            this.lblIstatistikBasligi.TabIndex = 0;
            this.lblIstatistikBasligi.Text = "İstatistik";
            //
            // pnlDenemeKarti
            //
            this.pnlDenemeKarti.BackColor = System.Drawing.Color.White;
            this.pnlDenemeKarti.Controls.Add(this.txtDeneme);
            this.pnlDenemeKarti.Controls.Add(this.lblDenemeIpucu);
            this.pnlDenemeKarti.Controls.Add(this.lblDenemeBasligi);
            this.pnlDenemeKarti.Location = new System.Drawing.Point(6, 12);
            this.pnlDenemeKarti.Name = "pnlDenemeKarti";
            this.pnlDenemeKarti.Size = new System.Drawing.Size(332, 132);
            this.pnlDenemeKarti.TabIndex = 0;
            //
            // txtDeneme
            //
            this.txtDeneme.AcceptsReturn = true;
            this.txtDeneme.AcceptsTab = true;
            this.txtDeneme.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeneme.Location = new System.Drawing.Point(12, 36);
            this.txtDeneme.Multiline = true;
            this.txtDeneme.Name = "txtDeneme";
            this.txtDeneme.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDeneme.Size = new System.Drawing.Size(308, 84);
            this.txtDeneme.TabIndex = 0;
            //
            // lblDenemeIpucu
            //
            this.lblDenemeIpucu.AutoSize = true;
            this.lblDenemeIpucu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDenemeIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblDenemeIpucu.Location = new System.Drawing.Point(112, 11);
            this.lblDenemeIpucu.Name = "lblDenemeIpucu";
            this.lblDenemeIpucu.Size = new System.Drawing.Size(158, 13);
            this.lblDenemeIpucu.TabIndex = 2;
            this.lblDenemeIpucu.Text = "(kayıt sırasında buraya yazın)";
            //
            // lblDenemeBasligi
            //
            this.lblDenemeBasligi.AutoSize = true;
            this.lblDenemeBasligi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDenemeBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblDenemeBasligi.Location = new System.Drawing.Point(10, 8);
            this.lblDenemeBasligi.Name = "lblDenemeBasligi";
            this.lblDenemeBasligi.Size = new System.Drawing.Size(98, 19);
            this.lblDenemeBasligi.TabIndex = 1;
            this.lblDenemeBasligi.Text = "Deneme Alanı";
            //
            // pnlGunluk
            //
            this.pnlGunluk.Controls.Add(this.pnlGunlukKarti);
            this.pnlGunluk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGunluk.Location = new System.Drawing.Point(0, 76);
            this.pnlGunluk.Name = "pnlGunluk";
            this.pnlGunluk.Padding = new System.Windows.Forms.Padding(12, 12, 6, 12);
            this.pnlGunluk.Size = new System.Drawing.Size(648, 550);
            this.pnlGunluk.TabIndex = 1;
            //
            // pnlGunlukKarti
            //
            this.pnlGunlukKarti.BackColor = System.Drawing.Color.White;
            this.pnlGunlukKarti.Controls.Add(this.rtbGunluk);
            this.pnlGunlukKarti.Controls.Add(this.tsGunluk);
            this.pnlGunlukKarti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGunlukKarti.Location = new System.Drawing.Point(12, 12);
            this.pnlGunlukKarti.Name = "pnlGunlukKarti";
            this.pnlGunlukKarti.Padding = new System.Windows.Forms.Padding(8);
            this.pnlGunlukKarti.Size = new System.Drawing.Size(630, 526);
            this.pnlGunlukKarti.TabIndex = 0;
            //
            // rtbGunluk
            //
            this.rtbGunluk.BackColor = System.Drawing.Color.White;
            this.rtbGunluk.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbGunluk.DetectUrls = false;
            this.rtbGunluk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbGunluk.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbGunluk.Location = new System.Drawing.Point(8, 33);
            this.rtbGunluk.Name = "rtbGunluk";
            this.rtbGunluk.ReadOnly = true;
            this.rtbGunluk.Size = new System.Drawing.Size(614, 485);
            this.rtbGunluk.TabIndex = 1;
            this.rtbGunluk.TabStop = false;
            this.rtbGunluk.Text = "";
            //
            // tsGunluk
            //
            this.tsGunluk.BackColor = System.Drawing.Color.White;
            this.tsGunluk.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsGunluk.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslGunlukBasligi,
            this.toolStripSeparator1,
            this.tslGoster,
            this.tsbBasildi,
            this.tsbBirakildi,
            this.tsbKarakter});
            this.tsGunluk.Location = new System.Drawing.Point(8, 8);
            this.tsGunluk.Name = "tsGunluk";
            this.tsGunluk.Size = new System.Drawing.Size(614, 25);
            this.tsGunluk.TabIndex = 0;
            this.tsGunluk.Text = "toolStrip1";
            //
            // tslGunlukBasligi
            //
            this.tslGunlukBasligi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tslGunlukBasligi.Name = "tslGunlukBasligi";
            this.tslGunlukBasligi.Size = new System.Drawing.Size(97, 22);
            this.tslGunlukBasligi.Text = "Olay Günlüğü";
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // tslGoster
            //
            this.tslGoster.Name = "tslGoster";
            this.tslGoster.Size = new System.Drawing.Size(45, 22);
            this.tslGoster.Text = "Göster:";
            //
            // tsbBasildi
            //
            this.tsbBasildi.Checked = true;
            this.tsbBasildi.CheckOnClick = true;
            this.tsbBasildi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbBasildi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBasildi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.tsbBasildi.Name = "tsbBasildi";
            this.tsbBasildi.Size = new System.Drawing.Size(105, 22);
            this.tsbBasildi.Text = "Basıldı (KeyDown)";
            this.tsbBasildi.CheckedChanged += new System.EventHandler(this.TurSecimi_Degisti);
            //
            // tsbBirakildi
            //
            this.tsbBirakildi.Checked = true;
            this.tsbBirakildi.CheckOnClick = true;
            this.tsbBirakildi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbBirakildi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBirakildi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.tsbBirakildi.Name = "tsbBirakildi";
            this.tsbBirakildi.Size = new System.Drawing.Size(98, 22);
            this.tsbBirakildi.Text = "Bırakıldı (KeyUp)";
            this.tsbBirakildi.CheckedChanged += new System.EventHandler(this.TurSecimi_Degisti);
            //
            // tsbKarakter
            //
            this.tsbKarakter.Checked = true;
            this.tsbKarakter.CheckOnClick = true;
            this.tsbKarakter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbKarakter.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbKarakter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(31)))), ((int)(((byte)(162)))));
            this.tsbKarakter.Name = "tsbKarakter";
            this.tsbKarakter.Size = new System.Drawing.Size(116, 22);
            this.tsbKarakter.Text = "Karakter (KeyPress)";
            this.tsbKarakter.CheckedChanged += new System.EventHandler(this.TurSecimi_Degisti);
            //
            // sureZamanlayicisi
            //
            this.sureZamanlayicisi.Interval = 500;
            this.sureZamanlayicisi.Tick += new System.EventHandler(this.sureZamanlayicisi_Tick);
            //
            // KayitFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(239)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.pnlGunluk);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pnlUst);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(940, 689);
            this.Name = "KayitFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tuş Olayı Kaydedici - YMH219";
            this.Activated += new System.EventHandler(this.KayitFormu_Activated);
            this.Deactivate += new System.EventHandler(this.KayitFormu_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.KayitFormu_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.KayitFormu_FormClosed);
            this.Load += new System.EventHandler(this.KayitFormu_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KayitFormu_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KayitFormu_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.KayitFormu_KeyUp);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlFiltreKarti.ResumeLayout(false);
            this.pnlFiltreKarti.PerformLayout();
            this.pnlIstatistikKarti.ResumeLayout(false);
            this.pnlIstatistikKarti.PerformLayout();
            this.pnlDenemeKarti.ResumeLayout(false);
            this.pnlDenemeKarti.PerformLayout();
            this.pnlGunluk.ResumeLayout(false);
            this.pnlGunlukKarti.ResumeLayout(false);
            this.pnlGunlukKarti.PerformLayout();
            this.tsGunluk.ResumeLayout(false);
            this.tsGunluk.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private YMH219_KeyEventLogger.DurumLambasi durumLambasi;
        private System.Windows.Forms.Label lblKayitDurumu;
        private System.Windows.Forms.Label lblKayitAyrintisi;
        private System.Windows.Forms.Label lblKayitSuresi;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblDurumMesaji;
        private System.Windows.Forms.ToolStripStatusLabel lblOlaySayisi;
        private System.Windows.Forms.ToolStripStatusLabel lblOdakDurumu;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlDenemeKarti;
        private System.Windows.Forms.Label lblDenemeBasligi;
        private System.Windows.Forms.Label lblDenemeIpucu;
        private System.Windows.Forms.TextBox txtDeneme;
        private System.Windows.Forms.Panel pnlIstatistikKarti;
        private System.Windows.Forms.Label lblIstatistikBasligi;
        private System.Windows.Forms.Label lblToplamBasim;
        private System.Windows.Forms.Label lblToplamBasimAciklama;
        private System.Windows.Forms.Label lblFarkliTus;
        private System.Windows.Forms.Label lblFarkliTusAciklama;
        private System.Windows.Forms.Label lblKarakterSayisi;
        private System.Windows.Forms.Label lblKarakterAciklama;
        private System.Windows.Forms.Label lblEnSikBasligi;
        private YMH219_KeyEventLogger.CubukGrafik cubukGrafik;
        private System.Windows.Forms.Panel pnlFiltreKarti;
        private System.Windows.Forms.Label lblFiltreBasligi;
        private System.Windows.Forms.ComboBox cmbZamanAraligi;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnFiltreUygula;
        private System.Windows.Forms.Button btnFiltreKaldir;
        private System.Windows.Forms.Panel pnlGunluk;
        private System.Windows.Forms.Panel pnlGunlukKarti;
        private System.Windows.Forms.ToolStrip tsGunluk;
        private System.Windows.Forms.ToolStripLabel tslGunlukBasligi;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel tslGoster;
        private System.Windows.Forms.ToolStripButton tsbBasildi;
        private System.Windows.Forms.ToolStripButton tsbBirakildi;
        private System.Windows.Forms.ToolStripButton tsbKarakter;
        private System.Windows.Forms.RichTextBox rtbGunluk;
        private System.Windows.Forms.Timer sureZamanlayicisi;
    }
}
