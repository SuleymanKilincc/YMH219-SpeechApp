namespace SpeechApp
{
    partial class DinlemePaneli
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

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslikStt = new Label();
            tlpDil = new TableLayoutPanel();
            lblDil = new Label();
            cmbDil = new ComboBox();
            lblNot = new Label();
            tlpMikrofon = new TableLayoutPanel();
            lblMikrofon = new Label();
            pbSeviye = new ProgressBar();
            lblAnlik = new Label();
            splitSonuc = new SplitContainer();
            rtbTanima = new RichTextBox();
            lvSonuclar = new ListView();
            colZaman = new ColumnHeader();
            colGuven = new ColumnHeader();
            colMetin = new ColumnHeader();
            pnlButonlarStt = new FlowLayoutPanel();
            btnDinle = new Button();
            btnDinlemeyiDurdur = new Button();
            btnDosyadanCevir = new Button();
            btnSonuclariTemizle = new Button();
            btnTxtKaydet = new Button();
            tlpDil.SuspendLayout();
            tlpMikrofon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitSonuc).BeginInit();
            splitSonuc.Panel1.SuspendLayout();
            splitSonuc.Panel2.SuspendLayout();
            splitSonuc.SuspendLayout();
            pnlButonlarStt.SuspendLayout();
            SuspendLayout();
            //
            // lblBaslikStt
            //
            lblBaslikStt.Dock = DockStyle.Top;
            lblBaslikStt.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaslikStt.ForeColor = Color.FromArgb(31, 78, 121);
            lblBaslikStt.Name = "lblBaslikStt";
            lblBaslikStt.Size = new Size(580, 36);
            lblBaslikStt.TabIndex = 0;
            lblBaslikStt.Text = "Konuşmayı Metne Çevir (Speech-to-Text)";
            lblBaslikStt.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tlpDil
            //
            tlpDil.ColumnCount = 2;
            tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDil.Controls.Add(lblDil, 0, 0);
            tlpDil.Controls.Add(cmbDil, 1, 0);
            tlpDil.Dock = DockStyle.Top;
            tlpDil.Name = "tlpDil";
            tlpDil.RowCount = 1;
            tlpDil.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDil.Size = new Size(580, 38);
            tlpDil.TabIndex = 1;
            //
            // lblDil
            //
            lblDil.Dock = DockStyle.Fill;
            lblDil.Name = "lblDil";
            lblDil.TabIndex = 0;
            lblDil.Text = "Tanıma dili:";
            lblDil.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbDil
            //
            cmbDil.Dock = DockStyle.Fill;
            cmbDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDil.Margin = new Padding(3, 6, 3, 3);
            cmbDil.Name = "cmbDil";
            cmbDil.TabIndex = 1;
            //
            // lblNot
            //
            lblNot.Dock = DockStyle.Top;
            lblNot.ForeColor = Color.FromArgb(178, 106, 0);
            lblNot.Name = "lblNot";
            lblNot.Padding = new Padding(2, 4, 2, 0);
            lblNot.Size = new Size(580, 52);
            lblNot.TabIndex = 2;
            lblNot.Visible = false;
            //
            // tlpMikrofon
            //
            tlpMikrofon.ColumnCount = 2;
            tlpMikrofon.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tlpMikrofon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMikrofon.Controls.Add(lblMikrofon, 0, 0);
            tlpMikrofon.Controls.Add(pbSeviye, 1, 0);
            tlpMikrofon.Dock = DockStyle.Top;
            tlpMikrofon.Name = "tlpMikrofon";
            tlpMikrofon.RowCount = 1;
            tlpMikrofon.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpMikrofon.Size = new Size(580, 34);
            tlpMikrofon.TabIndex = 3;
            //
            // lblMikrofon
            //
            lblMikrofon.Dock = DockStyle.Fill;
            lblMikrofon.Name = "lblMikrofon";
            lblMikrofon.TabIndex = 0;
            lblMikrofon.Text = "Ses seviyesi:";
            lblMikrofon.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pbSeviye
            //
            pbSeviye.Dock = DockStyle.Fill;
            pbSeviye.Margin = new Padding(3, 9, 3, 9);
            pbSeviye.Name = "pbSeviye";
            pbSeviye.Style = ProgressBarStyle.Continuous;
            pbSeviye.TabIndex = 1;
            //
            // lblAnlik
            //
            lblAnlik.Dock = DockStyle.Top;
            lblAnlik.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblAnlik.ForeColor = SystemColors.GrayText;
            lblAnlik.Name = "lblAnlik";
            lblAnlik.Size = new Size(580, 30);
            lblAnlik.TabIndex = 4;
            lblAnlik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // splitSonuc
            //
            splitSonuc.Dock = DockStyle.Fill;
            splitSonuc.Name = "splitSonuc";
            splitSonuc.Orientation = Orientation.Horizontal;
            //
            // splitSonuc.Panel1
            //
            splitSonuc.Panel1.Controls.Add(rtbTanima);
            //
            // splitSonuc.Panel2
            //
            splitSonuc.Panel2.Controls.Add(lvSonuclar);
            splitSonuc.Size = new Size(580, 400);
            splitSonuc.SplitterDistance = 200;
            splitSonuc.TabIndex = 5;
            //
            // rtbTanima
            //
            rtbTanima.BackColor = Color.White;
            rtbTanima.Dock = DockStyle.Fill;
            rtbTanima.Font = new Font("Segoe UI", 12F);
            rtbTanima.Name = "rtbTanima";
            rtbTanima.TabIndex = 0;
            rtbTanima.Text = "";
            //
            // lvSonuclar
            //
            lvSonuclar.Columns.AddRange(new ColumnHeader[] { colZaman, colGuven, colMetin });
            lvSonuclar.Dock = DockStyle.Fill;
            lvSonuclar.FullRowSelect = true;
            lvSonuclar.GridLines = true;
            lvSonuclar.Name = "lvSonuclar";
            lvSonuclar.TabIndex = 0;
            lvSonuclar.UseCompatibleStateImageBehavior = false;
            lvSonuclar.View = View.Details;
            //
            // colZaman
            //
            colZaman.Text = "Zaman";
            colZaman.Width = 80;
            //
            // colGuven
            //
            colGuven.Text = "Güven";
            colGuven.Width = 70;
            //
            // colMetin
            //
            colMetin.Text = "Tanınan metin";
            colMetin.Width = 400;
            //
            // pnlButonlarStt
            //
            pnlButonlarStt.Controls.Add(btnDinle);
            pnlButonlarStt.Controls.Add(btnDinlemeyiDurdur);
            pnlButonlarStt.Controls.Add(btnDosyadanCevir);
            pnlButonlarStt.Controls.Add(btnSonuclariTemizle);
            pnlButonlarStt.Controls.Add(btnTxtKaydet);
            pnlButonlarStt.Dock = DockStyle.Bottom;
            pnlButonlarStt.Name = "pnlButonlarStt";
            pnlButonlarStt.Padding = new Padding(0, 8, 0, 0);
            pnlButonlarStt.Size = new Size(580, 52);
            pnlButonlarStt.TabIndex = 6;
            //
            // btnDinle
            //
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(100, 38);
            btnDinle.TabIndex = 0;
            btnDinle.Text = "●  Dinle";
            btnDinle.UseVisualStyleBackColor = true;
            btnDinle.Click += btnDinle_Click;
            //
            // btnDinlemeyiDurdur
            //
            btnDinlemeyiDurdur.Enabled = false;
            btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            btnDinlemeyiDurdur.Size = new Size(100, 38);
            btnDinlemeyiDurdur.TabIndex = 1;
            btnDinlemeyiDurdur.Text = "■  Durdur";
            btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
            btnDinlemeyiDurdur.Click += btnDinlemeyiDurdur_Click;
            //
            // btnDosyadanCevir
            //
            btnDosyadanCevir.Name = "btnDosyadanCevir";
            btnDosyadanCevir.Size = new Size(140, 38);
            btnDosyadanCevir.TabIndex = 2;
            btnDosyadanCevir.Text = "WAV'dan Çevir";
            btnDosyadanCevir.UseVisualStyleBackColor = true;
            btnDosyadanCevir.Click += btnDosyadanCevir_Click;
            //
            // btnSonuclariTemizle
            //
            btnSonuclariTemizle.Name = "btnSonuclariTemizle";
            btnSonuclariTemizle.Size = new Size(90, 38);
            btnSonuclariTemizle.TabIndex = 3;
            btnSonuclariTemizle.Text = "Temizle";
            btnSonuclariTemizle.UseVisualStyleBackColor = true;
            btnSonuclariTemizle.Click += btnSonuclariTemizle_Click;
            //
            // btnTxtKaydet
            //
            btnTxtKaydet.Name = "btnTxtKaydet";
            btnTxtKaydet.Size = new Size(110, 38);
            btnTxtKaydet.TabIndex = 4;
            btnTxtKaydet.Text = ".txt Kaydet";
            btnTxtKaydet.UseVisualStyleBackColor = true;
            btnTxtKaydet.Click += btnTxtKaydet_Click;
            //
            // DinlemePaneli
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitSonuc);
            Controls.Add(pnlButonlarStt);
            Controls.Add(lblAnlik);
            Controls.Add(tlpMikrofon);
            Controls.Add(lblNot);
            Controls.Add(tlpDil);
            Controls.Add(lblBaslikStt);
            Name = "DinlemePaneli";
            Size = new Size(580, 620);
            tlpDil.ResumeLayout(false);
            tlpMikrofon.ResumeLayout(false);
            splitSonuc.Panel1.ResumeLayout(false);
            splitSonuc.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitSonuc).EndInit();
            splitSonuc.ResumeLayout(false);
            pnlButonlarStt.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslikStt;
        private TableLayoutPanel tlpDil;
        private Label lblDil;
        private ComboBox cmbDil;
        private Label lblNot;
        private TableLayoutPanel tlpMikrofon;
        private Label lblMikrofon;
        private ProgressBar pbSeviye;
        private Label lblAnlik;
        private SplitContainer splitSonuc;
        private RichTextBox rtbTanima;
        private ListView lvSonuclar;
        private ColumnHeader colZaman;
        private ColumnHeader colGuven;
        private ColumnHeader colMetin;
        private FlowLayoutPanel pnlButonlarStt;
        private Button btnDinle;
        private Button btnDinlemeyiDurdur;
        private Button btnDosyadanCevir;
        private Button btnSonuclariTemizle;
        private Button btnTxtKaydet;
    }
}
