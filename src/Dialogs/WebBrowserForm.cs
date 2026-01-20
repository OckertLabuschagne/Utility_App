using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Utilities.Dialogs
{
    public partial class WebBrowserForm : Form
    {
        private bool _getToken;

        public string Token { get; protected set; }
        public WebBrowserForm()
        {
            InitializeComponent();
        }

        private void tsbtnBrowse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tstxtbUrl.Text))
                return;
            webView21.Source = new Uri(tstxtbUrl.Text);
        }

        private async void webView21_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            var cookies = await webView21.CoreWebView2.CookieManager.GetCookiesAsync("https://accelerate-dev1.ehs.dev/");
            if(cookies != null)
            {
                var cookie = cookies.Where(c => c.Name == "accelerate.jwt").FirstOrDefault();
                Token = cookie?.Value;
                OnTokenChanged();
            }
        }

        private void tsbtnVelocity_Click(object sender, EventArgs e)
        {
            tstxtbUrl.Text = "https://accelerate-dev1.ehs.dev/";
            webView21.Source = new Uri(tstxtbUrl.Text);
        }

        private void tsbtnGetToken_Click(object sender, EventArgs e)
        {
            tstxtbUrl.Text = "https://hub.ehs.dev/api/token";
            webView21.Source = new Uri(tstxtbUrl.Text);
            _getToken = true;
        }

        private void WebBrowserForm_Resize(object sender, EventArgs e)
        {
            tstxtbUrl.Width = this.Width - 300;
        }

        protected virtual void OnTokenChanged()
        {
            TokenChanged?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<EventArgs> TokenChanged;
    }
}
