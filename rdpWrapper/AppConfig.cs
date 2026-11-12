using sergiye.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace rdpWrapper {

  internal static class AppConfig {

    private static string ConfigFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rdpWrapper.config");

    private static readonly Dictionary<string, ConfigItem> Defaults = new() {
      { "Username", new ConfigItem("admin", "ชื่อผู้ใช้สำหรับเข้าสู่ระบบ (Username for app login)") },
      { "PasswordHash", new ConfigItem("", "รหัสผ่านสำหรับเข้าสู่ระบบในรูปแบบแฮช (Password hash for app login)") },
      { "AlwaysRequirePassword", new ConfigItem("true", "ถามรหัสผ่านทุกครั้งที่เปิดโปรแกรมหรือกู้คืนจากถาดระบบ (Always prompt for password)") },
      { "ApiPort", new ConfigItem("8765", "พอร์ตสำหรับ REST API ตรวจสอบสถานะ (REST API port for app status)") },
      { "EnableApi", new ConfigItem("true", "เปิดใช้งาน REST API ตรวจสอบสถานะหรือไม่ (Enable REST API for app status)") },
      { "ShowLog", new ConfigItem("true", "แสดงหน้าต่างบันทึกการทำงานหรือไม่ (Show log window)") },
      { "Portable", new ConfigItem("true", "จัดเก็บการตั้งค่าในไฟล์แทนรีจิสทรีของวินโดวส์ (Store settings in file instead of Windows registry)") },
      { "ShowAntivirusWarn", new ConfigItem("true", "แจ้งเตือนเมื่อแอนติไวรัสอาจบล็อกโฟลเดอร์ติดตั้ง (Show warning when antivirus may block installation folder)") },
      { "AddDefenderExclusion", new ConfigItem("true", "เพิ่มการยกเว้นใน Windows Defender อัตโนมัติเมื่อติดตั้ง (Add Windows Defender folder exclusion automatically on install)") },
      { "SetFirewallRule", new ConfigItem("true", "เพิ่มกฎไฟร์วอลล์อัตโนมัติเมื่อเปลี่ยนพอร์ต RDP (Add firewall rule automatically when RDP port is changed)") },
    };

    private static readonly Dictionary<string, string> Values = new();

    static AppConfig() {
      Load();
    }

    private static void Load() {
      Values.Clear();

      if (!File.Exists(ConfigFilePath)) {
        foreach (var kv in Defaults) {
          Values[kv.Key] = kv.Value.Default;
        }
        Save();
        return;
      }

      try {
        foreach (var line in File.ReadAllLines(ConfigFilePath)) {
          var trimmed = line.Trim();
          if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
            continue;

          var eqIndex = trimmed.IndexOf('=');
          if (eqIndex > 0) {
            var key = trimmed.Substring(0, eqIndex).Trim();
            var value = trimmed.Substring(eqIndex + 1).Trim();

            if (Defaults.ContainsKey(key))
              Values[key] = value;
          }
        }

        foreach (var kv in Defaults) {
          if (!Values.ContainsKey(kv.Key))
            Values[kv.Key] = kv.Value.Default;
        }
      }
      catch {
        foreach (var kv in Defaults)
          Values[kv.Key] = kv.Value.Default;
      }
    }

    public static void Save() {
      try {
        var sb = new StringBuilder();
        sb.AppendLine("# ============================================");
        sb.AppendLine("# RDP Wrapper Configuration File");
        sb.AppendLine("# ไฟล์การตั้งค่าสำหรับ RDP Wrapper");
        sb.AppendLine("# ============================================");
        sb.AppendLine("#");
        sb.AppendLine("# ไฟล์นี้อยู่ในโฟลเดอร์เดียวกับไฟล์โปรแกรม (exe)");
        sb.AppendLine("# คุณสามารถแก้ไขค่าต่างๆ ได้โดยตรงในไฟล์นี้");
        sb.AppendLine("# หลังจากแก้ไขให้รีสตาร์ทโปรแกรมเพื่อให้การตั้งค่ามีผล");
        sb.AppendLine("#");

        foreach (var kv in Defaults) {
          var key = kv.Key;
          var desc = kv.Value.Description;
          var current = Values.ContainsKey(key) ? Values[key] : kv.Value.Default;

          sb.AppendLine();
          sb.AppendLine($"# {desc}");
          sb.AppendLine($"{key}={current}");
        }

        sb.AppendLine();
        sb.AppendLine("# ============================================");
        sb.AppendLine("# สิ้นสุดไฟล์การตั้งค่า");
        sb.AppendLine("# End of configuration file");
        sb.AppendLine("# ============================================");

        File.WriteAllText(ConfigFilePath, sb.ToString());
      }
      catch {
      }
    }

    public static string Get(string key) {
      return Values.TryGetValue(key, out var val) ? val : Defaults.ContainsKey(key) ? Defaults[key].Default : "";
    }

    public static void Set(string key, string value) {
      if (Defaults.ContainsKey(key))
        Values[key] = value;
    }

    public static string GetDescription(string key) {
      return Defaults.ContainsKey(key) ? Defaults[key].Description : "";
    }

    public static string HashPassword(string password) {
      if (string.IsNullOrEmpty(password))
        return "";

      using var sha = SHA256.Create();
      var bytes = Encoding.UTF8.GetBytes(password);
      var hash = sha.ComputeHash(bytes);
      var sb = new StringBuilder(hash.Length * 2);
      foreach (var b in hash)
        sb.Append(b.ToString("x2"));
      return sb.ToString();
    }

    public static bool ValidateLogin(string username, string password) {
      var storedUser = Get("Username");
      var storedHash = Get("PasswordHash");

      if (!string.Equals(username, storedUser, StringComparison.OrdinalIgnoreCase))
        return false;

      if (string.IsNullOrEmpty(storedHash))
        return string.IsNullOrEmpty(password);

      return string.Equals(HashPassword(password), storedHash, StringComparison.OrdinalIgnoreCase);
    }

    public static void SetCredentials(string username, string password) {
      Set("Username", username);
      Set("PasswordHash", HashPassword(password));
      Save();
    }

    public static bool AlwaysRequirePassword {
      get => !bool.TryParse(Get("AlwaysRequirePassword"), out var b) || b;
      set {
        Set("AlwaysRequirePassword", value ? "true" : "false");
        Save();
      }
    }

    private class ConfigItem {
      public string Default { get; }
      public string Description { get; }

      public ConfigItem(string defaultValue, string description) {
        Default = defaultValue;
        Description = description;
      }
    }
  }
}