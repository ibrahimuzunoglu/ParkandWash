#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.CarWash;

partial class WashForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblPackage = null!;
    private ComboBox cmbPackage = null!;
    private CheckBox chkPolish = null!;
    private CheckBox chkRimCleaning = null!;
    private Label lblPrice = null!;
    private Label lblBayOne = null!;
    private Label lblBayTwo = null!;
    private Label lblWaitingCount = null!;
    private Label lblOrderStatus = null!;
    private Label lblStatus = null!;
    private Button btnCreateOrder = null!;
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
        lblPackage = new Label();
        cmbPackage = new ComboBox();
        chkPolish = new CheckBox();
        chkRimCleaning = new CheckBox();
        lblPrice = new Label();
        lblBayOne = new Label();
        lblBayTwo = new Label();
        lblWaitingCount = new Label();
        lblOrderStatus = new Label();
        lblStatus = new Label();
        btnCreateOrder = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Oto yıkama";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Paket seçimi, yıkama alanları ve aracınızın durumu.";
        lblSubtitle.TabIndex = 1;

        // lblPackage
        lblPackage.Location = new Point(48, 156);
        lblPackage.Name = "lblPackage";
        lblPackage.Size = new Size(480, 32);
        lblPackage.Text = "Yıkama paketi";
        lblPackage.TabIndex = 2;

        // cmbPackage
        cmbPackage.Location = new Point(48, 191);
        cmbPackage.Name = "cmbPackage";
        cmbPackage.Size = new Size(320, 38);
        cmbPackage.TabIndex = 3;
        cmbPackage.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPackage.Items.AddRange(new object[] { "Dış yıkama", "İç-dış yıkama", "Detaylı temizlik" });
        cmbPackage.SelectedIndexChanged += SelectionChanged;

        // chkPolish
        chkPolish.Location = new Point(48, 247);
        chkPolish.Name = "chkPolish";
        chkPolish.Size = new Size(280, 34);
        chkPolish.Text = "Cila";
        chkPolish.TabIndex = 4;
        chkPolish.CheckedChanged += SelectionChanged;

        // chkRimCleaning
        chkRimCleaning.Location = new Point(48, 289);
        chkRimCleaning.Name = "chkRimCleaning";
        chkRimCleaning.Size = new Size(280, 34);
        chkRimCleaning.Text = "Jant temizliği";
        chkRimCleaning.TabIndex = 5;
        chkRimCleaning.CheckedChanged += SelectionChanged;

        // lblPrice
        lblPrice.Location = new Point(48, 345);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(540, 34);
        lblPrice.Text = "Toplam ücret";
        lblPrice.TabIndex = 6;

        // lblBayOne
        lblBayOne.Location = new Point(630, 161);
        lblBayOne.Name = "lblBayOne";
        lblBayOne.Size = new Size(480, 32);
        lblBayOne.Text = "Yıkama alanı 1";
        lblBayOne.TabIndex = 7;

        // lblBayTwo
        lblBayTwo.Location = new Point(630, 204);
        lblBayTwo.Name = "lblBayTwo";
        lblBayTwo.Size = new Size(480, 32);
        lblBayTwo.Text = "Yıkama alanı 2";
        lblBayTwo.TabIndex = 8;

        // lblWaitingCount
        lblWaitingCount.Location = new Point(630, 247);
        lblWaitingCount.Name = "lblWaitingCount";
        lblWaitingCount.Size = new Size(480, 32);
        lblWaitingCount.Text = "Bekleyen araç";
        lblWaitingCount.TabIndex = 9;

        // lblOrderStatus
        lblOrderStatus.Location = new Point(630, 290);
        lblOrderStatus.Name = "lblOrderStatus";
        lblOrderStatus.Size = new Size(480, 32);
        lblOrderStatus.Text = "Aracınızın yıkama durumu";
        lblOrderStatus.TabIndex = 10;

        // lblStatus
        lblStatus.Location = new Point(48, 457);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1096, 32);
        lblStatus.Text = "Talep oluşturmak için bir paket seçin.";
        lblStatus.TabIndex = 11;

        // btnCreateOrder
        btnCreateOrder.Location = new Point(48, 521);
        btnCreateOrder.Name = "btnCreateOrder";
        btnCreateOrder.Size = new Size(245, 48);
        btnCreateOrder.Text = "Talep oluştur";
        btnCreateOrder.TabIndex = 12;
        btnCreateOrder.FlatStyle = FlatStyle.Flat;
        btnCreateOrder.FlatAppearance.BorderSize = 0;
        btnCreateOrder.BackColor = Theme.Button;
        btnCreateOrder.ForeColor = Theme.White;
        btnCreateOrder.UseVisualStyleBackColor = false;
        btnCreateOrder.Click += CreateOrderButtonClick;

        // btnRefresh
        btnRefresh.Location = new Point(309, 521);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(245, 48);
        btnRefresh.Text = "Durumu yenile";
        btnRefresh.TabIndex = 13;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.BackColor = Theme.Button;
        btnRefresh.ForeColor = Theme.White;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += RefreshButtonClick;

        // btnClose
        btnClose.Location = new Point(570, 521);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(245, 48);
        btnClose.Text = "Kapat";
        btnClose.TabIndex = 14;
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
        Name = "WashForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Oto yıkama | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblPackage);
        Controls.Add(cmbPackage);
        Controls.Add(chkPolish);
        Controls.Add(chkRimCleaning);
        Controls.Add(lblPrice);
        Controls.Add(lblBayOne);
        Controls.Add(lblBayTwo);
        Controls.Add(lblWaitingCount);
        Controls.Add(lblOrderStatus);
        Controls.Add(lblStatus);
        Controls.Add(btnCreateOrder);
        Controls.Add(btnRefresh);
        Controls.Add(btnClose);
        Load += WashFormLoad;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
