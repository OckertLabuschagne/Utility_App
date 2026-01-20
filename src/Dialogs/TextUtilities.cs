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
    public partial class TextUtilities : Form
    {
        public TextUtilities()
        {
            InitializeComponent();
        }

        private void btnToUpper_Click(object sender, EventArgs e)
        {
            txtbUpper.Text = txtbLower.Text.ToUpper();
        }

        private void btnToLower_Click(object sender, EventArgs e)
        {
            txtbLower.Text = txtbUpper.Text.ToLower();
        }
    }
}
