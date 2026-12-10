#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.CarWash;

partial class WashManagementForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblQueue = null!;
    private ListBox lstQueue = null!;
    private Label lblBay = null!;
    private ComboBox cmbBay = null!;
    private Label lblBayOne = null!;
    private Label lblBayTwo = null!;
    private Button btnStartWash = null!;
    private Button btnCompleteWash = null!;
    private Label lblStatus = null!;
    private Button btnRefresh = null!;
    private Button btnClose = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer tarafından yönetilen kod

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblQueue = new Label();
        lstQueue = new ListBox();
        lblBay = new Label();
        cmbBay = new ComboBox();
        lblBayOne = new Label();
        lblBayTwo = new Label();
        btnStartWash = new Button();
        btnCompleteWash = new Button();
        lblStatus = new Label();
        btnRefresh = new Button();
        btnClose = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Yıkama yönetimi";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Çalışan ekranı. Sırayı ve iki yıkama alanını yönetin.";
        lblSubtitle.TabIndex = 1;

        // lblQueue
        lblQueue.Location = new Point(48, 151);
        lblQueue.Name = "lblQueue";
        lblQueue.Size = new Size(480, 32);
        lblQueue.Text = "Bekleyen araçlar";
        lblQueue.TabIndex = 2;

        // lstQueue
        lstQueue.Location = new Point(48, 196);
        lstQueue.Name = "lstQueue";
        lstQueue.Size = new Size(465, 235);
        lstQueue.TabIndex = 3;

        // lblBay
        lblBay.Location = new Point(578, 151);
        lblBay.Name = "lblBay";
        lblBay.Size = new Size(480, 32);
        lblBay.Text = "İşlem yapılacak alan";
        lblBay.TabIndex = 4;

        // cmbBay
        cmbBay.Location = new Point(578, 196);
        cmbBay.Name = "cmbBay";
        cmbBay.Size = new Size(260, 38);
        cmbBay.TabIndex = 5;
        cmbBay.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBay.Items.AddRange(new object[] { "1. alan", "2. alan" });

        // lblBayOne
        lblBayOne.Location = new Point(578, 253);
        lblBayOne.Name = "lblBayOne";
        lblBayOne.Size = new Size(480, 32);
        lblBayOne.Text = "Yıkama alanı 1";
        lblBayOne.TabIndex = 6;

        // lblBayTwo
        lblBayTwo.Location = new Point(578, 295);
        lblBayTwo.Name = "lblBayTwo";
        lblBayTwo.Size = new Size(480, 32);
        lblBayTwo.Text = "Yıkama alanı 2";
        lblBayTwo.TabIndex = 7;

        // btnStartWash
        btnStartWash.Location = new Point(578, 354);
        btnStartWash.Name = "btnStartWash";
        btnStartWash.Size = new Size(245, 48);
        btnStartWash.Text = "Yıkamayı başlat";
        btnStartWash.TabIndex = 8;
        btnStartWash.FlatStyle = FlatStyle.Flat;
        btnStartWash.FlatAppearance.BorderSize = 0;
        btnStartWash.BackColor = Theme.Button;
        btnStartWash.ForeColor = Theme.White;
        btnStartWash.UseVisualStyleBackColor = false;
        btnStartWash.Click += StartButtonClick;

        // btnCompleteWash
        btnCompleteWash.Location = new Point(838, 354);
        btnCompleteWash.Name = "btnCompleteWash";
        btnCompleteWash.Size = new Size(245, 48);
        btnCompleteWash.Text = "Yıkamayı tamamla";
        btnCompleteWash.TabIndex = 9;
        btnCompleteWash.FlatStyle = FlatStyle.Flat;
        btnCompleteWash.FlatAppearance.BorderSize = 0;
        btnCompleteWash.BackColor = Theme.Button;
        btnCompleteWash.ForeColor = Theme.White;
        btnCompleteWash.UseVisualStyleBackColor = false;
        btnCompleteWash.Click += CompleteButtonClick;

        // lblStatus
        lblStatus.Location = new Point(48, 477);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1096, 32);
        lblStatus.Text = "İşlem yapılacak alanı seçin.";
        lblStatus.TabIndex = 10;

        // btnRefresh
        btnRefresh.Location = new Point(48, 544);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(245, 48);
        btnRefresh.Text = "Yenile";
        btnRefresh.TabIndex = 11;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.BackColor = Theme.Button;
        btnRefresh.ForeColor = Theme.White;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += RefreshButtonClick;

        // btnClose
        btnClose.Location = new Point(309, 544);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(245, 48);
        btnClose.Text = "Kapat";
        btnClose.TabIndex = 12;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.BackColor = Theme.Button;
        btnClose.ForeColor = Theme.White;
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += CloseButtonClick;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Theme.Background;
        ClientSize = new Size(Theme.MainWidth, Theme.MainHeight);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "WashManagementForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Yıkama yönetimi | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblQueue);
        Controls.Add(lstQueue);
        Controls.Add(lblBay);
        Controls.Add(cmbBay);
        Controls.Add(lblBayOne);
        Controls.Add(lblBayTwo);
        Controls.Add(btnStartWash);
        Controls.Add(btnCompleteWash);
        Controls.Add(lblStatus);
        Controls.Add(btnRefresh);
        Controls.Add(btnClose);
        Load += WashManagementFormLoad;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
