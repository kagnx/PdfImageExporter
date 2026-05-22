namespace PdfImageExporter
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtPdfPath = new TextBox();
            numericUpDown1 = new NumericUpDown();
            btnExport = new Button();
            label1 = new Label();
            label2 = new Label();
            progressBar1 = new ProgressBar();
            txtUrl = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            btnSelectPdf = new Button();
            btnOpenBrowser = new Button();
            pnlBrowser = new Panel();
            btnRunAutoFlip = new Button();
            chkCompressPdf = new CheckBox();
            chkSplitPages = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // txtPdfPath
            // 
            txtPdfPath.Location = new Point(16, 748);
            txtPdfPath.Margin = new Padding(7, 6, 7, 6);
            txtPdfPath.Name = "txtPdfPath";
            txtPdfPath.Size = new Size(953, 47);
            txtPdfPath.TabIndex = 0;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numericUpDown1.Location = new Point(983, 748);
            numericUpDown1.Margin = new Padding(7, 6, 7, 6);
            numericUpDown1.Maximum = new decimal(new int[] { 1200, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 300, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(207, 47);
            numericUpDown1.TabIndex = 2;
            numericUpDown1.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // btnExport
            // 
            btnExport.Location = new Point(608, 700);
            btnExport.Margin = new Padding(7, 6, 7, 6);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(335, 45);
            btnExport.TabIndex = 1;
            btnExport.Text = "Resimleri Aktar";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 702);
            label1.Margin = new Padding(7, 0, 7, 0);
            label1.Name = "label1";
            label1.Size = new Size(260, 41);
            label1.TabIndex = 3;
            label1.Text = "Seçilen PDF yolu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(983, 691);
            label2.Margin = new Padding(7, 0, 7, 0);
            label2.Name = "label2";
            label2.Size = new Size(274, 41);
            label2.TabIndex = 3;
            label2.Text = "Çözünürlük (DPI)";
            // 
            // progressBar1
            // 
            progressBar1.Dock = DockStyle.Bottom;
            progressBar1.Location = new Point(0, 808);
            progressBar1.Margin = new Padding(7, 6, 7, 6);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(1270, 34);
            progressBar1.TabIndex = 4;
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(16, 62);
            txtUrl.Margin = new Padding(7, 6, 7, 6);
            txtUrl.Multiline = true;
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(1215, 28);
            txtUrl.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 15);
            label3.Margin = new Padding(7, 0, 7, 0);
            label3.Name = "label3";
            label3.Size = new Size(560, 41);
            label3.TabIndex = 3;
            label3.Text = "PDF intermet sitesi url adresini girin:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(485, -69);
            textBox1.Margin = new Padding(7, 6, 7, 6);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(551, 47);
            textBox1.TabIndex = 0;
            // 
            // btnSelectPdf
            // 
            btnSelectPdf.Location = new Point(415, 702);
            btnSelectPdf.Margin = new Padding(7, 6, 7, 6);
            btnSelectPdf.Name = "btnSelectPdf";
            btnSelectPdf.Size = new Size(156, 41);
            btnSelectPdf.TabIndex = 1;
            btnSelectPdf.Text = "PC";
            btnSelectPdf.UseVisualStyleBackColor = true;
            btnSelectPdf.Click += btnSelectPdf_Click;
            // 
            // btnOpenBrowser
            // 
            btnOpenBrowser.Location = new Point(590, 9);
            btnOpenBrowser.Margin = new Padding(7, 6, 7, 6);
            btnOpenBrowser.Name = "btnOpenBrowser";
            btnOpenBrowser.Size = new Size(95, 41);
            btnOpenBrowser.TabIndex = 1;
            btnOpenBrowser.Text = "web";
            btnOpenBrowser.UseVisualStyleBackColor = true;
            btnOpenBrowser.Click += btnOpenBrowser_Click;
            // 
            // pnlBrowser
            // 
            pnlBrowser.Location = new Point(0, 99);
            pnlBrowser.Name = "pnlBrowser";
            pnlBrowser.Size = new Size(1270, 589);
            pnlBrowser.TabIndex = 5;
            // 
            // btnRunAutoFlip
            // 
            btnRunAutoFlip.Location = new Point(1158, 12);
            btnRunAutoFlip.Margin = new Padding(7, 6, 7, 6);
            btnRunAutoFlip.Name = "btnRunAutoFlip";
            btnRunAutoFlip.Size = new Size(112, 43);
            btnRunAutoFlip.TabIndex = 1;
            btnRunAutoFlip.Text = "RUN";
            btnRunAutoFlip.UseVisualStyleBackColor = true;
            btnRunAutoFlip.Click += btnRunAutoFlip_Click;
            // 
            // chkCompressPdf
            // 
            chkCompressPdf.AutoSize = true;
            chkCompressPdf.Location = new Point(695, 10);
            chkCompressPdf.Name = "chkCompressPdf";
            chkCompressPdf.Size = new Size(201, 45);
            chkCompressPdf.TabIndex = 6;
            chkCompressPdf.Text = "pdf Sıkıştır";
            chkCompressPdf.UseVisualStyleBackColor = true;
            // 
            // chkSplitPages
            // 
            chkSplitPages.AutoSize = true;
            chkSplitPages.Location = new Point(901, 10);
            chkSplitPages.Name = "chkSplitPages";
            chkSplitPages.Size = new Size(247, 45);
            chkSplitPages.TabIndex = 6;
            chkSplitPages.Text = "Sayfa Birleştir";
            chkSplitPages.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(19F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1270, 842);
            Controls.Add(chkSplitPages);
            Controls.Add(chkCompressPdf);
            Controls.Add(btnRunAutoFlip);
            Controls.Add(btnOpenBrowser);
            Controls.Add(btnExport);
            Controls.Add(pnlBrowser);
            Controls.Add(progressBar1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Controls.Add(btnSelectPdf);
            Controls.Add(textBox1);
            Controls.Add(txtUrl);
            Controls.Add(txtPdfPath);
            Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(7, 6, 7, 6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PdfImageExporter";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPdfPath;
        private NumericUpDown numericUpDown1;
        private Button btnExport;
        private Label label1;
        private Label label2;
        private ProgressBar progressBar1;
        private TextBox txtUrl;
        private Label label3;
        private TextBox textBox1;
        private Button btnSelectPdf;
        private Button btnOpenBrowser;
        private Panel pnlBrowser;
        private Button btnRunAutoFlip;
        private CheckBox chkCompressPdf;
        private CheckBox chkSplitPages;
    }
}
