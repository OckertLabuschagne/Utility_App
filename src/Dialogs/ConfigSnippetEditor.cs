using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Xml.Linq;

using Utilities.Models;
using Utilities.UserControls;

namespace Utilities.Dialogs
{
    public partial class ConfigSnippetEditor : Form
    {
        public ConfigSnippetEditor()
        {
            InitializeComponent();
            uicSnippetAction.Items = new List<string> {
                "AddChild" ,
                "InsertAfter",
                "Replace",
                "Delete"
            };
        }
        List<ConfigButton> _configButtons;
        ConfigButton _selectedConfigButton;
        ConfigSnippet _selectedSnippet;
        public string Customer {  get; set; }

        public List<ConfigButton> ConfigButtons { 
            get => _configButtons; 
            set
            {
                _configButtons = value;
                BuildUI();
            }
        }

        private void BuildUI()
        {
            for (int i = 0; i < 10; i++)
            {
                var configButton = _configButtons[i];
                var control = (UserInputControl)gbButtons.Controls.Find($"uicButton{configButton.Index}", true).First();
                if (control != null)
                {
                    control.Value = configButton.Tooltip;
                    control.Tag = configButton;
                }
            }
        }

        private void uicGetPath_ButtonClicked(object sender, EventArgs e)
        {
            var dialog = new XmlViewer()
            {
                Document = XDocument.Load(uicFilePath.Value)
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                uicSnippetPath.Value = dialog.Path;
            }
        }

        private void uicFilePath_ButtonClicked(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Filter = "Config File (*.config)|*.config|Xml file (*.xml)|*.xml|AllFiles (*.*)|*.*",
                Title = "Open Xml File"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                _selectedConfigButton.FilePath = dialog.FileName;
            }
        }

        private void uicButton_EditorLeave(object sender, EventArgs e)
        {

        }

        private void uicButton_EditorEnter(object sender, EventArgs e)
        {
            _selectedConfigButton = ((UserInputControl)sender).Tag as ConfigButton;
            PopulateButtonConfig();
        }

        private void PopulateButtonConfig()
        {
            if (_selectedConfigButton != null)
            {
                gbButtonConfig.Text = $"Button {_selectedConfigButton.Index} Configuration";
                lbxSnippets.Items.Clear();
                uicFilePath.Value = string.Format(_selectedConfigButton.FilePath, Properties.Settings.Default.RepoPath, Customer);
                foreach (ConfigSnippet snippet in _selectedConfigButton.Snippets)
                {
                    lbxSnippets.Items.Add(snippet);
                }
            }
            else
            {
                gbButtonConfig.Text = $"Button Configuration";
                lbxSnippets.Items.Clear();
                _selectedSnippet = null;
                uicFilePath.Value = "";
                PopulateSnippet();
            }
        }

        private void lbxSnippets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbxSnippets.SelectedItem != null)
            {
                _selectedSnippet = lbxSnippets.SelectedItem as ConfigSnippet;
                PopulateSnippet();
            }
            tsbtnDeleteSnippet.Enabled = _selectedSnippet != null;
        }

        private void PopulateSnippet()
        {
            if (lbxSnippets.SelectedItem != null)
            {
                uicSnippetName.Value = _selectedSnippet.Name;
                uicSnippetPath.Value = _selectedSnippet.Path;
                uicSnippetAction.Value = Enum.GetName(typeof(SnippetAction), _selectedSnippet.Action);
                fctxtbSnippet.Text = _selectedSnippet.Code;
            }
            else
            {
                uicSnippetName.Value = null;
                uicSnippetPath.Value = null;
                uicSnippetAction.Value = null;
                fctxtbSnippet.Text = null;
            }
            uicSnippetName.Enabled = lbxSnippets != null;
            uicSnippetPath.Enabled = lbxSnippets != null;
            uicSnippetAction.Enabled = lbxSnippets != null;
            fctxtbSnippet.Enabled = lbxSnippets != null;
        }

        private void uicSnippetName_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedSnippet != null)
            {
                _selectedSnippet.Name = uicSnippetName.Value;
                lbxSnippets.Items.Clear();
                foreach(var snippet in _selectedConfigButton.Snippets)
                {
                    lbxSnippets.Items.Add(snippet);
                }
                lbxSnippets.SelectedItem = _selectedSnippet;
            }
        }

        private void uicSnippetPath_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedSnippet != null)
            {
                _selectedSnippet.Path = uicSnippetPath.Value;
            }
        }

        private void uicSnippetAction_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedSnippet != null)
            {
                _selectedSnippet.Action = (SnippetAction)Enum.Parse(typeof(SnippetAction), uicSnippetAction.Value);
            }
        }

        private void fctxtbSnippet_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            if (_selectedSnippet != null)
            {
                _selectedSnippet.Code = fctxtbSnippet.Text;
            }
        }

        private void uicButton_ButtonClicked(object sender, EventArgs e)
        {
            (sender as UserInputControl).Value = "";
            (sender as UserInputControl).Tag = null;
            _configButtons.Remove(_selectedConfigButton);
            _selectedConfigButton = null;
            PopulateButtonConfig();
        }

        private void uicButton_ValueChanged(object sender, EventArgs e)
        {
            var control = sender as UserInputControl;
            if (control != null)
            {
                _selectedConfigButton = control.Tag as ConfigButton;
                if(Tag == null)
                {
                    _selectedConfigButton = new ConfigButton();
                    _configButtons.Add(_selectedConfigButton);
                    _selectedConfigButton.Index = int.Parse(control.CaptionText.Replace("Button ", ""));
                }
                _selectedConfigButton.Tooltip = control.Value;
            }
        }

        private void tsbtnAddSnippet_Click(object sender, EventArgs e)
        {
            _selectedSnippet = new ConfigSnippet();
            if (_selectedConfigButton.Snippets == null)
            {
                _selectedConfigButton.Snippets = new List<ConfigSnippet> { };
            }
            _selectedConfigButton.Snippets.Add(_selectedSnippet);
            lbxSnippets.Items.Add( _selectedSnippet );
            lbxSnippets.SelectedItem = _selectedSnippet;
            PopulateSnippet();
        }

        private void tsbtnDeleteSnippet_Click(object sender, EventArgs e)
        {
            _selectedConfigButton.Snippets.Remove(_selectedSnippet);
            lbxSnippets.Items.Remove(lbxSnippets.SelectedItem);
            _selectedSnippet = null;
            PopulateSnippet();
        }
    }
}
