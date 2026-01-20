using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IdentityModel.Tokens.Jwt;
using Utilities.Models;
using System.Text.Json;
using Utilities.Services;
using IdentityModel;

namespace Utilities.Dialogs
{
    public partial class ContainerForm : Form
    {
        public string Token { get; set; }
        public bool TokenIsValid { get; protected set; }
        private FormWindowState _childWindowState = FormWindowState.Normal;
        public List<SharedVariable> Variables { get; protected set; }

        string _baseURL
            , _domain
            , _systemUserName
            , _systemUserPassword
            , _userAgent
            , _redirectURL
            , _clientId
            , _clientSecret;

        public ContainerForm()
        {
            InitializeComponent();
            if (string.IsNullOrEmpty(Properties.Settings.Default.Variables))
            {
                Variables = new List<SharedVariable>();
            }
            else
            {
                Variables = JsonSerializer.Deserialize<List<SharedVariable>>(Properties.Settings.Default.Variables);
            }
            if(! string.IsNullOrEmpty(Properties.Settings.Default.AccelerateAuthPath))
            {
                _systemUserPassword = Properties.Settings.Default.ClientSecret;
                _systemUserName = Properties.Settings.Default.ClientId;
                _baseURL = Properties.Settings.Default.AccelerateAuthPath;
                _domain = Properties.Settings.Default.Domain;
                _clientId = Properties.Settings.Default.SystemUserName;
                _clientSecret = Properties.Settings.Default.SystemUserPassword;
                _redirectURL = Properties.Settings.Default.RedirectURL;
                _userAgent = Properties.Settings.Default.UserAgent;
            }
        }

        public void GetToken()
        {
            if(string.IsNullOrEmpty(_clientId))
            {
                var dialog = new frmAccelerateCredentials();
                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    _clientId = dialog.SystemUserName;
                    _clientSecret= dialog.SystemUserPassword;
                    _baseURL= dialog.BaseURL;
                    _redirectURL= dialog.RedirectURL;
                    _userAgent = dialog.UserAgent;
                    Properties.Settings.Default.AccelerateAuthPath = _baseURL;
                    Properties.Settings.Default.ClientId = _clientId;
                    Properties.Settings.Default.ClientSecret = _clientSecret;
                    Properties.Settings.Default.RedirectURL = _redirectURL;
                    Properties.Settings.Default.UserAgent = _userAgent;
                    Properties.Settings.Default.Save();
                }
            }

            if(string.IsNullOrEmpty(_clientId))
            {
                var dialog = new frmLogin();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _systemUserName = dialog.UserName;
                    _systemUserPassword = dialog.Password;
                    _domain = dialog.Domain;
                    Properties.Settings.Default.Domain = _domain;
                    Properties.Settings.Default.SystemUserName = _systemUserName;
                    Properties.Settings.Default.SystemUserPassword = _systemUserPassword;
                    Properties.Settings.Default.Save();
                }
            }
            if(!TokenIsValid)
            {
                Token = JWTService.GetToken(_baseURL
            , _domain
            , _systemUserName
            , _systemUserPassword
            , _userAgent
            , _redirectURL
            , _clientId
            , _clientSecret);
            }
        }

        private void tsbtnAddQuery_Click(object sender, EventArgs e)
        {
            var queryForm = new QueryForm()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            queryForm.Show();
        }

        private void tcbtnAddGraphQl_Click(object sender, EventArgs e)
        {
            var graphQlForm = new GraphQLClientForm()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            if (graphQlForm != null)
            {
                graphQlForm.Show();
                graphQlForm.Token = Token;
            }
        }

        private void tsbtnLogFileViewer_Click(object sender, EventArgs e)
        {
            var logFileViewer = new LogFileAnalyzer()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            logFileViewer.Show();
        }

        private void tsbtnTextUtilities_Click(object sender, EventArgs e)
        {
            var dialog = new TextUtilities()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnCodeCoverage_Click(object sender, EventArgs e)
        {
            var dialog = new CodeCoverage()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnOpenLogFileViewer_Click(object sender, EventArgs e)
        {
            var dialog = new JsonLogFileViewer()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnOpenBrowser_Click(object sender, EventArgs e)
        {
            var dialog = new WebBrowserForm()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.TokenChanged += Dialog_TokenChanged;   
            dialog.Show();
        }

        private void Dialog_TokenChanged(object sender, EventArgs e)
        {
            if (sender is WebBrowserForm)
            {
                Token = (sender as WebBrowserForm).Token;
                if (Token != null)
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var token = tokenHandler.ReadToken(Token);
                    var validTo = token.ValidTo.ToLocalTime();
                    TokenIsValid = validTo > DateTime.Now;
                }
            }
            if(sender is GetTokenDialog)
            {
                Token = (sender as GetTokenDialog).Token;
                if (Token != null)
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var token = tokenHandler.ReadToken(Token);
                    var validTo = token.ValidTo.ToLocalTime();
                    TokenIsValid = validTo > DateTime.Now;
                }
            }
        }

        private void tsbtnOpenEFSeedData_Click(object sender, EventArgs e)
        {
            var dialog = new EFSeedData()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnMergeDatasets_Click(object sender, EventArgs e)
        {
            var dialog = new MergeDatasets()
            {
                WindowState = MdiChildren.Any() ? MdiChildren[0].WindowState : FormWindowState.Maximized,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnSendMessages_Click(object sender, EventArgs e)
        {
            var dialog = new KafkaProducer()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnOpenFileEditor_Click(object sender, EventArgs e)
        {
            TextViewer.OpenFile();
        }

        private void tsbtnOpenDocRepo_Click(object sender, EventArgs e)
        {
            var dialog = new DocRepoUtilities()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnOpenConfiguration_Click(object sender, EventArgs e)
        {
            var dialog = new ConfigFIleEdits()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnConfigUtilities_Click(object sender, EventArgs e)
        {
            var dialog = new ConfigFIleUtilities()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnListener_Click(object sender, EventArgs e)
        {
            var dialog = new KafkaConsumer()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void formsToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            e.ClickedItem.Click += ClickedItem_Click;
        }

        private void ClickedItem_Click(object sender, EventArgs e)
        {
            ActiveMdiChild.WindowState = _childWindowState;
        }

        private void tsbtnOpenPermissions_Click(object sender, EventArgs e)
        {
            var dialog = new AIMScriptGenerator()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnEditSharedVariables_Click(object sender, EventArgs e)
        {
            var dialog = new SharedVariables()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            var dialog = new HTTPClient()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.Show();
        }

        private void tsbtnGetToken_Click(object sender, EventArgs e)
        {
            var dialog = new GetTokenDialog()
            {
                WindowState = _childWindowState,
                MdiParent = this,
            };
            dialog.TokenChanged += Dialog_TokenChanged;
            dialog.Show();
        }
    }
}
