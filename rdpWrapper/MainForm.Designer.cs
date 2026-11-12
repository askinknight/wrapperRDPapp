using System.Windows.Forms;

namespace rdpWrapper {
  partial class MainForm {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.cbxSingleSessionPerUser = new System.Windows.Forms.CheckBox();
      this.cbxAllowTSConnections = new System.Windows.Forms.CheckBox();
      this.cbDontDisplayLastUser = new System.Windows.Forms.CheckBox();
      this.rgNLAOptions = new System.Windows.Forms.ComboBox();
      this.rgShadowOptions = new System.Windows.Forms.ComboBox();
      this.numRDPPort = new System.Windows.Forms.NumericUpDown();
      this.lRDPPort = new System.Windows.Forms.Label();
      this.cbxHonorLegacy = new System.Windows.Forms.CheckBox();
      this.btnRestartService = new System.Windows.Forms.Button();
      this.gbxGeneralSettings = new System.Windows.Forms.GroupBox();
      this.cbxRestrictClientUsbRedirection = new System.Windows.Forms.CheckBox();
      this.cbxDontDisplaySecurityWarning = new System.Windows.Forms.CheckBox();
      this.lblMaxConnections = new System.Windows.Forms.Label();
      this.numMaxConnections = new System.Windows.Forms.NumericUpDown();
      this.cbxAllowAudioCapture = new System.Windows.Forms.CheckBox();
      this.cbxAllowVideoCapture = new System.Windows.Forms.CheckBox();
      this.cbxAllowPnp = new System.Windows.Forms.CheckBox();
      this.cbxAllowPlaybackRedirect = new System.Windows.Forms.CheckBox();
      this.lblShadowMode = new System.Windows.Forms.Label();
      this.lblAuthMode = new System.Windows.Forms.Label();
      this.gbxStatus = new System.Windows.Forms.GroupBox();
      this.btnInstall = new System.Windows.Forms.Button();
      this.btnGenerate = new System.Windows.Forms.Button();
      this.txtServiceVersion = new System.Windows.Forms.TextBox();
      this.lblSupported = new System.Windows.Forms.Label();
      this.lblListenerStateValue = new System.Windows.Forms.Label();
      this.lblServiceStateValue = new System.Windows.Forms.Label();
      this.lblWrapperVersion = new System.Windows.Forms.Label();
      this.lblWrapperStateValue = new System.Windows.Forms.Label();
      this.lblListenerState = new System.Windows.Forms.Label();
      this.lblServiceState = new System.Windows.Forms.Label();
      this.lblWrapperState = new System.Windows.Forms.Label();
      this.mainMenu = new System.Windows.Forms.MenuStrip();
      this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.editWrapIniMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
      this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.apiStatusMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.installMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.uninstallMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.restartServiceMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.generateMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
      this.addUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.fixMSUserMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageUsersoldToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.preferencesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.storeSeiingsInFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.wrapperToInstallMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showAntivirusWarnMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.addDefenderExclusionMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.addFirewallRuleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
      this.themeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.siteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.checkFoNewVersionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
      this.txtLog = new sergiye.Common.SimplTextBox();
      ((System.ComponentModel.ISupportInitialize)(this.numRDPPort)).BeginInit();
      this.gbxGeneralSettings.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numMaxConnections)).BeginInit();
      this.gbxStatus.SuspendLayout();
      this.mainMenu.SuspendLayout();
      this.SuspendLayout();
      // 
      // cbxSingleSessionPerUser
      // 
      this.cbxSingleSessionPerUser.AutoSize = true;
      this.cbxSingleSessionPerUser.Location = new System.Drawing.Point(12, 50);
      this.cbxSingleSessionPerUser.Name = "cbxSingleSessionPerUser";
      this.cbxSingleSessionPerUser.Size = new System.Drawing.Size(320, 22);
      this.cbxSingleSessionPerUser.TabIndex = 1;
      this.cbxSingleSessionPerUser.Text = "จำกัด 1 เซสชันต่อผู้ใช้ (Single session per user)";
      // 
      // cbxAllowTSConnections
      // 
      this.cbxAllowTSConnections.AutoSize = true;
      this.cbxAllowTSConnections.Location = new System.Drawing.Point(12, 24);
      this.cbxAllowTSConnections.Name = "cbxAllowTSConnections";
      this.cbxAllowTSConnections.Size = new System.Drawing.Size(320, 22);
      this.cbxAllowTSConnections.TabIndex = 0;
      this.cbxAllowTSConnections.Text = "เปิดใช้งาน Remote Desktop (Enable RDP)";
      // 
      // cbDontDisplayLastUser
      // 
      this.cbDontDisplayLastUser.AutoSize = true;
      this.cbDontDisplayLastUser.Location = new System.Drawing.Point(12, 76);
      this.cbDontDisplayLastUser.Name = "cbDontDisplayLastUser";
      this.cbDontDisplayLastUser.Size = new System.Drawing.Size(320, 22);
      this.cbDontDisplayLastUser.TabIndex = 2;
      this.cbDontDisplayLastUser.Text = "ซ่อนชื่อผู้ใช้ล่าสุดที่หน้าจอ (Hide last username)";
      // 
      // rgNLAOptions
      // 
      this.rgNLAOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.rgNLAOptions.Location = new System.Drawing.Point(345, 96);
      this.rgNLAOptions.Name = "rgNLAOptions";
      this.rgNLAOptions.Size = new System.Drawing.Size(320, 24);
      this.rgNLAOptions.TabIndex = 13;
      // 
      // rgShadowOptions
      // 
      this.rgShadowOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.rgShadowOptions.Location = new System.Drawing.Point(345, 147);
      this.rgShadowOptions.Name = "rgShadowOptions";
      this.rgShadowOptions.Size = new System.Drawing.Size(320, 24);
      this.rgShadowOptions.TabIndex = 15;
      // 
      // numRDPPort
      // 
      this.numRDPPort.Location = new System.Drawing.Point(520, 22);
      this.numRDPPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
      this.numRDPPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.numRDPPort.Name = "numRDPPort";
      this.numRDPPort.Size = new System.Drawing.Size(145, 24);
      this.numRDPPort.TabIndex = 9;
      this.numRDPPort.Value = new decimal(new int[] {
            3389,
            0,
            0,
            0});
      // 
      // lRDPPort
      // 
      this.lRDPPort.AutoSize = true;
      this.lRDPPort.Location = new System.Drawing.Point(345, 25);
      this.lRDPPort.Name = "lRDPPort";
      this.lRDPPort.Size = new System.Drawing.Size(155, 18);
      this.lRDPPort.TabIndex = 8;
      this.lRDPPort.Text = "พอร์ต RDP (RDP Port):";
      // 
      // cbxHonorLegacy
      // 
      this.cbxHonorLegacy.AutoSize = true;
      this.cbxHonorLegacy.Location = new System.Drawing.Point(12, 102);
      this.cbxHonorLegacy.Name = "cbxHonorLegacy";
      this.cbxHonorLegacy.Size = new System.Drawing.Size(320, 22);
      this.cbxHonorLegacy.TabIndex = 3;
      this.cbxHonorLegacy.Text = "อนุญาตเริ่มโปรแกรมที่กำหนด (Custom programs)";
      // 
      // btnRestartService
      // 
      this.btnRestartService.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnRestartService.Location = new System.Drawing.Point(520, 16);
      this.btnRestartService.Name = "btnRestartService";
      this.btnRestartService.Size = new System.Drawing.Size(145, 27);
      this.btnRestartService.TabIndex = 3;
      this.btnRestartService.Text = "รีสตาร์ทบริการ (Restart)";
      this.btnRestartService.Click += new System.EventHandler(this.btnRestartService_Click);
      // 
      // gbxGeneralSettings
      // 
      this.gbxGeneralSettings.Controls.Add(this.cbxRestrictClientUsbRedirection);
      this.gbxGeneralSettings.Controls.Add(this.cbxDontDisplaySecurityWarning);
      this.gbxGeneralSettings.Controls.Add(this.lblMaxConnections);
      this.gbxGeneralSettings.Controls.Add(this.numMaxConnections);
      this.gbxGeneralSettings.Controls.Add(this.cbxAllowAudioCapture);
      this.gbxGeneralSettings.Controls.Add(this.cbxAllowVideoCapture);
      this.gbxGeneralSettings.Controls.Add(this.cbxAllowPnp);
      this.gbxGeneralSettings.Controls.Add(this.cbxAllowPlaybackRedirect);
      this.gbxGeneralSettings.Controls.Add(this.rgShadowOptions);
      this.gbxGeneralSettings.Controls.Add(this.lblShadowMode);
      this.gbxGeneralSettings.Controls.Add(this.rgNLAOptions);
      this.gbxGeneralSettings.Controls.Add(this.lblAuthMode);
      this.gbxGeneralSettings.Controls.Add(this.cbDontDisplayLastUser);
      this.gbxGeneralSettings.Controls.Add(this.lRDPPort);
      this.gbxGeneralSettings.Controls.Add(this.cbxHonorLegacy);
      this.gbxGeneralSettings.Controls.Add(this.numRDPPort);
      this.gbxGeneralSettings.Controls.Add(this.cbxAllowTSConnections);
      this.gbxGeneralSettings.Controls.Add(this.cbxSingleSessionPerUser);
      this.gbxGeneralSettings.Dock = System.Windows.Forms.DockStyle.Top;
      this.gbxGeneralSettings.Location = new System.Drawing.Point(0, 134);
      this.gbxGeneralSettings.Name = "gbxGeneralSettings";
      this.gbxGeneralSettings.Size = new System.Drawing.Size(680, 238);
      this.gbxGeneralSettings.TabIndex = 2;
      this.gbxGeneralSettings.TabStop = false;
      this.gbxGeneralSettings.Text = "การตั้งค่าระบบ RDP (General Settings)";
      // 
      // cbxRestrictUsbRedirection
      // 
      this.cbxRestrictClientUsbRedirection.AutoSize = true;
      this.cbxRestrictClientUsbRedirection.Location = new System.Drawing.Point(345, 206);
      this.cbxRestrictClientUsbRedirection.Name = "cbxRestrictUsbRedirection";
      this.cbxRestrictClientUsbRedirection.Size = new System.Drawing.Size(320, 22);
      this.cbxRestrictClientUsbRedirection.TabIndex = 17;
      this.cbxRestrictClientUsbRedirection.Text = "จำกัดการเชื่อมต่อ USB (Restrict USB)";
      // 
      // cbxDontDisplayWarning
      // 
      this.cbxDontDisplaySecurityWarning.AutoSize = true;
      this.cbxDontDisplaySecurityWarning.Location = new System.Drawing.Point(345, 180);
      this.cbxDontDisplaySecurityWarning.Name = "cbxDontDisplayWarning";
      this.cbxDontDisplaySecurityWarning.Size = new System.Drawing.Size(320, 22);
      this.cbxDontDisplaySecurityWarning.TabIndex = 16;
      this.cbxDontDisplaySecurityWarning.Text = "ซ่อนการเตือนความปลอดภัย (Hide warnings)";
      // 
      // lblMaxConnections
      // 
      this.lblMaxConnections.AutoSize = true;
      this.lblMaxConnections.Location = new System.Drawing.Point(345, 51);
      this.lblMaxConnections.Name = "lblMaxConnections";
      this.lblMaxConnections.Size = new System.Drawing.Size(165, 18);
      this.lblMaxConnections.TabIndex = 10;
      this.lblMaxConnections.Text = "จำนวนเชื่อมต่อสูงสุด:";
      // 
      // numMaxConnections
      // 
      this.numMaxConnections.Location = new System.Drawing.Point(520, 48);
      this.numMaxConnections.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
      this.numMaxConnections.Name = "numMaxConnections";
      this.numMaxConnections.Size = new System.Drawing.Size(145, 24);
      this.numMaxConnections.TabIndex = 11;
      // 
      // cbxAllowPlaybackRedirect
      // 
      this.cbxAllowPlaybackRedirect.AutoSize = true;
      this.cbxAllowPlaybackRedirect.Location = new System.Drawing.Point(12, 128);
      this.cbxAllowPlaybackRedirect.Name = "cbxAllowPlaybackRedirect";
      this.cbxAllowPlaybackRedirect.Size = new System.Drawing.Size(320, 22);
      this.cbxAllowPlaybackRedirect.TabIndex = 4;
      this.cbxAllowPlaybackRedirect.Text = "เปิดระบบเสียงจากเครื่องแม่ข่าย (Audio playback)";
      // 
      // cbxAllowAudioCapture
      // 
      this.cbxAllowAudioCapture.AutoSize = true;
      this.cbxAllowAudioCapture.Location = new System.Drawing.Point(12, 154);
      this.cbxAllowAudioCapture.Name = "cbxAllowAudioCapture";
      this.cbxAllowAudioCapture.Size = new System.Drawing.Size(320, 22);
      this.cbxAllowAudioCapture.TabIndex = 5;
      this.cbxAllowAudioCapture.Text = "อนุญาตส่งเสียงไมโครโฟนเข้ามา (Audio capture)";
      // 
      // cbxAllowVideoCapture
      // 
      this.cbxAllowVideoCapture.AutoSize = true;
      this.cbxAllowVideoCapture.Location = new System.Drawing.Point(12, 180);
      this.cbxAllowVideoCapture.Name = "cbxAllowVideoCapture";
      this.cbxAllowVideoCapture.Size = new System.Drawing.Size(320, 22);
      this.cbxAllowVideoCapture.TabIndex = 6;
      this.cbxAllowVideoCapture.Text = "อนุญาตส่งสัญญาณกล้องเว็บแคม (Video capture)";
      // 
      // cbxAllowPnp
      // 
      this.cbxAllowPnp.AutoSize = true;
      this.cbxAllowPnp.Location = new System.Drawing.Point(12, 206);
      this.cbxAllowPnp.Name = "cbxAllowPnp";
      this.cbxAllowPnp.Size = new System.Drawing.Size(320, 22);
      this.cbxAllowPnp.TabIndex = 7;
      this.cbxAllowPnp.Text = "อนุญาตอุปกรณ์ Plug & Play (PNP redirect)";
      // 
      // lblShadowMode
      // 
      this.lblShadowMode.AutoSize = true;
      this.lblShadowMode.Location = new System.Drawing.Point(345, 127);
      this.lblShadowMode.Name = "lblShadowMode";
      this.lblShadowMode.Size = new System.Drawing.Size(320, 18);
      this.lblShadowMode.TabIndex = 14;
      this.lblShadowMode.Text = "โหมดควบคุมระยะไกล (Shadowing):";
      // 
      // lblAuthMode
      // 
      this.lblAuthMode.AutoSize = true;
      this.lblAuthMode.Location = new System.Drawing.Point(345, 76);
      this.lblAuthMode.Name = "lblAuthMode";
      this.lblAuthMode.Size = new System.Drawing.Size(320, 18);
      this.lblAuthMode.TabIndex = 12;
      this.lblAuthMode.Text = "โหมดการยืนยันตัวตน (Authentication):";
      // 
      // gbxStatus
      // 
      this.gbxStatus.Controls.Add(this.btnRestartService);
      this.gbxStatus.Controls.Add(this.btnInstall);
      this.gbxStatus.Controls.Add(this.btnGenerate);
      this.gbxStatus.Controls.Add(this.txtServiceVersion);
      this.gbxStatus.Controls.Add(this.lblSupported);
      this.gbxStatus.Controls.Add(this.lblListenerStateValue);
      this.gbxStatus.Controls.Add(this.lblServiceStateValue);
      this.gbxStatus.Controls.Add(this.lblWrapperVersion);
      this.gbxStatus.Controls.Add(this.lblWrapperStateValue);
      this.gbxStatus.Controls.Add(this.lblListenerState);
      this.gbxStatus.Controls.Add(this.lblServiceState);
      this.gbxStatus.Controls.Add(this.lblWrapperState);
      this.gbxStatus.Dock = System.Windows.Forms.DockStyle.Top;
      this.gbxStatus.Location = new System.Drawing.Point(0, 24);
      this.gbxStatus.Name = "gbxStatus";
      this.gbxStatus.Size = new System.Drawing.Size(680, 110);
      this.gbxStatus.TabIndex = 1;
      this.gbxStatus.TabStop = false;
      this.gbxStatus.Text = "สถานะการทำงานและวินิจฉัยระบบ (Diagnostics & Status)";
      // 
      // btnInstall
      // 
      this.btnInstall.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnInstall.Location = new System.Drawing.Point(520, 46);
      this.btnInstall.Name = "btnInstall";
      this.btnInstall.Size = new System.Drawing.Size(145, 27);
      this.btnInstall.TabIndex = 7;
      this.btnInstall.Text = "ติดตั้ง (Install)";
      this.btnInstall.Visible = false;
      this.btnInstall.Click += new System.EventHandler(this.btnInstall_Click);
      // 
      // btnGenerate
      // 
      this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnGenerate.Location = new System.Drawing.Point(520, 76);
      this.btnGenerate.Name = "btnGenerate";
      this.btnGenerate.Size = new System.Drawing.Size(145, 27);
      this.btnGenerate.TabIndex = 11;
      this.btnGenerate.Text = "สร้างไฟล์ ini (Generate)";
      this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
      // 
      // txtServiceVersion
      // 
      this.txtServiceVersion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtServiceVersion.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.txtServiceVersion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.txtServiceVersion.Location = new System.Drawing.Point(275, 25);
      this.txtServiceVersion.Name = "txtServiceVersion";
      this.txtServiceVersion.ReadOnly = true;
      this.txtServiceVersion.Size = new System.Drawing.Size(235, 16);
      this.txtServiceVersion.TabIndex = 2;
      this.txtServiceVersion.TabStop = false;
      // 
      // lblSupported
      // 
      this.lblSupported.AutoSize = true;
      this.lblSupported.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.lblSupported.ForeColor = System.Drawing.Color.Red;
      this.lblSupported.Location = new System.Drawing.Point(275, 79);
      this.lblSupported.Name = "lblSupported";
      this.lblSupported.Size = new System.Drawing.Size(100, 15);
      this.lblSupported.TabIndex = 10;
      this.lblSupported.Text = "[not supported]";
      // 
      // lblListenerStateValue
      // 
      this.lblListenerStateValue.AutoSize = true;
      this.lblListenerStateValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.lblListenerStateValue.ForeColor = System.Drawing.Color.Red;
      this.lblListenerStateValue.Location = new System.Drawing.Point(140, 79);
      this.lblListenerStateValue.Name = "lblListenerStateValue";
      this.lblListenerStateValue.Size = new System.Drawing.Size(60, 15);
      this.lblListenerStateValue.TabIndex = 9;
      this.lblListenerStateValue.Text = "Unknown";
      // 
      // lblServiceStateValue
      // 
      this.lblServiceStateValue.AutoSize = true;
      this.lblServiceStateValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.lblServiceStateValue.ForeColor = System.Drawing.Color.Red;
      this.lblServiceStateValue.Location = new System.Drawing.Point(140, 25);
      this.lblServiceStateValue.Name = "lblServiceStateValue";
      this.lblServiceStateValue.Size = new System.Drawing.Size(60, 15);
      this.lblServiceStateValue.TabIndex = 1;
      this.lblServiceStateValue.Text = "Unknown";
      // 
      // lblWrapperVersion
      // 
      this.lblWrapperVersion.AutoSize = true;
      this.lblWrapperVersion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.lblWrapperVersion.Location = new System.Drawing.Point(275, 52);
      this.lblWrapperVersion.Name = "lblWrapperVersion";
      this.lblWrapperVersion.Size = new System.Drawing.Size(47, 15);
      this.lblWrapperVersion.TabIndex = 6;
      this.lblWrapperVersion.Text = "1.0.0.0";
      // 
      // lblWrapperStateValue
      // 
      this.lblWrapperStateValue.AutoSize = true;
      this.lblWrapperStateValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.lblWrapperStateValue.ForeColor = System.Drawing.Color.Red;
      this.lblWrapperStateValue.Location = new System.Drawing.Point(140, 52);
      this.lblWrapperStateValue.Name = "lblWrapperStateValue";
      this.lblWrapperStateValue.Size = new System.Drawing.Size(60, 15);
      this.lblWrapperStateValue.TabIndex = 5;
      this.lblWrapperStateValue.Text = "Unknown";
      // 
      // lblListenerState
      // 
      this.lblListenerState.AutoSize = true;
      this.lblListenerState.Location = new System.Drawing.Point(12, 79);
      this.lblListenerState.Name = "lblListenerState";
      this.lblListenerState.Size = new System.Drawing.Size(125, 18);
      this.lblListenerState.TabIndex = 8;
      this.lblListenerState.Text = "สถานะพอร์ตเชื่อมต่อ:";
      // 
      // lblServiceState
      // 
      this.lblServiceState.AutoSize = true;
      this.lblServiceState.Location = new System.Drawing.Point(12, 25);
      this.lblServiceState.Name = "lblServiceState";
      this.lblServiceState.Size = new System.Drawing.Size(125, 18);
      this.lblServiceState.TabIndex = 0;
      this.lblServiceState.Text = "สถานะ TermService:";
      // 
      // lblWrapperState
      // 
      this.lblWrapperState.AutoSize = true;
      this.lblWrapperState.Location = new System.Drawing.Point(12, 52);
      this.lblWrapperState.Name = "lblWrapperState";
      this.lblWrapperState.Size = new System.Drawing.Size(125, 18);
      this.lblWrapperState.TabIndex = 4;
      this.lblWrapperState.Text = "สถานะ Wrapper:";
      // 
      // mainMenu
      // 
      this.mainMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
      this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.preferencesToolStripMenuItem,
            this.helpToolStripMenuItem});
      this.mainMenu.Location = new System.Drawing.Point(0, 0);
      this.mainMenu.Name = "mainMenu";
      this.mainMenu.Size = new System.Drawing.Size(680, 24);
      this.mainMenu.TabIndex = 11;
      this.mainMenu.Text = "menuStrip1";
      // 
      // fileToolStripMenuItem
      // 
      this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.testToolStripMenuItem,
            this.editWrapIniMenuItem,
            this.toolStripMenuItem2,
            this.exitToolStripMenuItem});
      this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
      this.fileToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
      this.fileToolStripMenuItem.Text = "ไฟล์ (File)";
      // 
      // testToolStripMenuItem
      // 
      this.testToolStripMenuItem.Name = "testToolStripMenuItem";
      this.testToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
      this.testToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
      this.testToolStripMenuItem.Text = "ทดสอบการเชื่อมต่อ (Test RDP)";
      this.testToolStripMenuItem.Click += new System.EventHandler(this.btnTest_Click);
      // 
      // editWrapIniMenuItem
      // 
      this.editWrapIniMenuItem.Name = "editWrapIniMenuItem";
      this.editWrapIniMenuItem.Size = new System.Drawing.Size(240, 22);
      this.editWrapIniMenuItem.Text = "แก้ไขไฟล์ \'rdpwrap.ini\' (Edit Ini)";
      this.editWrapIniMenuItem.Click += new System.EventHandler(this.btnEditWrapIni_Click);
      // 
      // toolStripMenuItem2
      // 
      this.toolStripMenuItem2.Name = "toolStripMenuItem2";
      this.toolStripMenuItem2.Size = new System.Drawing.Size(237, 6);
      // 
      // exitToolStripMenuItem
      // 
      this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
      this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
      this.exitToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
      this.exitToolStripMenuItem.Text = "ออกจากโปรแกรม (Exit)";
      this.exitToolStripMenuItem.Click += new System.EventHandler(this.btnClose_Click);
      // 
      // toolsToolStripMenuItem
      // 
      this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.apiStatusMenuItem,
            this.toolStripMenuItem3,
            this.installMenuItem,
            this.uninstallMenuItem,
            this.restartServiceMenuItem,
            this.generateMenuItem,
            this.addUserToolStripMenuItem,
            this.fixMSUserMenuItem,
            this.manageUsersToolStripMenuItem,
            this.manageUsersoldToolStripMenuItem});
      this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
      this.toolsToolStripMenuItem.Size = new System.Drawing.Size(107, 20);
      this.toolsToolStripMenuItem.Text = "เครื่องมือ (Tools)";
      // 
      // apiStatusMenuItem
      // 
      this.apiStatusMenuItem.Name = "apiStatusMenuItem";
      this.apiStatusMenuItem.Size = new System.Drawing.Size(325, 22);
      this.apiStatusMenuItem.Text = "ดูสถานะผ่าน REST API (Open API Status)";
      this.apiStatusMenuItem.Click += new System.EventHandler(this.apiStatusMenuItem_Click);
      // 
      // installMenuItem
      // 
      this.installMenuItem.Name = "installMenuItem";
      this.installMenuItem.Size = new System.Drawing.Size(325, 22);
      this.installMenuItem.Text = "ติดตั้ง Wrapper (Install)";
      this.installMenuItem.Click += new System.EventHandler(this.btnInstall_Click);
      // 
      // uninstallMenuItem
      // 
      this.uninstallMenuItem.Name = "uninstallMenuItem";
      this.uninstallMenuItem.Size = new System.Drawing.Size(325, 22);
      this.uninstallMenuItem.Text = "ถอนการติดตั้ง Wrapper (Uninstall)";
      this.uninstallMenuItem.Click += new System.EventHandler(this.btnInstall_Click);
      // 
      // restartServiceMenuItem
      // 
      this.restartServiceMenuItem.Name = "restartServiceMenuItem";
      this.restartServiceMenuItem.Size = new System.Drawing.Size(325, 22);
      this.restartServiceMenuItem.Text = "รีสตาร์ทบริการ RDP (Restart Service)";
      this.restartServiceMenuItem.Click += new System.EventHandler(this.btnRestartService_Click);
      // 
      // generateMenuItem
      // 
      this.generateMenuItem.Name = "generateMenuItem";
      this.generateMenuItem.Size = new System.Drawing.Size(325, 22);
      this.generateMenuItem.Text = "สร้าง/อัปเดตไฟล์ ini (Generate Ini)";
      this.generateMenuItem.Click += new System.EventHandler(this.btnGenerate_Click);
      // 
      // toolStripMenuItem3
      // 
      this.toolStripMenuItem3.Name = "toolStripMenuItem3";
      this.toolStripMenuItem3.Size = new System.Drawing.Size(322, 6);
      // 
      // addUserToolStripMenuItem
      // 
      this.addUserToolStripMenuItem.Name = "addUserToolStripMenuItem";
      this.addUserToolStripMenuItem.Size = new System.Drawing.Size(325, 22);
      this.addUserToolStripMenuItem.Text = "เพิ่มผู้ใช้ Remote Desktop (Add RDP User)";
      this.addUserToolStripMenuItem.Click += new System.EventHandler(this.addUserToolStripMenuItem_Click);
      // 
      // fixMSUserMenuItem
      // 
      this.fixMSUserMenuItem.Name = "fixMSUserMenuItem";
      this.fixMSUserMenuItem.Size = new System.Drawing.Size(325, 22);
      this.fixMSUserMenuItem.Text = "แก้ไขแคชบัญชี Microsoft Account";
      this.fixMSUserMenuItem.Click += new System.EventHandler(this.fixMSUserMenuItem_Click);
      // 
      // manageUsersToolStripMenuItem
      // 
      this.manageUsersToolStripMenuItem.Name = "manageUsersToolStripMenuItem";
      this.manageUsersToolStripMenuItem.Size = new System.Drawing.Size(325, 22);
      this.manageUsersToolStripMenuItem.Text = "จัดการผู้ใช้ Windows (Manage Users)";
      this.manageUsersToolStripMenuItem.Click += new System.EventHandler(this.manageUsersToolStripMenuItem_Click);
      // 
      // manageUsersoldToolStripMenuItem
      // 
      this.manageUsersoldToolStripMenuItem.Name = "manageUsersoldToolStripMenuItem";
      this.manageUsersoldToolStripMenuItem.Size = new System.Drawing.Size(325, 22);
      this.manageUsersoldToolStripMenuItem.Text = "จัดการผู้ใช้ Windows แบบเดิม (control userpasswords2)";
      this.manageUsersoldToolStripMenuItem.Click += new System.EventHandler(this.manageUsersoldToolStripMenuItem_Click);
      // 
      // preferencesToolStripMenuItem
      // 
      this.preferencesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.storeSeiingsInFileToolStripMenuItem,
            this.wrapperToInstallMenuItem,
            this.showAntivirusWarnMenuItem,
            this.addDefenderExclusionMenuItem,
            this.addFirewallRuleMenuItem,
            this.toolStripMenuItem4,
            this.themeMenuItem,
            this.showLogToolStripMenuItem});
      this.preferencesToolStripMenuItem.Name = "preferencesToolStripMenuItem";
      this.preferencesToolStripMenuItem.Size = new System.Drawing.Size(125, 20);
      this.preferencesToolStripMenuItem.Text = "การตั้งค่า (Preferences)";
      // 
      // storeSeiingsInFileToolStripMenuItem
      // 
      this.storeSeiingsInFileToolStripMenuItem.Name = "storeSeiingsInFileToolStripMenuItem";
      this.storeSeiingsInFileToolStripMenuItem.Size = new System.Drawing.Size(310, 22);
      this.storeSeiingsInFileToolStripMenuItem.Text = "จัดเก็บการตั้งค่าลงไฟล์ (Portable mode)";
      // 
      // wrapperToInstallMenuItem
      // 
      this.wrapperToInstallMenuItem.Name = "wrapperToInstallMenuItem";
      this.wrapperToInstallMenuItem.Size = new System.Drawing.Size(310, 22);
      this.wrapperToInstallMenuItem.Text = "ประเภท Wrapper ที่จะติดตั้ง (Preferred Wrapper)";
      // 
      // showAntivirusWarnMenuItem
      // 
      this.showAntivirusWarnMenuItem.Name = "showAntivirusWarnMenuItem";
      this.showAntivirusWarnMenuItem.Size = new System.Drawing.Size(310, 22);
      this.showAntivirusWarnMenuItem.Text = "แสดงการแจ้งเตือนแอนติไวรัส";
      // 
      // addDefenderExclusionMenuItem
      // 
      this.addDefenderExclusionMenuItem.Name = "addDefenderExclusionMenuItem";
      this.addDefenderExclusionMenuItem.Size = new System.Drawing.Size(310, 22);
      this.addDefenderExclusionMenuItem.Text = "เพิ่มข้อยกเว้นใน Windows Defender อัตโนมัติ";
      // 
      // addFirewallRuleMenuItem
      // 
      this.addFirewallRuleMenuItem.Name = "addFirewallRuleMenuItem";
      this.addFirewallRuleMenuItem.Size = new System.Drawing.Size(310, 22);
      this.addFirewallRuleMenuItem.Text = "เพิ่มกฎ Windows Firewall อัตโนมัติเมื่อเปลี่ยนพอร์ต";
      // 
      // toolStripMenuItem4
      // 
      this.toolStripMenuItem4.Name = "toolStripMenuItem4";
      this.toolStripMenuItem4.Size = new System.Drawing.Size(307, 6);
      // 
      // themeMenuItem
      // 
      this.themeMenuItem.Name = "themeMenuItem";
      this.themeMenuItem.Size = new System.Drawing.Size(310, 22);
      this.themeMenuItem.Text = "ชุดรูปแบบ/ธีม (Themes)";
      // 
      // showLogToolStripMenuItem
      // 
      this.showLogToolStripMenuItem.Checked = true;
      this.showLogToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.showLogToolStripMenuItem.Name = "showLogToolStripMenuItem";
      this.showLogToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F12;
      this.showLogToolStripMenuItem.Size = new System.Drawing.Size(310, 22);
      this.showLogToolStripMenuItem.Text = "แสดงหน้าต่างบันทึก (Show Log)";
      // 
      // helpToolStripMenuItem
      // 
      this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.siteToolStripMenuItem,
            this.checkFoNewVersionToolStripMenuItem,
            this.aboutToolStripMenuItem});
      this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
      this.helpToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
      this.helpToolStripMenuItem.Text = "ช่วยเหลือ (Help)";
      // 
      // siteToolStripMenuItem
      // 
      this.siteToolStripMenuItem.Name = "siteToolStripMenuItem";
      this.siteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F1)));
      this.siteToolStripMenuItem.Size = new System.Drawing.Size(275, 22);
      this.siteToolStripMenuItem.Text = "เว็บไซต์โครงการ (Project Website)";
      this.siteToolStripMenuItem.Click += new System.EventHandler(this.siteToolStripMenuItem_Click);
      // 
      // checkFoNewVersionToolStripMenuItem
      // 
      this.checkFoNewVersionToolStripMenuItem.Name = "checkFoNewVersionToolStripMenuItem";
      this.checkFoNewVersionToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
      this.checkFoNewVersionToolStripMenuItem.Size = new System.Drawing.Size(275, 22);
      this.checkFoNewVersionToolStripMenuItem.Text = "ตรวจสอบเวอร์ชันใหม่ (Check for updates)";
      this.checkFoNewVersionToolStripMenuItem.Click += new System.EventHandler(this.checkFoNewVersionToolStripMenuItem_Click);
      // 
      // aboutToolStripMenuItem
      // 
      this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
      this.aboutToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
      this.aboutToolStripMenuItem.Size = new System.Drawing.Size(275, 22);
      this.aboutToolStripMenuItem.Text = "เกี่ยวกับโปรแกรม (About)";
      this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
      // 
      // toolStripMenuItem1
      // 
      this.toolStripMenuItem1.Name = "toolStripMenuItem1";
      this.toolStripMenuItem1.Size = new System.Drawing.Size(342, 6);
      // 
      // txtLog
      // 
      this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtLog.Location = new System.Drawing.Point(0, 372);
      this.txtLog.Name = "txtLog";
      this.txtLog.ReadOnly = true;
      this.txtLog.Size = new System.Drawing.Size(680, 208);
      this.txtLog.TabIndex = 0;
      this.txtLog.Text = "";
      // 
      // MainForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(680, 580);
      this.Controls.Add(this.txtLog);
      this.Controls.Add(this.gbxGeneralSettings);
      this.Controls.Add(this.gbxStatus);
      this.Controls.Add(this.mainMenu);
      this.MainMenuStrip = this.mainMenu;
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(1200, 1994);
      this.MinimumSize = new System.Drawing.Size(680, 480);
      this.Name = "MainForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Vertical RDP INET";
      ((System.ComponentModel.ISupportInitialize)(this.numRDPPort)).EndInit();
      this.gbxGeneralSettings.ResumeLayout(false);
      this.gbxGeneralSettings.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numMaxConnections)).EndInit();
      this.gbxStatus.ResumeLayout(false);
      this.gbxStatus.PerformLayout();
      this.mainMenu.ResumeLayout(false);
      this.mainMenu.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion
    private CheckBox cbxSingleSessionPerUser;
    private CheckBox cbxAllowTSConnections;
    private CheckBox cbDontDisplayLastUser;
    private ComboBox rgNLAOptions;
    private ComboBox rgShadowOptions;
    private NumericUpDown numRDPPort;
    private Label lRDPPort;
    private CheckBox cbxHonorLegacy;
    private System.Windows.Forms.GroupBox gbxGeneralSettings;
    private Label lblAuthMode;
    private Label lblShadowMode;
    private Button btnRestartService;
    private System.Windows.Forms.GroupBox gbxStatus;
    private Label lblSupported;
    private Label lblListenerStateValue;
    private Label lblServiceStateValue;
    private Label lblWrapperVersion;
    private Label lblWrapperStateValue;
    private Label lblListenerState;
    private Label lblServiceState;
    private Label lblWrapperState;
    private TextBox txtServiceVersion;
    private Button btnGenerate;
    private sergiye.Common.SimplTextBox txtLog;
    private Button btnInstall;
    private MenuStrip mainMenu;
    private ToolStripMenuItem fileToolStripMenuItem;
    private ToolStripSeparator toolStripMenuItem2;
    private ToolStripMenuItem exitToolStripMenuItem;
    private ToolStripMenuItem toolsToolStripMenuItem;
    private ToolStripMenuItem apiStatusMenuItem;
    private ToolStripMenuItem helpToolStripMenuItem;
    private ToolStripMenuItem checkFoNewVersionToolStripMenuItem;
    private ToolStripSeparator toolStripMenuItem1;
    private ToolStripMenuItem siteToolStripMenuItem;
    private ToolStripMenuItem aboutToolStripMenuItem;
    private ToolStripMenuItem testToolStripMenuItem;
    private ToolStripSeparator toolStripMenuItem3;
    private ToolStripMenuItem themeMenuItem;
    private ToolStripMenuItem showLogToolStripMenuItem;
    private ToolStripMenuItem installMenuItem;
    private ToolStripMenuItem uninstallMenuItem;
    private ToolStripMenuItem generateMenuItem;
    private ToolStripMenuItem editWrapIniMenuItem;
    private ToolStripMenuItem restartServiceMenuItem;
    private ToolStripMenuItem addUserToolStripMenuItem;
    private ToolStripMenuItem fixMSUserMenuItem;
    private ToolStripMenuItem manageUsersToolStripMenuItem;
    private ToolStripMenuItem manageUsersoldToolStripMenuItem;
    private ToolStripMenuItem preferencesToolStripMenuItem;
    private ToolStripMenuItem storeSeiingsInFileToolStripMenuItem;
    private ToolStripMenuItem wrapperToInstallMenuItem;
    private ToolStripMenuItem showAntivirusWarnMenuItem;
    private ToolStripMenuItem addDefenderExclusionMenuItem;
    private ToolStripMenuItem addFirewallRuleMenuItem;
    private CheckBox cbxAllowPnp;
    private CheckBox cbxAllowPlaybackRedirect;
    private CheckBox cbxAllowVideoCapture;
    private CheckBox cbxAllowAudioCapture;
    private ToolStripSeparator toolStripMenuItem4;
    private Label lblMaxConnections;
    private NumericUpDown numMaxConnections;
    private CheckBox cbxDontDisplaySecurityWarning;
    private CheckBox cbxRestrictClientUsbRedirection;
  }
}