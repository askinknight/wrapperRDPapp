using sergiye.Common;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace rdpWrapper {

  /// <summary>
  /// หน้าจอล็อกอินก่อนเข้าใช้งานโปรแกรม (Login screen before accessing the application)
  /// ตรวจสอบชื่อผู้ใช้และรหัสผ่านจากไฟล์การตั้งค่าถัดจากโปรแกรม
  /// </summary>
  public partial class LoginForm : Form {

    private readonly ModernTextBox txtUsername;
    private readonly ModernTextBox txtPassword;
    private readonly ModernButton btnLogin;
    private readonly Button btnCancel;
    private readonly Label lblStatus;

    // ── Colour palette ────────────────────────────────────────
    private static readonly Color Bg        = Color.FromArgb(18,  24,  38);
    private static readonly Color Surface   = Color.FromArgb(26,  34,  52);
    private static readonly Color Accent    = Color.FromArgb(0,  122, 255);
    private static readonly Color AccentHov = Color.FromArgb(0,  100, 220);
    private static readonly Color Border    = Color.FromArgb(50,  65,  90);
    private static readonly Color TextPri   = Color.FromArgb(220, 230, 255);
    private static readonly Color TextSec   = Color.FromArgb(120, 140, 175);
    // ─────────────────────────────────────────────────────────

    public LoginForm(bool isUnlock = false) {
      InitializeComponent();

      Text            = isUnlock ? "Vertical RDP INET - ยืนยันรหัสผ่าน" : "Vertical RDP INET";
      Size            = new Size(460, 540);
      MinimumSize     = new Size(460, 540);
      MaximizeBox     = false;
      MinimizeBox     = false;
      FormBorderStyle = FormBorderStyle.None;
      StartPosition   = FormStartPosition.CenterScreen;
      BackColor       = Bg;

      // ── Drag-to-move on title bar ─────────────────────────
      bool dragging  = false;
      Point dragOrig = Point.Empty;
      MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { dragging = true;  dragOrig = e.Location; } };
      MouseUp   += (s, e) => { dragging = false; };
      MouseMove += (s, e) => { if (dragging) Location = new Point(Location.X + e.X - dragOrig.X, Location.Y + e.Y - dragOrig.Y); };

      // ── Close [×] button ─────────────────────────────────
      var btnClose = new Button {
        Text      = "×",
        Font      = new Font("Segoe UI", 15F, FontStyle.Regular),
        ForeColor = TextSec,
        BackColor = Color.Transparent,
        FlatStyle = FlatStyle.Flat,
        Size      = new Size(38, 38),
        Location  = new Point(Width - 50, 10),
        Cursor    = Cursors.Hand,
        TabStop   = false,
      };
      btnClose.FlatAppearance.BorderSize = 0;
      btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 50);
      btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 30, 30);
      btnClose.Click    += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
      btnClose.MouseEnter += (s, e) => ((Button)s).ForeColor = Color.White;
      btnClose.MouseLeave += (s, e) => ((Button)s).ForeColor = TextSec;

      // ── Gradient logo block ───────────────────────────────
      var pnlLogo = new GradientPanel {
        Size      = new Size(460, 180),
        Location  = new Point(0, 0),
      };
      pnlLogo.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragOrig = e.Location; } };
      pnlLogo.MouseUp   += (s, e) => dragging = false;
      pnlLogo.MouseMove += (s, e) => { if (dragging) Location = new Point(Location.X + e.X - dragOrig.X, Location.Y + e.Y - dragOrig.Y); };

      // Icon circle
      var pnlIcon = new Panel {
        Size      = new Size(64, 64),
        Location  = new Point(32, 55),
        BackColor = Color.Transparent,
      };
      pnlIcon.Paint += (s, e) => {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var br = new SolidBrush(Color.FromArgb(80, 255, 255, 255)))
          g.FillEllipse(br, 0, 0, 62, 62);
        // Monitor icon
        var pen = new Pen(Color.White, 2.5f);
        g.DrawRectangle(pen, 10, 14, 44, 28);
        g.DrawLine(pen, 24, 42, 24, 50);
        g.DrawLine(pen, 40, 42, 40, 50);
        g.DrawLine(pen, 18, 50, 46, 50);
        pen.Dispose();
      };

      var lblAppName = new Label {
        Text      = "Vertical RDP INET",
        Font      = new Font("Segoe UI", 20F, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(108, 55),
      };
      var lblSub = new Label {
        Text      = "Remote Desktop Management Console",
        Font      = new Font("Segoe UI", 9.5F),
        ForeColor = Color.FromArgb(180, 210, 255),
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(110, 92),
      };
      var lblSub2 = new Label {
        Text      = "ระบบจัดการ Remote Desktop สำหรับผู้ดูแลระบบ",
        Font      = new Font("Segoe UI", 8.5F),
        ForeColor = Color.FromArgb(140, 170, 220),
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(110, 115),
      };

      pnlLogo.Controls.AddRange(new Control[] { pnlIcon, lblAppName, lblSub, lblSub2 });

      // ── Form card ─────────────────────────────────────────
      var pnlCard = new Panel {
        Size      = new Size(460, 360),
        Location  = new Point(0, 180),
        BackColor = Surface,
      };

      // Top separator line
      var pnlLine = new Panel {
        Size      = new Size(460, 3),
        Location  = new Point(0, 0),
        BackColor = Accent,
      };

      // "เข้าสู่ระบบ" heading
      var lblHeading = new Label {
        Text      = isUnlock ? "ยืนยันรหัสผ่าน / Unlock" : "เข้าสู่ระบบ / Sign In",
        Font      = new Font("Segoe UI", 15F, FontStyle.Bold),
        ForeColor = TextPri,
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(36, 28),
      };

      // ── Username ──
      var lblUser = new Label {
        Text      = "ชื่อผู้ใช้ (Username)",
        Font      = new Font("Segoe UI", 9F),
        ForeColor = TextSec,
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(36, 80),
      };
      txtUsername = new ModernTextBox {
        Location  = new Point(36, 100),
        Size      = new Size(390, 42),
        Placeholder = "กรอกชื่อผู้ใช้...",
        TabIndex  = 0,
      };

      // ── Password ──
      var lblPass = new Label {
        Text      = "รหัสผ่าน (Password)",
        Font      = new Font("Segoe UI", 9F),
        ForeColor = TextSec,
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(36, 160),
      };
      txtPassword = new ModernTextBox {
        Location     = new Point(36, 180),
        Size         = new Size(390, 42),
        Placeholder  = "กรอกรหัสผ่าน...",
        IsPassword   = true,
        TabIndex     = 1,
      };

      // ── Status label ──
      lblStatus = new Label {
        Text      = "",
        Font      = new Font("Segoe UI", 8.5F),
        ForeColor = Color.FromArgb(255, 90, 90),
        BackColor = Color.Transparent,
        Location  = new Point(36, 230),
        Size      = new Size(390, 18),
        Visible   = false,
      };

      // ── Login button ──
      btnLogin = new ModernButton {
        Text     = "  เข้าสู่ระบบ  (Login)",
        Size     = new Size(390, 46),
        Location = new Point(36, 254),
        TabIndex = 2,
      };
      btnLogin.Click += BtnLogin_Click;

      // ── Cancel link ──
      btnCancel = new Button {
        Text      = "ยกเลิก (Cancel)",
        Font      = new Font("Segoe UI", 9F),
        ForeColor = TextSec,
        BackColor = Color.Transparent,
        FlatStyle = FlatStyle.Flat,
        Location  = new Point(166, 308),
        Size      = new Size(130, 28),
        TabIndex  = 3,
        Cursor    = Cursors.Hand,
      };
      btnCancel.FlatAppearance.BorderSize = 0;
      btnCancel.MouseEnter += (s, e) => ((Button)s).ForeColor = Accent;
      btnCancel.MouseLeave += (s, e) => ((Button)s).ForeColor = TextSec;
      btnCancel.Click      += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

      // ── Hint ──
      var hasHash = !string.IsNullOrEmpty(AppConfig.Get("PasswordHash"));
      var lblHint = new Label {
        Text      = hasHash
          ? "ความปลอดภัย: ต้องกรอกรหัสผ่านทุกครั้งเพื่อเข้าใช้งาน"
          : "ค่าเริ่มต้น: username = admin  •  ยังไม่ได้ตั้งรหัสผ่าน (เว้นว่างได้)",
        Font      = new Font("Segoe UI", 8F),
        ForeColor = Color.FromArgb(80, 100, 130),
        BackColor = Color.Transparent,
        TextAlign = ContentAlignment.MiddleCenter,
        Location  = new Point(36, 338),
        Size      = new Size(390, 16),
      };

      pnlCard.Controls.AddRange(new Control[] {
        pnlLine, lblHeading,
        lblUser,  txtUsername,
        lblPass,  txtPassword,
        lblStatus, btnLogin, btnCancel, lblHint
      });

      Controls.AddRange(new Control[] { pnlLogo, pnlCard, btnClose });

      AcceptButton = btnLogin;
      CancelButton = btnCancel;

      txtUsername.Focus();
      txtUsername.SetText(AppConfig.Get("Username") ?? "");
    }

    private void InitializeComponent() {
      // โฟลว์ลีย์เอาท์ถูกจัดการในคอนสตรัคเตอร์แล้ว
    }

    private void BtnLogin_Click(object sender, EventArgs e) {
      var username = txtUsername.GetText().Trim();
      var password = txtPassword.GetText();

      if (string.IsNullOrEmpty(username)) {
        lblStatus.Text    = "⚠  กรุณาระบุชื่อผู้ใช้ (Please enter a username)";
        lblStatus.Visible = true;
        txtUsername.Focus();
        return;
      }

      if (AppConfig.ValidateLogin(username, password)) {
        AppConfig.Set("Username", username);
        AppConfig.Save();
        DialogResult = DialogResult.OK;
      }
      else {
        lblStatus.Text    = "⚠  ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง (Invalid credentials)";
        lblStatus.Visible = true;
        txtPassword.ClearText();
        txtPassword.Focus();
      }
    }

    protected override void OnFormClosing(FormClosingEventArgs e) {
      base.OnFormClosing(e);
    }

    // ══════════════════════════════════════════════════════════
    //  Helper: Rounded gradient panel (logo area)
    // ══════════════════════════════════════════════════════════
    internal class GradientPanel : Panel {
      protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var br = new LinearGradientBrush(
          ClientRectangle,
          Color.FromArgb(0, 80, 180),
          Color.FromArgb(0, 30, 70),
          LinearGradientMode.ForwardDiagonal);
        g.FillRectangle(br, ClientRectangle);

        // subtle bottom glow line
        using var glow = new LinearGradientBrush(
          new Rectangle(0, Height - 3, Width, 3),
          Color.Transparent,
          Color.FromArgb(100, 0, 122, 255),
          LinearGradientMode.Horizontal);
        g.FillRectangle(glow, 0, Height - 3, Width, 3);
      }
    }

    // ══════════════════════════════════════════════════════════
    //  Helper: Modern styled text-box with placeholder & border
    // ══════════════════════════════════════════════════════════
    internal class ModernTextBox : Control {
      private static readonly Color BgNormal  = Color.FromArgb(36, 46, 68);
      private static readonly Color BgFocus   = Color.FromArgb(42, 54, 80);
      private static readonly Color BorderNorm = Color.FromArgb(60, 80, 110);
      private static readonly Color BorderFoc  = Color.FromArgb(0, 122, 255);
      private static readonly Color PlaceColor = Color.FromArgb(80, 100, 135);
      private static readonly Color TextColor  = Color.FromArgb(220, 232, 255);

      private readonly TextBox inner;
      private bool focused;

      public string Placeholder { get; set; } = "";
      public bool   IsPassword  { get; set; }

      public ModernTextBox() {
        inner = new TextBox {
          BorderStyle = BorderStyle.None,
          BackColor   = BgNormal,
          ForeColor   = TextColor,
          Font        = new Font("Segoe UI", 11F),
        };
        inner.GotFocus  += (s, e) => { focused = true;  Invalidate(); };
        inner.LostFocus += (s, e) => { focused = false; Invalidate(); };
        inner.TextChanged += (s, e) => Invalidate();

        Controls.Add(inner);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        BackColor = BgNormal;
        Cursor    = Cursors.IBeam;
      }

      protected override void OnLayout(LayoutEventArgs e) {
        base.OnLayout(e);
        inner.PasswordChar = IsPassword ? '●' : '\0';
        inner.SetBounds(14, (Height - inner.Height) / 2, Width - 28, inner.Height);
      }

      protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); inner.Focus(); }

      protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // background rounded rect
        var bg    = focused ? BgFocus : BgNormal;
        var bord  = focused ? BorderFoc : BorderNorm;
        using (var br = new SolidBrush(bg))
          g.FillRoundedRectangle(br, 0, 0, Width - 1, Height - 1, 8);
        using (var pen = new Pen(bord, focused ? 2f : 1f))
          g.DrawRoundedRectangle(pen, 1, 1, Width - 3, Height - 3, 7);

        // placeholder
        if (!focused && string.IsNullOrEmpty(inner.Text) && !string.IsNullOrEmpty(Placeholder)) {
          using var ph = new SolidBrush(PlaceColor);
          g.DrawString(Placeholder, inner.Font, ph, 15, (Height - inner.Font.Height) / 2f - 1);
        }

        inner.BackColor = bg;
      }

      public void   SetText(string text) => inner.Text = text;
      public string GetText()             => inner.Text;
      public void   ClearText()           => inner.Clear();

      // Let Tab stop work
      protected override bool IsInputKey(Keys key) => key == Keys.Tab || base.IsInputKey(key);
    }

    // ══════════════════════════════════════════════════════════
    //  Helper: Modern styled button with gradient + hover effect
    // ══════════════════════════════════════════════════════════
    internal class ModernButton : Button {
      private bool hovered;
      public ModernButton() {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
        ForeColor = Color.White;
        BackColor = Color.Transparent;
        Cursor    = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
      }
      protected override void OnMouseEnter(EventArgs e) { hovered = true;  Invalidate(); base.OnMouseEnter(e); }
      protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
      protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color c1 = hovered ? Color.FromArgb(0, 100, 220) : Color.FromArgb(0, 122, 255);
        Color c2 = hovered ? Color.FromArgb(0, 60,  160) : Color.FromArgb(0,  80, 200);
        using (var br = new LinearGradientBrush(ClientRectangle, c1, c2, LinearGradientMode.Vertical))
          g.FillRoundedRectangle(br, 0, 0, Width - 1, Height - 1, 10);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
          TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
      }
    }
  }

  // ══════════════════════════════════════════════════════════
  //  Extension helpers for rounded rectangles
  // ══════════════════════════════════════════════════════════
  internal static class GraphicsExtensions {
    public static void FillRoundedRectangle(this Graphics g, Brush br, int x, int y, int w, int h, int r) {
      using var path = GetRoundedPath(x, y, w, h, r);
      g.FillPath(br, path);
    }
    public static void DrawRoundedRectangle(this Graphics g, Pen pen, int x, int y, int w, int h, int r) {
      using var path = GetRoundedPath(x, y, w, h, r);
      g.DrawPath(pen, path);
    }
    private static System.Drawing.Drawing2D.GraphicsPath GetRoundedPath(int x, int y, int w, int h, int r) {
      var path = new System.Drawing.Drawing2D.GraphicsPath();
      path.AddArc(x,         y,         r * 2, r * 2, 180, 90);
      path.AddArc(x + w - r * 2, y,         r * 2, r * 2,  270, 90);
      path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2,    0, 90);
      path.AddArc(x,         y + h - r * 2, r * 2, r * 2,   90, 90);
      path.CloseFigure();
      return path;
    }
  }
}
