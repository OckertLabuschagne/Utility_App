using GraphQLParser;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Web;
using System.Windows.Forms;
using Utilities.Models.HTTP;
using Utilities.Services;

namespace Utilities.Dialogs
{
    public partial class GetTokenDialog : Form
    {
        public GetTokenDialog()
        {
            InitializeComponent();
            txtSystemUserPassword.Text = Properties.Settings.Default.ClientSecret;
            txtbSystemUserName.Text = Properties.Settings.Default.ClientId;
            txtbBaseURL.Text = Properties.Settings.Default.AccelerateAuthPath;
            txtbDomain.Text = Properties.Settings.Default.Domain;
            txtbClientId.Text = Properties.Settings.Default.SystemUserName;
            txtbClientSecret.Text = Properties.Settings.Default.SystemUserPassword;
            txtbRedirectURL.Text = Properties.Settings.Default.RedirectURL;
            txtbUserAgent.Text = Properties.Settings.Default.UserAgent;
        }

        public string Token => lblToken.Text;

        private void tsbtnGetToken_Click(object sender, EventArgs e)
        {
            lblToken.Text = JWTService.GetToken(txtbBaseURL.Text
                , txtbDomain.Text
                , txtbSystemUserName.Text
                , txtSystemUserPassword.Text
                , txtbUserAgent.Text
                , txtbRedirectURL.Text
                , txtbClientId.Text
                , txtbClientSecret.Text);

            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(lblToken.Text);
            if (jwtSecurityToken != null)
            {
                tsslblUserName.Text = $"{jwtSecurityToken.Claims.ToArray()[1]} {jwtSecurityToken.Claims.First()}";
                tsslblExpirationDate.Text = $"{jwtSecurityToken.ValidTo.ToLocalTime()}";
            }
            OnTokenChanged();
            Properties.Settings.Default.ClientSecret = txtSystemUserPassword.Text;
            Properties.Settings.Default.ClientId = txtbSystemUserName.Text;
            Properties.Settings.Default.AccelerateAuthPath = txtbBaseURL.Text;
            Properties.Settings.Default.Domain = txtbDomain.Text;
            Properties.Settings.Default.SystemUserName = txtbClientId.Text;
            Properties.Settings.Default.SystemUserPassword = txtbClientSecret.Text;
            Properties.Settings.Default.RedirectURL = txtbRedirectURL.Text;
            Properties.Settings.Default.UserAgent= txtbUserAgent.Text;
            Properties.Settings.Default.Save();
        }

        private void tsbtnCopyJWT_Click(object sender, EventArgs e)
        {
            Clipboard.SetData(System.Windows.Forms.DataFormats.Text, lblToken.Text);
        }

        protected virtual void OnTokenChanged()
        {
            TokenChanged?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<EventArgs> TokenChanged;

    }
}
