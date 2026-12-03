namespace SerialPortListener
{
    partial class ucSetting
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tcSetting = new System.Windows.Forms.TabControl();
            this.tabPage12 = new System.Windows.Forms.TabPage();
            this.gbBackupConfig = new System.Windows.Forms.GroupBox();
            this.lbPgDumpPath = new System.Windows.Forms.Label();
            this.tbPgDumpPath = new System.Windows.Forms.TextBox();
            this.btnBrowsePgDump = new System.Windows.Forms.Button();
            this.lbBackupDir = new System.Windows.Forms.Label();
            this.tbBackupDir = new System.Windows.Forms.TextBox();
            this.btnBrowseBackupDir = new System.Windows.Forms.Button();
            this.lbAutoBackupTime = new System.Windows.Forms.Label();
            this.dtpAutoBackupStart = new System.Windows.Forms.DateTimePicker();
            this.lbAutoBackupTimeTo = new System.Windows.Forms.Label();
            this.dtpAutoBackupEnd = new System.Windows.Forms.DateTimePicker();
            this.btnBackup = new System.Windows.Forms.Button();
            this.lbLastAutoBackup = new System.Windows.Forms.Label();
            this.chkAutoBackup = new System.Windows.Forms.CheckBox();
            this.chkOwnWeightOnly = new System.Windows.Forms.CheckBox();
            this.btnSaveReportLogo = new System.Windows.Forms.Button();
            this.chkAutoFillWeightIn = new System.Windows.Forms.CheckBox();
            this.chkShowReportAddress = new System.Windows.Forms.CheckBox();
            this.cboReportLogo = new System.Windows.Forms.ComboBox();
            this.lblReportLogo = new System.Windows.Forms.Label();
            this.lblReportHeaderName = new System.Windows.Forms.Label();
            this.tbReportHeaderName = new System.Windows.Forms.TextBox();
            this.lblReportHeaderHint = new System.Windows.Forms.Label();
            this.gbReportSetting = new System.Windows.Forms.GroupBox();
            this.gbWeighSetting = new System.Windows.Forms.GroupBox();
            this.tabPage1 =new System.Windows.Forms.TabPage();
            this.btDelScale = new System.Windows.Forms.Button();
            this.btSaveScale = new System.Windows.Forms.Button();
            this.dgvScale = new System.Windows.Forms.DataGridView();
            this.รหัสพนักงาน = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อพนักงาน = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basescaleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseScaleDataSet = new SerialPortListener.baseScaleDataSet();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btDelStoneType = new System.Windows.Forms.Button();
            this.btSaveStoneType = new System.Windows.Forms.Button();
            this.dgvStoneType = new System.Windows.Forms.DataGridView();
            this.รหัสหิน = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อหิน = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ค่าคำนวณคิว = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basestonetypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseStoneTypeDataSet = new SerialPortListener.baseStoneTypeDataSet();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btDelScoop = new System.Windows.Forms.Button();
            this.btSaveScoop = new System.Windows.Forms.Button();
            this.dgvScoop = new System.Windows.Forms.DataGridView();
            this.รหัสผู้ตัก = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อผู้ตัก = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basescoopBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseScoopDataSet = new SerialPortListener.baseScoopDataSet();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btDelApprove = new System.Windows.Forms.Button();
            this.btSaveApprove = new System.Windows.Forms.Button();
            this.dgvApprove = new System.Windows.Forms.DataGridView();
            this.รหัสผู้อนุมัติจ่าย = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อผู้อนุมัติจ่าย = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.baseapproveBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseApproveDataSet = new SerialPortListener.baseApproveDataSet();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.btDelCustomer = new System.Windows.Forms.Button();
            this.btSaveCustomer = new System.Windows.Forms.Button();
            this.dgvCustomer = new System.Windows.Forms.DataGridView();
            this.รหัสลูกค้า = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อลูกค้า = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ที่อยู่ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ส่งที่ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basecustomerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseCustomerDataSet = new SerialPortListener.baseCustomerDataSet();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.btDelCity = new System.Windows.Forms.Button();
            this.btSaveCity = new System.Windows.Forms.Button();
            this.dgvCarCity = new System.Windows.Forms.DataGridView();
            this.รหัสจังหวัด = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อจังหวัด = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basecarcityBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseCarCityDataSet = new SerialPortListener.baseCarCityDataSet();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbEncryption = new System.Windows.Forms.TextBox();
            this.tbText = new System.Windows.Forms.TextBox();
            this.btSaveUsers = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.users_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.permission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersDataSet = new SerialPortListener.usersDataSet();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.btDelCarTeam = new System.Windows.Forms.Button();
            this.btSaveCarTeam = new System.Windows.Forms.Button();
            this.dgvTeamCar = new System.Windows.Forms.DataGridView();
            this.รหัสทีม = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อทีม = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basecarteamBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseCarTeamDataSet = new SerialPortListener.baseCarTeamDataSet();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.btClearCar = new System.Windows.Forms.Button();
            this.tbCarTeamId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbCarName = new System.Windows.Forms.TextBox();
            this.tbCarId = new System.Windows.Forms.TextBox();
            this.cbbCarTeamName = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvCar = new System.Windows.Forms.DataGridView();
            this.รหัสรถร่วม = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อรถร่วม = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.รหัสทีมFrk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basecarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.baseCarDataSet = new SerialPortListener.baseCarDataSet();
            this.btDelCar = new System.Windows.Forms.Button();
            this.btSaveCar = new System.Windows.Forms.Button();
            this.tabPage10 = new System.Windows.Forms.TabPage();
            this.dgvDriver = new System.Windows.Forms.DataGridView();
            this.รหัสผู้ขับ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อผู้ขับ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basedriverBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.truck_mDataSet = new SerialPortListener.truck_mDataSet();
            this.btDelDriver = new System.Windows.Forms.Button();
            this.btSaveDriver = new System.Windows.Forms.Button();
            this.tabPage11 = new System.Windows.Forms.TabPage();
            this.btDelCarRegistration = new System.Windows.Forms.Button();
            this.btSaveCarRegistration = new System.Windows.Forms.Button();
            this.dgvCarRegistration = new System.Windows.Forms.DataGridView();
            this.รหัสทะเบียนรถ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ชื่อทะเบียนรถ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ประเภทรถ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basecarregistrationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.truckDataSet3 = new SerialPortListener.truckDataSet3();
            this.basedriverBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.truckDataSet1 = new SerialPortListener.truckDataSet1();
            this.base_stone_typeTableAdapter = new SerialPortListener.baseStoneTypeDataSetTableAdapters.base_stone_typeTableAdapter();
            this.base_scaleTableAdapter = new SerialPortListener.baseScaleDataSetTableAdapters.base_scaleTableAdapter();
            this.base_scoopTableAdapter = new SerialPortListener.baseScoopDataSetTableAdapters.base_scoopTableAdapter();
            this.base_approveTableAdapter = new SerialPortListener.baseApproveDataSetTableAdapters.base_approveTableAdapter();
            this.base_customerTableAdapter = new SerialPortListener.baseCustomerDataSetTableAdapters.base_customerTableAdapter();
            this.base_car_cityTableAdapter = new SerialPortListener.baseCarCityDataSetTableAdapters.base_car_cityTableAdapter();
            this.usersTableAdapter = new SerialPortListener.usersDataSetTableAdapters.usersTableAdapter();
            this.base_car_teamTableAdapter = new SerialPortListener.baseCarTeamDataSetTableAdapters.base_car_teamTableAdapter();
            this.base_carTableAdapter = new SerialPortListener.baseCarDataSetTableAdapters.base_carTableAdapter();
            this.base_driverTableAdapter1 = new SerialPortListener.truckDataSet1TableAdapters.base_driverTableAdapter();
            this.truck_mDataSet1 = new SerialPortListener.truck_mDataSet1();
            this.basedriverBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.base_driverTableAdapter = new SerialPortListener.truck_mDataSet1TableAdapters.base_driverTableAdapter();
            this.truckDataSet2 = new SerialPortListener.truckDataSet2();
            this.basedriverBindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.base_driverTableAdapter2 = new SerialPortListener.truckDataSet2TableAdapters.base_driverTableAdapter();
            this.base_car_registrationTableAdapter = new SerialPortListener.truckDataSet3TableAdapters.base_car_registrationTableAdapter();
            this.tcSetting.SuspendLayout();
            this.tabPage12.SuspendLayout();
            this.gbReportSetting.SuspendLayout();
            this.gbWeighSetting.SuspendLayout();
            this.gbBackupConfig.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basescaleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseScaleDataSet)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStoneType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basestonetypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseStoneTypeDataSet)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScoop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basescoopBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseScoopDataSet)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApprove)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseapproveBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseApproveDataSet)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecustomerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCustomerDataSet)).BeginInit();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarCity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarcityBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCarCityDataSet)).BeginInit();
            this.tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersDataSet)).BeginInit();
            this.tabPage8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeamCar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarteamBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCarTeamDataSet)).BeginInit();
            this.tabPage9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCarDataSet)).BeginInit();
            this.tabPage10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriver)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.truck_mDataSet)).BeginInit();
            this.tabPage11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarRegistration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarregistrationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.truckDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.truckDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.truck_mDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.truckDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource3)).BeginInit();
            this.SuspendLayout();
            // 
            // tcSetting
            // 
            this.tcSetting.Controls.Add(this.tabPage12);
            this.tcSetting.Controls.Add(this.tabPage1);
            this.tcSetting.Controls.Add(this.tabPage2);
            this.tcSetting.Controls.Add(this.tabPage3);
            this.tcSetting.Controls.Add(this.tabPage4);
            this.tcSetting.Controls.Add(this.tabPage5);
            this.tcSetting.Controls.Add(this.tabPage6);
            this.tcSetting.Controls.Add(this.tabPage7);
            this.tcSetting.Controls.Add(this.tabPage8);
            this.tcSetting.Controls.Add(this.tabPage9);
            this.tcSetting.Controls.Add(this.tabPage10);
            this.tcSetting.Controls.Add(this.tabPage11);
            this.tcSetting.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcSetting.Location = new System.Drawing.Point(3, 3);
            this.tcSetting.Name = "tcSetting";
            this.tcSetting.SelectedIndex = 0;
            this.tcSetting.Size = new System.Drawing.Size(761, 490);
            this.tcSetting.TabIndex = 0;
            this.tcSetting.SelectedIndexChanged += new System.EventHandler(this.tcSetting_SelectedIndexChanged);
            //
            // tabPage12
            //
            this.tabPage12.BackColor = System.Drawing.Color.FloralWhite;
            this.tabPage12.Controls.Add(this.gbReportSetting);
            this.tabPage12.Controls.Add(this.gbWeighSetting);
            this.tabPage12.Controls.Add(this.gbBackupConfig);
            this.tabPage12.Controls.Add(this.btnSaveReportLogo);
            this.tabPage12.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage12.Location = new System.Drawing.Point(4, 26);
            this.tabPage12.Name = "tabPage12";
            this.tabPage12.Padding = new System.Windows.Forms.Padding(12);
            this.tabPage12.Size = new System.Drawing.Size(753, 460);
            this.tabPage12.TabIndex = 11;
            this.tabPage12.Text = "ตั้งค่าทั่วไป";
            //
            // gbReportSetting
            //
            this.gbReportSetting.Controls.Add(this.lblReportLogo);
            this.gbReportSetting.Controls.Add(this.cboReportLogo);
            this.gbReportSetting.Controls.Add(this.chkShowReportAddress);
            this.gbReportSetting.Controls.Add(this.lblReportHeaderName);
            this.gbReportSetting.Controls.Add(this.tbReportHeaderName);
            this.gbReportSetting.Controls.Add(this.lblReportHeaderHint);
            this.gbReportSetting.Location = new System.Drawing.Point(12, 8);
            this.gbReportSetting.Name = "gbReportSetting";
            this.gbReportSetting.Size = new System.Drawing.Size(729, 132);
            this.gbReportSetting.TabIndex = 0;
            this.gbReportSetting.TabStop = false;
            this.gbReportSetting.Text = "ใบชั่งน้ำหนัก";
            //
            // lblReportLogo
            //
            this.lblReportLogo.AutoSize = true;
            this.lblReportLogo.Location = new System.Drawing.Point(20, 35);
            this.lblReportLogo.Name = "lblReportLogo";
            this.lblReportLogo.Size = new System.Drawing.Size(110, 20);
            this.lblReportLogo.TabIndex = 0;
            this.lblReportLogo.Text = "โลโก้บนใบชั่ง :";
            //
            // cboReportLogo
            //
            this.cboReportLogo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReportLogo.FormattingEnabled = true;
            this.cboReportLogo.Location = new System.Drawing.Point(170, 31);
            this.cboReportLogo.Name = "cboReportLogo";
            this.cboReportLogo.Size = new System.Drawing.Size(250, 28);
            this.cboReportLogo.TabIndex = 1;
            //
            // chkShowReportAddress
            //
            this.chkShowReportAddress.AutoSize = true;
            this.chkShowReportAddress.Location = new System.Drawing.Point(445, 34);
            this.chkShowReportAddress.Name = "chkShowReportAddress";
            this.chkShowReportAddress.Size = new System.Drawing.Size(200, 24);
            this.chkShowReportAddress.TabIndex = 2;
            this.chkShowReportAddress.Text = "แสดงที่อยู่บริษัทบนใบชั่ง";
            this.chkShowReportAddress.UseVisualStyleBackColor = true;
            //
            // lblReportHeaderName
            //
            this.lblReportHeaderName.AutoSize = true;
            this.lblReportHeaderName.Location = new System.Drawing.Point(20, 76);
            this.lblReportHeaderName.Name = "lblReportHeaderName";
            this.lblReportHeaderName.Size = new System.Drawing.Size(110, 20);
            this.lblReportHeaderName.TabIndex = 3;
            this.lblReportHeaderName.Text = "หัวกระดาษบิล :";
            //
            // tbReportHeaderName
            //
            this.tbReportHeaderName.Location = new System.Drawing.Point(170, 73);
            this.tbReportHeaderName.Name = "tbReportHeaderName";
            this.tbReportHeaderName.Size = new System.Drawing.Size(540, 26);
            this.tbReportHeaderName.TabIndex = 4;
            //
            // lblReportHeaderHint
            //
            this.lblReportHeaderHint.AutoSize = true;
            this.lblReportHeaderHint.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportHeaderHint.ForeColor = System.Drawing.Color.Gray;
            this.lblReportHeaderHint.Location = new System.Drawing.Point(170, 103);
            this.lblReportHeaderHint.Name = "lblReportHeaderHint";
            this.lblReportHeaderHint.Size = new System.Drawing.Size(220, 17);
            this.lblReportHeaderHint.TabIndex = 5;
            this.lblReportHeaderHint.Text = "เว้นว่าง = ใช้ชื่อบริษัทจากฐานข้อมูล";
            //
            // gbWeighSetting
            //
            this.gbWeighSetting.Controls.Add(this.chkAutoFillWeightIn);
            this.gbWeighSetting.Controls.Add(this.chkOwnWeightOnly);
            this.gbWeighSetting.Location = new System.Drawing.Point(12, 148);
            this.gbWeighSetting.Name = "gbWeighSetting";
            this.gbWeighSetting.Size = new System.Drawing.Size(729, 80);
            this.gbWeighSetting.TabIndex = 1;
            this.gbWeighSetting.TabStop = false;
            this.gbWeighSetting.Text = "การชั่งน้ำหนัก";
            //
            // chkAutoFillWeightIn
            //
            this.chkAutoFillWeightIn.Location = new System.Drawing.Point(20, 22);
            this.chkAutoFillWeightIn.Name = "chkAutoFillWeightIn";
            this.chkAutoFillWeightIn.Size = new System.Drawing.Size(695, 26);
            this.chkAutoFillWeightIn.TabIndex = 0;
            this.chkAutoFillWeightIn.Text = "ดึงน้ำหนักเข้าจากรายการแรกของรถในวันเดียวกันมาใส่อัตโนมัติเมื่อกรอกทะเบียนรถ";
            this.chkAutoFillWeightIn.UseVisualStyleBackColor = true;
            //
            // chkOwnWeightOnly
            //
            this.chkOwnWeightOnly.Location = new System.Drawing.Point(20, 48);
            this.chkOwnWeightOnly.Name = "chkOwnWeightOnly";
            this.chkOwnWeightOnly.Size = new System.Drawing.Size(695, 26);
            this.chkOwnWeightOnly.TabIndex = 1;
            this.chkOwnWeightOnly.Text = "มองเห็นรายการชั่งเฉพาะ user ของตัวเอง";
            this.chkOwnWeightOnly.UseVisualStyleBackColor = true;
            //
            // gbBackupConfig
            //
            this.gbBackupConfig.Controls.Add(this.lbPgDumpPath);
            this.gbBackupConfig.Controls.Add(this.tbPgDumpPath);
            this.gbBackupConfig.Controls.Add(this.btnBrowsePgDump);
            this.gbBackupConfig.Controls.Add(this.lbBackupDir);
            this.gbBackupConfig.Controls.Add(this.tbBackupDir);
            this.gbBackupConfig.Controls.Add(this.btnBrowseBackupDir);
            this.gbBackupConfig.Controls.Add(this.lbAutoBackupTime);
            this.gbBackupConfig.Controls.Add(this.dtpAutoBackupStart);
            this.gbBackupConfig.Controls.Add(this.lbAutoBackupTimeTo);
            this.gbBackupConfig.Controls.Add(this.dtpAutoBackupEnd);
            this.gbBackupConfig.Controls.Add(this.btnBackup);
            this.gbBackupConfig.Controls.Add(this.lbLastAutoBackup);
            this.gbBackupConfig.Controls.Add(this.chkAutoBackup);
            this.gbBackupConfig.Location = new System.Drawing.Point(12, 236);
            this.gbBackupConfig.Name = "gbBackupConfig";
            this.gbBackupConfig.Size = new System.Drawing.Size(729, 172);
            this.gbBackupConfig.TabIndex = 2;
            this.gbBackupConfig.TabStop = false;
            this.gbBackupConfig.Text = "สำรองข้อมูล (Backup)";
            this.gbBackupConfig.Enter += new System.EventHandler(this.gbBackupConfig_Enter);
            //
            // lbPgDumpPath
            //
            this.lbPgDumpPath.AutoSize = true;
            this.lbPgDumpPath.Location = new System.Drawing.Point(20, 34);
            this.lbPgDumpPath.Name = "lbPgDumpPath";
            this.lbPgDumpPath.Size = new System.Drawing.Size(115, 20);
            this.lbPgDumpPath.TabIndex = 0;
            this.lbPgDumpPath.Text = "pg_dump.exe :";
            //
            // tbPgDumpPath
            //
            this.tbPgDumpPath.Location = new System.Drawing.Point(170, 31);
            this.tbPgDumpPath.Name = "tbPgDumpPath";
            this.tbPgDumpPath.Size = new System.Drawing.Size(440, 26);
            this.tbPgDumpPath.TabIndex = 1;
            //
            // btnBrowsePgDump
            //
            this.btnBrowsePgDump.Location = new System.Drawing.Point(620, 30);
            this.btnBrowsePgDump.Name = "btnBrowsePgDump";
            this.btnBrowsePgDump.Size = new System.Drawing.Size(90, 28);
            this.btnBrowsePgDump.TabIndex = 2;
            this.btnBrowsePgDump.Text = "Browse...";
            this.btnBrowsePgDump.UseVisualStyleBackColor = true;
            this.btnBrowsePgDump.Click += new System.EventHandler(this.btnBrowsePgDump_Click);
            //
            // lbBackupDir
            //
            this.lbBackupDir.AutoSize = true;
            this.lbBackupDir.Location = new System.Drawing.Point(20, 70);
            this.lbBackupDir.Name = "lbBackupDir";
            this.lbBackupDir.Size = new System.Drawing.Size(117, 20);
            this.lbBackupDir.TabIndex = 3;
            this.lbBackupDir.Text = "Backup Folder :";
            //
            // tbBackupDir
            //
            this.tbBackupDir.Location = new System.Drawing.Point(170, 67);
            this.tbBackupDir.Name = "tbBackupDir";
            this.tbBackupDir.Size = new System.Drawing.Size(440, 26);
            this.tbBackupDir.TabIndex = 4;
            //
            // btnBrowseBackupDir
            //
            this.btnBrowseBackupDir.Location = new System.Drawing.Point(620, 66);
            this.btnBrowseBackupDir.Name = "btnBrowseBackupDir";
            this.btnBrowseBackupDir.Size = new System.Drawing.Size(90, 28);
            this.btnBrowseBackupDir.TabIndex = 5;
            this.btnBrowseBackupDir.Text = "Browse...";
            this.btnBrowseBackupDir.UseVisualStyleBackColor = true;
            this.btnBrowseBackupDir.Click += new System.EventHandler(this.btnBrowseBackupDir_Click);
            //
            // lbAutoBackupTime
            //
            this.lbAutoBackupTime.AutoSize = true;
            this.lbAutoBackupTime.Location = new System.Drawing.Point(20, 106);
            this.lbAutoBackupTime.Name = "lbAutoBackupTime";
            this.lbAutoBackupTime.Size = new System.Drawing.Size(140, 20);
            this.lbAutoBackupTime.TabIndex = 6;
            this.lbAutoBackupTime.Text = "เวลา Auto Backup :";
            //
            // dtpAutoBackupStart
            //
            this.dtpAutoBackupStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpAutoBackupStart.Location = new System.Drawing.Point(170, 103);
            this.dtpAutoBackupStart.Name = "dtpAutoBackupStart";
            this.dtpAutoBackupStart.ShowUpDown = true;
            this.dtpAutoBackupStart.Size = new System.Drawing.Size(110, 26);
            this.dtpAutoBackupStart.TabIndex = 7;
            //
            // lbAutoBackupTimeTo
            //
            this.lbAutoBackupTimeTo.AutoSize = true;
            this.lbAutoBackupTimeTo.Location = new System.Drawing.Point(288, 106);
            this.lbAutoBackupTimeTo.Name = "lbAutoBackupTimeTo";
            this.lbAutoBackupTimeTo.Size = new System.Drawing.Size(30, 20);
            this.lbAutoBackupTimeTo.TabIndex = 8;
            this.lbAutoBackupTimeTo.Text = "ถึง";
            //
            // dtpAutoBackupEnd
            //
            this.dtpAutoBackupEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpAutoBackupEnd.Location = new System.Drawing.Point(325, 103);
            this.dtpAutoBackupEnd.Name = "dtpAutoBackupEnd";
            this.dtpAutoBackupEnd.ShowUpDown = true;
            this.dtpAutoBackupEnd.Size = new System.Drawing.Size(110, 26);
            this.dtpAutoBackupEnd.TabIndex = 9;
            //
            // btnBackup
            //
            this.btnBackup.Location = new System.Drawing.Point(560, 102);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(150, 28);
            this.btnBackup.TabIndex = 10;
            this.btnBackup.Text = "Backup ตอนนี้";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            //
            // lbLastAutoBackup
            //
            this.lbLastAutoBackup.AutoSize = true;
            this.lbLastAutoBackup.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLastAutoBackup.ForeColor = System.Drawing.Color.Gray;
            this.lbLastAutoBackup.Location = new System.Drawing.Point(20, 142);
            this.lbLastAutoBackup.Name = "lbLastAutoBackup";
            this.lbLastAutoBackup.Size = new System.Drawing.Size(100, 17);
            this.lbLastAutoBackup.TabIndex = 11;
            this.lbLastAutoBackup.Text = "Backup ล่าสุด: -";
            //
            // chkAutoBackup
            //
            this.chkAutoBackup.AutoSize = true;
            this.chkAutoBackup.Checked = true;
            this.chkAutoBackup.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoBackup.Location = new System.Drawing.Point(445, 140);
            this.chkAutoBackup.Name = "chkAutoBackup";
            this.chkAutoBackup.Size = new System.Drawing.Size(270, 24);
            this.chkAutoBackup.TabIndex = 13;
            this.chkAutoBackup.Text = "Auto Backup ทุก 2 ชม. (09:00 - 17:00)";
            this.chkAutoBackup.UseVisualStyleBackColor = true;
            this.chkAutoBackup.Visible = false;
            //
            // btnSaveReportLogo
            //
            this.btnSaveReportLogo.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSaveReportLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveReportLogo.FlatAppearance.BorderSize = 0;
            this.btnSaveReportLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReportLogo.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveReportLogo.ForeColor = System.Drawing.Color.White;
            this.btnSaveReportLogo.Location = new System.Drawing.Point(12, 414);
            this.btnSaveReportLogo.Name = "btnSaveReportLogo";
            this.btnSaveReportLogo.Size = new System.Drawing.Size(729, 40);
            this.btnSaveReportLogo.TabIndex = 3;
            this.btnSaveReportLogo.Text = "บันทึกการตั้งค่าทั้งหมด";
            this.btnSaveReportLogo.UseVisualStyleBackColor = false;
            this.btnSaveReportLogo.Click += new System.EventHandler(this.btnSaveReportLogo_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Lavender;
            this.tabPage1.Controls.Add(this.btDelScale);
            this.tabPage1.Controls.Add(this.btSaveScale);
            this.tabPage1.Controls.Add(this.dgvScale);
            this.tabPage1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(753, 460);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "ผู้ชั่ง";
            // 
            // btDelScale
            // 
            this.btDelScale.BackColor = System.Drawing.Color.IndianRed;
            this.btDelScale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelScale.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelScale.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelScale.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelScale.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelScale.Location = new System.Drawing.Point(626, 428);
            this.btDelScale.Name = "btDelScale";
            this.btDelScale.Size = new System.Drawing.Size(46, 30);
            this.btDelScale.TabIndex = 3;
            this.btDelScale.Text = "ลบ";
            this.btDelScale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelScale.UseVisualStyleBackColor = false;
            this.btDelScale.Click += new System.EventHandler(this.btDelScale_Click);
            // 
            // btSaveScale
            // 
            this.btSaveScale.BackColor = System.Drawing.Color.MediumPurple;
            this.btSaveScale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveScale.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveScale.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveScale.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveScale.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveScale.Location = new System.Drawing.Point(678, 428);
            this.btSaveScale.Name = "btSaveScale";
            this.btSaveScale.Size = new System.Drawing.Size(60, 30);
            this.btSaveScale.TabIndex = 2;
            this.btSaveScale.Text = "บันทึก";
            this.btSaveScale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveScale.UseVisualStyleBackColor = false;
            this.btSaveScale.Click += new System.EventHandler(this.btSaveScale_Click);
            // 
            // dgvScale
            // 
            this.dgvScale.AutoGenerateColumns = false;
            this.dgvScale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScale.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสพนักงาน,
            this.ชื่อพนักงาน});
            this.dgvScale.DataSource = this.basescaleBindingSource;
            this.dgvScale.Location = new System.Drawing.Point(18, 21);
            this.dgvScale.Name = "dgvScale";
            this.dgvScale.Size = new System.Drawing.Size(720, 401);
            this.dgvScale.TabIndex = 1;
            this.dgvScale.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvScale_KeyDown);
            // 
            // รหัสพนักงาน
            // 
            this.รหัสพนักงาน.DataPropertyName = "รหัสพนักงาน";
            this.รหัสพนักงาน.HeaderText = "รหัสพนักงาน";
            this.รหัสพนักงาน.Name = "รหัสพนักงาน";
            this.รหัสพนักงาน.Width = 300;
            // 
            // ชื่อพนักงาน
            // 
            this.ชื่อพนักงาน.DataPropertyName = "ชื่อพนักงาน";
            this.ชื่อพนักงาน.HeaderText = "ชื่อพนักงาน";
            this.ชื่อพนักงาน.Name = "ชื่อพนักงาน";
            this.ชื่อพนักงาน.Width = 600;
            // 
            // basescaleBindingSource
            // 
            this.basescaleBindingSource.DataMember = "base_scale";
            this.basescaleBindingSource.DataSource = this.baseScaleDataSet;
            // 
            // baseScaleDataSet
            // 
            this.baseScaleDataSet.DataSetName = "baseScaleDataSet";
            this.baseScaleDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.AliceBlue;
            this.tabPage2.Controls.Add(this.btDelStoneType);
            this.tabPage2.Controls.Add(this.btSaveStoneType);
            this.tabPage2.Controls.Add(this.dgvStoneType);
            this.tabPage2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 26);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(753, 460);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ชนิดหิน";
            // 
            // btDelStoneType
            // 
            this.btDelStoneType.BackColor = System.Drawing.Color.IndianRed;
            this.btDelStoneType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelStoneType.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelStoneType.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelStoneType.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelStoneType.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelStoneType.Location = new System.Drawing.Point(626, 428);
            this.btDelStoneType.Name = "btDelStoneType";
            this.btDelStoneType.Size = new System.Drawing.Size(46, 30);
            this.btDelStoneType.TabIndex = 2;
            this.btDelStoneType.Text = "ลบ";
            this.btDelStoneType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelStoneType.UseVisualStyleBackColor = false;
            this.btDelStoneType.Click += new System.EventHandler(this.btDelStoneType_Click);
            // 
            // btSaveStoneType
            // 
            this.btSaveStoneType.BackColor = System.Drawing.Color.DodgerBlue;
            this.btSaveStoneType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveStoneType.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveStoneType.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveStoneType.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveStoneType.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveStoneType.Location = new System.Drawing.Point(678, 428);
            this.btSaveStoneType.Name = "btSaveStoneType";
            this.btSaveStoneType.Size = new System.Drawing.Size(60, 30);
            this.btSaveStoneType.TabIndex = 1;
            this.btSaveStoneType.Text = "บันทึก";
            this.btSaveStoneType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveStoneType.UseVisualStyleBackColor = false;
            this.btSaveStoneType.Click += new System.EventHandler(this.btSaveStoneType_Click);
            // 
            // dgvStoneType
            // 
            this.dgvStoneType.AutoGenerateColumns = false;
            this.dgvStoneType.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStoneType.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสหิน,
            this.ชื่อหิน,
            this.ค่าคำนวณคิว});
            this.dgvStoneType.DataSource = this.basestonetypeBindingSource;
            this.dgvStoneType.Location = new System.Drawing.Point(18, 21);
            this.dgvStoneType.Name = "dgvStoneType";
            this.dgvStoneType.ShowRowErrors = false;
            this.dgvStoneType.Size = new System.Drawing.Size(720, 401);
            this.dgvStoneType.TabIndex = 0;
            this.dgvStoneType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvStoneType_KeyDown);
            // 
            // รหัสหิน
            // 
            this.รหัสหิน.DataPropertyName = "รหัสหิน";
            this.รหัสหิน.HeaderText = "รหัสหิน";
            this.รหัสหิน.Name = "รหัสหิน";
            this.รหัสหิน.Width = 250;
            // 
            // ชื่อหิน
            // 
            this.ชื่อหิน.DataPropertyName = "ชื่อหิน";
            this.ชื่อหิน.HeaderText = "ชื่อหิน";
            this.ชื่อหิน.Name = "ชื่อหิน";
            this.ชื่อหิน.Width = 500;
            // 
            // ค่าคำนวณคิว
            // 
            this.ค่าคำนวณคิว.DataPropertyName = "ค่าคำนวณคิว";
            this.ค่าคำนวณคิว.HeaderText = "ค่าคำนวณคิว";
            this.ค่าคำนวณคิว.Name = "ค่าคำนวณคิว";
            this.ค่าคำนวณคิว.Width = 250;
            // 
            // basestonetypeBindingSource
            // 
            this.basestonetypeBindingSource.DataMember = "base_stone_type";
            this.basestonetypeBindingSource.DataSource = this.baseStoneTypeDataSet;
            // 
            // baseStoneTypeDataSet
            // 
            this.baseStoneTypeDataSet.DataSetName = "baseStoneTypeDataSet";
            this.baseStoneTypeDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.Azure;
            this.tabPage3.Controls.Add(this.btDelScoop);
            this.tabPage3.Controls.Add(this.btSaveScoop);
            this.tabPage3.Controls.Add(this.dgvScoop);
            this.tabPage3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage3.Location = new System.Drawing.Point(4, 26);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(753, 460);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "ผู้ตัก";
            // 
            // btDelScoop
            // 
            this.btDelScoop.BackColor = System.Drawing.Color.IndianRed;
            this.btDelScoop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelScoop.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelScoop.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelScoop.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelScoop.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelScoop.Location = new System.Drawing.Point(624, 431);
            this.btDelScoop.Name = "btDelScoop";
            this.btDelScoop.Size = new System.Drawing.Size(46, 30);
            this.btDelScoop.TabIndex = 3;
            this.btDelScoop.Text = "ลบ";
            this.btDelScoop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelScoop.UseVisualStyleBackColor = false;
            this.btDelScoop.Click += new System.EventHandler(this.btDelScoop_Click);
            // 
            // btSaveScoop
            // 
            this.btSaveScoop.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btSaveScoop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveScoop.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveScoop.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveScoop.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveScoop.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveScoop.Location = new System.Drawing.Point(676, 431);
            this.btSaveScoop.Name = "btSaveScoop";
            this.btSaveScoop.Size = new System.Drawing.Size(60, 30);
            this.btSaveScoop.TabIndex = 2;
            this.btSaveScoop.Text = "บันทึก";
            this.btSaveScoop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveScoop.UseVisualStyleBackColor = false;
            this.btSaveScoop.Click += new System.EventHandler(this.btSaveScoop_Click);
            // 
            // dgvScoop
            // 
            this.dgvScoop.AutoGenerateColumns = false;
            this.dgvScoop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScoop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสผู้ตัก,
            this.ชื่อผู้ตัก});
            this.dgvScoop.DataSource = this.basescoopBindingSource;
            this.dgvScoop.Location = new System.Drawing.Point(16, 22);
            this.dgvScoop.Name = "dgvScoop";
            this.dgvScoop.ShowRowErrors = false;
            this.dgvScoop.Size = new System.Drawing.Size(720, 403);
            this.dgvScoop.TabIndex = 1;
            this.dgvScoop.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvScoop_KeyDown);
            // 
            // รหัสผู้ตัก
            // 
            this.รหัสผู้ตัก.DataPropertyName = "รหัสผู้ตัก";
            this.รหัสผู้ตัก.HeaderText = "รหัสผู้ตัก";
            this.รหัสผู้ตัก.Name = "รหัสผู้ตัก";
            this.รหัสผู้ตัก.Width = 300;
            // 
            // ชื่อผู้ตัก
            // 
            this.ชื่อผู้ตัก.DataPropertyName = "ชื่อผู้ตัก";
            this.ชื่อผู้ตัก.HeaderText = "ชื่อผู้ตัก";
            this.ชื่อผู้ตัก.Name = "ชื่อผู้ตัก";
            this.ชื่อผู้ตัก.Width = 600;
            // 
            // basescoopBindingSource
            // 
            this.basescoopBindingSource.DataMember = "base_scoop";
            this.basescoopBindingSource.DataSource = this.baseScoopDataSet;
            // 
            // baseScoopDataSet
            // 
            this.baseScoopDataSet.DataSetName = "baseScoopDataSet";
            this.baseScoopDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.MintCream;
            this.tabPage4.Controls.Add(this.btDelApprove);
            this.tabPage4.Controls.Add(this.btSaveApprove);
            this.tabPage4.Controls.Add(this.dgvApprove);
            this.tabPage4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage4.Location = new System.Drawing.Point(4, 26);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(753, 460);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "ผู้อนุมัติจ่าย";
            // 
            // btDelApprove
            // 
            this.btDelApprove.BackColor = System.Drawing.Color.IndianRed;
            this.btDelApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelApprove.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelApprove.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelApprove.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelApprove.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelApprove.Location = new System.Drawing.Point(624, 431);
            this.btDelApprove.Name = "btDelApprove";
            this.btDelApprove.Size = new System.Drawing.Size(46, 30);
            this.btDelApprove.TabIndex = 4;
            this.btDelApprove.Text = "ลบ";
            this.btDelApprove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelApprove.UseVisualStyleBackColor = false;
            this.btDelApprove.Click += new System.EventHandler(this.btDelApprove_Click);
            // 
            // btSaveApprove
            // 
            this.btSaveApprove.BackColor = System.Drawing.Color.MediumAquamarine;
            this.btSaveApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveApprove.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveApprove.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveApprove.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveApprove.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveApprove.Location = new System.Drawing.Point(676, 431);
            this.btSaveApprove.Name = "btSaveApprove";
            this.btSaveApprove.Size = new System.Drawing.Size(60, 30);
            this.btSaveApprove.TabIndex = 3;
            this.btSaveApprove.Text = "บันทึก";
            this.btSaveApprove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveApprove.UseVisualStyleBackColor = false;
            this.btSaveApprove.Click += new System.EventHandler(this.btSaveApprove_Click);
            // 
            // dgvApprove
            // 
            this.dgvApprove.AutoGenerateColumns = false;
            this.dgvApprove.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApprove.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสผู้อนุมัติจ่าย,
            this.ชื่อผู้อนุมัติจ่าย});
            this.dgvApprove.DataSource = this.baseapproveBindingSource;
            this.dgvApprove.Location = new System.Drawing.Point(16, 22);
            this.dgvApprove.Name = "dgvApprove";
            this.dgvApprove.ShowRowErrors = false;
            this.dgvApprove.Size = new System.Drawing.Size(720, 403);
            this.dgvApprove.TabIndex = 2;
            this.dgvApprove.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvApprove_KeyDown);
            // 
            // รหัสผู้อนุมัติจ่าย
            // 
            this.รหัสผู้อนุมัติจ่าย.DataPropertyName = "รหัสผู้อนุมัติจ่าย";
            this.รหัสผู้อนุมัติจ่าย.HeaderText = "รหัสผู้อนุมัติจ่าย";
            this.รหัสผู้อนุมัติจ่าย.Name = "รหัสผู้อนุมัติจ่าย";
            this.รหัสผู้อนุมัติจ่าย.Width = 300;
            // 
            // ชื่อผู้อนุมัติจ่าย
            // 
            this.ชื่อผู้อนุมัติจ่าย.DataPropertyName = "ชื่อผู้อนุมัติจ่าย";
            this.ชื่อผู้อนุมัติจ่าย.HeaderText = "ชื่อผู้อนุมัติจ่าย";
            this.ชื่อผู้อนุมัติจ่าย.Name = "ชื่อผู้อนุมัติจ่าย";
            this.ชื่อผู้อนุมัติจ่าย.Width = 600;
            // 
            // baseapproveBindingSource
            // 
            this.baseapproveBindingSource.DataMember = "base_approve";
            this.baseapproveBindingSource.DataSource = this.baseApproveDataSet;
            // 
            // baseApproveDataSet
            // 
            this.baseApproveDataSet.DataSetName = "baseApproveDataSet";
            this.baseApproveDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage5
            // 
            this.tabPage5.BackColor = System.Drawing.Color.Ivory;
            this.tabPage5.Controls.Add(this.btDelCustomer);
            this.tabPage5.Controls.Add(this.btSaveCustomer);
            this.tabPage5.Controls.Add(this.dgvCustomer);
            this.tabPage5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage5.Location = new System.Drawing.Point(4, 26);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(753, 460);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "หน้างาน";
            // 
            // btDelCustomer
            // 
            this.btDelCustomer.BackColor = System.Drawing.Color.IndianRed;
            this.btDelCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelCustomer.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelCustomer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelCustomer.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelCustomer.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelCustomer.Location = new System.Drawing.Point(625, 431);
            this.btDelCustomer.Name = "btDelCustomer";
            this.btDelCustomer.Size = new System.Drawing.Size(46, 30);
            this.btDelCustomer.TabIndex = 5;
            this.btDelCustomer.Text = "ลบ";
            this.btDelCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelCustomer.UseVisualStyleBackColor = false;
            this.btDelCustomer.Click += new System.EventHandler(this.btDelCustomer_Click);
            // 
            // btSaveCustomer
            // 
            this.btSaveCustomer.BackColor = System.Drawing.Color.Goldenrod;
            this.btSaveCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveCustomer.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveCustomer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveCustomer.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveCustomer.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveCustomer.Location = new System.Drawing.Point(677, 431);
            this.btSaveCustomer.Name = "btSaveCustomer";
            this.btSaveCustomer.Size = new System.Drawing.Size(60, 30);
            this.btSaveCustomer.TabIndex = 4;
            this.btSaveCustomer.Text = "บันทึก";
            this.btSaveCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveCustomer.UseVisualStyleBackColor = false;
            this.btSaveCustomer.Click += new System.EventHandler(this.btSaveCustomer_Click);
            // 
            // dgvCustomer
            // 
            this.dgvCustomer.AutoGenerateColumns = false;
            this.dgvCustomer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสลูกค้า,
            this.ชื่อลูกค้า,
            this.ที่อยู่,
            this.ส่งที่});
            this.dgvCustomer.DataSource = this.basecustomerBindingSource;
            this.dgvCustomer.Location = new System.Drawing.Point(17, 22);
            this.dgvCustomer.Name = "dgvCustomer";
            this.dgvCustomer.ShowRowErrors = false;
            this.dgvCustomer.Size = new System.Drawing.Size(720, 403);
            this.dgvCustomer.TabIndex = 3;
            this.dgvCustomer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCustomer_KeyDown);
            // 
            // รหัสลูกค้า
            // 
            this.รหัสลูกค้า.DataPropertyName = "รหัสลูกค้า";
            this.รหัสลูกค้า.HeaderText = "รหัสหน้างาน";
            this.รหัสลูกค้า.Name = "รหัสลูกค้า";
            this.รหัสลูกค้า.Width = 200;
            // 
            // ชื่อลูกค้า
            // 
            this.ชื่อลูกค้า.DataPropertyName = "ชื่อลูกค้า";
            this.ชื่อลูกค้า.HeaderText = "ชื่อหน้างาน";
            this.ชื่อลูกค้า.Name = "ชื่อลูกค้า";
            this.ชื่อลูกค้า.Width = 400;
            // 
            // ที่อยู่
            // 
            this.ที่อยู่.DataPropertyName = "ที่อยู่";
            this.ที่อยู่.HeaderText = "ที่อยู่";
            this.ที่อยู่.Name = "ที่อยู่";
            this.ที่อยู่.Width = 400;
            // 
            // ส่งที่
            // 
            this.ส่งที่.DataPropertyName = "ส่งที่";
            this.ส่งที่.HeaderText = "ส่งที่";
            this.ส่งที่.Name = "ส่งที่";
            this.ส่งที่.Visible = false;
            this.ส่งที่.Width = 300;
            // 
            // basecustomerBindingSource
            // 
            this.basecustomerBindingSource.DataMember = "base_customer";
            this.basecustomerBindingSource.DataSource = this.baseCustomerDataSet;
            // 
            // baseCustomerDataSet
            // 
            this.baseCustomerDataSet.DataSetName = "baseCustomerDataSet";
            this.baseCustomerDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage6
            // 
            this.tabPage6.BackColor = System.Drawing.Color.Snow;
            this.tabPage6.Controls.Add(this.btDelCity);
            this.tabPage6.Controls.Add(this.btSaveCity);
            this.tabPage6.Controls.Add(this.dgvCarCity);
            this.tabPage6.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage6.Location = new System.Drawing.Point(4, 26);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(753, 460);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "จังหวัด";
            // 
            // btDelCity
            // 
            this.btDelCity.BackColor = System.Drawing.Color.IndianRed;
            this.btDelCity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelCity.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelCity.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelCity.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelCity.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelCity.Location = new System.Drawing.Point(625, 431);
            this.btDelCity.Name = "btDelCity";
            this.btDelCity.Size = new System.Drawing.Size(46, 30);
            this.btDelCity.TabIndex = 6;
            this.btDelCity.Text = "ลบ";
            this.btDelCity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelCity.UseVisualStyleBackColor = false;
            this.btDelCity.Click += new System.EventHandler(this.btDelCity_Click);
            // 
            // btSaveCity
            // 
            this.btSaveCity.BackColor = System.Drawing.Color.LightCoral;
            this.btSaveCity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveCity.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveCity.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveCity.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveCity.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveCity.Location = new System.Drawing.Point(677, 431);
            this.btSaveCity.Name = "btSaveCity";
            this.btSaveCity.Size = new System.Drawing.Size(60, 30);
            this.btSaveCity.TabIndex = 5;
            this.btSaveCity.Text = "บันทึก";
            this.btSaveCity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveCity.UseVisualStyleBackColor = false;
            this.btSaveCity.Click += new System.EventHandler(this.btSaveCity_Click);
            // 
            // dgvCarCity
            // 
            this.dgvCarCity.AutoGenerateColumns = false;
            this.dgvCarCity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarCity.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสจังหวัด,
            this.ชื่อจังหวัด});
            this.dgvCarCity.DataSource = this.basecarcityBindingSource;
            this.dgvCarCity.Location = new System.Drawing.Point(17, 22);
            this.dgvCarCity.Name = "dgvCarCity";
            this.dgvCarCity.ShowRowErrors = false;
            this.dgvCarCity.Size = new System.Drawing.Size(720, 403);
            this.dgvCarCity.TabIndex = 4;
            this.dgvCarCity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCarCity_KeyDown);
            // 
            // รหัสจังหวัด
            // 
            this.รหัสจังหวัด.DataPropertyName = "รหัสจังหวัด";
            this.รหัสจังหวัด.HeaderText = "รหัสจังหวัด";
            this.รหัสจังหวัด.Name = "รหัสจังหวัด";
            this.รหัสจังหวัด.Width = 300;
            // 
            // ชื่อจังหวัด
            // 
            this.ชื่อจังหวัด.DataPropertyName = "ชื่อจังหวัด";
            this.ชื่อจังหวัด.HeaderText = "ชื่อจังหวัด";
            this.ชื่อจังหวัด.Name = "ชื่อจังหวัด";
            this.ชื่อจังหวัด.Width = 600;
            // 
            // basecarcityBindingSource
            // 
            this.basecarcityBindingSource.DataMember = "base_car_city";
            this.basecarcityBindingSource.DataSource = this.baseCarCityDataSet;
            // 
            // baseCarCityDataSet
            // 
            this.baseCarCityDataSet.DataSetName = "baseCarCityDataSet";
            this.baseCarCityDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage7
            // 
            this.tabPage7.BackColor = System.Drawing.Color.SeaShell;
            this.tabPage7.Controls.Add(this.label2);
            this.tabPage7.Controls.Add(this.label1);
            this.tabPage7.Controls.Add(this.tbEncryption);
            this.tabPage7.Controls.Add(this.tbText);
            this.tabPage7.Controls.Add(this.btSaveUsers);
            this.tabPage7.Controls.Add(this.dgvUsers);
            this.tabPage7.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage7.Location = new System.Drawing.Point(4, 26);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Size = new System.Drawing.Size(753, 460);
            this.tabPage7.TabIndex = 6;
            this.tabPage7.Text = "User";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(258, 414);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 21);
            this.label2.TabIndex = 10;
            this.label2.Text = "encryption";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 414);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 21);
            this.label1.TabIndex = 9;
            this.label1.Text = "text";
            // 
            // tbEncryption
            // 
            this.tbEncryption.Location = new System.Drawing.Point(358, 411);
            this.tbEncryption.Name = "tbEncryption";
            this.tbEncryption.Size = new System.Drawing.Size(157, 27);
            this.tbEncryption.TabIndex = 8;
            // 
            // tbText
            // 
            this.tbText.Location = new System.Drawing.Point(71, 411);
            this.tbText.Name = "tbText";
            this.tbText.Size = new System.Drawing.Size(157, 27);
            this.tbText.TabIndex = 7;
            this.tbText.Leave += new System.EventHandler(this.tbText_Leave);
            // 
            // btSaveUsers
            // 
            this.btSaveUsers.BackColor = System.Drawing.Color.Chocolate;
            this.btSaveUsers.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveUsers.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveUsers.Location = new System.Drawing.Point(678, 411);
            this.btSaveUsers.Name = "btSaveUsers";
            this.btSaveUsers.Size = new System.Drawing.Size(60, 30);
            this.btSaveUsers.TabIndex = 6;
            this.btSaveUsers.Text = "บันทึก";
            this.btSaveUsers.UseVisualStyleBackColor = false;
            this.btSaveUsers.Click += new System.EventHandler(this.btSaveUsers_Click);
            // 
            // dgvUsers
            // 
            this.dgvUsers.AutoGenerateColumns = false;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.users_id,
            this.firstname,
            this.lastname,
            this.username,
            this.password,
            this.permission});
            this.dgvUsers.DataSource = this.usersBindingSource;
            this.dgvUsers.Location = new System.Drawing.Point(18, 22);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ShowRowErrors = false;
            this.dgvUsers.Size = new System.Drawing.Size(720, 368);
            this.dgvUsers.TabIndex = 5;
            this.dgvUsers.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvUsers_KeyDown);
            // 
            // users_id
            // 
            this.users_id.DataPropertyName = "users_id";
            this.users_id.HeaderText = "users_id";
            this.users_id.Name = "users_id";
            this.users_id.Width = 150;
            // 
            // firstname
            // 
            this.firstname.DataPropertyName = "firstname";
            this.firstname.HeaderText = "firstname";
            this.firstname.Name = "firstname";
            this.firstname.Width = 150;
            // 
            // lastname
            // 
            this.lastname.DataPropertyName = "lastname";
            this.lastname.HeaderText = "lastname";
            this.lastname.Name = "lastname";
            this.lastname.Width = 150;
            // 
            // username
            // 
            this.username.DataPropertyName = "username";
            this.username.HeaderText = "username";
            this.username.Name = "username";
            this.username.Width = 150;
            // 
            // password
            // 
            this.password.DataPropertyName = "password";
            this.password.HeaderText = "password";
            this.password.Name = "password";
            this.password.Width = 150;
            // 
            // permission
            // 
            this.permission.DataPropertyName = "permission";
            this.permission.HeaderText = "permission";
            this.permission.Name = "permission";
            this.permission.Width = 150;
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "users";
            this.usersBindingSource.DataSource = this.usersDataSet;
            // 
            // usersDataSet
            // 
            this.usersDataSet.DataSetName = "usersDataSet";
            this.usersDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage8
            // 
            this.tabPage8.BackColor = System.Drawing.Color.Azure;
            this.tabPage8.Controls.Add(this.btDelCarTeam);
            this.tabPage8.Controls.Add(this.btSaveCarTeam);
            this.tabPage8.Controls.Add(this.dgvTeamCar);
            this.tabPage8.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage8.Location = new System.Drawing.Point(4, 26);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Size = new System.Drawing.Size(753, 460);
            this.tabPage8.TabIndex = 7;
            this.tabPage8.Text = "ทีม";
            // 
            // btDelCarTeam
            // 
            this.btDelCarTeam.BackColor = System.Drawing.Color.IndianRed;
            this.btDelCarTeam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelCarTeam.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelCarTeam.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelCarTeam.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelCarTeam.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelCarTeam.Location = new System.Drawing.Point(625, 431);
            this.btDelCarTeam.Name = "btDelCarTeam";
            this.btDelCarTeam.Size = new System.Drawing.Size(46, 30);
            this.btDelCarTeam.TabIndex = 8;
            this.btDelCarTeam.Text = "ลบ";
            this.btDelCarTeam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelCarTeam.UseVisualStyleBackColor = false;
            this.btDelCarTeam.Click += new System.EventHandler(this.btDelCarTeam_Click);
            // 
            // btSaveCarTeam
            // 
            this.btSaveCarTeam.BackColor = System.Drawing.Color.CadetBlue;
            this.btSaveCarTeam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveCarTeam.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveCarTeam.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveCarTeam.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveCarTeam.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveCarTeam.Location = new System.Drawing.Point(677, 431);
            this.btSaveCarTeam.Name = "btSaveCarTeam";
            this.btSaveCarTeam.Size = new System.Drawing.Size(60, 30);
            this.btSaveCarTeam.TabIndex = 7;
            this.btSaveCarTeam.Text = "บันทึก";
            this.btSaveCarTeam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveCarTeam.UseVisualStyleBackColor = false;
            this.btSaveCarTeam.Click += new System.EventHandler(this.btSaveCarTeam_Click);
            // 
            // dgvTeamCar
            // 
            this.dgvTeamCar.AutoGenerateColumns = false;
            this.dgvTeamCar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTeamCar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสทีม,
            this.ชื่อทีม});
            this.dgvTeamCar.DataSource = this.basecarteamBindingSource;
            this.dgvTeamCar.Location = new System.Drawing.Point(17, 24);
            this.dgvTeamCar.Name = "dgvTeamCar";
            this.dgvTeamCar.ShowRowErrors = false;
            this.dgvTeamCar.Size = new System.Drawing.Size(720, 401);
            this.dgvTeamCar.TabIndex = 0;
            // 
            // รหัสทีม
            // 
            this.รหัสทีม.DataPropertyName = "รหัสทีม";
            this.รหัสทีม.HeaderText = "รหัสทีม";
            this.รหัสทีม.Name = "รหัสทีม";
            this.รหัสทีม.Width = 300;
            // 
            // ชื่อทีม
            // 
            this.ชื่อทีม.DataPropertyName = "ชื่อทีม";
            this.ชื่อทีม.HeaderText = "ชื่อทีม";
            this.ชื่อทีม.Name = "ชื่อทีม";
            this.ชื่อทีม.Width = 600;
            // 
            // basecarteamBindingSource
            // 
            this.basecarteamBindingSource.DataMember = "base_car_team";
            this.basecarteamBindingSource.DataSource = this.baseCarTeamDataSet;
            // 
            // baseCarTeamDataSet
            // 
            this.baseCarTeamDataSet.DataSetName = "baseCarTeamDataSet";
            this.baseCarTeamDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabPage9
            // 
            this.tabPage9.BackColor = System.Drawing.Color.Beige;
            this.tabPage9.Controls.Add(this.btClearCar);
            this.tabPage9.Controls.Add(this.tbCarTeamId);
            this.tabPage9.Controls.Add(this.label6);
            this.tabPage9.Controls.Add(this.tbCarName);
            this.tabPage9.Controls.Add(this.tbCarId);
            this.tabPage9.Controls.Add(this.cbbCarTeamName);
            this.tabPage9.Controls.Add(this.label5);
            this.tabPage9.Controls.Add(this.label4);
            this.tabPage9.Controls.Add(this.label3);
            this.tabPage9.Controls.Add(this.dgvCar);
            this.tabPage9.Controls.Add(this.btDelCar);
            this.tabPage9.Controls.Add(this.btSaveCar);
            this.tabPage9.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage9.Location = new System.Drawing.Point(4, 26);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Size = new System.Drawing.Size(753, 460);
            this.tabPage9.TabIndex = 8;
            this.tabPage9.Text = "รถร่วม";
            // 
            // btClearCar
            // 
            this.btClearCar.BackColor = System.Drawing.Color.DimGray;
            this.btClearCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btClearCar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btClearCar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btClearCar.Image = global::SerialPortListener.Properties.Resources.erase_24px;
            this.btClearCar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btClearCar.Location = new System.Drawing.Point(572, 59);
            this.btClearCar.Name = "btClearCar";
            this.btClearCar.Size = new System.Drawing.Size(47, 30);
            this.btClearCar.TabIndex = 20;
            this.btClearCar.Text = "ล้าง";
            this.btClearCar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btClearCar.UseVisualStyleBackColor = false;
            this.btClearCar.Click += new System.EventHandler(this.btClearCar_Click);
            // 
            // tbCarTeamId
            // 
            this.tbCarTeamId.Location = new System.Drawing.Point(94, 16);
            this.tbCarTeamId.Name = "tbCarTeamId";
            this.tbCarTeamId.ReadOnly = true;
            this.tbCarTeamId.Size = new System.Drawing.Size(186, 27);
            this.tbCarTeamId.TabIndex = 19;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 21);
            this.label6.TabIndex = 18;
            this.label6.Text = "รหัสทีม";
            // 
            // tbCarName
            // 
            this.tbCarName.Location = new System.Drawing.Point(380, 61);
            this.tbCarName.Name = "tbCarName";
            this.tbCarName.Size = new System.Drawing.Size(186, 27);
            this.tbCarName.TabIndex = 17;
            // 
            // tbCarId
            // 
            this.tbCarId.Location = new System.Drawing.Point(93, 61);
            this.tbCarId.Name = "tbCarId";
            this.tbCarId.Size = new System.Drawing.Size(187, 27);
            this.tbCarId.TabIndex = 16;
            // 
            // cbbCarTeamName
            // 
            this.cbbCarTeamName.FormattingEnabled = true;
            this.cbbCarTeamName.Location = new System.Drawing.Point(380, 13);
            this.cbbCarTeamName.Name = "cbbCarTeamName";
            this.cbbCarTeamName.Size = new System.Drawing.Size(186, 29);
            this.cbbCarTeamName.TabIndex = 15;
            this.cbbCarTeamName.SelectedIndexChanged += new System.EventHandler(this.cbbCarTeamName_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(286, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 21);
            this.label5.TabIndex = 14;
            this.label5.Text = "ทะเบียนรถร่วม";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 64);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 21);
            this.label4.TabIndex = 13;
            this.label4.Text = "รหัสรถร่วม";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(286, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 21);
            this.label3.TabIndex = 12;
            this.label3.Text = "ชื่อทีม";
            // 
            // dgvCar
            // 
            this.dgvCar.AutoGenerateColumns = false;
            this.dgvCar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสรถร่วม,
            this.ชื่อรถร่วม,
            this.รหัสทีมFrk});
            this.dgvCar.DataSource = this.basecarBindingSource;
            this.dgvCar.Location = new System.Drawing.Point(17, 95);
            this.dgvCar.Name = "dgvCar";
            this.dgvCar.ReadOnly = true;
            this.dgvCar.Size = new System.Drawing.Size(720, 352);
            this.dgvCar.TabIndex = 11;
            this.dgvCar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCar_CellClick);
            // 
            // รหัสรถร่วม
            // 
            this.รหัสรถร่วม.DataPropertyName = "รหัสรถร่วม";
            this.รหัสรถร่วม.HeaderText = "รหัสรถร่วม";
            this.รหัสรถร่วม.Name = "รหัสรถร่วม";
            this.รหัสรถร่วม.ReadOnly = true;
            this.รหัสรถร่วม.Width = 300;
            // 
            // ชื่อรถร่วม
            // 
            this.ชื่อรถร่วม.DataPropertyName = "ชื่อรถร่วม";
            this.ชื่อรถร่วม.HeaderText = "ทะเบียนรถร่วม";
            this.ชื่อรถร่วม.Name = "ชื่อรถร่วม";
            this.ชื่อรถร่วม.ReadOnly = true;
            this.ชื่อรถร่วม.Width = 600;
            // 
            // รหัสทีมFrk
            // 
            this.รหัสทีมFrk.DataPropertyName = "รหัสทีม";
            this.รหัสทีมFrk.HeaderText = "รหัสทีม";
            this.รหัสทีมFrk.Name = "รหัสทีมFrk";
            this.รหัสทีมFrk.ReadOnly = true;
            this.รหัสทีมFrk.Visible = false;
            this.รหัสทีมFrk.Width = 200;
            // 
            // basecarBindingSource
            // 
            this.basecarBindingSource.DataMember = "base_car";
            this.basecarBindingSource.DataSource = this.baseCarDataSet;
            // 
            // baseCarDataSet
            // 
            this.baseCarDataSet.DataSetName = "baseCarDataSet";
            this.baseCarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btDelCar
            // 
            this.btDelCar.BackColor = System.Drawing.Color.IndianRed;
            this.btDelCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelCar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelCar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelCar.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelCar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelCar.Location = new System.Drawing.Point(691, 59);
            this.btDelCar.Name = "btDelCar";
            this.btDelCar.Size = new System.Drawing.Size(46, 30);
            this.btDelCar.TabIndex = 10;
            this.btDelCar.Text = "ลบ";
            this.btDelCar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelCar.UseVisualStyleBackColor = false;
            this.btDelCar.Click += new System.EventHandler(this.btDelCar_Click);
            // 
            // btSaveCar
            // 
            this.btSaveCar.BackColor = System.Drawing.Color.Olive;
            this.btSaveCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveCar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveCar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveCar.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveCar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveCar.Location = new System.Drawing.Point(625, 59);
            this.btSaveCar.Name = "btSaveCar";
            this.btSaveCar.Size = new System.Drawing.Size(60, 30);
            this.btSaveCar.TabIndex = 9;
            this.btSaveCar.Text = "บันทึก";
            this.btSaveCar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveCar.UseVisualStyleBackColor = false;
            this.btSaveCar.Click += new System.EventHandler(this.btSaveCar_Click);
            // 
            // tabPage10
            // 
            this.tabPage10.BackColor = System.Drawing.Color.GhostWhite;
            this.tabPage10.Controls.Add(this.dgvDriver);
            this.tabPage10.Controls.Add(this.btDelDriver);
            this.tabPage10.Controls.Add(this.btSaveDriver);
            this.tabPage10.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage10.Location = new System.Drawing.Point(4, 26);
            this.tabPage10.Name = "tabPage10";
            this.tabPage10.Size = new System.Drawing.Size(753, 460);
            this.tabPage10.TabIndex = 9;
            this.tabPage10.Text = "ผู้ขับ";
            // 
            // dgvDriver
            // 
            this.dgvDriver.AutoGenerateColumns = false;
            this.dgvDriver.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDriver.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสผู้ขับ,
            this.ชื่อผู้ขับ});
            this.dgvDriver.DataSource = this.basedriverBindingSource;
            this.dgvDriver.Location = new System.Drawing.Point(13, 16);
            this.dgvDriver.Name = "dgvDriver";
            this.dgvDriver.ShowCellErrors = false;
            this.dgvDriver.ShowRowErrors = false;
            this.dgvDriver.Size = new System.Drawing.Size(730, 398);
            this.dgvDriver.TabIndex = 11;
            // 
            // รหัสผู้ขับ
            // 
            this.รหัสผู้ขับ.DataPropertyName = "รหัสผู้ขับ";
            this.รหัสผู้ขับ.HeaderText = "รหัสผู้ขับ";
            this.รหัสผู้ขับ.Name = "รหัสผู้ขับ";
            this.รหัสผู้ขับ.Width = 300;
            // 
            // ชื่อผู้ขับ
            // 
            this.ชื่อผู้ขับ.DataPropertyName = "ชื่อผู้ขับ";
            this.ชื่อผู้ขับ.HeaderText = "ชื่อผู้ขับ";
            this.ชื่อผู้ขับ.Name = "ชื่อผู้ขับ";
            this.ชื่อผู้ขับ.Width = 600;
            // 
            // basedriverBindingSource
            // 
            this.basedriverBindingSource.DataMember = "base_driver";
            this.basedriverBindingSource.DataSource = this.truck_mDataSet;
            // 
            // truck_mDataSet
            // 
            this.truck_mDataSet.DataSetName = "truck_mDataSet";
            this.truck_mDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btDelDriver
            // 
            this.btDelDriver.BackColor = System.Drawing.Color.IndianRed;
            this.btDelDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelDriver.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelDriver.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelDriver.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelDriver.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelDriver.Location = new System.Drawing.Point(631, 430);
            this.btDelDriver.Name = "btDelDriver";
            this.btDelDriver.Size = new System.Drawing.Size(46, 30);
            this.btDelDriver.TabIndex = 10;
            this.btDelDriver.Text = "ลบ";
            this.btDelDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelDriver.UseVisualStyleBackColor = false;
            this.btDelDriver.Click += new System.EventHandler(this.btDelDriver_Click);
            // 
            // btSaveDriver
            // 
            this.btSaveDriver.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btSaveDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveDriver.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveDriver.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveDriver.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveDriver.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveDriver.Location = new System.Drawing.Point(683, 430);
            this.btSaveDriver.Name = "btSaveDriver";
            this.btSaveDriver.Size = new System.Drawing.Size(60, 30);
            this.btSaveDriver.TabIndex = 9;
            this.btSaveDriver.Text = "บันทึก";
            this.btSaveDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveDriver.UseVisualStyleBackColor = false;
            this.btSaveDriver.Click += new System.EventHandler(this.btSaveDriver_Click);
            // 
            // tabPage11
            // 
            this.tabPage11.BackColor = System.Drawing.Color.FloralWhite;
            this.tabPage11.Controls.Add(this.btDelCarRegistration);
            this.tabPage11.Controls.Add(this.btSaveCarRegistration);
            this.tabPage11.Controls.Add(this.dgvCarRegistration);
            this.tabPage11.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage11.Location = new System.Drawing.Point(4, 26);
            this.tabPage11.Name = "tabPage11";
            this.tabPage11.Size = new System.Drawing.Size(753, 460);
            this.tabPage11.TabIndex = 10;
            this.tabPage11.Text = "ทะเบียนรถ";
            // 
            // btDelCarRegistration
            // 
            this.btDelCarRegistration.BackColor = System.Drawing.Color.IndianRed;
            this.btDelCarRegistration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDelCarRegistration.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelCarRegistration.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btDelCarRegistration.Image = global::SerialPortListener.Properties.Resources.delete_bin_24px;
            this.btDelCarRegistration.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelCarRegistration.Location = new System.Drawing.Point(625, 427);
            this.btDelCarRegistration.Name = "btDelCarRegistration";
            this.btDelCarRegistration.Size = new System.Drawing.Size(46, 30);
            this.btDelCarRegistration.TabIndex = 12;
            this.btDelCarRegistration.Text = "ลบ";
            this.btDelCarRegistration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelCarRegistration.UseVisualStyleBackColor = false;
            this.btDelCarRegistration.Click += new System.EventHandler(this.btDelCarRegistration_Click);
            // 
            // btSaveCarRegistration
            // 
            this.btSaveCarRegistration.BackColor = System.Drawing.Color.DarkKhaki;
            this.btSaveCarRegistration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSaveCarRegistration.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveCarRegistration.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSaveCarRegistration.Image = global::SerialPortListener.Properties.Resources.save_24px;
            this.btSaveCarRegistration.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSaveCarRegistration.Location = new System.Drawing.Point(677, 427);
            this.btSaveCarRegistration.Name = "btSaveCarRegistration";
            this.btSaveCarRegistration.Size = new System.Drawing.Size(60, 30);
            this.btSaveCarRegistration.TabIndex = 11;
            this.btSaveCarRegistration.Text = "บันทึก";
            this.btSaveCarRegistration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSaveCarRegistration.UseVisualStyleBackColor = false;
            this.btSaveCarRegistration.Click += new System.EventHandler(this.btSaveCarRegistration_Click);
            // 
            // dgvCarRegistration
            // 
            this.dgvCarRegistration.AutoGenerateColumns = false;
            this.dgvCarRegistration.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarRegistration.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.รหัสทะเบียนรถ,
            this.ชื่อทะเบียนรถ,
            this.ประเภทรถ});
            this.dgvCarRegistration.DataSource = this.basecarregistrationBindingSource;
            this.dgvCarRegistration.Location = new System.Drawing.Point(13, 15);
            this.dgvCarRegistration.Name = "dgvCarRegistration";
            this.dgvCarRegistration.ShowCellErrors = false;
            this.dgvCarRegistration.ShowRowErrors = false;
            this.dgvCarRegistration.Size = new System.Drawing.Size(724, 406);
            this.dgvCarRegistration.TabIndex = 1;
            // 
            // รหัสทะเบียนรถ
            // 
            this.รหัสทะเบียนรถ.DataPropertyName = "รหัสทะเบียนรถ";
            this.รหัสทะเบียนรถ.HeaderText = "รหัสทะเบียนรถ";
            this.รหัสทะเบียนรถ.Name = "รหัสทะเบียนรถ";
            this.รหัสทะเบียนรถ.Width = 200;
            // 
            // ชื่อทะเบียนรถ
            // 
            this.ชื่อทะเบียนรถ.DataPropertyName = "ชื่อทะเบียนรถ";
            this.ชื่อทะเบียนรถ.HeaderText = "ชื่อทะเบียนรถ";
            this.ชื่อทะเบียนรถ.Name = "ชื่อทะเบียนรถ";
            this.ชื่อทะเบียนรถ.Width = 500;
            // 
            // ประเภทรถ
            // 
            this.ประเภทรถ.DataPropertyName = "ประเภทรถ";
            this.ประเภทรถ.HeaderText = "ประเภทรถ";
            this.ประเภทรถ.Name = "ประเภทรถ";
            this.ประเภทรถ.Width = 200;
            // 
            // basecarregistrationBindingSource
            // 
            this.basecarregistrationBindingSource.DataMember = "base_car_registration";
            this.basecarregistrationBindingSource.DataSource = this.truckDataSet3;
            // 
            // truckDataSet3
            // 
            this.truckDataSet3.DataSetName = "truckDataSet3";
            this.truckDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // basedriverBindingSource1
            // 
            this.basedriverBindingSource1.DataMember = "base_driver";
            this.basedriverBindingSource1.DataSource = this.truckDataSet1;
            // 
            // truckDataSet1
            // 
            this.truckDataSet1.DataSetName = "truckDataSet1";
            this.truckDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // base_stone_typeTableAdapter
            // 
            this.base_stone_typeTableAdapter.ClearBeforeFill = true;
            // 
            // base_scaleTableAdapter
            // 
            this.base_scaleTableAdapter.ClearBeforeFill = true;
            // 
            // base_scoopTableAdapter
            // 
            this.base_scoopTableAdapter.ClearBeforeFill = true;
            // 
            // base_approveTableAdapter
            // 
            this.base_approveTableAdapter.ClearBeforeFill = true;
            // 
            // base_customerTableAdapter
            // 
            this.base_customerTableAdapter.ClearBeforeFill = true;
            // 
            // base_car_cityTableAdapter
            // 
            this.base_car_cityTableAdapter.ClearBeforeFill = true;
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // base_car_teamTableAdapter
            // 
            this.base_car_teamTableAdapter.ClearBeforeFill = true;
            // 
            // base_carTableAdapter
            // 
            this.base_carTableAdapter.ClearBeforeFill = true;
            // 
            // base_driverTableAdapter1
            // 
            this.base_driverTableAdapter1.ClearBeforeFill = true;
            // 
            // truck_mDataSet1
            // 
            this.truck_mDataSet1.DataSetName = "truck_mDataSet1";
            this.truck_mDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // basedriverBindingSource2
            // 
            this.basedriverBindingSource2.DataMember = "base_driver";
            this.basedriverBindingSource2.DataSource = this.truck_mDataSet1;
            // 
            // base_driverTableAdapter
            // 
            this.base_driverTableAdapter.ClearBeforeFill = true;
            // 
            // truckDataSet2
            // 
            this.truckDataSet2.DataSetName = "truckDataSet2";
            this.truckDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // basedriverBindingSource3
            // 
            this.basedriverBindingSource3.DataMember = "base_driver";
            this.basedriverBindingSource3.DataSource = this.truckDataSet2;
            // 
            // base_driverTableAdapter2
            // 
            this.base_driverTableAdapter2.ClearBeforeFill = true;
            // 
            // base_car_registrationTableAdapter
            // 
            this.base_car_registrationTableAdapter.ClearBeforeFill = true;
            // 
            // ucSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tcSetting);
            this.Name = "ucSetting";
            this.Size = new System.Drawing.Size(769, 496);
            this.Load += new System.EventHandler(this.ucSetting_Load);
            this.tcSetting.ResumeLayout(false);
            this.tabPage12.ResumeLayout(false);
            this.tabPage12.PerformLayout();
            this.gbReportSetting.ResumeLayout(false);
            this.gbReportSetting.PerformLayout();
            this.gbWeighSetting.ResumeLayout(false);
            this.gbBackupConfig.ResumeLayout(false);
            this.gbBackupConfig.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basescaleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseScaleDataSet)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStoneType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basestonetypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseStoneTypeDataSet)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvScoop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basescoopBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseScoopDataSet)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvApprove)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseapproveBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseApproveDataSet)).EndInit();
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecustomerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCustomerDataSet)).EndInit();
            this.tabPage6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarCity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarcityBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCarCityDataSet)).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.tabPage7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersDataSet)).EndInit();
            this.tabPage8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeamCar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarteamBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCarTeamDataSet)).EndInit();
            this.tabPage9.ResumeLayout(false);
            this.tabPage9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baseCarDataSet)).EndInit();
            this.tabPage10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriver)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.truck_mDataSet)).EndInit();
            this.tabPage11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarRegistration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basecarregistrationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.truckDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.truckDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.truck_mDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.truckDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.basedriverBindingSource3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcSetting;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvStoneType;
        private System.Windows.Forms.BindingSource basestonetypeBindingSource;
        private baseStoneTypeDataSet baseStoneTypeDataSet;
        private baseStoneTypeDataSetTableAdapters.base_stone_typeTableAdapter base_stone_typeTableAdapter;
        private System.Windows.Forms.Button btSaveStoneType;
        private System.Windows.Forms.Button btSaveScale;
        private System.Windows.Forms.DataGridView dgvScale;
        private System.Windows.Forms.BindingSource basescaleBindingSource;
        private baseScaleDataSet baseScaleDataSet;
        private baseScaleDataSetTableAdapters.base_scaleTableAdapter base_scaleTableAdapter;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.DataGridView dgvScoop;
        private System.Windows.Forms.BindingSource basescoopBindingSource;
        private baseScoopDataSet baseScoopDataSet;
        private baseScoopDataSetTableAdapters.base_scoopTableAdapter base_scoopTableAdapter;
        private System.Windows.Forms.DataGridView dgvApprove;
        private System.Windows.Forms.BindingSource baseapproveBindingSource;
        private baseApproveDataSet baseApproveDataSet;
        private System.Windows.Forms.DataGridView dgvCustomer;
        private System.Windows.Forms.BindingSource basecustomerBindingSource;
        private baseCustomerDataSet baseCustomerDataSet;
        private System.Windows.Forms.DataGridView dgvCarCity;
        private System.Windows.Forms.BindingSource basecarcityBindingSource;
        private baseCarCityDataSet baseCarCityDataSet;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private usersDataSet usersDataSet;
        private baseApproveDataSetTableAdapters.base_approveTableAdapter base_approveTableAdapter;
        private baseCustomerDataSetTableAdapters.base_customerTableAdapter base_customerTableAdapter;
        private baseCarCityDataSetTableAdapters.base_car_cityTableAdapter base_car_cityTableAdapter;
        private usersDataSetTableAdapters.usersTableAdapter usersTableAdapter;
        private System.Windows.Forms.Button btSaveScoop;
        private System.Windows.Forms.Button btSaveApprove;
        private System.Windows.Forms.Button btSaveCity;
        private System.Windows.Forms.Button btSaveUsers;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbEncryption;
        private System.Windows.Forms.TextBox tbText;
        private System.Windows.Forms.Button btDelScale;
        private System.Windows.Forms.Button btDelStoneType;
        private System.Windows.Forms.Button btDelScoop;
        private System.Windows.Forms.Button btDelApprove;
        private System.Windows.Forms.Button btDelCustomer;
        private System.Windows.Forms.Button btDelCity;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.Button btDelCarTeam;
        private System.Windows.Forms.Button btSaveCarTeam;
        private System.Windows.Forms.DataGridView dgvTeamCar;
        private System.Windows.Forms.TabPage tabPage9;
        private System.Windows.Forms.DataGridView dgvCar;
        private System.Windows.Forms.Button btDelCar;
        private System.Windows.Forms.Button btSaveCar;
        private System.Windows.Forms.BindingSource basecarteamBindingSource;
        private baseCarTeamDataSet baseCarTeamDataSet;
        private baseCarTeamDataSetTableAdapters.base_car_teamTableAdapter base_car_teamTableAdapter;
        private System.Windows.Forms.TextBox tbCarName;
        private System.Windows.Forms.TextBox tbCarId;
        private System.Windows.Forms.ComboBox cbbCarTeamName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหสรถรวมDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชอรถรวมDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหสทมDataGridViewTextBoxColumn1;
        private System.Windows.Forms.BindingSource basecarBindingSource;
        private baseCarDataSet baseCarDataSet;
        private baseCarDataSetTableAdapters.base_carTableAdapter base_carTableAdapter;
        private System.Windows.Forms.TextBox tbCarTeamId;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btClearCar;
        private System.Windows.Forms.DataGridViewTextBoxColumn basescoopidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn basescoopnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btSaveCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสพนักงาน;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อพนักงาน;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสผู้ตัก;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อผู้ตัก;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสผู้อนุมัติจ่าย;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อผู้อนุมัติจ่าย;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสจังหวัด;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อจังหวัด;
        private System.Windows.Forms.DataGridViewTextBoxColumn users_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstname;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastname;
        private System.Windows.Forms.DataGridViewTextBoxColumn username;
        private System.Windows.Forms.DataGridViewTextBoxColumn password;
        private System.Windows.Forms.DataGridViewTextBoxColumn permission;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสทีม;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อทีม;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสรถร่วม;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อรถร่วม;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสทีมFrk;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสหิน;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อหิน;
        private System.Windows.Forms.DataGridViewTextBoxColumn ค่าคำนวณคิว;
        private System.Windows.Forms.TabPage tabPage10;
        private System.Windows.Forms.BindingSource basedriverBindingSource;
        private truck_mDataSet truck_mDataSet;
        private System.Windows.Forms.Button btDelDriver;
        private System.Windows.Forms.Button btSaveDriver;
        private truckDataSet1 truckDataSet1;
        private System.Windows.Forms.BindingSource basedriverBindingSource1;
        private truckDataSet1TableAdapters.base_driverTableAdapter base_driverTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชออผขบDataGridViewTextBoxColumn;
        private truck_mDataSet1 truck_mDataSet1;
        private System.Windows.Forms.BindingSource basedriverBindingSource2;
        private truck_mDataSet1TableAdapters.base_driverTableAdapter base_driverTableAdapter;
        private System.Windows.Forms.DataGridView dgvDriver;
        private System.Windows.Forms.BindingSource basedriverBindingSource3;
        private truckDataSet2 truckDataSet2;
        private truckDataSet2TableAdapters.base_driverTableAdapter base_driverTableAdapter2;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสผู้ขับ;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อผู้ขับ;
        private System.Windows.Forms.TabPage tabPage11;
        private System.Windows.Forms.Button btDelCarRegistration;
        private System.Windows.Forms.Button btSaveCarRegistration;
        private System.Windows.Forms.DataGridView dgvCarRegistration;
        private System.Windows.Forms.BindingSource basecarregistrationBindingSource;
        private truckDataSet3 truckDataSet3;
        private truckDataSet3TableAdapters.base_car_registrationTableAdapter base_car_registrationTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสทะเบียนรถ;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อทะเบียนรถ;
        private System.Windows.Forms.DataGridViewTextBoxColumn ประเภทรถ;
        private System.Windows.Forms.DataGridViewTextBoxColumn รหัสลูกค้า;
        private System.Windows.Forms.DataGridViewTextBoxColumn ชื่อลูกค้า;
        private System.Windows.Forms.DataGridViewTextBoxColumn ที่อยู่;
        private System.Windows.Forms.DataGridViewTextBoxColumn ส่งที่;
        private System.Windows.Forms.TabPage tabPage12;
        private System.Windows.Forms.Label lblReportLogo;
        private System.Windows.Forms.Label lblReportHeaderName;
        private System.Windows.Forms.TextBox tbReportHeaderName;
        private System.Windows.Forms.Label lblReportHeaderHint;
        private System.Windows.Forms.GroupBox gbReportSetting;
        private System.Windows.Forms.GroupBox gbWeighSetting;
        private System.Windows.Forms.ComboBox cboReportLogo;
        private System.Windows.Forms.Button btnSaveReportLogo;
        private System.Windows.Forms.CheckBox chkAutoFillWeightIn;
        private System.Windows.Forms.CheckBox chkShowReportAddress;
        private System.Windows.Forms.GroupBox gbBackupConfig;
        private System.Windows.Forms.Label lbPgDumpPath;
        private System.Windows.Forms.TextBox tbPgDumpPath;
        private System.Windows.Forms.Button btnBrowsePgDump;
        private System.Windows.Forms.Label lbBackupDir;
        private System.Windows.Forms.TextBox tbBackupDir;
        private System.Windows.Forms.Button btnBrowseBackupDir;
        private System.Windows.Forms.Label lbAutoBackupTime;
        private System.Windows.Forms.DateTimePicker dtpAutoBackupStart;
        private System.Windows.Forms.Label lbAutoBackupTimeTo;
        private System.Windows.Forms.DateTimePicker dtpAutoBackupEnd;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Label lbLastAutoBackup;
        private System.Windows.Forms.CheckBox chkAutoBackup;
        private System.Windows.Forms.CheckBox chkOwnWeightOnly;
    }
}
