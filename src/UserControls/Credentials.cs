using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Utilities.UserControls
{
    public partial class Credentials : UserControl
    {
        public Credentials()
        {
            InitializeComponent();
        }

        public string UserName
        {
            get { return uicName.Value; }
            set { uicName.Value = value; }
        }

        public string Password
        {
            get { return uicPassword.Value; }
            set { uicPassword.Value = value; }
        }

        public event EventHandler UserNameChanged;
        public event EventHandler PasswordChanged;

        private void uicName_ValueChanged(object sender, EventArgs e)
        {
            UserNameChanged?.Invoke(this, EventArgs.Empty);
        }

        private void uicPassword_ValueChanged(object sender, EventArgs e)
        {
            PasswordChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
