#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Parking;

partial class ParkingForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblAvailableCount = null!;
    private Label lblOccupiedCount = null!;
    private Label lblHourlyRate = null!;
    private Label lblVehicleParking = null!;
    private Label lblDuration = null!;
    private Label lblCurrentFee = null!;
    private Label lblStatus = null!;
    private Button btnClose = null!;
    private Button btnPark01 = null!;
    private Button btnPark02 = null!;
    private Button btnPark03 = null!;
    private Button btnPark04 = null!;
    private Button btnPark05 = null!;
    private Button btnPark06 = null!;
    private Button btnPark07 = null!;
    private Button btnPark08 = null!;
    private Button btnPark09 = null!;
    private Button btnPark10 = null!;
    private Button btnPark11 = null!;
    private Button btnPark12 = null!;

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
        lblAvailableCount = new Label();
        lblOccupiedCount = new Label();
        lblHourlyRate = new Label();
        lblVehicleParking = new Label();
        lblDuration = new Label();
        lblCurrentFee = new Label();
        lblStatus = new Label();
        btnClose = new Button();
        btnPark01 = new Button();
        btnPark02 = new Button();
        btnPark03 = new Button();
        btnPark04 = new Button();
        btnPark05 = new Button();
        btnPark06 = new Button();
        btnPark07 = new Button();
        btnPark08 = new Button();
        btnPark09 = new Button();
        btnPark10 = new Button();
        btnPark11 = new Button();
        btnPark12 = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Otopark";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Park yeri seçimi ve aracınızın otopark bilgileri.";
        lblSubtitle.TabIndex = 1;

        // lblAvailableCount
        lblAvailableCount.Location = new Point(48, 152);
        lblAvailableCount.Name = "lblAvailableCount";
        lblAvailableCount.Size = new Size(540, 34);
        lblAvailableCount.Text = "Boş park yeri";
        lblAvailableCount.TabIndex = 2;

        // lblOccupiedCount
        lblOccupiedCount.Location = new Point(330, 152);
        lblOccupiedCount.Name = "lblOccupiedCount";
        lblOccupiedCount.Size = new Size(260, 32);
        lblOccupiedCount.Text = "Dolu park yeri";
        lblOccupiedCount.TabIndex = 3;

        // lblHourlyRate
        lblHourlyRate.Location = new Point(620, 152);
        lblHourlyRate.Name = "lblHourlyRate";
        lblHourlyRate.Size = new Size(480, 32);
        lblHourlyRate.Text = "Saatlik ücret";
        lblHourlyRate.TabIndex = 4;

        // lblVehicleParking
        lblVehicleParking.Location = new Point(48, 455);
        lblVehicleParking.Name = "lblVehicleParking";
        lblVehicleParking.Size = new Size(540, 34);
        lblVehicleParking.Text = "Aracınızın park yeri ve giriş saati";
        lblVehicleParking.TabIndex = 5;

        // lblDuration
        lblDuration.Location = new Point(48, 494);
        lblDuration.Name = "lblDuration";
        lblDuration.Size = new Size(540, 34);
        lblDuration.Text = "Otopark süresi";
        lblDuration.TabIndex = 6;

        // lblCurrentFee
        lblCurrentFee.Location = new Point(48, 533);
        lblCurrentFee.Name = "lblCurrentFee";
        lblCurrentFee.Size = new Size(540, 34);
        lblCurrentFee.Text = "Güncel otopark ücreti";
        lblCurrentFee.TabIndex = 7;

        // lblStatus
        lblStatus.Location = new Point(48, 594);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1096, 32);
        lblStatus.Text = "Park etmek için boş bir yer seçin.";
        lblStatus.TabIndex = 8;

        // btnClose
        btnClose.Location = new Point(48, 647);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(245, 48);
        btnClose.Text = "Kapat";
        btnClose.TabIndex = 9;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.BackColor = Theme.Button;
        btnClose.ForeColor = Theme.White;
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += CloseButtonClick;

        // btnPark01
        btnPark01.Location = new Point(48, 207);
        btnPark01.Name = "btnPark01";
        btnPark01.Size = new Size(246, 48);
        btnPark01.Text = "Park 01";
        btnPark01.TabIndex = 10;
        btnPark01.FlatStyle = FlatStyle.Flat;
        btnPark01.FlatAppearance.BorderSize = 0;
        btnPark01.BackColor = Theme.Available;
        btnPark01.ForeColor = Theme.Primary;
        btnPark01.UseVisualStyleBackColor = false;
        btnPark01.Tag = "1";
        btnPark01.Click += ParkButtonClick;

        // btnPark02
        btnPark02.Location = new Point(322, 207);
        btnPark02.Name = "btnPark02";
        btnPark02.Size = new Size(246, 48);
        btnPark02.Text = "Park 02";
        btnPark02.TabIndex = 11;
        btnPark02.FlatStyle = FlatStyle.Flat;
        btnPark02.FlatAppearance.BorderSize = 0;
        btnPark02.BackColor = Theme.Available;
        btnPark02.ForeColor = Theme.Primary;
        btnPark02.UseVisualStyleBackColor = false;
        btnPark02.Tag = "2";
        btnPark02.Click += ParkButtonClick;

        // btnPark03
        btnPark03.Location = new Point(596, 207);
        btnPark03.Name = "btnPark03";
        btnPark03.Size = new Size(246, 48);
        btnPark03.Text = "Park 03";
        btnPark03.TabIndex = 12;
        btnPark03.FlatStyle = FlatStyle.Flat;
        btnPark03.FlatAppearance.BorderSize = 0;
        btnPark03.BackColor = Theme.Available;
        btnPark03.ForeColor = Theme.Primary;
        btnPark03.UseVisualStyleBackColor = false;
        btnPark03.Tag = "3";
        btnPark03.Click += ParkButtonClick;

        // btnPark04
        btnPark04.Location = new Point(870, 207);
        btnPark04.Name = "btnPark04";
        btnPark04.Size = new Size(246, 48);
        btnPark04.Text = "Park 04";
        btnPark04.TabIndex = 13;
        btnPark04.FlatStyle = FlatStyle.Flat;
        btnPark04.FlatAppearance.BorderSize = 0;
        btnPark04.BackColor = Theme.Available;
        btnPark04.ForeColor = Theme.Primary;
        btnPark04.UseVisualStyleBackColor = false;
        btnPark04.Tag = "4";
        btnPark04.Click += ParkButtonClick;

        // btnPark05
        btnPark05.Location = new Point(48, 279);
        btnPark05.Name = "btnPark05";
        btnPark05.Size = new Size(246, 48);
        btnPark05.Text = "Park 05";
        btnPark05.TabIndex = 14;
        btnPark05.FlatStyle = FlatStyle.Flat;
        btnPark05.FlatAppearance.BorderSize = 0;
        btnPark05.BackColor = Theme.Available;
        btnPark05.ForeColor = Theme.Primary;
        btnPark05.UseVisualStyleBackColor = false;
        btnPark05.Tag = "5";
        btnPark05.Click += ParkButtonClick;

        // btnPark06
        btnPark06.Location = new Point(322, 279);
        btnPark06.Name = "btnPark06";
        btnPark06.Size = new Size(246, 48);
        btnPark06.Text = "Park 06";
        btnPark06.TabIndex = 15;
        btnPark06.FlatStyle = FlatStyle.Flat;
        btnPark06.FlatAppearance.BorderSize = 0;
        btnPark06.BackColor = Theme.Available;
        btnPark06.ForeColor = Theme.Primary;
        btnPark06.UseVisualStyleBackColor = false;
        btnPark06.Tag = "6";
        btnPark06.Click += ParkButtonClick;

        // btnPark07
        btnPark07.Location = new Point(596, 279);
        btnPark07.Name = "btnPark07";
        btnPark07.Size = new Size(246, 48);
        btnPark07.Text = "Park 07";
        btnPark07.TabIndex = 16;
        btnPark07.FlatStyle = FlatStyle.Flat;
        btnPark07.FlatAppearance.BorderSize = 0;
        btnPark07.BackColor = Theme.Available;
        btnPark07.ForeColor = Theme.Primary;
        btnPark07.UseVisualStyleBackColor = false;
        btnPark07.Tag = "7";
        btnPark07.Click += ParkButtonClick;

        // btnPark08
        btnPark08.Location = new Point(870, 279);
        btnPark08.Name = "btnPark08";
        btnPark08.Size = new Size(246, 48);
        btnPark08.Text = "Park 08";
        btnPark08.TabIndex = 17;
        btnPark08.FlatStyle = FlatStyle.Flat;
        btnPark08.FlatAppearance.BorderSize = 0;
        btnPark08.BackColor = Theme.Available;
        btnPark08.ForeColor = Theme.Primary;
        btnPark08.UseVisualStyleBackColor = false;
        btnPark08.Tag = "8";
        btnPark08.Click += ParkButtonClick;

        // btnPark09
        btnPark09.Location = new Point(48, 351);
        btnPark09.Name = "btnPark09";
        btnPark09.Size = new Size(246, 48);
        btnPark09.Text = "Park 09";
        btnPark09.TabIndex = 18;
        btnPark09.FlatStyle = FlatStyle.Flat;
        btnPark09.FlatAppearance.BorderSize = 0;
        btnPark09.BackColor = Theme.Available;
        btnPark09.ForeColor = Theme.Primary;
        btnPark09.UseVisualStyleBackColor = false;
        btnPark09.Tag = "9";
        btnPark09.Click += ParkButtonClick;

        // btnPark10
        btnPark10.Location = new Point(322, 351);
        btnPark10.Name = "btnPark10";
        btnPark10.Size = new Size(246, 48);
        btnPark10.Text = "Park 10";
        btnPark10.TabIndex = 19;
        btnPark10.FlatStyle = FlatStyle.Flat;
        btnPark10.FlatAppearance.BorderSize = 0;
        btnPark10.BackColor = Theme.Available;
        btnPark10.ForeColor = Theme.Primary;
        btnPark10.UseVisualStyleBackColor = false;
        btnPark10.Tag = "10";
        btnPark10.Click += ParkButtonClick;

        // btnPark11
        btnPark11.Location = new Point(596, 351);
        btnPark11.Name = "btnPark11";
        btnPark11.Size = new Size(246, 48);
        btnPark11.Text = "Park 11";
        btnPark11.TabIndex = 20;
        btnPark11.FlatStyle = FlatStyle.Flat;
        btnPark11.FlatAppearance.BorderSize = 0;
        btnPark11.BackColor = Theme.Available;
        btnPark11.ForeColor = Theme.Primary;
        btnPark11.UseVisualStyleBackColor = false;
        btnPark11.Tag = "11";
        btnPark11.Click += ParkButtonClick;

        // btnPark12
        btnPark12.Location = new Point(870, 351);
        btnPark12.Name = "btnPark12";
        btnPark12.Size = new Size(246, 48);
        btnPark12.Text = "Park 12";
        btnPark12.TabIndex = 21;
        btnPark12.FlatStyle = FlatStyle.Flat;
        btnPark12.FlatAppearance.BorderSize = 0;
        btnPark12.BackColor = Theme.Available;
        btnPark12.ForeColor = Theme.Primary;
        btnPark12.UseVisualStyleBackColor = false;
        btnPark12.Tag = "12";
        btnPark12.Click += ParkButtonClick;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Theme.Background;
        ClientSize = new Size(Theme.MainWidth, Theme.MainHeight);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "ParkingForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Otopark | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblAvailableCount);
        Controls.Add(lblOccupiedCount);
        Controls.Add(lblHourlyRate);
        Controls.Add(lblVehicleParking);
        Controls.Add(lblDuration);
        Controls.Add(lblCurrentFee);
        Controls.Add(lblStatus);
        Controls.Add(btnClose);
        Controls.Add(btnPark01);
        Controls.Add(btnPark02);
        Controls.Add(btnPark03);
        Controls.Add(btnPark04);
        Controls.Add(btnPark05);
        Controls.Add(btnPark06);
        Controls.Add(btnPark07);
        Controls.Add(btnPark08);
        Controls.Add(btnPark09);
        Controls.Add(btnPark10);
        Controls.Add(btnPark11);
        Controls.Add(btnPark12);
        Load += ParkingFormLoad;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
