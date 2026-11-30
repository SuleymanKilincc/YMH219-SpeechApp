namespace SpeechApp
{
    partial class SesFormu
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
            lblGosterge = new Label();
            tlpAna = new TableLayoutPanel();
            seslendirmePaneli = new SeslendirmePaneli();
            dinlemePaneli = new DinlemePaneli();
            statusStrip = new StatusStrip();
            lblBilgi = new ToolStripStatusLabel();
            tlpAna.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // lblGosterge
            //
            lblGosterge.BackColor = Color.DimGray;
            lblGosterge.Dock = DockStyle.Top;
            lblGosterge.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblGosterge.ForeColor = Color.White;
            lblGosterge.Name = "lblGosterge";
            lblGosterge.Size = new Size(1240, 56);
            lblGosterge.TabIndex = 0;
            lblGosterge.Text = "■  Hazır — bir işlem seçin";
            lblGosterge.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tlpAna
            //
            tlpAna.ColumnCount = 2;
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpAna.Controls.Add(seslendirmePaneli, 0, 0);
            tlpAna.Controls.Add(dinlemePaneli, 1, 0);
            tlpAna.Dock = DockStyle.Fill;
            tlpAna.Name = "tlpAna";
            tlpAna.Padding = new Padding(10);
            tlpAna.RowCount = 1;
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAna.TabIndex = 1;
            //
            // seslendirmePaneli
            //
            seslendirmePaneli.Dock = DockStyle.Fill;
            seslendirmePaneli.Margin = new Padding(6);
            seslendirmePaneli.Name = "seslendirmePaneli";
            seslendirmePaneli.TabIndex = 0;
            //
            // dinlemePaneli
            //
            dinlemePaneli.Dock = DockStyle.Fill;
            dinlemePaneli.Margin = new Padding(6);
            dinlemePaneli.Name = "dinlemePaneli";
            dinlemePaneli.TabIndex = 1;
            //
            // statusStrip
            //
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblBilgi });
            statusStrip.Name = "statusStrip";
            statusStrip.TabIndex = 2;
            //
            // lblBilgi
            //
            lblBilgi.ForeColor = SystemColors.GrayText;
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(0, 20);
            //
            // SesFormu
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 760);
            Controls.Add(tlpAna);
            Controls.Add(statusStrip);
            Controls.Add(lblGosterge);
            MinimumSize = new Size(1000, 640);
            Name = "SesFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ses Uygulaması — YMH219 (Metin ↔ Konuşma)";
            FormClosing += SesFormu_FormClosing;
            tlpAna.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGosterge;
        private TableLayoutPanel tlpAna;
        private SeslendirmePaneli seslendirmePaneli;
        private DinlemePaneli dinlemePaneli;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblBilgi;
    }
}
