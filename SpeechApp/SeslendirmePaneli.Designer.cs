namespace SpeechApp
{
    partial class SeslendirmePaneli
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
            lblBaslikTts = new Label();
            tlpAyarlarTts = new TableLayoutPanel();
            lblSes = new Label();
            cmbSes = new ComboBox();
            lblHizEtiket = new Label();
            tbHiz = new TrackBar();
            lblHiz = new Label();
            lblSeviyeEtiket = new Label();
            tbSeviye = new TrackBar();
            lblSeviye = new Label();
            lblUyari = new Label();
            rtbOkunacak = new RichTextBox();
            pnlButonlarTts = new FlowLayoutPanel();
            btnOku = new Button();
            btnDuraklat = new Button();
            btnOkumayiDurdur = new Button();
            btnMetniTemizle = new Button();
            tlpAyarlarTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbHiz).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbSeviye).BeginInit();
            pnlButonlarTts.SuspendLayout();
            SuspendLayout();
            //
            // lblBaslikTts
            //
            lblBaslikTts.Dock = DockStyle.Top;
            lblBaslikTts.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaslikTts.ForeColor = Color.FromArgb(31, 78, 121);
            lblBaslikTts.Name = "lblBaslikTts";
            lblBaslikTts.Size = new Size(580, 36);
            lblBaslikTts.TabIndex = 0;
            lblBaslikTts.Text = "Metni Seslendir (Text-to-Speech)";
            lblBaslikTts.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tlpAyarlarTts
            //
            tlpAyarlarTts.ColumnCount = 3;
            tlpAyarlarTts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            tlpAyarlarTts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAyarlarTts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tlpAyarlarTts.Controls.Add(lblSes, 0, 0);
            tlpAyarlarTts.Controls.Add(cmbSes, 1, 0);
            tlpAyarlarTts.Controls.Add(lblHizEtiket, 0, 1);
            tlpAyarlarTts.Controls.Add(tbHiz, 1, 1);
            tlpAyarlarTts.Controls.Add(lblHiz, 2, 1);
            tlpAyarlarTts.Controls.Add(lblSeviyeEtiket, 0, 2);
            tlpAyarlarTts.Controls.Add(tbSeviye, 1, 2);
            tlpAyarlarTts.Controls.Add(lblSeviye, 2, 2);
            tlpAyarlarTts.Dock = DockStyle.Top;
            tlpAyarlarTts.Name = "tlpAyarlarTts";
            tlpAyarlarTts.RowCount = 3;
            tlpAyarlarTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpAyarlarTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpAyarlarTts.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpAyarlarTts.Size = new Size(580, 114);
            tlpAyarlarTts.TabIndex = 1;
            //
            // lblSes
            //
            lblSes.Dock = DockStyle.Fill;
            lblSes.Name = "lblSes";
            lblSes.TabIndex = 0;
            lblSes.Text = "Ses:";
            lblSes.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbSes
            //
            cmbSes.Dock = DockStyle.Fill;
            cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSes.Margin = new Padding(3, 6, 3, 3);
            cmbSes.Name = "cmbSes";
            cmbSes.TabIndex = 1;
            cmbSes.SelectedIndexChanged += cmbSes_SelectedIndexChanged;
            tlpAyarlarTts.SetColumnSpan(cmbSes, 2);
            //
            // lblHizEtiket
            //
            lblHizEtiket.Dock = DockStyle.Fill;
            lblHizEtiket.Name = "lblHizEtiket";
            lblHizEtiket.TabIndex = 2;
            lblHizEtiket.Text = "Konuşma hızı:";
            lblHizEtiket.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tbHiz
            //
            tbHiz.Dock = DockStyle.Fill;
            tbHiz.Maximum = 10;
            tbHiz.Minimum = -10;
            tbHiz.Name = "tbHiz";
            tbHiz.TabIndex = 3;
            tbHiz.TickStyle = TickStyle.None;
            tbHiz.ValueChanged += tbHiz_ValueChanged;
            //
            // lblHiz
            //
            lblHiz.Dock = DockStyle.Fill;
            lblHiz.Name = "lblHiz";
            lblHiz.TabIndex = 4;
            lblHiz.Text = "0";
            lblHiz.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSeviyeEtiket
            //
            lblSeviyeEtiket.Dock = DockStyle.Fill;
            lblSeviyeEtiket.Name = "lblSeviyeEtiket";
            lblSeviyeEtiket.TabIndex = 5;
            lblSeviyeEtiket.Text = "Ses seviyesi:";
            lblSeviyeEtiket.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tbSeviye
            //
            tbSeviye.Dock = DockStyle.Fill;
            tbSeviye.Maximum = 100;
            tbSeviye.Name = "tbSeviye";
            tbSeviye.TabIndex = 6;
            tbSeviye.TickStyle = TickStyle.None;
            tbSeviye.Value = 100;
            tbSeviye.ValueChanged += tbSeviye_ValueChanged;
            //
            // lblSeviye
            //
            lblSeviye.Dock = DockStyle.Fill;
            lblSeviye.Name = "lblSeviye";
            lblSeviye.TabIndex = 7;
            lblSeviye.Text = "%100";
            lblSeviye.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUyari
            //
            lblUyari.Dock = DockStyle.Top;
            lblUyari.ForeColor = Color.FromArgb(178, 106, 0);
            lblUyari.Name = "lblUyari";
            lblUyari.Padding = new Padding(2, 4, 2, 0);
            lblUyari.Size = new Size(580, 52);
            lblUyari.TabIndex = 2;
            lblUyari.Visible = false;
            //
            // rtbOkunacak
            //
            rtbOkunacak.BackColor = Color.White;   // salt okunurken gri olmasın (vurgu temizliği beyaza döner)
            rtbOkunacak.Dock = DockStyle.Fill;
            rtbOkunacak.Font = new Font("Segoe UI", 12F);
            rtbOkunacak.HideSelection = false;
            rtbOkunacak.Name = "rtbOkunacak";
            rtbOkunacak.TabIndex = 3;
            rtbOkunacak.Text = "Hello! This is a text to speech demonstration. Type any text here and press the Start button, and the computer will read it aloud.";
            rtbOkunacak.TextChanged += rtbOkunacak_TextChanged;
            //
            // pnlButonlarTts
            //
            pnlButonlarTts.Controls.Add(btnOku);
            pnlButonlarTts.Controls.Add(btnDuraklat);
            pnlButonlarTts.Controls.Add(btnOkumayiDurdur);
            pnlButonlarTts.Controls.Add(btnMetniTemizle);
            pnlButonlarTts.Dock = DockStyle.Bottom;
            pnlButonlarTts.Name = "pnlButonlarTts";
            pnlButonlarTts.Padding = new Padding(0, 8, 0, 0);
            pnlButonlarTts.Size = new Size(580, 52);
            pnlButonlarTts.TabIndex = 4;
            //
            // btnOku
            //
            btnOku.Name = "btnOku";
            btnOku.Size = new Size(130, 38);
            btnOku.TabIndex = 0;
            btnOku.Text = "▶  Başlat";
            btnOku.UseVisualStyleBackColor = true;
            btnOku.Click += btnOku_Click;
            //
            // btnDuraklat
            //
            btnDuraklat.Enabled = false;
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(130, 38);
            btnDuraklat.TabIndex = 1;
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            btnDuraklat.Click += btnDuraklat_Click;
            //
            // btnOkumayiDurdur
            //
            btnOkumayiDurdur.Enabled = false;
            btnOkumayiDurdur.Name = "btnOkumayiDurdur";
            btnOkumayiDurdur.Size = new Size(130, 38);
            btnOkumayiDurdur.TabIndex = 2;
            btnOkumayiDurdur.Text = "■  Durdur";
            btnOkumayiDurdur.UseVisualStyleBackColor = true;
            btnOkumayiDurdur.Click += btnOkumayiDurdur_Click;
            //
            // btnMetniTemizle
            //
            btnMetniTemizle.Name = "btnMetniTemizle";
            btnMetniTemizle.Size = new Size(130, 38);
            btnMetniTemizle.TabIndex = 3;
            btnMetniTemizle.Text = "Temizle";
            btnMetniTemizle.UseVisualStyleBackColor = true;
            btnMetniTemizle.Click += btnMetniTemizle_Click;
            //
            // SeslendirmePaneli
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(rtbOkunacak);
            Controls.Add(pnlButonlarTts);
            Controls.Add(lblUyari);
            Controls.Add(tlpAyarlarTts);
            Controls.Add(lblBaslikTts);
            Name = "SeslendirmePaneli";
            Size = new Size(580, 620);
            tlpAyarlarTts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tbHiz).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbSeviye).EndInit();
            pnlButonlarTts.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslikTts;
        private TableLayoutPanel tlpAyarlarTts;
        private Label lblSes;
        private ComboBox cmbSes;
        private Label lblHizEtiket;
        private TrackBar tbHiz;
        private Label lblHiz;
        private Label lblSeviyeEtiket;
        private TrackBar tbSeviye;
        private Label lblSeviye;
        private Label lblUyari;
        private RichTextBox rtbOkunacak;
        private FlowLayoutPanel pnlButonlarTts;
        private Button btnOku;
        private Button btnDuraklat;
        private Button btnOkumayiDurdur;
        private Button btnMetniTemizle;
    }
}
