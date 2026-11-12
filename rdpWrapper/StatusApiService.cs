using sergiye.Common;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace rdpWrapper {

  /// <summary>
  /// บริการ REST API สำหรับตรวจสอบสถานะของ Vertical RDP INET
  /// ให้บริการผ่าน HTTP เช่น http://localhost:8765/api/status
  /// </summary>
  internal class StatusApiService : IDisposable {

    public const string AppName = "Vertical RDP INET";

    private readonly Wrapper wrapper;
    private readonly Logger logger;
    private readonly Func<string> customStatusProvider;
    private readonly DateTime startTime = DateTime.Now;

    private HttpListener listener;
    private Thread listenerThread;
    private volatile bool isRunning;

    public int Port { get; private set; } = 8765;
    public string ApiUrl => $"http://localhost:{Port}/api/status";
    public bool IsActive => isRunning;

    public StatusApiService(Wrapper wrapper, Logger logger, Func<string> customStatusProvider = null) {
      this.wrapper = wrapper;
      this.logger = logger;
      this.customStatusProvider = customStatusProvider;
    }

    /// <summary>
    /// เริ่มต้นการทำงานของ HTTP API Server
    /// </summary>
    public void Start(int preferredPort = 8765) {
      if (isRunning)
        return;

      var currentPort = preferredPort;
      const int maxAttempts = 10;

      for (var attempt = 0; attempt < maxAttempts; attempt++) {
        try {
          listener = new HttpListener();
          listener.Prefixes.Add($"http://+:{currentPort}/");
          listener.Start();

          Port = currentPort;
          isRunning = true;

          listenerThread = new Thread(ListenLoop) {
            IsBackground = true,
            Name = "StatusApiServiceWorker"
          };
          listenerThread.Start();

          logger?.Log($"[API] เริ่มต้น REST API ตรวจสอบสถานะแล้วที่: {ApiUrl}", Logger.StateKind.Info);
          return;
        }
        catch (Exception ex) {
          listener?.Close();
          listener = null;
          currentPort++;
          if (attempt == maxAttempts - 1) {
            logger?.Log($"[API] ไม่สามารถเริ่มต้น REST API ได้: {ex.Message}", Logger.StateKind.Error);
          }
        }
      }
    }

    private void ListenLoop() {
      while (isRunning && listener != null && listener.IsListening) {
        try {
          var context = listener.GetContext();
          ThreadPool.QueueUserWorkItem(_ => ProcessRequest(context));
        }
        catch (HttpListenerException) {
          // เกิดเมื่อ listener ถูกปิด ข้ามได้
          break;
        }
        catch (ObjectDisposedException) {
          break;
        }
        catch (Exception ex) {
          logger?.Log($"[API] ข้อผิดพลาดในการรับคำขอ: {ex.Message}", Logger.StateKind.Error);
        }
      }
    }

    private void ProcessRequest(HttpListenerContext context) {
      try {
        var req = context.Request;
        var resp = context.Response;

        // รองรับ CORS สำหรับ Dashboard หรือเครื่องมือภายนอก
        resp.Headers["Access-Control-Allow-Origin"] = "*";
        resp.Headers["Access-Control-Allow-Methods"] = "GET, OPTIONS";
        resp.Headers["Access-Control-Allow-Headers"] = "Content-Type";

        if (string.Equals(req.HttpMethod, "OPTIONS", StringComparison.OrdinalIgnoreCase)) {
          resp.StatusCode = (int)HttpStatusCode.NoContent;
          resp.Close();
          return;
        }

        var path = req.Url.AbsolutePath.ToLowerInvariant().TrimEnd('/');
        if (string.IsNullOrEmpty(path))
          path = "/";

        string responseJson;

        switch (path) {
          case "/api/health":
            responseJson = "{\"status\":\"ok\",\"app\":\"" + EscapeJson(AppName) + "\"}";
            break;

          case "/api/ping":
            responseJson = "{\"pong\":true}";
            break;

          case "/api/status":
          case "/status":
          case "/":
          default:
            responseJson = customStatusProvider != null ? customStatusProvider() : BuildDefaultStatusJson();
            break;
        }

        var buffer = Encoding.UTF8.GetBytes(responseJson);
        resp.ContentType = "application/json; charset=utf-8";
        resp.ContentLength64 = buffer.Length;
        resp.StatusCode = (int)HttpStatusCode.OK;

        using (var output = resp.OutputStream) {
          output.Write(buffer, 0, buffer.Length);
        }
      }
      catch {
        // จัดการข้อผิดพลาดเงียบๆ เพื่อไม่ให้รบกวนเธรดอื่น
      }
      finally {
        try {
          context.Response.Close();
        }
        catch { }
      }
    }

    /// <summary>
    /// สร้างข้อมูลสถานะ JSON ของระบบ
    /// </summary>
    public string BuildDefaultStatusJson() {
      var sb = new StringBuilder();

      var wrapperState = wrapper != null ? wrapper.CheckWrapperInstalled() : WrapperInstalledState.Unknown;
      var serviceState = wrapper != null ? wrapper.GetServiceState() : null;
      var isListening = WinStationHelper.IsListenerWorking();

      string wrapperVersion = "N/A";
      if (wrapper != null && !string.IsNullOrEmpty(wrapper.WrapperPath) && File.Exists(wrapper.WrapperPath)) {
        try {
          var vi = FileVersionInfo.GetVersionInfo(wrapper.WrapperPath);
          wrapperVersion = Wrapper.GetVersionString(vi);
        }
        catch { }
      }

      string termSrvVersion = "N/A";
      if (wrapper != null && !string.IsNullOrEmpty(wrapper.TermSrvFile) && File.Exists(wrapper.TermSrvFile)) {
        try {
          var vi = FileVersionInfo.GetVersionInfo(wrapper.TermSrvFile);
          termSrvVersion = Wrapper.GetVersionString(vi);
        }
        catch { }
      }

      var uptimeSec = (int)(DateTime.Now - startTime).TotalSeconds;

      sb.Append("{\n");
      sb.Append("  \"app\": \"" + EscapeJson(AppName) + "\",\n");
      sb.Append("  \"version\": \"" + EscapeJson(Updater.CurrentVersion ?? "2.11") + "\",\n");
      sb.Append("  \"status\": \"ok\",\n");
      sb.Append("  \"timestamp\": \"" + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz") + "\",\n");
      sb.Append("  \"uptimeSeconds\": " + uptimeSec + ",\n");
      sb.Append("  \"system\": {\n");
      sb.Append("    \"osVersion\": \"" + EscapeJson(Environment.OSVersion.VersionString) + "\",\n");
      sb.Append("    \"is64BitOs\": " + (Environment.Is64BitOperatingSystem ? "true" : "false") + ",\n");
      sb.Append("    \"is64BitProcess\": " + (Environment.Is64BitProcess ? "true" : "false") + "\n");
      sb.Append("  },\n");

      // ส่วนของบริการ TermService
      sb.Append("  \"service\": {\n");
      sb.Append("    \"name\": \"TermService\",\n");
      sb.Append("    \"status\": \"" + EscapeJson(serviceState?.ToString() ?? "Unknown") + "\",\n");
      sb.Append("    \"isRunning\": " + (serviceState == System.ServiceProcess.ServiceControllerStatus.Running ? "true" : "false") + ",\n");
      sb.Append("    \"termsrvVersion\": \"" + EscapeJson(termSrvVersion) + "\"\n");
      sb.Append("  },\n");

      // ส่วนของ Wrapper
      sb.Append("  \"wrapper\": {\n");
      sb.Append("    \"state\": \"" + EscapeJson(wrapperState.ToString()) + "\",\n");
      sb.Append("    \"isInstalled\": " + (wrapperState == WrapperInstalledState.TermWrap || wrapperState == WrapperInstalledState.RdpWrap ? "true" : "false") + ",\n");
      sb.Append("    \"version\": \"" + EscapeJson(wrapperVersion) + "\",\n");
      sb.Append("    \"wrapperPath\": \"" + EscapeJson(wrapper?.WrapperPath ?? "") + "\"\n");
      sb.Append("  },\n");

      // ส่วนของ Listener (พอร์ต)
      int port = wrapper?.RdpPort ?? 3389;
      sb.Append("  \"listener\": {\n");
      sb.Append("    \"isListening\": " + (isListening ? "true" : "false") + ",\n");
      sb.Append("    \"status\": \"" + (isListening ? "Listening" : "Not listening") + "\",\n");
      sb.Append("    \"port\": " + port + "\n");
      sb.Append("  },\n");

      // การตั้งค่าปัจจุบัน
      sb.Append("  \"settings\": {\n");
      sb.Append("    \"allowRemoteDesktop\": " + (wrapper?.AllowTsConnections == true ? "true" : "false") + ",\n");
      sb.Append("    \"singleSessionPerUser\": " + (wrapper?.SingleSessionPerUser == true ? "true" : "false") + ",\n");
      sb.Append("    \"dontDisplayLastUser\": " + (wrapper?.DontDisplayLastUser == true ? "true" : "false") + ",\n");
      sb.Append("    \"maxConnections\": " + (wrapper?.MaximumConnectionsAllowed ?? 999999) + ",\n");
      sb.Append("    \"rdpPort\": " + port + "\n");
      sb.Append("  },\n");

      sb.Append("  \"api\": {\n");
      sb.Append("    \"port\": " + Port + ",\n");
      sb.Append("    \"endpoint\": \"" + ApiUrl + "\"\n");
      sb.Append("  }\n");
      sb.Append("}");

      return sb.ToString();
    }

    private static string EscapeJson(string s) {
      if (string.IsNullOrEmpty(s))
        return "";
      return s.Replace("\\", "\\\\")
              .Replace("\"", "\\\"")
              .Replace("\r", "\\r")
              .Replace("\n", "\\n")
              .Replace("\t", "\\t");
    }

    public void Stop() {
      isRunning = false;
      try {
        listener?.Stop();
        listener?.Close();
      }
      catch { }
      listener = null;
    }

    public void Dispose() {
      Stop();
    }
  }
}

