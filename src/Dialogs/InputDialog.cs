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
    public partial class InputDialog : Form
    {
        public InputDialog()
        {
            InitializeComponent();
        }
        public string TextValue { get => txtbTextInput.Text; set => txtbTextInput.Text = value; }
        public string Caption { get => lblCaption.Text; set => lblCaption.Text = value; }

        public static string GetText(string caption, string defaultValue)
        {
            var dialog = new InputDialog()
            {
                Caption = caption,
                TextValue = caption
            };

            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.TextValue;
            return null;
        }
    }
}
