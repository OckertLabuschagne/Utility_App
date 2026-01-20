using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Utilities.Dialogs
{
    public partial class CodeCoverage : Form
    {
        public CodeCoverage()
        {
            InitializeComponent();
        }

        private void openFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog()
            {
                Title = "Open Coverge File",
                Filter = "Coverage files (*.xml)|*.xml|All files (*.*)|*.*"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                fctxtbXml.OpenFile(dialog.FileName);
                this.Text = $"Code Coverage({Path.GetFileName(dialog.FileName)})";
            }
        }
    }
}
