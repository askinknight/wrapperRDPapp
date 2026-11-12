using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace rdpWrapper {

  /// <summary>
  /// หน้าต่างจัดการชื่อผู้ใช้และรหัสผ่านสำหรับเข้าสู่โปรแกรม Vertical RDP INET
  /// </summary>
  public class ManageAccountForm : Form {

    private readonly LoginForm.ModernTextBox txtUsername;
    private readonly LoginForm.ModernTextBox txtCurrentPassword;
    private readonly LoginForm.ModernTextBox txtNewPassword;
    private readonly LoginForm.ModernTextBox txtConfirmPassword;
    private readonly CheckBox cbxAlwaysPrompt;
    private readonly Label lblStatus;
    private readonly LoginForm.ModernButton btnSave;
    private readonly Button btnCancel;

    // Palette
    private static readonly Color Bg        = Color.FromArgb(18,  24,  38);
    private static readonly Color Surface   = Color.FromArgb(26,  34,  52);
    private static readonly Color Accent    = Color.FromArgb(0,  122, 255);
    private static readonly Color TextPri   = Color.FromArgb(220, 230, 255);
    private static readonly Color TextSec   = Color.FromArgb(120, 140, 175);

    public ManageAccountForm() {
      Text            = "จัดการรหัสผ่าน - Vertical RDP INET";
      Size            = new Size(480, 620);
      MinimumSize     = new Size(480, 620);
      MaximizeBox     = false;
      MinimizeBox     = false;
      FormBorderStyle = FormBorderStyle.None;
      StartPosition   = FormStartPosition.CenterParent;
      BackColor       = Bg;

      // Drag window
      bool dragging = false;
      Point dragOrig = Point.Empty;
      MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragOrig = e.Location; } };
      MouseUp   += (s, e) => dragging = false;
      MouseMove += (s, e) => { if (dragging) Location = new Point(Location.X + e.X - dragOrig.X, Location.Y + e.Y - dragOrig.Y); };

      // Close [x] button
      var btnClose = new Button {
        Text      = "×",
        Font      = new Font("Segoe UI", 15F, FontStyle.Regular),
        ForeColor = TextSec,
        BackColor = Color.Transparent,
        FlatStyle = FlatStyle.Flat,
        Size      = new Size(38, 38),
        Location  = new Point(Width - 48, 10),
        Cursor    = Cursors.Hand,
        TabStop   = false,
      };
      btnClose.FlatAppearance.BorderSize = 0;
      btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 50);
      btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

      // Header panel
      var pnlHeader = new LoginForm.GradientPanel {
        Size     = new Size(480, 110),
        Location = new Point(0, 0),
      };
      pnlHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragOrig = e.Location; } };
      pnlHeader.MouseUp   += (s, e) => dragging = false;
      pnlHeader.MouseMove += (s, e) => { if (dragging) Location = new Point(Location.X + e.X - dragOrig.X, Location.Y + e.Y - dragOrig.Y); };

      var lblHeaderTitle = new Label {
        Text      = "🔑  จัดการผู้ใช้และรหัสผ่าน (Account)",
        Font      = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(28, 28),
      };
      var lblHeaderSub = new Label {
        Text      = "ตั้งค่ารหัสผ่านสำหรับการเข้าใช้งานโปรแกรม Vertical RDP INET",
        Font      = new Font("Segoe UI", 9F),
        ForeColor = Color.FromArgb(190, 215, 255),
        BackColor = Color.Transparent,
        AutoSize  = true,
        Location  = new Point(32, 62),
      };
      pnlHeader.Controls.AddRange(new Control[] { lblHeaderTitle, lblHeaderSub });

      // Card body
      var pnlCard = new Panel {
        Size      = new Size(480, 510),
        Location  = new Point(0, 110),
        BackColor = Surface,
      };

      var pnlLine = new Panel {
        Size      = new Size(480, 3),
        Location  = new Point(0, 0),
        BackColor = Accent,
      };

      int y = 20;

      // ── Username ──
      var lblUser = new Label {
        Text      = "ชื่อผู้ใช้ (Username)",
        Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = TextSec,
        Location  = new Point(35, y),
        AutoSize  = true,
      };
      y += 24;
      txtUsername = new LoginForm.ModernTextBox {
        Location    = new Point(35, y),
        Size        = new Size(410, 38),
        Placeholder = "ชื่อผู้ใช้ เช่น admin",
        TabIndex    = 0,
      };
      txtUsername.SetText(AppConfig.Get("Username") ?? "admin");
      y += 50;

      // ── Current Password ──
      var hasCurrentHash = !string.IsNullOrEmpty(AppConfig.Get("PasswordHash"));
      var lblCurrPass = new Label {
        Text      = "รหัสผ่านเดิม (Current Password)" + (hasCurrentHash ? " *" : " (ยังไม่ได้ตั้งค่า)"),
        Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = TextSec,
        Location  = new Point(35, y),
        AutoSize  = true,
      };
      y += 24;
      txtCurrentPassword = new LoginForm.ModernTextBox {
        Location    = new Point(35, y),
        Size        = new Size(410, 38),
        Placeholder = hasCurrentHash ? "กรอกรหัสผ่านปัจจุบันเพื่อยืนยัน" : "ยังไม่มีรหัสผ่านเดิม (เว้นว่างได้)",
        IsPassword  = true,
        TabIndex    = 1,
      };
      y += 50;

      // ── New Password ──
      var lblNewPass = new Label {
        Text      = "รหัสผ่านใหม่ (New Password)",
        Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = TextSec,
        Location  = new Point(35, y),
        AutoSize  = true,
      };
      y += 24;
      txtNewPassword = new LoginForm.ModernTextBox {
        Location    = new Point(35, y),
        Size        = new Size(410, 38),
        Placeholder = "กรอกรหัสผ่านใหม่ที่ต้องการตั้ง",
        IsPassword  = true,
        TabIndex    = 2,
      };
      y += 50;

      // ── Confirm New Password ──
      var lblConfirm = new Label {
        Text      = "ยืนยันรหัสผ่านใหม่ (Confirm Password)",
        Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = TextSec,
        Location  = new Point(35, y),
        AutoSize  = true,
      };
      y += 24;
      txtConfirmPassword = new LoginForm.ModernTextBox {
        Location    = new Point(35, y),
        Size        = new Size(410, 38),
        Placeholder = "กรอกรหัสผ่านใหม่อีกครั้งให้ตรงกัน",
        IsPassword  = true,
        TabIndex    = 3,
      };
      y += 50;

      // ── Always Prompt Checkbox ──
      cbxAlwaysPrompt = new CheckBox {
        Text      = "บังคับถามรหัสผ่านทุกครั้งที่เปิดโปรแกรมหรือกู้คืนจากถาดระบบ",
        Font      = new Font("Segoe UI", 9F),
        ForeColor = TextPri,
        Location  = new Point(35, y),
        Size      = new Size(410, 24),
        Checked   = AppConfig.AlwaysRequirePassword,
        TabIndex  = 4,
        Cursor    = Cursors.Hand,
      };
      y += 32;

      // ── Status Label ──
      lblStatus = new Label {
        Text      = "",
        Font      = new Font("Segoe UI", 8.5F),
        ForeColor = Color.FromArgb(255, 90, 90),
        Location  = new Point(35, y),
        Size      = new Size(410, 20),
        Visible   = false,
      };
      y += 24;

      // ── Save Button ──
      btnSave = new LoginForm.ModernButton {
        Text     = "💾  บันทึกข้อมูล (Save Changes)",
        Location = new Point(35, y),
        Size     = new Size(410, 44),
        TabIndex = 5,
      };
      btnSave.Click += BtnSave_Click;
      y += 52;

      // ── Cancel Button ──
      btnCancel = new Button {
        Text      = "ยกเลิก (Cancel)",
        Font      = new Font("Segoe UI", 9F),
        ForeColor = TextSec,
        BackColor = Color.Transparent,
        FlatStyle = FlatStyle.Flat,
        Location  = new Point(175, y),
        Size      = new Size(130, 28),
        TabIndex  = 6,
        Cursor    = Cursors.Hand,
      };
      btnCancel.FlatAppearance.BorderSize = 0;
      btnCancel.MouseEnter += (s, e) => ((Button)s).ForeColor = Accent;
      btnCancel.MouseLeave += (s, e) => ((Button)s).ForeColor = TextSec;
      btnCancel.Click      += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

      pnlCard.Controls.AddRange(new Control[] {
        pnlLine,
        lblUser, txtUsername,
        lblCurrPass, txtCurrentPassword,
        lblNewPass, txtNewPassword,
        lblConfirm, txtConfirmPassword,
        cbxAlwaysPrompt,
        lblStatus,
        btnSave, btnCancel
      });

      Controls.AddRange(new Control[] { pnlHeader, pnlCard, btnClose });

      AcceptButton = btnSave;
      CancelButton = btnCancel;
    }

    private void BtnSave_Click(object sender, EventArgs e) {
      var username = txtUsername.GetText().Trim();
      var currentPassword = txtCurrentPassword.GetText();
      var newPassword = txtNewPassword.GetText();
      var confirmPassword = txtConfirmPassword.GetText();

      if (string.IsNullOrEmpty(username)) {
        ShowError("กรุณาระบุชื่อผู้ใช้ (Please enter a username)");
        txtUsername.Focus();
        return;
      }

      var currentHash = AppConfig.Get("PasswordHash");
      if (!string.IsNullOrEmpty(currentHash)) {
        if (!AppConfig.ValidateLogin(AppConfig.Get("Username"), currentPassword)) {
          ShowError("รหัสผ่านเดิมไม่ถูกต้อง (Current password is incorrect)");
          txtCurrentPassword.Focus();
          return;
        }
      }

      if (newPassword != confirmPassword) {
        ShowError("รหัสผ่านใหม่และการยืนยันรหัสผ่านไม่ตรงกัน (Passwords do not match)");
        txtConfirmPassword.Focus();
        return;
      }

      if (string.IsNullOrEmpty(newPassword)) {
        var warnResult = MessageBox.Show(this,
          "คุณกำลังตั้งค่าให้ไม่มีรหัสผ่าน (เว้นว่าง)\nต้องการดำเนินการต่อหรือไม่?",
          "ยืนยันการตั้งค่า", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (warnResult != DialogResult.Yes) {
          txtNewPassword.Focus();
          return;
        }
      }

      try {
        AppConfig.SetCredentials(username, newPassword);
        AppConfig.AlwaysRequirePassword = cbxAlwaysPrompt.Checked;

        MessageBox.Show(this,
          $"บันทึกข้อมูลเรียบร้อยแล้ว!\n\nชื่อผู้ใช้: {username}\nในการเปิดใช้งานครั้งต่อไปจะต้องใช้รหัสผ่านใหม่นี้",
          "Vertical RDP INET", MessageBoxButtons.OK, MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
      }
      catch (Exception ex) {
        ShowError("เกิดข้อผิดพลาดในการบันทึก: " + ex.Message);
      }
    }

    private void ShowError(string msg) {
      lblStatus.Text = "⚠ " + msg;
      lblStatus.Visible = true;
    }
  }
}

