using Doway.Core;
using FastColoredTextBoxNS;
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
    public partial class TextViewer : Form
    {

        string _fileName;
        public TextViewer()
        {
            InitializeComponent();
        }

        public static void ShowTest(string text, Language language = Language.Custom)
        {
            var dialog = new TextViewer();
            dialog.Show();
            dialog.fastColoredTextBox1.Language = language;
            dialog.fastColoredTextBox1.Text = text;
            dialog.fastColoredTextBox1.ReadOnly = true;
        }

        public static void OpenFile()
        {
            var dialog = new TextViewer();
            dialog.tsTextEditor.Visible = true;
            dialog.msTextEditor.Visible = true;
            dialog.fastColoredTextBox1.ReadOnly = false;
            dialog.Show();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fastColoredTextBox1.Language = (Language)Enum.Parse(typeof(Language), toolStripComboBox1.SelectedItem as string);
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Text (*.txt)|*.txt|All Files(*.*)|*.*";
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrEmpty(dialog.FileName))
                {
                    _fileName = dialog.FileName;
                    fastColoredTextBox1.OpenFile(_fileName);

                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(_fileName))
            {
                var dialog = new SaveFileDialog();
                dialog.Filter = "Text (*.txt)|*.txt|All Files(*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if(!string.IsNullOrEmpty(dialog.FileName))
                    {
                        _fileName = dialog.FileName;
                        fastColoredTextBox1.SaveToFile(_fileName, Encoding.ASCII);
                    }
                }
            }
            else
            {
                fastColoredTextBox1.SaveToFile(_fileName, Encoding.ASCII);
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
