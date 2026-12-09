using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace HoaTieu
{
    static class Program
    {
        public const string AppUrl = "https://jonytruonglam-maker.github.io/gofa-cam/";
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        static readonly Color Brand = ColorTranslator.FromHtml("#0B6D72");
        const string HideBannerJs = "(function(){if(location.hostname.indexOf('script.google.com')<0)return;" +
            "function add(){try{if(document.getElementById('app-hide'))return;" +
            "var r=document.head||document.documentElement;if(!r)return;" +
            "var s=document.createElement('style');s.id='app-hide';" +
            "s.textContent='#warning,#warning-bar-table>tbody>tr:first-child{display:none!important}html,body{background:#0B6D72!important}';" +
            "r.appendChild(s);}catch(e){}}" +
            "document.addEventListener('DOMContentLoaded',add);add();})();";

        readonly WebView2 web = new WebView2();
        readonly Panel chao = new Panel();
        readonly PictureBox logo = new PictureBox();
        bool daTat = false;

        public MainForm()
        {
            Text = "Hoa Tiêu";
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1280, 820);
            MinimumSize = new Size(400, 500);
            BackColor = Brand;

            web.Dock = DockStyle.Fill;
            web.DefaultBackgroundColor = Brand;

            chao.Dock = DockStyle.Fill;
            chao.BackColor = Brand;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Size = new Size(180, 180);
            try { logo.Image = new Bitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream("splash.png")); } catch { }
            chao.Controls.Add(logo);
            chao.Resize += (s, e) => CanhGiua();
            CanhGiua();

            Controls.Add(web);
            Controls.Add(chao);
            chao.BringToFront();

            var t = new Timer { Interval = 15000 };
            t.Tick += (s, e) => { t.Stop(); TatChao(); };
            t.Start();

            Load += async (s, e) => await InitAsync();
        }

        void CanhGiua()
        {
            logo.Left = (chao.ClientSize.Width - logo.Width) / 2;
            logo.Top = (chao.ClientSize.Height - logo.Height) / 2;
        }

        void TatChao()
        {
            if (daTat) return;
            daTat = true;
            chao.Visible = false;
            chao.Dispose();
        }

        async Task InitAsync()
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HoaTieu", "WebView2");
                var env = await CoreWebView2Environment.CreateAsync(null, dir);
                await web.EnsureCoreWebView2Async(env);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                if (MessageBox.Show("Máy chưa có Microsoft Edge WebView2. Bấm OK để tải về (miễn phí), cài xong mở lại Hoa Tiêu.", "Hoa Tiêu", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    MoNgoai("https://go.microsoft.com/fwlink/p/?LinkId=2124703");
                Close();
                return;
            }

            var core = web.CoreWebView2;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            await core.AddScriptToExecuteOnDocumentCreatedAsync(HideBannerJs);
            core.DOMContentLoaded += async (s, e) => { try { await core.ExecuteScriptAsync(HideBannerJs); } catch { } };

            core.PermissionRequested += (s, e) =>
            {
                var k = e.PermissionKind;
                if (k == CoreWebView2PermissionKind.Geolocation || k == CoreWebView2PermissionKind.Camera ||
                    k == CoreWebView2PermissionKind.ClipboardRead || k == CoreWebView2PermissionKind.Notifications)
                    e.State = CoreWebView2PermissionState.Allow;
            };

            core.NewWindowRequested += (s, e) =>
            {
                e.Handled = true;
                try
                {
                    var host = new Uri(e.Uri).Host;
                    if (host.EndsWith("google.com") || host.EndsWith("googleusercontent.com") || host.EndsWith("github.io")) core.Navigate(e.Uri);
                    else MoNgoai(e.Uri);
                }
                catch { }
            };

            core.NavigationStarting += (s, e) =>
            {
                var u = e.Uri ?? "";
                if (u.StartsWith("http") || u.StartsWith("data:") || u.StartsWith("about:")) return;
                e.Cancel = true;
                MoNgoai(u);
            };

            core.NavigationCompleted += async (s, e) =>
            {
                if (!e.IsSuccess && e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled)
                {
                    core.NavigateToString(OfflineHtml());
                    TatChao();
                    return;
                }
                if (e.IsSuccess) { await Task.Delay(500); TatChao(); }
            };

            core.Navigate(Program.AppUrl);
        }

        static void MoNgoai(string uri)
        {
            try { Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true }); } catch { }
        }

        static string OfflineHtml()
        {
            return "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width\"></head>" +
                "<body style=\"margin:0;background:#0B6D72;color:#fff;font-family:Segoe UI,Arial;display:flex;align-items:center;justify-content:center;height:100vh;text-align:center\">" +
                "<div><div style=\"font-size:56px\">📡</div><h2>Không có kết nối mạng</h2><p>Kiểm tra wifi / 4G rồi thử lại.</p>" +
                "<a href=\"" + Program.AppUrl + "\" style=\"display:inline-block;margin-top:10px;padding:12px 26px;background:#2EC4B6;color:#fff;border-radius:24px;text-decoration:none;font-weight:700\">Thử lại</a></div></body></html>";
        }
    }
}
