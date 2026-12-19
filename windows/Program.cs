using System.Reflection;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace RDBPdfViewer;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(args.Length > 0 ? args[0] : null));
    }
}

internal sealed class MainForm : Form
{
    private readonly WebView2 _webView = new() { Dock = DockStyle.Fill, Visible = false };
    private readonly Panel _splash = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(11, 74, 51) };
    private readonly string? _initialPdf;

    public MainForm(string? initialPdf)
    {
        _initialPdf = initialPdf;
        Text = "RDB PDF Viewer";
        Width = 1280;
        Height = 860;
        MinimumSize = new Size(860, 600);
        StartPosition = FormStartPosition.CenterScreen;
        var splashLabel = new Label
        {
            Text = "RDB PDF Viewer",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        _splash.Controls.Add(splashLabel);
        Controls.Add(_webView);
        Controls.Add(_splash);
        _splash.BringToFront();
        Load += async (_, _) =>
        {
            try { await InitializeAsync(); }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "RDB PDF Viewer could not start.\n\n" + ex.Message,
                    "RDB PDF Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        };
    }

    private async Task InitializeAsync()
    {
        var userData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RDBPdfViewer", "WebView2");
        Directory.CreateDirectory(userData);
        var env = await CoreWebView2Environment.CreateAsync(null, userData);
        await _webView.EnsureCoreWebView2Async(env);

        var core = _webView.CoreWebView2;
        core.Settings.AreDefaultContextMenusEnabled = true;
        core.Settings.IsStatusBarEnabled = false;
        core.NewWindowRequested += (_, e) =>
        {
            e.Handled = true;
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri)
                {
                    UseShellExecute = true
                });
            }
            catch { }
        };

        // NavigateToString has a size limit and our bundled viewer is larger,
        // so write the embedded page to AppData and navigate to the file.
        string appDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RDBPdfViewer");
        Directory.CreateDirectory(appDir);
        string indexPath = Path.Combine(appDir, "index.html");
        string html = ReadEmbeddedHtml();
        if (!File.Exists(indexPath) || new FileInfo(indexPath).Length != System.Text.Encoding.UTF8.GetByteCount(html))
        {
            await File.WriteAllTextAsync(indexPath, html);
        }
        core.NavigationCompleted += async (_, e) =>
        {
            if (e.IsSuccess)
            {
                _webView.Visible = true;
                _splash.Visible = false;
                if (!string.IsNullOrWhiteSpace(_initialPdf) && File.Exists(_initialPdf))
                {
                    await OpenPdfAsync(_initialPdf);
                }
            }
        };
        core.Navigate(new Uri(indexPath).AbsoluteUri);
    }

    private static string ReadEmbeddedHtml()
    {
        var asm = Assembly.GetExecutingAssembly();
        string name = asm.GetManifestResourceNames()
            .First(n => n.EndsWith("index.html", StringComparison.OrdinalIgnoreCase));
        using var stream = asm.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private async Task OpenPdfAsync(string path)
    {
        try
        {
            byte[] bytes = await File.ReadAllBytesAsync(path);
            string base64 = Convert.ToBase64String(bytes);
            string fileName = System.Text.Json.JsonSerializer.Serialize(Path.GetFileName(path));
            string script = $$"""
                (() => {
                  const b64 = "{{base64}}";
                  const bin = atob(b64);
                  const bytes = new Uint8Array(bin.length);
                  for (let i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
                  const file = new File([bytes], {{fileName}}, { type: "application/pdf" });
                  const input = document.querySelector('input[type="file"]');
                  if (input) {
                    const dt = new DataTransfer();
                    dt.items.add(file);
                    input.files = dt.files;
                    input.dispatchEvent(new Event("change", { bubbles: true }));
                  }
                })();
                """;
            await _webView.CoreWebView2.ExecuteScriptAsync(script);
        }
        catch { }
    }
}
