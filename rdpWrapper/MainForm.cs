using sergiye.Common;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace rdpWrapper {

  internal partial class MainForm : Form {

    private int oldPort;
    private string wrapperIniLastPath;
    private DateTime wrapperIniLastChecked = DateTime.MinValue;
    private bool wrapperIniLastSupported;
    private readonly Timer refreshTimer;
    private readonly Logger logger;
    private readonly Wrapper wrapper;
    private readonly PersistentSettings settings;
    private SupportedWrappers preferredWrapper;
    private readonly UserOption showAntivirusWarn;
    private readonly UserOption addDefenderExclusion;
    private readonly UserOption setFirewallRule;
    private readonly StatusApiService statusApiService;

    // ── System Tray ──────────────────────────────────────────
    private NotifyIcon trayIcon;
    private bool _reallyClose = false;   // true เฉพาะเมื่อกด "ออกจากโปรแกรม" จริงๆ

    public MainForm() {

      InitializeComponent();

      try {
        var loc = typeof(MainForm).Assembly.Location;
        if (!string.IsNullOrEmpty(loc) && File.Exists(loc)) {
          Icon = Icon.ExtractAssociatedIcon(loc);
        }
      }
      catch { }
      var appArch = Environment.Is64BitProcess ? "x64" : "x86";
      var sysArch = Environment.Is64BitOperatingSystem ? "x64" : "x86";
      var title = $"Vertical RDP INET v{Updater.CurrentVersion} {appArch}";
      if (appArch != sysArch)
        title += "/" + sysArch;
      Text = title;

      settings = new PersistentSettings();
      settings.Load();
      InitializeTheme();
      ModernizeUI();

      var sizeSpan = Height - ClientSize.Height;
      MinimumSize = new Size { Width = 680, Height = sizeSpan + gbxGeneralSettings.Height + gbxStatus.Height + mainMenu.Height + 80 };
      
      var showLog = new UserOption("showLog", true, showLogToolStripMenuItem, settings);
      showLog.Changed += delegate {
        SetLogVisible(showLogToolStripMenuItem.Checked);
      };
      SetLogVisible(showLog.Value);
      var portable = new UserOption("portable", true, storeSeiingsInFileToolStripMenuItem, settings);
      portable.Changed += delegate {
        settings.IsPortable = portable.Value;
      };
      showAntivirusWarn = new UserOption("showAntivirusWarn", true, showAntivirusWarnMenuItem, settings);
      addDefenderExclusion = new UserOption("addDefenderExclusion", true, addDefenderExclusionMenuItem, settings);
      setFirewallRule = new UserOption("setFirewallRule", true, addFirewallRuleMenuItem, settings);

      if (!Enum.TryParse(settings.GetValue("preferredWrapper", "TermWrap"), out preferredWrapper)){
        preferredWrapper = SupportedWrappers.TermWrap;
      }
      foreach (SupportedWrappers wrap in Enum.GetValues(typeof(SupportedWrappers))) {
        var menuItem = new ToolStripRadioButtonMenuItem(wrap.ToString(), null, (sender, _) => {
          if (sender is not ToolStripRadioButtonMenuItem menuItem || !Enum.TryParse(menuItem.Text, out preferredWrapper))
            return;
          settings.SetValue("preferredWrapper", preferredWrapper.ToString());
          menuItem.Checked = true;
        });
        wrapperToInstallMenuItem.DropDownItems.Add(menuItem);
        if (wrap == preferredWrapper)
          menuItem.Checked = true;
      }

      logger = new Logger();
      logger.OnNewLogEvent += AddToLog;
      logger.Log($"Application started: {title}", Logger.StateKind.Info, false);
      
      wrapper = new Wrapper(logger);

      // เริ่มต้น REST API Status Service
      statusApiService = new StatusApiService(wrapper, logger);
      if (bool.TryParse(AppConfig.Get("EnableApi"), out var enableApi) ? enableApi : true) {
        int.TryParse(AppConfig.Get("ApiPort"), out var port);
        if (port <= 0) port = 8765;
        statusApiService.Start(port);
      }

      // ── System Tray icon ──────────────────────────────────
      InitializeTrayIcon();

      // ปิดหน้าต่าง = ซ่อนลง Tray  (ไม่ Dispose API)
      FormClosing += (_, e) => {
        if (!_reallyClose) {
          e.Cancel = true;
          HideToTray();
        }
      };

      FormClosed += delegate {
        statusApiService?.Dispose();
        trayIcon?.Dispose();
      };
      
      rgNLAOptions.Items.AddRange([
        "การยืนยันตัวตนผ่าน GUI เท่านั้น (GUI Authentication Only)", 
        "การยืนยันตัวตน RDP มาตรฐาน (Default RDP Authentication)", 
        "การยืนยันตัวตนระดับเครือข่าย NLA (Network Level Authentication - แนะนำ)" 
      ]);
      rgShadowOptions.Items.AddRange([
        "ปิดการควบคุมระยะไกล (Disable Shadowing)",
        "ควบคุมเต็มรูปแบบ โดยต้องขออนุญาตผู้ใช้ (Full access with permission)",
        "ควบคุมเต็มรูปแบบ โดยไม่ต้องขออนุญาต (Full access without permission)",
        "ดูหน้าจออย่างเดียว โดยต้องขออนุญาต (View only with permission)",
        "ดูหน้าจออย่างเดียว โดยไม่ต้องขออนุญาต (View only without permission)"
      ]);

      refreshTimer = new Timer();
      refreshTimer.Tick += TimerTick;
      refreshTimer.Interval = 1000;

      Load += (_, _) => {
        RestorePosition();
        RefreshSystemSettings();
        TimerTick(null, EventArgs.Empty);
        refreshTimer.Enabled = true;

        cbxSingleSessionPerUser.CheckedChanged += (_, _) => { wrapper.SingleSessionPerUser = cbxSingleSessionPerUser.Checked; };
        cbxAllowTSConnections.CheckedChanged += (_, _) => { wrapper.AllowTsConnections = cbxAllowTSConnections.Checked; };
        cbDontDisplayLastUser.CheckedChanged += (_, _) => { wrapper.DontDisplayLastUser = cbDontDisplayLastUser.Checked; };
        cbxDontDisplaySecurityWarning.CheckedChanged += (_, _) => { wrapper.DontDisplaySecurityWarning = cbxDontDisplaySecurityWarning.Checked; };
        cbxRestrictClientUsbRedirection.CheckedChanged += (_, _) => { wrapper.RestrictUsbRedirection = cbxRestrictClientUsbRedirection.Checked; };
        rgShadowOptions.SelectedIndexChanged += (_, _) => { wrapper.ShadowOptions = rgShadowOptions.SelectedIndex; };
        cbxHonorLegacy.CheckedChanged += (_, _) => { wrapper.HonorLegacy = cbxHonorLegacy.Checked; };
        cbxAllowPlaybackRedirect.CheckedChanged += (_, _) => { wrapper.AllowHostPlaybackRedirect = cbxAllowPlaybackRedirect.Checked; };
        cbxAllowAudioCapture.CheckedChanged += (_, _) => { wrapper.AllowClientAudioCapture = cbxAllowAudioCapture.Checked; };
        cbxAllowVideoCapture.CheckedChanged += (_, _) => { wrapper.AllowClientVideoCapture = cbxAllowVideoCapture.Checked; };
        cbxAllowPnp.CheckedChanged += (_, _) => { wrapper.AllowPnpRedirect = cbxAllowPnp.Checked; };

        numRDPPort.ValueChanged += (_, _) => {
          var newPort = (int)numRDPPort.Value;
          if (oldPort != newPort) {
            if (setFirewallRule.Value) {
              try {
                dynamic fwPolicy = Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2")); //INetFwPolicy2
                dynamic inboundRule = null; //INetFwRule
                try {
                  inboundRule = fwPolicy.Rules.Item(Updater.ApplicationName);
                }
                catch (FileNotFoundException) {
                  //ignore
                }
                var createNewRule = inboundRule != null;
                if (inboundRule == null) {
                  inboundRule = Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));
                  inboundRule.Name = Updater.ApplicationName;
                }

                inboundRule.Enabled = true;
                inboundRule.Action = 1;// NET_FW_ACTION_.NET_FW_ACTION_ALLOW;
                inboundRule.Protocol = 6; // TCP
                inboundRule.LocalPorts = newPort.ToString();
                inboundRule.Profiles = fwPolicy.CurrentProfileTypes;

                if (!createNewRule) {
                  fwPolicy.Rules.Add(inboundRule);
                  logger.Log($"Firewall rule added for port {newPort}", Logger.StateKind.Info);
                }
                else {
                  logger.Log($"Firewall rule updated to use port {newPort}", Logger.StateKind.Info);
                }
              }
              catch (Exception ex) {
                logger.Log($"Error configuring firewall: " + ex.Message, Logger.StateKind.Error);
              }
            }
            oldPort = wrapper.RdpPort = newPort;
          }
        };
        numMaxConnections.ValueChanged += (_, _) => {
          wrapper.MaximumConnectionsAllowed = (int)numMaxConnections.Value;
        };

        rgNLAOptions.SelectedIndexChanged += (_, _) => {
          switch (rgNLAOptions.SelectedIndex) {
            case 0:
              wrapper.UserAuthentication = 0;
              wrapper.SecurityLayer = 0;
              break;
            case 1:
              wrapper.UserAuthentication = 0;
              wrapper.SecurityLayer = 1;
              break;
            case 2:
              wrapper.UserAuthentication = 1;
              wrapper.SecurityLayer = 2;
              break;
          }
        };
      };

      FormClosed += (_, _) => {
        SavePosition();
      };

      // เมื่อ Updater ต้องการออก → ออกจริงๆ
      Updater.Subscribe(
        (message, isError) => {
          if (InvokeRequired)
            Invoke(new Action(() => MessageBox.Show(message, Updater.ApplicationName, MessageBoxButtons.OK, isError ? MessageBoxIcon.Warning : MessageBoxIcon.Information)));
          else
            MessageBox.Show(message, Updater.ApplicationName, MessageBoxButtons.OK, isError ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        },
        message => InvokeRequired
          ? (bool)Invoke(new Func<bool>(() => MessageBox.Show(this, message, Updater.ApplicationName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK))
          : MessageBox.Show(this, message, Updater.ApplicationName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK,
        () => { _reallyClose = true; btnClose_Click(null, EventArgs.Empty); }
      );
    }

    protected override void WndProc(ref Message m) {

      base.WndProc(ref m);
      if (m.Msg == WinApiHelper.WM_SHOWME) {
        if (WindowState == FormWindowState.Minimized)
          WindowState = FormWindowState.Normal;
        BringToFront();
        Activate();
        bool top = TopMost;
        TopMost = true;
        TopMost = top;
      }
    }

    private void SetLogVisible(bool visible) {
      var sizeSpan = Height - ClientSize.Height;
      if (visible) {
        FormBorderStyle = FormBorderStyle.Sizable;
        txtLog.Visible = true;
        Height = sizeSpan + gbxGeneralSettings.Height + gbxStatus.Height + 100 + mainMenu.Height;
      }
      else {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Height = sizeSpan + gbxGeneralSettings.Height + gbxStatus.Height + mainMenu.Height;
        txtLog.Visible = false;
      }
    }
    
    private void checkFoNewVersionToolStripMenuItem_Click(object sender, EventArgs e) {
      Updater.CheckForUpdates(Updater.CheckUpdatesMode.AllMessages);
    }

    private void siteToolStripMenuItem_Click(object sender, EventArgs e) {
      Updater.VisitAppSite();
    }

    private void aboutToolStripMenuItem_Click(object sender, EventArgs e) {
      Updater.ShowAbout();
    }

    private void RefreshSystemSettings() {
      try {
        logger.Log("Retrieving system configuration...");

        cbxSingleSessionPerUser.Checked = wrapper.SingleSessionPerUser;
        cbxAllowTSConnections.Checked = wrapper.AllowTsConnections;
        cbxHonorLegacy.Checked = wrapper.HonorLegacy;
        numRDPPort.Value = oldPort = wrapper.RdpPort;
        numMaxConnections.Enabled = OperatingSystemHelper.IsWindowsServer;
        numMaxConnections.Value = wrapper.MaximumConnectionsAllowed;
        
        rgNLAOptions.SelectedIndex = wrapper.SecurityLayer switch {
          0 when wrapper.UserAuthentication == 0 => 0,
          1 when wrapper.UserAuthentication == 0 => 1,
          2 when wrapper.UserAuthentication == 1 => 2,
          _ => rgNLAOptions.SelectedIndex
        };

        rgShadowOptions.SelectedIndex = wrapper.ShadowOptions;
        cbDontDisplayLastUser.Checked = wrapper.DontDisplayLastUser;
        cbxDontDisplaySecurityWarning.Checked = wrapper.DontDisplaySecurityWarning;
        cbxRestrictClientUsbRedirection.Checked = wrapper.RestrictUsbRedirection.Value;
        cbxAllowPlaybackRedirect.Checked = wrapper.AllowHostPlaybackRedirect;
        cbxAllowAudioCapture.Checked = wrapper.AllowClientAudioCapture;
        cbxAllowVideoCapture.Checked = wrapper.AllowClientVideoCapture;
        cbxAllowPnp.Checked = wrapper.AllowPnpRedirect;

        logger.Log(" Done", Logger.StateKind.Info, false);
      }
      catch (Exception ex) {
        var message = "Error loading settings: " + ex.Message;
        logger.Log(message, Logger.StateKind.Error);
        //MessageBox.Show(message, Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void btnClose_Click(object sender, EventArgs e) {
      if (InvokeRequired) {
        Invoke(new EventHandler(btnClose_Click), sender, e);
        return;
      }
      // "Exit" menu item → ออกจริงๆ
      _reallyClose = true;
      Close();
    }

    // ── Tray helpers ──────────────────────────────────────────
    private void HideToTray() {
      Hide();
      var apiInfo = statusApiService?.IsActive == true
        ? $"\nAPI: http://localhost:{statusApiService.Port}/api/status"
        : "";
      trayIcon.ShowBalloonTip(2500,
        "Vertical RDP INET ทำงานอยู่เบื้องหลัง",
        $"REST API ยังคงให้บริการอยู่{apiInfo}\nดับเบิลคลิก tray icon เพื่อเปิดหน้าต่าง",
        ToolTipIcon.Info);
    }

    private void ShowFromTray() {
      Show();
      WindowState = FormWindowState.Normal;
      BringToFront();
      Activate();
    }

    private void InitializeTrayIcon() {
      // ใช้ icon ของ app ถ้ามี ไม่งั้นใช้ SystemIcon
      Icon trayIco;
      try {
        var loc = typeof(MainForm).Assembly.Location;
        trayIco = !string.IsNullOrEmpty(loc) && File.Exists(loc)
          ? Icon.ExtractAssociatedIcon(loc)
          : SystemIcons.Application;
      }
      catch { trayIco = SystemIcons.Application; }

      // Right-click context menu
      var trayMenu = new ContextMenuStrip();

      var openItem = new ToolStripMenuItem("🖥  เปิดหน้าต่าง (Open)") {
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
      };
      openItem.Click += (_, __) => ShowFromTray();

      var apiItem = new ToolStripMenuItem("🌐  ดูสถานะ API (API Status)");
      apiItem.Click += (_, __) => apiStatusMenuItem_Click(null, EventArgs.Empty);

      var sep = new ToolStripSeparator();

      var exitItem = new ToolStripMenuItem("❌  ออกจากโปรแกรม (Exit)");
      exitItem.Click += (_, __) => { _reallyClose = true; Close(); };

      trayMenu.Items.AddRange(new ToolStripItem[] { openItem, apiItem, sep, exitItem });

      trayIcon = new NotifyIcon {
        Icon    = trayIco,
        Text    = "Vertical RDP INET",
        Visible = true,
        ContextMenuStrip = trayMenu,
      };
      trayIcon.DoubleClick += (_, __) => ShowFromTray();
    }

    private void InitializeTheme() {

      ToolStripRadioButtonMenuItem.DisplayAsCheckboxes = true;
      // Renderer is set in ModernizeUI(); just stub here so library code is happy
      mainMenu.Renderer = new ThemedToolStripRenderer();

      var currentItem = CustomTheme.FillThemesMenu((title, theme, onClick) => {
        if (theme == null && onClick == null) {
          themeMenuItem.DropDownItems.Add(title);
          return null;
        }
        var item = new ToolStripRadioButtonMenuItem(title, null, onClick);
        themeMenuItem.DropDownItems.Add(item);
        return item;
      }, () => {
        settings.SetValue("theme", Theme.IsAutoThemeEnabled ? "auto" : Theme.Current.Id);
      }, settings.GetValue("theme", "auto"), "rdpWrapper.themes");
      currentItem?.PerformClick();
      // Don't apply external theme — ModernizeUI overrides everything
      // Theme.Current.Apply(this);
    }

    private void btnRestartService_Click(object sender, EventArgs e) {
      try {
        SetControlsState(false);
        //todo: async
        wrapper.StopService(TimeSpan.FromSeconds(10));
        wrapper.StartService(TimeSpan.FromSeconds(10));
      }
      catch (Exception ex) {
        var message = "Error restarting service: " + ex.Message;
        logger.Log(message, Logger.StateKind.Error);
        MessageBox.Show(message, Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      finally {
        SetControlsState(true);
      }
    }

    private void TimerTick(object sender, EventArgs e) {

      bool? checkSupported = false;
      var wrapperInstalled = wrapper.CheckWrapperInstalled();
      switch (wrapperInstalled) {
        case WrapperInstalledState.Unknown:
          lblWrapperStateValue.Text = "กำลังตรวจสอบ...";
          lblWrapperStateValue.ForeColor = Theme.Current.InfoColor;
          uninstallMenuItem.Enabled = installMenuItem.Enabled = btnInstall.Enabled = btnInstall.Visible = false;
          break;
        case WrapperInstalledState.NotInstalled:
          lblWrapperStateValue.Text = "ยังไม่ได้ติดตั้ง (Not installed)";
          lblWrapperStateValue.ForeColor = Theme.Current.InfoColor;
          installMenuItem.Enabled = btnInstall.Enabled = btnInstall.Visible = true;
          uninstallMenuItem.Enabled = false;
          btnInstall.Text = "ติดตั้ง (Install)";
          break;
        case WrapperInstalledState.RdpWrap:
          lblWrapperStateValue.Text = "RdpWrap (ติดตั้งแล้ว)";
          lblWrapperStateValue.ForeColor = Theme.Current.MessageColor;
          string wrapperIniPath = null;
          if (!string.IsNullOrEmpty(wrapper.WrapperPath)) {
            var wrappedDir = Path.GetDirectoryName(wrapper.WrapperPath);
            if (wrappedDir != null) {
              wrapperIniPath = Path.Combine(wrappedDir, Wrapper.RdpWrapIniName);
              checkSupported = File.Exists(wrapperIniPath);
            }
          }
          if (wrapperIniPath != wrapperIniLastPath) {
            wrapperIniLastPath = wrapperIniPath;
            wrapperIniLastChecked = DateTime.MinValue;
          }
          installMenuItem.Enabled = false;
          uninstallMenuItem.Enabled = btnInstall.Enabled = btnInstall.Visible = true;
          btnInstall.Text = "ถอนการติดตั้ง (Uninstall)";
          break;
        case WrapperInstalledState.ThirdParty:
          lblWrapperStateValue.Text = "3rd-party (ภายนอก)";
          lblWrapperStateValue.ForeColor = Theme.Current.WarnColor;
          uninstallMenuItem.Enabled = installMenuItem.Enabled = btnInstall.Enabled = btnInstall.Visible = false;
          break;
        case WrapperInstalledState.TermWrap:
          lblWrapperStateValue.Text = "TermWrap (ติดตั้งแล้ว)";
          lblWrapperStateValue.ForeColor = Theme.Current.MessageColor;
          checkSupported = null;
          wrapperIniLastChecked = DateTime.MinValue;
          wrapperIniLastPath = null;
          installMenuItem.Enabled = false;
          uninstallMenuItem.Enabled = btnInstall.Enabled = btnInstall.Visible = true;
          btnInstall.Text = "ถอนการติดตั้ง (Uninstall)";
          break;
      }

      switch (wrapper.GetServiceState()) {
        case ServiceControllerStatus.Stopped:
          lblServiceStateValue.Text = "หยุดทำงาน (Stopped)";
          lblServiceStateValue.ForeColor = Theme.Current.WarnColor;
          break;
        case ServiceControllerStatus.StartPending:
          lblServiceStateValue.Text = "กำลังเริ่ม... (Starting)";
          lblServiceStateValue.ForeColor = Theme.Current.ForegroundColor;
          break;
        case ServiceControllerStatus.StopPending:
          lblServiceStateValue.Text = "กำลังหยุด... (Stopping)";
          lblServiceStateValue.ForeColor = Theme.Current.ForegroundColor;
          break;
        case ServiceControllerStatus.Running:
          lblServiceStateValue.Text = "กำลังทำงาน (Running)";
          lblServiceStateValue.ForeColor = Theme.Current.MessageColor;
          break;
        case ServiceControllerStatus.ContinuePending:
          lblServiceStateValue.Text = "กำลังกลับมาทำงาน...";
          lblServiceStateValue.ForeColor = Theme.Current.ForegroundColor;
          break;
        case ServiceControllerStatus.PausePending:
          lblServiceStateValue.Text = "กำลังระงับชั่วคราว...";
          lblServiceStateValue.ForeColor = Theme.Current.ForegroundColor;
          break;
        case ServiceControllerStatus.Paused:
          lblServiceStateValue.Text = "หยุดชั่วคราว (Paused)";
          lblServiceStateValue.ForeColor = Theme.Current.ForegroundColor;
          break;
        default:
          lblServiceStateValue.Text = "ไม่ทราบสถานะ (Unknown)";
          lblServiceStateValue.ForeColor = Theme.Current.ForegroundColor;
          break;
      }

      if (WinStationHelper.IsListenerWorking()){
        lblListenerStateValue.Text = "พร้อมเชื่อมต่อ (Listening)";
        lblListenerStateValue.ForeColor = Theme.Current.MessageColor;
      }
      else {
        lblListenerStateValue.Text = "ยังไม่พร้อมเชื่อมต่อ (Not listening)";
        lblListenerStateValue.ForeColor = Theme.Current.WarnColor;
      }

      if (string.IsNullOrEmpty(wrapper.WrapperPath) || !File.Exists(wrapper.WrapperPath)) {
        lblWrapperVersion.Text = "N/A";
        lblWrapperVersion.ForeColor = Theme.Current.WarnColor;
      }
      else {
        var versionInfo = FileVersionInfo.GetVersionInfo(wrapper.WrapperPath);
        lblWrapperVersion.Text = Wrapper.GetVersionString(versionInfo);
        lblWrapperVersion.ForeColor = Theme.Current.ForegroundColor;
      }

      if (!File.Exists(wrapper.TermSrvFile)) {
        txtServiceVersion.Text = "N/A";
        txtServiceVersion.ForeColor = Theme.Current.WarnColor;
      }
      else {
        var versionInfo = FileVersionInfo.GetVersionInfo(wrapper.TermSrvFile);
        txtServiceVersion.Text = Wrapper.GetVersionString(versionInfo);
        txtServiceVersion.ForeColor = Theme.Current.ForegroundColor;

#if LITEVERSION
        btnGenerate.Visible = false;
#else
        editWrapIniMenuItem.Enabled = generateMenuItem.Enabled = btnGenerate.Enabled = btnGenerate.Visible = wrapperInstalled == WrapperInstalledState.RdpWrap;
#endif
        lblSupported.Visible = checkSupported is true;
        if (checkSupported is true) {
          if (versionInfo.FileMajorPart == 6 && versionInfo.FileMinorPart == 0 ||
              versionInfo.FileMajorPart == 6 && versionInfo.FileMinorPart == 1) {
            lblSupported.Text = "[ รองรับบางส่วน (Partially supported) ]";
            lblSupported.ForeColor = Theme.Current.InfoColor;
          }
          else {
            var lastModified = File.GetLastWriteTime(wrapperIniLastPath);
            if (lastModified > wrapperIniLastChecked) {
              var iniContent = File.ReadAllText(wrapperIniLastPath);
              wrapperIniLastSupported = iniContent.Contains("[" + Wrapper.GetVersionString(versionInfo) + "]");
              wrapperIniLastChecked = lastModified;
            }
            if (wrapperIniLastSupported) {
              lblSupported.Text = "[ รองรับสมบูรณ์ (Fully supported) ]";
              lblSupported.ForeColor = Theme.Current.MessageColor;
              return;
            }
          }
          lblSupported.Text = "[ ไม่รองรับเวอร์ชันนี้ (Not supported) ]";
          lblSupported.ForeColor = Theme.Current.WarnColor;
        }
        else if (!checkSupported.HasValue) {
          lblSupported.Text = "[ รองรับ (Supported) ]";
          lblSupported.ForeColor = Theme.Current.MessageColor;
        }
      }
    }

    private void addUserToolStripMenuItem_Click(object sender, EventArgs e) {
      try {
        SetControlsState(false);
        addUserToolStripMenuItem.Enabled = false;
        if (InputForm.GetValue(Updater.ApplicationName, "Please enter the 'User name':", out var userName) == DialogResult.OK) {
          using (var usersManager = new LocalUsersManager(logger)) {
            if (usersManager.GetRemoteDesktopUsers().Any(u => u.Equals(userName, StringComparison.OrdinalIgnoreCase))) {
              MessageBox.Show($"User '{userName}' is already a member of 'Remote Desktop Users' group.", Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else {
              var user = usersManager.CreateUserIfNotExist(userName);
              //if (user.GetAuthorizationGroups().Any(g => g.Sid.Value == LocalUsersManager.RemoteDesktopUsersGroupSid)) {
              //  MessageBox.Show($"User '{userName}' is already a member of 'Remote Desktop Users' group.", Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
              //}
              //else {
                if (InputForm.GetValue(Updater.ApplicationName, "Please enter the 'Password':", out var password) == DialogResult.OK) {
                  usersManager.SetUserPassword(user, password);
                  usersManager.EnsureUserInRemoteDesktopUsers(user);
                  MessageBox.Show($"User '{user.Name}' is a member of 'Remote Desktop Users' group.", Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
              //}
            }
          }
        }
      }
      catch (Exception ex) {
        logger.Log(ex.Message, Logger.StateKind.Error);
        MessageBox.Show(ex.Message, Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
      finally {
        SetControlsState(true);
        addUserToolStripMenuItem.Enabled = true;
      }
    }

    private void fixMSUserMenuItem_Click(object sender, EventArgs e) {
      try {
        SetControlsState(false);
        fixMSUserMenuItem.Enabled = false;
        if (InputForm.GetValue(Updater.ApplicationName, "Enter MS account 'User name':", out var userName) == DialogResult.OK) {
          var process = Process.Start("runAs", $"/u:{userName} \"{Updater.CurrentFileLocation}\"");
          if (process != null) {
            process.WaitForExit(10000);
            if (process.ExitCode == 0) {
              MessageBox.Show("Action completed successfully!", Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
              return;
            }
          }
          MessageBox.Show("Oops, something went wrong. Please try again later.", Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
      }
      catch (Exception ex) {
        logger.Log(ex.Message, Logger.StateKind.Error);
        MessageBox.Show(ex.Message, Updater.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
      finally {
        SetControlsState(true);
        fixMSUserMenuItem.Enabled = true;
      }
    }

    private void manageUsersToolStripMenuItem_Click(object sender, EventArgs e) {
      Process.Start("lusrmgr.msc");
    }

    private void manageUsersoldToolStripMenuItem_Click(object sender, EventArgs e) {
      Process.Start("netplwiz");
      //Process.Start("control", "userpasswords2");
    }

    private void btnTest_Click(object sender, EventArgs e) {

      var width = Screen.PrimaryScreen.Bounds.Width * 2 / 3;
      var height = Screen.PrimaryScreen.Bounds.Height * 2 / 3;
      var arguments = $"/v:127.0.0.2:{oldPort} /w:{width} /h:{height}";
      if (MessageBox.Show("Test as public connection? (Passwords and bitmaps aren't cached)", Updater.ApplicationTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK) {
        arguments += " /public";
      }
      //https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/mstsc
      Process.Start("mstsc.exe", arguments);
    }

    private void btnGenerate_Click(object sender, EventArgs e) {
      try {
        SetControlsState(false);
#if LITEVERSION
        MessageBox.Show("No need for Ini file with TermWrap.", Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
#else
        wrapper.GenerateIniFile(wrapperIniLastPath, true, (message) =>
          MessageBox.Show(message, Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
        );
#endif
      }
      finally {
        SetControlsState(true);
      }
    }

    private void btnEditWrapIni_Click(object sender, EventArgs e) {
      try {
        SetControlsState(false);
#if LITEVERSION
        MessageBox.Show("No Ini file available with TermWrap.", Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
#else
        if (!File.Exists(wrapperIniLastPath)) {
          MessageBox.Show($"File '{wrapperIniLastPath}' not found.", Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        Process.Start(new ProcessStartInfo {
          FileName = wrapperIniLastPath,
          UseShellExecute = true
        });
#endif
      }
      finally {
        SetControlsState(true);
      }
    }

    private void AddToLog(string message, Logger.StateKind state, bool newLine) {
      if (InvokeRequired) {
        Invoke(new Action<string, Logger.StateKind, bool>(AddToLog), message, state);
        return;
      }

      if (newLine)
        txtLog.AppendLine($"{DateTime.Now:T} - ", Theme.Current.ForegroundColor);
      switch (state) {
        case Logger.StateKind.Error:
          txtLog.AppendLine(message, Theme.Current.WarnColor, false);
          break;
        case Logger.StateKind.Info:
          txtLog.AppendLine(message, Theme.Current.MessageColor, false);
          break;
        default:
          txtLog.AppendLine(message, Theme.Current.ForegroundColor, false);
          break;
      }

      // if (!string.IsNullOrEmpty(_logFileName))
      //   File.AppendAllText(_logFileName, $"{DateTime.Now:T} - {message}\n");
      txtLog.ScrollToCaret();
      Application.DoEvents();
    }

    private void btnInstall_Click(object sender, EventArgs e) {
      bool shouldInstall;
      if (sender == installMenuItem) {
        shouldInstall = true;
      }
      else if (sender == uninstallMenuItem) {
        shouldInstall = false;
      }
      else if (sender == btnInstall) {
        var state = wrapper.CheckWrapperInstalled();
        if (state == WrapperInstalledState.NotInstalled) {
          shouldInstall = true;
        }
        else if (state == WrapperInstalledState.RdpWrap || state == WrapperInstalledState.TermWrap) {
          shouldInstall = false;
        }
        else {
          return;
        }
      }
      else {
        return;
      }

      var operation = shouldInstall ? "Install" : "Uninstall";
      SetControlsState(false);
      try {
        if (shouldInstall) {
          wrapper.Install(preferredWrapper, addDefenderExclusion.Value);
          if (showAntivirusWarn.Value) {
            MessageBox.Show($"Wrapper was installed in folder: '{wrapper.WrapperFolderPath}'\nYour antivirus software might block or interfere with wrapper folder.\nPlease verify that it is included in the exclusion list!", Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
          }
        }
        else {
          wrapper.Uninstall();
        }
      }
      catch (Exception ex) {
        var message = $"Failed to {operation}: {ex.Message}";
        logger.Log(message, Logger.StateKind.Error);
        MessageBox.Show(message, Updater.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      finally {
        SetControlsState(true);
      }
    }

    private void SetControlsState(bool enabled) {
      refreshTimer.Enabled = enabled;
      if (!enabled) {
        btnInstall.Enabled = installMenuItem.Enabled = uninstallMenuItem.Enabled = false;
        editWrapIniMenuItem.Enabled = btnGenerate.Enabled = generateMenuItem.Enabled = false;
      }
      btnRestartService.Enabled = restartServiceMenuItem.Enabled = enabled;
    }

    private void SavePosition() {
      var bounds = WindowState == FormWindowState.Normal
          ? Bounds
          : RestoreBounds;
      settings.SetValue("Window_X", bounds.X.ToString());
      settings.SetValue("Window_Y", bounds.Y.ToString());
      //settings.SetValue("Window_Width", bounds.Width.ToString());
      settings.SetValue("Window_Height", bounds.Height.ToString());

      //var state = WindowState == FormWindowState.Minimized
      //    ? FormWindowState.Normal
      //    : WindowState;
      //settings.SetValue("Window_State", ((int)state).ToString());
    }

    private void RestorePosition() {
      var x = settings.GetValue("Window_X", -1);
      var y = settings.GetValue("Window_Y", -1);
      var w = Width;// settings.GetValue("Window_Width", -1);
      var h = settings.GetValue("Window_Height", -1);
      bool hasAll = x >= 0 && y >= 0 && w >= 0 && h >= 0;

      Rectangle bounds = new(x, y, w, h);
      bool isVisible = Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(bounds));

      if (hasAll && isVisible) {
        StartPosition = FormStartPosition.Manual;
        Bounds = bounds;
        //var stateValue = settings.GetValue("Window_State", -1);
        //if (stateValue > -1) {
        //  var state = (FormWindowState)stateValue;
        //  if (state != FormWindowState.Minimized) {
        //    WindowState = state;
        //  }
        //}
      }
      else {
        StartPosition = FormStartPosition.CenterScreen;
      }
    }

    private void ModernizeUI() {
      // ── Palette ──────────────────────────────────────────────
      var bgMain      = Color.FromArgb(18,  24,  38);
      var bgPanel     = Color.FromArgb(26,  34,  52);
      var bgCard      = Color.FromArgb(32,  42,  64);
      var accent      = Color.FromArgb(0,  122, 255);
      var accentHov   = Color.FromArgb(0,  100, 220);
      var accentGreen = Color.FromArgb(39, 174,  96);
      var accentGray  = Color.FromArgb(72,  85, 105);
      var border      = Color.FromArgb(50,  65,  90);
      var textPri     = Color.FromArgb(220, 232, 255);
      var textSec     = Color.FromArgb(120, 145, 185);
      var defaultFont = new Font("Segoe UI", 9.5F);

      // ── Form itself ──────────────────────────────────────────
      BackColor       = bgMain;
      ForeColor       = textPri;
      Font            = defaultFont;

      // ── Inject a gradient header banner ──────────────────────
      var pnlHeader = new GradientHeaderPanel {
        Dock      = DockStyle.Top,
        Height    = 52,
        BackColor = bgPanel,
      };
      var lblBanner = new Label {
        Text      = "  🖥  Vertical RDP INET — Remote Desktop Management",
        Font      = new Font("Segoe UI", 10.5F, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Transparent,
        Dock      = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding   = new Padding(8, 0, 0, 0),
      };
      pnlHeader.Controls.Add(lblBanner);

      // Insert header ABOVE everything
      Controls.Add(pnlHeader);
      Controls.SetChildIndex(pnlHeader, 0);

      // ── MenuStrip ────────────────────────────────────────────
      if (mainMenu != null) {
        mainMenu.BackColor = bgPanel;
        mainMenu.ForeColor = textPri;
        mainMenu.Font      = defaultFont;
        mainMenu.Renderer  = new DarkMenuRenderer(accent, bgPanel, textPri);
        foreach (ToolStripMenuItem item in mainMenu.Items) {
          item.ForeColor = textPri;
          StyleDropDownItems(item, bgPanel, accent, textPri);
        }
      }

      // ── Status GroupBox ──────────────────────────────────────
      StyleGroupBox(gbxStatus, bgCard, border, accent, textPri, defaultFont);

      // Status indicator labels (make values pop)
      foreach (var lbl in new[] { lblServiceStateValue, lblWrapperStateValue, lblListenerStateValue }) {
        lbl.Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lbl.BackColor = Color.Transparent;
      }
      foreach (var lbl in new[] { lblServiceState, lblWrapperState, lblListenerState }) {
        lbl.Font      = defaultFont;
        lbl.ForeColor = textSec;
        lbl.BackColor = Color.Transparent;
      }
      txtServiceVersion.BackColor = bgCard;
      txtServiceVersion.ForeColor = textPri;
      txtServiceVersion.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);

      lblWrapperVersion.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
      lblWrapperVersion.ForeColor = textPri;
      lblWrapperVersion.BackColor = Color.Transparent;

      lblSupported.BackColor = Color.Transparent;

      // ── Buttons in status box ─────────────────────────────────
      StyleButton(btnInstall,        accent,      accentHov, Color.White, new Font("Segoe UI", 9.5F, FontStyle.Bold));
      StyleButton(btnGenerate,       accentGreen, Color.FromArgb(30, 150, 80), Color.White, defaultFont);
      StyleButton(btnRestartService, accentGray,  Color.FromArgb(55, 70, 90),  Color.White, defaultFont);

      // ── Settings GroupBox ─────────────────────────────────────
      StyleGroupBox(gbxGeneralSettings, bgCard, border, accent, textPri, defaultFont);

      // Style all checkboxes inside settings
      foreach (var cbx in gbxGeneralSettings.Controls.OfType<CheckBox>()) {
        cbx.Font      = defaultFont;
        cbx.ForeColor = textPri;
        cbx.BackColor = Color.Transparent;
      }

      // ComboBoxes
      foreach (var cb in gbxGeneralSettings.Controls.OfType<ComboBox>()) {
        cb.BackColor  = bgMain;
        cb.ForeColor  = textPri;
        cb.Font       = defaultFont;
        cb.FlatStyle  = FlatStyle.Flat;
      }

      // Labels inside settings
      foreach (var lbl in gbxGeneralSettings.Controls.OfType<Label>()) {
        lbl.Font      = defaultFont;
        lbl.ForeColor = textSec;
        lbl.BackColor = Color.Transparent;
      }

      // NumericUpDowns
      foreach (var nud in gbxGeneralSettings.Controls.OfType<NumericUpDown>()) {
        nud.BackColor = bgMain;
        nud.ForeColor = textPri;
        nud.Font      = defaultFont;
      }

      // ── Log panel ─────────────────────────────────────────────
      txtLog.BackColor = Color.FromArgb(14, 18, 30);
      txtLog.ForeColor = textPri;
      txtLog.Font      = new Font("Cascadia Code", 9F) is var ff && ff != null ? ff : new Font("Consolas", 9.5F);

      // ── Window chrome ─────────────────────────────────────────
      var appArch = Environment.Is64BitProcess ? "x64" : "x86";
      var sysArch = Environment.Is64BitOperatingSystem ? "x64" : "x86";
      Text = $"Vertical RDP INET  v{Updater.CurrentVersion}  [{appArch}]";
    }

    // ── Helper: style a GroupBox ──────────────────────────────
    private static void StyleGroupBox(GroupBox gbx, Color bg, Color border, Color titleColor, Color fg, Font font) {
      gbx.BackColor = bg;
      gbx.ForeColor = titleColor;
      gbx.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
    }

    // ── Helper: style a Button ────────────────────────────────
    private static void StyleButton(Button btn, Color bg, Color hoverBg, Color fg, Font font) {
      btn.FlatStyle  = FlatStyle.Flat;
      btn.FlatAppearance.BorderSize = 0;
      btn.BackColor  = bg;
      btn.ForeColor  = fg;
      btn.Font       = font;
      btn.Cursor     = Cursors.Hand;
      btn.MouseEnter += (s, e) => ((Button)s).BackColor = hoverBg;
      btn.MouseLeave += (s, e) => ((Button)s).BackColor = bg;
    }

    // ── Helper: recursively style drop-down items ─────────────
    private static void StyleDropDownItems(ToolStripMenuItem parent, Color bg, Color accent, Color fg) {
      foreach (ToolStripItem item in parent.DropDownItems) {
        item.BackColor = bg;
        item.ForeColor = fg;
        if (item is ToolStripMenuItem sub)
          StyleDropDownItems(sub, bg, accent, fg);
      }
    }

    // ══════════════════════════════════════════════════════════
    //  Gradient header panel (subtle blue gradient)
    // ══════════════════════════════════════════════════════════
    private class GradientHeaderPanel : Panel {
      protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var br = new LinearGradientBrush(
          ClientRectangle,
          Color.FromArgb(0, 60, 140),
          Color.FromArgb(26, 34, 52),
          LinearGradientMode.Horizontal);
        g.FillRectangle(br, ClientRectangle);
        // bottom border
        using var pen = new Pen(Color.FromArgb(0, 100, 220), 2);
        g.DrawLine(pen, 0, Height - 2, Width, Height - 2);
      }
    }

    // ══════════════════════════════════════════════════════════
    //  Dark menu renderer
    // ══════════════════════════════════════════════════════════
    private class DarkMenuRenderer : ToolStripProfessionalRenderer {
      private readonly Color _accent, _bg, _fg;
      public DarkMenuRenderer(Color accent, Color bg, Color fg) : base() {
        _accent = accent; _bg = bg; _fg = fg;
      }
      protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }
      protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) {
        using var br = new SolidBrush(_bg);
        e.Graphics.FillRectangle(br, e.AffectedBounds);
      }
      protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e) {
        var color = e.Item.Selected ? _accent : _bg;
        using var br = new SolidBrush(color);
        e.Graphics.FillRectangle(br, e.Item.ContentRectangle);
      }
      protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
        e.TextColor = e.Item.Selected ? Color.White : _fg;
        base.OnRenderItemText(e);
      }
      protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e) {
        using var pen = new Pen(Color.FromArgb(50, 65, 90));
        e.Graphics.DrawLine(pen, 0, 3, e.Item.Width, 3);
      }
    }

    private void apiStatusMenuItem_Click(object sender, EventArgs e) {
      try {
        if (statusApiService != null && statusApiService.IsActive) {
          Process.Start(statusApiService.ApiUrl);
        }
        else {
          MessageBox.Show("บริการ REST API ยังไม่ได้เปิดใช้งาน", "Vertical RDP INET", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
      }
      catch (Exception ex) {
        MessageBox.Show("ไม่สามารถเปิดเบราว์เซอร์ได้: " + ex.Message, "Vertical RDP INET", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }
  }
}
