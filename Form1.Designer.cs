namespace FaceRecognitionApp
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblModeIndicator = new System.Windows.Forms.Label();
            this.lblPrivacyNotice = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.grpTraining = new System.Windows.Forms.GroupBox();
            this.lnkDataFolder = new System.Windows.Forms.LinkLabel();
            this.lblModelState = new System.Windows.Forms.Label();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.lstLabelSummary = new System.Windows.Forms.ListBox();
            this.lblSummaryCaption = new System.Windows.Forms.Label();
            this.btnAddSampleFromFile = new System.Windows.Forms.Button();
            this.btnAddSample = new System.Windows.Forms.Button();
            this.txtLabel = new System.Windows.Forms.TextBox();
            this.lblLabelCaption = new System.Windows.Forms.Label();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.lstFaces = new System.Windows.Forms.ListBox();
            this.lblPrediction = new System.Windows.Forms.Label();
            this.grpSource = new System.Windows.Forms.GroupBox();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.btnStopCamera = new System.Windows.Forms.Button();
            this.btnStartCamera = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.panelTop.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.grpTraining.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.grpSource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTop.Controls.Add(this.lblHint);
            this.panelTop.Controls.Add(this.lblModeIndicator);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1184, 40);
            this.panelTop.TabIndex = 0;
            // 
            // lblHint
            // 
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.Location = new System.Drawing.Point(230, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHint.Size = new System.Drawing.Size(954, 40);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Kamera yalnızca \"Kamera Başlat\" butonuna basıldığında açılır. Örnekler yalnızca \"Örnek Ekle\" ile kaydedilir.";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblModeIndicator
            // 
            this.lblModeIndicator.BackColor = System.Drawing.Color.DimGray;
            this.lblModeIndicator.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblModeIndicator.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblModeIndicator.ForeColor = System.Drawing.Color.White;
            this.lblModeIndicator.Location = new System.Drawing.Point(0, 0);
            this.lblModeIndicator.Name = "lblModeIndicator";
            this.lblModeIndicator.Size = new System.Drawing.Size(230, 40);
            this.lblModeIndicator.TabIndex = 0;
            this.lblModeIndicator.Text = "○ HAZIR";
            this.lblModeIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPrivacyNotice
            // 
            this.lblPrivacyNotice.BackColor = System.Drawing.Color.LightYellow;
            this.lblPrivacyNotice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPrivacyNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPrivacyNotice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPrivacyNotice.Location = new System.Drawing.Point(0, 40);
            this.lblPrivacyNotice.Name = "lblPrivacyNotice";
            this.lblPrivacyNotice.Size = new System.Drawing.Size(1184, 28);
            this.lblPrivacyNotice.TabIndex = 1;
            this.lblPrivacyNotice.Text = "Bu uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle çalışır. Görüntüler ağa gönderilmez.";
            this.lblPrivacyNotice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 699);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip.TabIndex = 4;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(1169, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Hazır.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.Controls.Add(this.grpTraining);
            this.panelRight.Controls.Add(this.grpResult);
            this.panelRight.Controls.Add(this.grpSource);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(840, 68);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(344, 631);
            this.panelRight.TabIndex = 3;
            // 
            // grpTraining
            // 
            this.grpTraining.Controls.Add(this.lnkDataFolder);
            this.grpTraining.Controls.Add(this.lblModelState);
            this.grpTraining.Controls.Add(this.btnClearAll);
            this.grpTraining.Controls.Add(this.btnTrain);
            this.grpTraining.Controls.Add(this.lstLabelSummary);
            this.grpTraining.Controls.Add(this.lblSummaryCaption);
            this.grpTraining.Controls.Add(this.btnAddSampleFromFile);
            this.grpTraining.Controls.Add(this.btnAddSample);
            this.grpTraining.Controls.Add(this.txtLabel);
            this.grpTraining.Controls.Add(this.lblLabelCaption);
            this.grpTraining.Location = new System.Drawing.Point(8, 258);
            this.grpTraining.Name = "grpTraining";
            this.grpTraining.Size = new System.Drawing.Size(322, 318);
            this.grpTraining.TabIndex = 2;
            this.grpTraining.TabStop = false;
            this.grpTraining.Text = "Eğitim / Veri Ekleme";
            // 
            // lnkDataFolder
            // 
            this.lnkDataFolder.AutoEllipsis = true;
            this.lnkDataFolder.Location = new System.Drawing.Point(12, 268);
            this.lnkDataFolder.Name = "lnkDataFolder";
            this.lnkDataFolder.Size = new System.Drawing.Size(298, 42);
            this.lnkDataFolder.TabIndex = 9;
            this.lnkDataFolder.TabStop = true;
            this.lnkDataFolder.Text = "Veri klasörü:";
            this.lnkDataFolder.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkDataFolder_LinkClicked);
            // 
            // lblModelState
            // 
            this.lblModelState.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblModelState.ForeColor = System.Drawing.Color.DarkRed;
            this.lblModelState.Location = new System.Drawing.Point(12, 246);
            this.lblModelState.Name = "lblModelState";
            this.lblModelState.Size = new System.Drawing.Size(298, 20);
            this.lblModelState.TabIndex = 8;
            this.lblModelState.Text = "Model durumu: Eğitilmedi";
            // 
            // btnClearAll
            // 
            this.btnClearAll.Location = new System.Drawing.Point(165, 210);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(145, 30);
            this.btnClearAll.TabIndex = 7;
            this.btnClearAll.TabStop = false;
            this.btnClearAll.Text = "Tüm Örnekleri Sil";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);
            // 
            // btnTrain
            // 
            this.btnTrain.Location = new System.Drawing.Point(12, 210);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(145, 30);
            this.btnTrain.TabIndex = 6;
            this.btnTrain.TabStop = false;
            this.btnTrain.Text = "Modeli Eğit";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.BtnTrain_Click);
            // 
            // lstLabelSummary
            // 
            this.lstLabelSummary.FormattingEnabled = true;
            this.lstLabelSummary.IntegralHeight = false;
            this.lstLabelSummary.ItemHeight = 15;
            this.lstLabelSummary.Location = new System.Drawing.Point(12, 124);
            this.lstLabelSummary.Name = "lstLabelSummary";
            this.lstLabelSummary.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstLabelSummary.Size = new System.Drawing.Size(298, 79);
            this.lstLabelSummary.TabIndex = 5;
            // 
            // lblSummaryCaption
            // 
            this.lblSummaryCaption.AutoSize = true;
            this.lblSummaryCaption.Location = new System.Drawing.Point(12, 106);
            this.lblSummaryCaption.Name = "lblSummaryCaption";
            this.lblSummaryCaption.Size = new System.Drawing.Size(150, 15);
            this.lblSummaryCaption.TabIndex = 4;
            this.lblSummaryCaption.Text = "Etiketler ve örnek sayıları:";
            // 
            // btnAddSampleFromFile
            // 
            this.btnAddSampleFromFile.Location = new System.Drawing.Point(165, 70);
            this.btnAddSampleFromFile.Name = "btnAddSampleFromFile";
            this.btnAddSampleFromFile.Size = new System.Drawing.Size(145, 30);
            this.btnAddSampleFromFile.TabIndex = 3;
            this.btnAddSampleFromFile.TabStop = false;
            this.btnAddSampleFromFile.Text = "Dosyadan Örnek Ekle";
            this.btnAddSampleFromFile.UseVisualStyleBackColor = true;
            this.btnAddSampleFromFile.Click += new System.EventHandler(this.BtnAddSampleFromFile_Click);
            // 
            // btnAddSample
            // 
            this.btnAddSample.Location = new System.Drawing.Point(12, 70);
            this.btnAddSample.Name = "btnAddSample";
            this.btnAddSample.Size = new System.Drawing.Size(145, 30);
            this.btnAddSample.TabIndex = 2;
            this.btnAddSample.TabStop = false;
            this.btnAddSample.Text = "Örnek Ekle";
            this.btnAddSample.UseVisualStyleBackColor = true;
            this.btnAddSample.Click += new System.EventHandler(this.BtnAddSample_Click);
            // 
            // txtLabel
            // 
            this.txtLabel.Location = new System.Drawing.Point(12, 40);
            this.txtLabel.MaxLength = 30;
            this.txtLabel.Name = "txtLabel";
            this.txtLabel.PlaceholderText = "Örn: Ali";
            this.txtLabel.Size = new System.Drawing.Size(298, 23);
            this.txtLabel.TabIndex = 1;
            // 
            // lblLabelCaption
            // 
            this.lblLabelCaption.AutoSize = true;
            this.lblLabelCaption.Location = new System.Drawing.Point(12, 22);
            this.lblLabelCaption.Name = "lblLabelCaption";
            this.lblLabelCaption.Size = new System.Drawing.Size(232, 15);
            this.lblLabelCaption.TabIndex = 0;
            this.lblLabelCaption.Text = "Etiket (ad - harf, rakam, boşluk, tire):";
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.lstFaces);
            this.grpResult.Controls.Add(this.lblPrediction);
            this.grpResult.Location = new System.Drawing.Point(8, 104);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(322, 150);
            this.grpResult.TabIndex = 1;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Tanıma Sonucu";
            // 
            // lstFaces
            // 
            this.lstFaces.FormattingEnabled = true;
            this.lstFaces.IntegralHeight = false;
            this.lstFaces.ItemHeight = 15;
            this.lstFaces.Location = new System.Drawing.Point(12, 58);
            this.lstFaces.Name = "lstFaces";
            this.lstFaces.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstFaces.Size = new System.Drawing.Size(298, 84);
            this.lstFaces.TabIndex = 1;
            // 
            // lblPrediction
            // 
            this.lblPrediction.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPrediction.Location = new System.Drawing.Point(12, 20);
            this.lblPrediction.Name = "lblPrediction";
            this.lblPrediction.Size = new System.Drawing.Size(298, 36);
            this.lblPrediction.TabIndex = 0;
            this.lblPrediction.Text = "Tahmin: - | Güven: -";
            this.lblPrediction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpSource
            // 
            this.grpSource.Controls.Add(this.btnSelectImage);
            this.grpSource.Controls.Add(this.btnStopCamera);
            this.grpSource.Controls.Add(this.btnStartCamera);
            this.grpSource.Location = new System.Drawing.Point(8, 4);
            this.grpSource.Name = "grpSource";
            this.grpSource.Size = new System.Drawing.Size(322, 96);
            this.grpSource.TabIndex = 0;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "Görüntü Kaynağı";
            // 
            // btnSelectImage
            // 
            this.btnSelectImage.Location = new System.Drawing.Point(12, 58);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(298, 30);
            this.btnSelectImage.TabIndex = 2;
            this.btnSelectImage.TabStop = false;
            this.btnSelectImage.Text = "Görüntü Seç";
            this.btnSelectImage.UseVisualStyleBackColor = true;
            this.btnSelectImage.Click += new System.EventHandler(this.BtnSelectImage_Click);
            // 
            // btnStopCamera
            // 
            this.btnStopCamera.Location = new System.Drawing.Point(165, 22);
            this.btnStopCamera.Name = "btnStopCamera";
            this.btnStopCamera.Size = new System.Drawing.Size(145, 30);
            this.btnStopCamera.TabIndex = 1;
            this.btnStopCamera.TabStop = false;
            this.btnStopCamera.Text = "Kamera Durdur";
            this.btnStopCamera.UseVisualStyleBackColor = true;
            this.btnStopCamera.Click += new System.EventHandler(this.BtnStopCamera_Click);
            // 
            // btnStartCamera
            // 
            this.btnStartCamera.Location = new System.Drawing.Point(12, 22);
            this.btnStartCamera.Name = "btnStartCamera";
            this.btnStartCamera.Size = new System.Drawing.Size(145, 30);
            this.btnStartCamera.TabIndex = 0;
            this.btnStartCamera.TabStop = false;
            this.btnStartCamera.Text = "Kamera Başlat";
            this.btnStartCamera.UseVisualStyleBackColor = true;
            this.btnStartCamera.Click += new System.EventHandler(this.BtnStartCamera_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.Location = new System.Drawing.Point(0, 68);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(840, 631);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 2;
            this.pictureBox.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 721);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.lblPrivacyNotice);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OpenCV ile Yüz Algılama ve Tanıma - Eğitsel Uygulama";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.grpTraining.ResumeLayout(false);
            this.grpTraining.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpSource.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblModeIndicator;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblPrivacyNotice;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.Button btnStartCamera;
        private System.Windows.Forms.Button btnStopCamera;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Label lblPrediction;
        private System.Windows.Forms.ListBox lstFaces;
        private System.Windows.Forms.GroupBox grpTraining;
        private System.Windows.Forms.Label lblLabelCaption;
        private System.Windows.Forms.TextBox txtLabel;
        private System.Windows.Forms.Button btnAddSample;
        private System.Windows.Forms.Button btnAddSampleFromFile;
        private System.Windows.Forms.Label lblSummaryCaption;
        private System.Windows.Forms.ListBox lstLabelSummary;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Label lblModelState;
        private System.Windows.Forms.LinkLabel lnkDataFolder;
        private System.Windows.Forms.PictureBox pictureBox;
    }
}
