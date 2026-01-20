using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Web.ModelBinding;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

using Newtonsoft.Json;

using NPOI.SS.Formula.Functions;

using SharpSvn;

using Utilities.Extensions;
using Utilities.Models;
using Utilities.Properties;

namespace Utilities.Dialogs
{
    public partial class ConfigFIleEdits : Form
    {
        XDocument xml = null;
        XElement selectedNode = null;
        List<ConfigSnippet> snippets = null;
        ConfigSnippet _selectedSnippet = null;
        List<ConfigButton> buttons = null;
        Dictionary<int, ToolStripButton> fileButtons = null;
        string _snippetFile,
            _configFile,
            _svnUri;
        SvnClient _svnClient;

        public ConfigFIleEdits()
        {
            InitializeComponent();
            fileButtons = new Dictionary<int, ToolStripButton>()
            {
                { 1, tsbtnOne },
                { 2, tsbtnTwo },
                { 3, tsbtnThree },
                { 4, tsbtnFour },
                { 5, tsbtnFive },
                { 6, tsbtnSix },
                { 7, tsbtnSeven },
                { 8, tsbtnEight },
                { 9, tsbtnNine },
                { 10, tsbtnTen },
            };

            if (string.IsNullOrEmpty(Properties.Settings.Default.RepoPath) || string.IsNullOrEmpty(Properties.Settings.Default.SVNUserName))
            {
                var dialog = new ConfigFileEditorConfig();
                dialog.RepositoryPath = Properties.Settings.Default.RepoPath;
                dialog.SVNBaseUri = Properties.Settings.Default.SVNBaseUrl;
                dialog.SVNComment = Properties.Settings.Default.SVNComment;
                dialog.SVNUserName = Properties.Settings.Default.SVNUserName;
                dialog.SvnPassword = Properties.Settings.Default.SVNPassword;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Properties.Settings.Default.RepoPath = dialog.RepositoryPath;
                    Properties.Settings.Default.SVNBaseUrl = dialog.SVNBaseUri;
                    Properties.Settings.Default.SVNComment = dialog.SVNComment;
                    Properties.Settings.Default.SVNUserName = dialog.SVNUserName;
                    Properties.Settings.Default.SVNPassword = dialog.SvnPassword;
                    Properties.Settings.Default.Save();
                }
                else
                {
                    MessageBox.Show("You need to configure the app before you can use it. Please reopen the form.", "User Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }
            }
            this.uicSnippetAction.Items = new List<string> {
                "AddChild" ,
                "InsertAfter",
                "Replace",
                "Delete"
            };
            tstxtbRepoRoot.Text = Properties.Settings.Default.RepoPath;
            _snippetFile = Properties.Settings.Default.SnippetFile;
            tstbSVNComment.Text = Properties.Settings.Default.SVNComment;
            tstbSVNBaseUrl.Text = Properties.Settings.Default.SVNBaseUrl;
            if (!string.IsNullOrWhiteSpace(_snippetFile))
            {
                LoadSnippets(_snippetFile);
                ShowButtons();
            }
            _svnClient = new SvnClient();
            _svnClient.Authentication.Clear();
            _svnClient.Authentication.DefaultCredentials = new System.Net.NetworkCredential(Properties.Settings.Default.SVNUserName, Properties.Settings.Default.SVNPassword);
            _svnClient.Authentication.SslServerTrustHandlers += delegate (object sender, SharpSvn.Security.SvnSslServerTrustEventArgs e)
            {
                e.AcceptedFailures = e.Failures;
                e.Save = true; // save acceptance to authentication store
            };
            refreshSVN();
        }

        private void refreshSVN()
        {
            if (Directory.Exists(tstxtbRepoRoot.Text))
            {
                _svnUri = _svnClient.GetUriFromWorkingCopy(tstxtbRepoRoot.Text).AbsoluteUri;
                tstbSVNCustomer.Text = _svnUri.Replace($"{Properties.Settings.Default.SVNBaseUrl}/", "").Replace("/Current/", "");
                ReportSVNStatus(_svnUri);
            }
        }

        private bool ReportSVNStatus(string uri)
        {
            System.Collections.ObjectModel.Collection<SvnStatusEventArgs> svnStatuses;
            _svnClient.GetStatus(tstxtbRepoRoot.Text, out svnStatuses);
            if (svnStatuses.Any(s => s.LocalNodeStatus == SvnStatus.Modified))
            {
                tsslblStatus.Text = $"{uri} has changes.";
                tsslblStatus.ForeColor = Color.Red;
                return false;
            }
            else
            {
                tsslblStatus.Text = $"{uri} has no changes.";
                tsslblStatus.ForeColor = Color.Green;
                return true;
            }
        }

        private void tsbtnOpen_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Title = "Open Configuration File",
                Filter = "(*.config)|*.config|(*.config.production)|*.config.production|(*.config.regression)|*.config.regression|(*.config.staging)|*.config.staging|(All files)|*.*"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                _configFile = dialog.FileName;
                LoadConfig();
            }
        }

        private void LoadConfig()
        {
            try
            {
                gbFile.Text = $"File ({_configFile})";
                xml = XDocument.Load(_configFile);
                BuildTree();
            }
            catch (Exception excp)
            {
                MessageBox.Show($"Error loading file. {excp.Message}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildTree()
        {
            tvNodes.Nodes.Clear();
            var docNode = xml.Root;
            var newNode = tvNodes.Nodes.Add(docNode.Name.LocalName);
            newNode.Tag = docNode;
            foreach (var node in docNode.Elements())
            {
                BuildTree(newNode, node);
            }
            if (tvNodes.Nodes.Count > 0)
                tvNodes.Nodes[0].Expand();
        }

        private void BuildTree(TreeNode parent, XElement node)
        {
            string nodeText;
            switch(node.Name.LocalName.ToLower())
            {
                case "add":
                case "section":
                case "state":
                case "action":
                case "configuration":
                case "actionsegment":
                case "report":
                    nodeText = $"{node.Name} {node.FirstAttribute.Name}=\"{node.FirstAttribute.Value}\"";
                    break;
                default:
                    nodeText = node.Name.LocalName;
                    break;
            }
            var newNode = parent.Nodes.Add(nodeText);
            newNode.Tag = node;
            foreach (var node2 in node.Elements())
            {
                BuildTree(newNode, node2);
            }
        }

        private void userInputControl1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tabtnFind_Click(object sender, EventArgs e)
        {
            FindElement(uicPath.Value as string);
        }

        private bool FindElement(string path)
        {
            tvNodes.SelectedNode = tvNodes.FindNodeByPath(path);
            if (tvNodes.SelectedNode == null)
            {
                MessageBox.Show("No element exist for the given path.","Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            tvNodes.SelectedNode.EnsureVisible();
            XmlNode selectedNode = tvNodes.SelectedNode.Tag as XmlNode;
            return true;
        }

        private void fctbFile_SelectionChanged(object sender, EventArgs e)
        {
        }

        private string GetFormatterXml(XElement node)
        {
            return node.ToString();
            /*
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            settings.Indent = true;
            settings.NewLineOnAttributes = true;
            settings.ConformanceLevel = ConformanceLevel.Fragment;
            StringBuilder sb = new StringBuilder();
            using (var xmlWriter = XmlWriter.Create(sb, settings))
            {
                node.ToXmlNode().WriteTo(xmlWriter);
                return sb.Length > 0 ? sb.ToString() : node.ToString();
            }
            */
        }

        private void tvNodes_AfterSelect(object sender, TreeViewEventArgs e)
        {
            fctbFile.Text = GetFormatterXml(e.Node.Tag as XElement);
            uicPath.Value = e.Node.FullPath;
            selectedNode = e.Node.Tag as XElement;
        }

        private void tsbtnOpenSnippets_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Config");
            OpenFileDialog dialog = new OpenFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "Json files(*.json)|*.json|All files(*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _snippetFile = dialog.FileName;
                LoadSnippets(dialog.FileName);
                ShowButtons();
                Properties.Settings.Default.SnippetFile = _snippetFile;
                Properties.Settings.Default.Save();
            }
        }

        private void ShowButtons()
        {
            for (int i = 1; i < 11; i++)
            {
                ConfigButton btn = buttons.FirstOrDefault(b => b.Index == i);
                if(btn != null)
                {
                    ToolStripButton button = fileButtons[i];
                    button.Visible = true;
                    button.Text = string.Format(btn.Tooltip, tstbSVNCustomer.Text);
                    button.ToolTipText = btn.Tooltip;
                    button.Tag = btn;
                }
                else
                {
                    fileButtons[i].Visible = false;    
                }
            }
        }

        private void ShowSnippets()
        {
            lbxSnippets.Items.Clear();
            foreach (var snippet in snippets)
            {
                lbxSnippets.Items.Add(snippet);
            }
            lbxSnippets.SelectedIndex = snippets.Count > 0 ? 0: -1;
        }

        private void LoadSnippets(string fileName)
        {
            if (File.Exists(fileName))
            {
                using (StreamReader sr = new StreamReader(fileName))
                {
                    buttons = JsonConvert.DeserializeObject<List<ConfigButton>>(sr.ReadToEnd());
                }
            }
        }

        private void tabtnAddNewSnippet_Click(object sender, EventArgs e)
        {
            if(snippets == null)
                snippets = new List<ConfigSnippet>();
            snippets.Add(new ConfigSnippet()
            {
                Name = uicSnippetName.Value,
                Path = uicPath.Value,
                Code = fctbSnippet.Text,
                Action = (SnippetAction)Enum.Parse(typeof(SnippetAction), uicSnippetAction.Value)
            });
            ShowSnippets();
        }

        private void tsbtnAddSnippet_Click(object sender, EventArgs e)
        {
            try
            {
                var newNode = XElement.Parse(fctbSnippet.Text);
                selectedNode.AddAfterSelf(newNode);
                gbFile.ForeColor = Color.Red;
                EnableButtons(false);
                BuildTree();
            }
            catch (Exception excp)
            {
                MessageBox.Show($"Could not process command. Error: {excp.Message}", "Xml Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbtnSaveSnippets_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Config");
            if (snippets != null)
            {
                if (string.IsNullOrEmpty(_snippetFile))
                {
                    var dialog = new SaveFileDialog()
                    {
                        InitialDirectory = rootPath,
                        Filter = "Json files(*.json)|*.json"
                    };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        _snippetFile = dialog.FileName;
                    }
                    else
                    {
                        return;
                    }
                }
                using (StreamWriter streamWriter = new StreamWriter(_snippetFile))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(snippets));
                    streamWriter.Flush();
                    streamWriter.Close();
                }
            }
            else
            {
                MessageBox.Show("There are no snippets to save.", "Nothing To Do", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tsbthDeleteNode_Click(object sender, EventArgs e)
        {
            if(selectedNode != null)
            {
                selectedNode.Remove();
                gbFile.ForeColor = Color.Red;
                EnableButtons(false);
                BuildTree();
            }
        }

        private void tsbtnInsertNode_Click(object sender, EventArgs e)
        {
            if (selectedNode != null)
            {
                var newNode = XElement.Parse(fctbSnippet.Text);
                selectedNode.Add(newNode);
                gbFile.ForeColor = Color.Red;
                EnableButtons(false);
                BuildTree();
            }
        }

        private void tsbtnReplace_Click(object sender, EventArgs e)
        {
            if (selectedNode != null)
            {
                var newNode = XElement.Parse(fctbSnippet.Text);
                selectedNode.ReplaceWith(newNode);
                gbFile.ForeColor = Color.Red;
                EnableButtons(false);
                BuildTree();
            }
        }

        private void lbxSnippets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lbxSnippets.SelectedItem != null)
            {
                _selectedSnippet = lbxSnippets.SelectedItem as ConfigSnippet;
                uicPath.Value = _selectedSnippet.Path;
                uicSnippetName.Value = _selectedSnippet.Name;
                uicSnippetAction.Value = Enum.GetName(typeof(SnippetAction), _selectedSnippet.Action);
                fctbSnippet.Text = _selectedSnippet.Code;
                tsbtnApplySnippet.Enabled = _selectedSnippet != null && tvNodes.Nodes.Count > 0;
                tsbtnRunAllSnippets.Enabled = lbxSnippets.Items.Count > 0 && tvNodes.Nodes.Count > 0;
            }
        }

        private void tsbtnApplySnippet_Click(object sender, EventArgs e)
        {
            if (_selectedSnippet != null)
            {
                RunSnippet(_selectedSnippet.Path, _selectedSnippet.Code);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            foreach (ConfigSnippet snippet in lbxSnippets.Items)
            {
                RunSnippet(snippet.Path, snippet.Code);
            }
        }

        private void RunSnippet(string path, string code)
        {
            if (FindElement(path))
            {
                tvNodes.Refresh();
                object newNode = null;
                if (!string.IsNullOrWhiteSpace(code))
                {
                    if (_selectedSnippet.Code.StartsWith("<!--"))
                    {
                        newNode = new XComment(code.Replace("<!--", "").Replace("/-->", ""));
                    }
                    else
                        newNode = XElement.Parse(code);
                }
                switch (_selectedSnippet.Action)
                {
                    case SnippetAction.Delete:
                        selectedNode.Remove();
                        gbFile.ForeColor = Color.Red;
                        EnableButtons(false);
                        break;
                    case SnippetAction.InsertAfter:
                        if (newNode == null)
                        {
                            MessageBox.Show("Selected element cannot be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                        selectedNode.AddAfterSelf(newNode);
                        gbFile.ForeColor = Color.Red;
                        EnableButtons(false);
                        break;
                    case SnippetAction.Replace:
                        if (newNode == null)
                        {
                            MessageBox.Show("Selected element cannot be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                        selectedNode.ReplaceWith(newNode);
                        gbFile.ForeColor = Color.Red;
                        EnableButtons(false);
                        break;
                    case SnippetAction.AddChild:
                        if (newNode == null)
                        {
                            MessageBox.Show("Selected element cannot be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                        selectedNode.Add(newNode);
                        gbFile.ForeColor = Color.Red;
                        EnableButtons(false);
                        break;
                }
                BuildTree();
            }
        }

        private void tsbtnCloseFile_Click(object sender, EventArgs e)
        {
            if(gbFile.ForeColor == Color.Red)
            {
                if(MessageBox.Show("The file has changed. Do you want to discard the changes?","Data Loss", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    return;
                }
            }
            xml = null;
            fctbFile.Text = "";
            _configFile = null;
            tvNodes.Nodes.Clear();
            gbFile.Text = "File";
            selectedNode = null;
            EnableButtons(true);
        }

        private void tsbtnNumber_Click(object sender, EventArgs e)
        {
            uicPath.Value = "";
            uicSnippetName.Value = "";
            uicSnippetAction.Value = null;
            fctbSnippet.Text = "";
            ToolStripButton button = sender as ToolStripButton;
            ConfigButton btn = button.Tag as ConfigButton;
            snippets = btn.Snippets;
            ShowSnippets();
            ResourceManager rm = new ResourceManager("Utilities.Properties.Resources", Assembly.GetExecutingAssembly());
            var image =rm.GetObject($"Numbers_{btn.Index}_Black_32") as Image;

            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            button.Text = string.Format(btn.Tooltip, tstbSVNCustomer.Text);
            button.ToolTipText = string.Format(btn.Tooltip, tstbSVNCustomer.Text);
            _configFile = string.Format(btn.FilePath, tstxtbRepoRoot.Text, tstbSVNCustomer.Text);
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            button.Image = image;
        }

        private void tsbtnOpenWebConfig_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\web.config";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnTwo.Image = Properties.Resources.Numbers_2_Black_32;
        }

        private void tsbtnOpenWebConfigProdustion_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\web.config.production";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnThree.Image = Properties.Resources.Numbers_3_Black_32;
        }

        private void tsbtnOpenWebConfigStaging_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\web.config.staging";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnFour.Image = Properties.Resources.Numbers_4_Black_32;
        }

        private void tsbtnOpenWebConfigTraining_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\web.config.training";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnFive.Image = Properties.Resources.Numbers_5_Black_32;
        }


        private void tsbtnOpenWebConfigurationCustomerConfig_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\Configuration\\{tstbSVNCustomer.Text}.config";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnNine.Image = Properties.Resources.Numbers_9_Black_32;
        }

        private void tsbtnOpenWebMocConfig_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\Moc\\Configuration\\{tstbSVNCustomer.Text}.config";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnTen.Image = Properties.Resources.Numbers_10_Black_32;
        }

        private void tstxtbRepoRoot_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.RepoPath = tstxtbRepoRoot.Text;
            Properties.Settings.Default.Save();
        }

        private void tsbtnWebConfigProduction_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\Configuration\\Production\\AppSettings.config";
            if (File.Exists(_configFile))
            {
                LoadConfig();
                tsbtnSix.Image = Properties.Resources.Numbers_6_Black_32;
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tsbtnWebConfigTraining_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\Configuration\\Regression\\AppSettings.config";
            if (File.Exists(_configFile))
            {
                LoadConfig();
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsbtnSeven.Image = Properties.Resources.Numbers_7_Black_32;
        }

        private void tsbtnWebConfigAutomatedTests_Click(object sender, EventArgs e)
        {
            tvNodes.Nodes.Clear();
            fctbFile.Text = "";
            _configFile = $"{tstxtbRepoRoot.Text}\\web\\Configuration\\AutomatedTest\\AppSettings.config";
            if (File.Exists(_configFile))
            {
                LoadConfig();
                tsbtnEight.Image = Properties.Resources.Numbers_8_Black_32;
            }
            else
                MessageBox.Show("The file does not exist.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SVNBaseUrl = tstbSVNBaseUrl.Text;
            Properties.Settings.Default.Save();
        }

        private void tsbtnSwitch_Click(object sender, EventArgs e)
        {
            if(!ReportSVNStatus(_svnUri))
            {
                MessageBox.Show($"There are still changed files in the \"{tstbSVNCustomer.Text}\" repository.\nPlease revert or commit changes.", "SVN Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            tsslblStatus.Text = "";

            try
            {
                _svnClient.Switch(tstxtbRepoRoot.Text
                    , new SvnUriTarget($"{tstbSVNBaseUrl}/{tstbSVNCustomer}/Current"));

            }
            catch (Exception excp)
            {
                MessageBox.Show($"Unable to switch branches. {excp.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }            
            tsslblStatus.Text = $"{tstbSVNBaseUrl}/{tstbSVNCustomer}/Current checked out.";
            tsslblStatus.ForeColor = Color.Red;
            tsbtnOne.Image = Properties.Resources.Numbers_1_32;
            tsbtnTwo.Image = Properties.Resources.Numbers_2_32;
            tsbtnThree.Image = Properties.Resources.Numbers_3_32;
            tsbtnFour.Image = Properties.Resources.Numbers_4_32;
            tsbtnFive.Image = Properties.Resources.Numbers_5_32;
            tsbtnSix.Image = Properties.Resources.Numbers_6_32;
            tsbtnSeven.Image = Properties.Resources.Numbers_7_32;
            tsbtnEight.Image = Properties.Resources.Numbers_8_32;
            tsbtnNine.Image = Properties.Resources.Numbers_9_32;
            tsbtnTen.Image = Properties.Resources.Numbers_10_32;
            uicPath.Value = "";
            uicSnippetName.Value = "";
            uicSnippetAction.Value = null;
            fctbSnippet.Text = "";
            lbxSnippets.Items.Clear();
        }

        private void EnableButtons(bool value)
        {
            tsbtnOne.Enabled = value;
            tsbtnTwo.Enabled = value;
            tsbtnThree.Enabled = value;
            tsbtnFour.Enabled = value;
            tsbtnFive.Enabled = value;
            tsbtnSix.Enabled = value;
            tsbtnSeven.Enabled = value;
            tsbtnEight.Enabled = value;
            tsbtnNine.Enabled = value;
            tsbtnTen.Enabled = value;
            tsbtnApplySnippet.Enabled = _selectedSnippet != null && tvNodes.Nodes.Count > 0;
            tsbtnRunAllSnippets.Enabled = lbxSnippets.Items.Count > 0 && tvNodes.Nodes.Count > 0;
        }
        private void tsbtnCommit_Click(object sender, EventArgs e)
        {
            try
            {
                SvnCommitArgs svnArguments = new SvnCommitArgs();
                svnArguments.LogMessage = tstbSVNComment.Text;
                _svnClient.Commit(tstxtbRepoRoot.Text, svnArguments);
                tsslblStatus.Text = $"{tstbSVNBaseUrl}/{tstbSVNCustomer}/Current committed.";
                tsslblStatus.ForeColor = Color.Green;
            }
            catch (Exception excp)
            {
                MessageBox.Show($"Unable to commit branch.\n{excp.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void tstbSVNComment_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SVNComment = tstbSVNComment.Text;
            Properties.Settings.Default.Save();
        }

        private void tsbtnRefreshSVN_Click(object sender, EventArgs e)
        {
            refreshSVN();
        }

        private void tsbtnEditSnippets_Click(object sender, EventArgs e)
        {
            var dialog = new ConfigSnippetEditor()
            {
                ConfigButtons = buttons,
                Customer = tstbSVNCustomer.Text,
            };
            dialog.ShowDialog();
        }

        private void tsbtnConfigSVN_Click(object sender, EventArgs e)
        {
            var dialog = new ConfigFileEditorConfig();
            dialog.RepositoryPath = Properties.Settings.Default.RepoPath;
            dialog.SVNBaseUri = Properties.Settings.Default.SVNBaseUrl;
            dialog.SVNComment = Properties.Settings.Default.SVNComment;
            dialog.SVNUserName = Properties.Settings.Default.SVNUserName;
            dialog.SvnPassword = Properties.Settings.Default.SVNPassword;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.RepoPath = dialog.RepositoryPath;
                Properties.Settings.Default.SVNBaseUrl = dialog.SVNBaseUri;
                Properties.Settings.Default.SVNComment = dialog.SVNComment;
                Properties.Settings.Default.SVNUserName = dialog.SVNUserName;
                Properties.Settings.Default.SVNPassword = dialog.SvnPassword;
                Properties.Settings.Default.Save();
            }
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            using (StreamWriter sb = new StreamWriter(_configFile, false))
            {
                var settings = new XmlWriterSettings
                {
                    OmitXmlDeclaration = true,
                    Indent = true,
                    IndentChars = "\t",
                };
                using (XmlWriter writer = XmlWriter.Create(sb, settings))
                {
                    xml.WriteTo(writer);
                }

                gbFile.ForeColor = SystemColors.ControlText;
                ReportSVNStatus(_svnUri);
                EnableButtons(true);
                tvNodes.Nodes.Clear();
                fctbFile.Text = "";
            }
        }
    }
}
