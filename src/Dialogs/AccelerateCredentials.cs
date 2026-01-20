using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Utilities.Dialogs
{
    public partial class frmAccelerateCredentials : Form
    {
        public frmAccelerateCredentials()
        {
            InitializeComponent();
        }

        public string BaseURL => txtbBaseURL.Text;
        public string SystemUserName => txtbSystemUserName.Text;
        public string SystemUserPassword => txtSystemUserPassword.Text;
        public string UserAgent => txtbUserAgent.Text;
        public string RedirectURL => txtbRedirectURL.Text;
    }
}
