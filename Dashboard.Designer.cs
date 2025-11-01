namespace ParkingSystem_Final
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.chartMotor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cbType = new Guna.UI.WinForms.GunaComboBox();
            this.cbArea = new Guna.UI.WinForms.GunaComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gunaShadowPanel1 = new Guna.UI.WinForms.GunaShadowPanel();
            this.gunaShadowPanel2 = new Guna.UI.WinForms.GunaShadowPanel();
            this.btnShow = new Guna.UI.WinForms.GunaButton();
            this.gunaShadowPanel3 = new Guna.UI.WinForms.GunaShadowPanel();
            this.txttotal = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.gunaShadowPanel4 = new Guna.UI.WinForms.GunaShadowPanel();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.txtavailable = new System.Windows.Forms.Label();
            this.gunaShadowPanel5 = new Guna.UI.WinForms.GunaShadowPanel();
            this.lblOccupied = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Exit = new Guna.UI.WinForms.GunaPictureBox();
            this.btnHome = new Guna.UI.WinForms.GunaButton();
            this.btnAbout = new Guna.UI.WinForms.GunaButton();
            this.btnParkingInfo = new Guna.UI.WinForms.GunaButton();
            this.btnRegister = new Guna.UI.WinForms.GunaButton();
            this.Close = new Guna.UI.WinForms.GunaPictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartMotor)).BeginInit();
            this.gunaShadowPanel1.SuspendLayout();
            this.gunaShadowPanel2.SuspendLayout();
            this.gunaShadowPanel3.SuspendLayout();
            this.gunaShadowPanel4.SuspendLayout();
            this.gunaShadowPanel5.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Exit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // chartMotor
            // 
            chartArea3.Name = "ChartArea1";
            this.chartMotor.ChartAreas.Add(chartArea3);
            legend3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend3.IsTextAutoFit = false;
            legend3.Name = "Legend1";
            this.chartMotor.Legends.Add(legend3);
            this.chartMotor.Location = new System.Drawing.Point(121, 47);
            this.chartMotor.Name = "chartMotor";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series3.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartMotor.Series.Add(series3);
            this.chartMotor.Size = new System.Drawing.Size(386, 241);
            this.chartMotor.TabIndex = 0;
            this.chartMotor.Text = "chart1";
            // 
            // cbType
            // 
            this.cbType.BackColor = System.Drawing.Color.Transparent;
            this.cbType.BaseColor = System.Drawing.Color.White;
            this.cbType.BorderColor = System.Drawing.Color.Silver;
            this.cbType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbType.FocusedColor = System.Drawing.Color.Empty;
            this.cbType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbType.ForeColor = System.Drawing.Color.Black;
            this.cbType.FormattingEnabled = true;
            this.cbType.Location = new System.Drawing.Point(79, 97);
            this.cbType.Name = "cbType";
            this.cbType.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cbType.OnHoverItemForeColor = System.Drawing.Color.White;
            this.cbType.Size = new System.Drawing.Size(311, 31);
            this.cbType.TabIndex = 2;
            this.cbType.SelectedIndexChanged += new System.EventHandler(this.cbVehicleType_SelectedIndexChanged);
            // 
            // cbArea
            // 
            this.cbArea.BackColor = System.Drawing.Color.Transparent;
            this.cbArea.BaseColor = System.Drawing.Color.White;
            this.cbArea.BorderColor = System.Drawing.Color.Silver;
            this.cbArea.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbArea.FocusedColor = System.Drawing.Color.Empty;
            this.cbArea.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbArea.ForeColor = System.Drawing.Color.Black;
            this.cbArea.FormattingEnabled = true;
            this.cbArea.Location = new System.Drawing.Point(79, 177);
            this.cbArea.Name = "cbArea";
            this.cbArea.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cbArea.OnHoverItemForeColor = System.Drawing.Color.White;
            this.cbArea.Size = new System.Drawing.Size(311, 31);
            this.cbArea.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(74, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 28);
            this.label1.TabIndex = 4;
            this.label1.Text = "Vehicle Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(74, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 28);
            this.label2.TabIndex = 5;
            this.label2.Text = "Area";
            // 
            // gunaShadowPanel1
            // 
            this.gunaShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.gunaShadowPanel1.BaseColor = System.Drawing.Color.White;
            this.gunaShadowPanel1.Controls.Add(this.cbArea);
            this.gunaShadowPanel1.Controls.Add(this.label1);
            this.gunaShadowPanel1.Controls.Add(this.label2);
            this.gunaShadowPanel1.Controls.Add(this.cbType);
            this.gunaShadowPanel1.Location = new System.Drawing.Point(187, 240);
            this.gunaShadowPanel1.Name = "gunaShadowPanel1";
            this.gunaShadowPanel1.Radius = 15;
            this.gunaShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.gunaShadowPanel1.ShadowDepth = 150;
            this.gunaShadowPanel1.ShadowShift = 10;
            this.gunaShadowPanel1.Size = new System.Drawing.Size(448, 343);
            this.gunaShadowPanel1.TabIndex = 300;
            this.gunaShadowPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.gunaShadowPanel1_Paint);
            // 
            // gunaShadowPanel2
            // 
            this.gunaShadowPanel2.BackColor = System.Drawing.Color.Transparent;
            this.gunaShadowPanel2.BaseColor = System.Drawing.Color.White;
            this.gunaShadowPanel2.Controls.Add(this.btnShow);
            this.gunaShadowPanel2.Controls.Add(this.chartMotor);
            this.gunaShadowPanel2.Location = new System.Drawing.Point(875, 157);
            this.gunaShadowPanel2.Name = "gunaShadowPanel2";
            this.gunaShadowPanel2.Radius = 15;
            this.gunaShadowPanel2.ShadowColor = System.Drawing.Color.Black;
            this.gunaShadowPanel2.ShadowDepth = 150;
            this.gunaShadowPanel2.ShadowShift = 10;
            this.gunaShadowPanel2.Size = new System.Drawing.Size(782, 340);
            this.gunaShadowPanel2.TabIndex = 301;
            // 
            // btnShow
            // 
            this.btnShow.AnimationHoverSpeed = 0.07F;
            this.btnShow.AnimationSpeed = 0.03F;
            this.btnShow.BackColor = System.Drawing.Color.Transparent;
            this.btnShow.BaseColor = System.Drawing.Color.SteelBlue;
            this.btnShow.BorderColor = System.Drawing.Color.Black;
            this.btnShow.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnShow.FocusedColor = System.Drawing.Color.Empty;
            this.btnShow.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Image = null;
            this.btnShow.ImageSize = new System.Drawing.Size(20, 20);
            this.btnShow.Location = new System.Drawing.Point(587, 245);
            this.btnShow.Name = "btnShow";
            this.btnShow.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnShow.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnShow.OnHoverForeColor = System.Drawing.Color.White;
            this.btnShow.OnHoverImage = null;
            this.btnShow.OnPressedColor = System.Drawing.Color.Black;
            this.btnShow.Radius = 15;
            this.btnShow.Size = new System.Drawing.Size(163, 57);
            this.btnShow.TabIndex = 1;
            this.btnShow.Text = "Show";
            this.btnShow.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // gunaShadowPanel3
            // 
            this.gunaShadowPanel3.BackColor = System.Drawing.Color.Transparent;
            this.gunaShadowPanel3.BaseColor = System.Drawing.Color.White;
            this.gunaShadowPanel3.Controls.Add(this.txttotal);
            this.gunaShadowPanel3.Controls.Add(this.lblTotal);
            this.gunaShadowPanel3.Location = new System.Drawing.Point(875, 559);
            this.gunaShadowPanel3.Name = "gunaShadowPanel3";
            this.gunaShadowPanel3.Radius = 15;
            this.gunaShadowPanel3.ShadowColor = System.Drawing.Color.Black;
            this.gunaShadowPanel3.ShadowDepth = 150;
            this.gunaShadowPanel3.Size = new System.Drawing.Size(176, 187);
            this.gunaShadowPanel3.TabIndex = 303;
            // 
            // txttotal
            // 
            this.txttotal.AutoSize = true;
            this.txttotal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttotal.Location = new System.Drawing.Point(62, 41);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(55, 28);
            this.txttotal.TabIndex = 1;
            this.txttotal.Text = "Total";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(26, 112);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(132, 28);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "TotalNUmber";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gunaShadowPanel4
            // 
            this.gunaShadowPanel4.BackColor = System.Drawing.Color.Transparent;
            this.gunaShadowPanel4.BaseColor = System.Drawing.Color.White;
            this.gunaShadowPanel4.Controls.Add(this.lblAvailable);
            this.gunaShadowPanel4.Controls.Add(this.txtavailable);
            this.gunaShadowPanel4.Location = new System.Drawing.Point(1192, 559);
            this.gunaShadowPanel4.Name = "gunaShadowPanel4";
            this.gunaShadowPanel4.Radius = 15;
            this.gunaShadowPanel4.ShadowColor = System.Drawing.Color.Black;
            this.gunaShadowPanel4.ShadowDepth = 150;
            this.gunaShadowPanel4.Size = new System.Drawing.Size(176, 187);
            this.gunaShadowPanel4.TabIndex = 304;
            // 
            // lblAvailable
            // 
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailable.Location = new System.Drawing.Point(45, 112);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(92, 25);
            this.lblAvailable.TabIndex = 2;
            this.lblAvailable.Text = "Available";
            this.lblAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtavailable
            // 
            this.txtavailable.AutoSize = true;
            this.txtavailable.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtavailable.Location = new System.Drawing.Point(44, 41);
            this.txtavailable.Name = "txtavailable";
            this.txtavailable.Size = new System.Drawing.Size(93, 28);
            this.txtavailable.TabIndex = 2;
            this.txtavailable.Text = "Available";
            // 
            // gunaShadowPanel5
            // 
            this.gunaShadowPanel5.BackColor = System.Drawing.Color.Transparent;
            this.gunaShadowPanel5.BaseColor = System.Drawing.Color.White;
            this.gunaShadowPanel5.Controls.Add(this.lblOccupied);
            this.gunaShadowPanel5.Controls.Add(this.label4);
            this.gunaShadowPanel5.Location = new System.Drawing.Point(1481, 559);
            this.gunaShadowPanel5.Name = "gunaShadowPanel5";
            this.gunaShadowPanel5.Radius = 15;
            this.gunaShadowPanel5.ShadowColor = System.Drawing.Color.Black;
            this.gunaShadowPanel5.ShadowDepth = 150;
            this.gunaShadowPanel5.Size = new System.Drawing.Size(176, 187);
            this.gunaShadowPanel5.TabIndex = 305;
            // 
            // lblOccupied
            // 
            this.lblOccupied.AutoSize = true;
            this.lblOccupied.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOccupied.Location = new System.Drawing.Point(36, 112);
            this.lblOccupied.Name = "lblOccupied";
            this.lblOccupied.Size = new System.Drawing.Size(97, 28);
            this.lblOccupied.TabIndex = 3;
            this.lblOccupied.Text = "Occupied";
            this.lblOccupied.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 28);
            this.label4.TabIndex = 3;
            this.label4.Text = "Occupied";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.Close);
            this.panel1.Controls.Add(this.Exit);
            this.panel1.Controls.Add(this.btnHome);
            this.panel1.Controls.Add(this.btnAbout);
            this.panel1.Controls.Add(this.btnParkingInfo);
            this.panel1.Controls.Add(this.btnRegister);
            this.panel1.Location = new System.Drawing.Point(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1945, 98);
            this.panel1.TabIndex = 397;
            // 
            // Exit
            // 
            this.Exit.BaseColor = System.Drawing.Color.White;
            this.Exit.Image = ((System.Drawing.Image)(resources.GetObject("Exit.Image")));
            this.Exit.Location = new System.Drawing.Point(28, 28);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(40, 40);
            this.Exit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Exit.TabIndex = 6;
            this.Exit.TabStop = false;
            this.Exit.Click += new System.EventHandler(this.Exit_Click_1);
            // 
            // btnHome
            // 
            this.btnHome.AnimationHoverSpeed = 0.07F;
            this.btnHome.AnimationSpeed = 0.03F;
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BaseColor = System.Drawing.Color.Transparent;
            this.btnHome.BorderColor = System.Drawing.Color.Transparent;
            this.btnHome.BorderSize = 2;
            this.btnHome.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnHome.FocusedColor = System.Drawing.Color.Empty;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Image = null;
            this.btnHome.ImageSize = new System.Drawing.Size(20, 20);
            this.btnHome.Location = new System.Drawing.Point(1143, 29);
            this.btnHome.Name = "btnHome";
            this.btnHome.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnHome.OnHoverBorderColor = System.Drawing.Color.Silver;
            this.btnHome.OnHoverForeColor = System.Drawing.Color.White;
            this.btnHome.OnHoverImage = null;
            this.btnHome.OnPressedColor = System.Drawing.Color.Black;
            this.btnHome.Size = new System.Drawing.Size(90, 39);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "Home";
            this.btnHome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.AnimationHoverSpeed = 0.07F;
            this.btnAbout.AnimationSpeed = 0.03F;
            this.btnAbout.BackColor = System.Drawing.Color.Transparent;
            this.btnAbout.BaseColor = System.Drawing.Color.Transparent;
            this.btnAbout.BorderColor = System.Drawing.Color.Transparent;
            this.btnAbout.BorderSize = 2;
            this.btnAbout.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnAbout.FocusedColor = System.Drawing.Color.Empty;
            this.btnAbout.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbout.ForeColor = System.Drawing.Color.White;
            this.btnAbout.Image = null;
            this.btnAbout.ImageSize = new System.Drawing.Size(20, 20);
            this.btnAbout.Location = new System.Drawing.Point(1691, 29);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAbout.OnHoverBorderColor = System.Drawing.Color.Silver;
            this.btnAbout.OnHoverForeColor = System.Drawing.Color.White;
            this.btnAbout.OnHoverImage = null;
            this.btnAbout.OnPressedColor = System.Drawing.Color.Black;
            this.btnAbout.Size = new System.Drawing.Size(126, 39);
            this.btnAbout.TabIndex = 3;
            this.btnAbout.Text = "About";
            this.btnAbout.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnParkingInfo
            // 
            this.btnParkingInfo.AnimationHoverSpeed = 0.07F;
            this.btnParkingInfo.AnimationSpeed = 0.03F;
            this.btnParkingInfo.BackColor = System.Drawing.Color.Transparent;
            this.btnParkingInfo.BaseColor = System.Drawing.Color.Transparent;
            this.btnParkingInfo.BorderColor = System.Drawing.Color.Transparent;
            this.btnParkingInfo.BorderSize = 2;
            this.btnParkingInfo.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnParkingInfo.FocusedColor = System.Drawing.Color.Empty;
            this.btnParkingInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnParkingInfo.ForeColor = System.Drawing.Color.White;
            this.btnParkingInfo.Image = null;
            this.btnParkingInfo.ImageSize = new System.Drawing.Size(20, 20);
            this.btnParkingInfo.Location = new System.Drawing.Point(1409, 29);
            this.btnParkingInfo.Name = "btnParkingInfo";
            this.btnParkingInfo.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnParkingInfo.OnHoverBorderColor = System.Drawing.Color.Silver;
            this.btnParkingInfo.OnHoverForeColor = System.Drawing.Color.White;
            this.btnParkingInfo.OnHoverImage = null;
            this.btnParkingInfo.OnPressedColor = System.Drawing.Color.Black;
            this.btnParkingInfo.Size = new System.Drawing.Size(256, 39);
            this.btnParkingInfo.TabIndex = 2;
            this.btnParkingInfo.Text = "Parking Information";
            this.btnParkingInfo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnParkingInfo.Click += new System.EventHandler(this.btnParkingInfo_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.AnimationHoverSpeed = 0.07F;
            this.btnRegister.AnimationSpeed = 0.03F;
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BaseColor = System.Drawing.Color.Transparent;
            this.btnRegister.BorderColor = System.Drawing.Color.Transparent;
            this.btnRegister.BorderSize = 2;
            this.btnRegister.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnRegister.FocusedColor = System.Drawing.Color.Empty;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Image = null;
            this.btnRegister.ImageSize = new System.Drawing.Size(20, 20);
            this.btnRegister.Location = new System.Drawing.Point(1267, 29);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnRegister.OnHoverBorderColor = System.Drawing.Color.Silver;
            this.btnRegister.OnHoverForeColor = System.Drawing.Color.White;
            this.btnRegister.OnHoverImage = null;
            this.btnRegister.OnPressedColor = System.Drawing.Color.Black;
            this.btnRegister.Size = new System.Drawing.Size(121, 39);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "Register";
            this.btnRegister.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // Close
            // 
            this.Close.BaseColor = System.Drawing.Color.White;
            this.Close.Image = ((System.Drawing.Image)(resources.GetObject("Close.Image")));
            this.Close.Location = new System.Drawing.Point(1838, 29);
            this.Close.Name = "Close";
            this.Close.Size = new System.Drawing.Size(40, 40);
            this.Close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Close.TabIndex = 8;
            this.Close.TabStop = false;
            this.Close.Click += new System.EventHandler(this.Close_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(94, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(115, 78);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(228, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(231, 31);
            this.label3.TabIndex = 11;
            this.label3.Text = "Campus Parking Hub";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 758);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gunaShadowPanel5);
            this.Controls.Add(this.gunaShadowPanel4);
            this.Controls.Add(this.gunaShadowPanel3);
            this.Controls.Add(this.gunaShadowPanel1);
            this.Controls.Add(this.gunaShadowPanel2);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartMotor)).EndInit();
            this.gunaShadowPanel1.ResumeLayout(false);
            this.gunaShadowPanel1.PerformLayout();
            this.gunaShadowPanel2.ResumeLayout(false);
            this.gunaShadowPanel3.ResumeLayout(false);
            this.gunaShadowPanel3.PerformLayout();
            this.gunaShadowPanel4.ResumeLayout(false);
            this.gunaShadowPanel4.PerformLayout();
            this.gunaShadowPanel5.ResumeLayout(false);
            this.gunaShadowPanel5.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Exit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartMotor;
        private Guna.UI.WinForms.GunaComboBox cbType;
        private Guna.UI.WinForms.GunaComboBox cbArea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Guna.UI.WinForms.GunaShadowPanel gunaShadowPanel1;
        private Guna.UI.WinForms.GunaShadowPanel gunaShadowPanel2;
        private Guna.UI.WinForms.GunaShadowPanel gunaShadowPanel3;
        private Guna.UI.WinForms.GunaShadowPanel gunaShadowPanel4;
        private Guna.UI.WinForms.GunaShadowPanel gunaShadowPanel5;
        private System.Windows.Forms.Label txttotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label txtavailable;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblOccupied;
        private Guna.UI.WinForms.GunaButton btnShow;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaPictureBox Exit;
        private Guna.UI.WinForms.GunaButton btnHome;
        private Guna.UI.WinForms.GunaButton btnAbout;
        private Guna.UI.WinForms.GunaButton btnParkingInfo;
        private Guna.UI.WinForms.GunaButton btnRegister;
        private Guna.UI.WinForms.GunaPictureBox Close;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
    }
}