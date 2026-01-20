using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Text;

using Newtonsoft.Json;

using Utilities.Models;
using Utilities.Models.GraphQL;
using System.Security.Policy;
using NPOI.POIFS.Properties;

namespace Utilities.Dialogs
{
    public partial class CommandEditor : Form
    {
        GraphQLCommands _graphQLCommands;
        List<Command> _commands;
        Command _selectedCommand;
        string _fileName;
        bool _isDirty;
        bool _loading = false;
        List<SchemaType> _Types;
        SchemaField _SelectedField;

        public List<Command> Commands { get => _commands; set => SetCommands(value); }

        public List<SharedVariable> Variables { get; set; }

        public ContainerForm ContainerForm { get; set; }

        public CommandEditor()
        {
            InitializeComponent();
            tscmbxActionType.ComboBox.DisplayMember = "Name";
        }

        public List<SchemaType> Types
        {
            get => _Types;
            set
            {
                _Types = value;
                if (_Types != null)
                {
                    addMutationToolStripMenuItem.DropDownItems.Clear();
                    addQueryToolStripMenuItem.DropDownItems.Clear();
                    foreach (var type in _Types.Where(t => t.Kind == "OBJECT" && t.Name == "Mutation"))
                    {
                        var menuItem = addMutationToolStripMenuItem.DropDownItems.Add(type.Name);
                        menuItem.Tag = type;
                        menuItem.Click += AddMutationMenuItem_Click;
                    }
                    foreach (var type in _Types.Where(t => t.Kind == "OBJECT" && t.Name == "Queery"))
                    {
                        var menuItem = addQueryToolStripMenuItem.DropDownItems.Add(type.Name);
                        menuItem.Tag = type;
                        menuItem.Click += AddQueryMenuItem_Click;
                    }
                }
            }
        }

        private void AddQueryMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.Text = BuildQuery("queries", (SchemaField)(sender as ToolStripMenuItem).Tag);
        }

        private void AddMutationMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.Text = BuildQuery("mutation", (SchemaField)(sender as ToolStripMenuItem).Tag);
        }

        public string CommandFile
        {
            get => _fileName; set
            {
                _fileName = value;
                OpenFile();
            }
        }

        private void tsbtnAddNewCommand_Click(object sender, EventArgs e)
        {
            fctxtbCommand.Text = "";
            fctxtbVariables.Text = "";
            var newCommand = new Command();
            gbCommand.Enabled = true;
            txtbName.Text = "New Command";
            newCommand.Name = txtbName.Text;
            if(_commands == null)
            {
                _commands = new List<Command>();
            }
            _commands.Add(newCommand);
            SetCommands(_commands);
            lbxCommands.SelectedItem = newCommand;
        }

        private void tsbtnDeleteSelectedCommand_Click(object sender, EventArgs e)
        {
            _commands.Remove(_selectedCommand);
            SetCommands(_commands);
        }

        private void tsbtnOpenCommandFile_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "GraphQL");
            OpenFileDialog dialog = new OpenFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "Json files(*.json)|*.json|All files(*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                CommandFile = dialog.FileName;
            }
        }

        private void tsbtnSaveCommandFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_fileName))
            {
                saveAsToolStripMenuItem_Click(sender, e);
            }
            else
            {
                using (StreamWriter streamWriter = new StreamWriter(_fileName))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(_graphQLCommands));
                    streamWriter.Flush();
                    streamWriter.Close();
                }
            }
        }

        private void lbxCommands_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedCommand = null;
            if (lbxCommands.SelectedItem != null)
            {
                _selectedCommand = lbxCommands.SelectedItem as Command;
            }
            SetCommand();
        }
        private void OpenFile()
        {
            if (_fileName == null)
                return;
            _loading = true;
            using (StreamReader sr = new StreamReader(_fileName))
            {
                _graphQLCommands = JsonConvert.DeserializeObject<GraphQLCommands>(sr.ReadToEnd());
                dgvUrls.Rows.Clear();
                cmsUrls.Items.Clear(); 
                foreach(var url in _graphQLCommands.URLs)
                {
                    dgvUrls.Rows.Add(url);
                    cmsUrls.Items.Add(url);
                }
                _commands = _graphQLCommands.Commands;
                SetCommands(_commands);
            }
            _loading = false;
        }
        private void SetCommand()
        {
            if (_selectedCommand != null)
            {
                gbCommand.Enabled = true;
                tsbtnDeleteSelectedCommand.Enabled = true;
                deleteSelectedToolStripMenuItem.Enabled = true;
                txtbName.Text = _selectedCommand.Name;
                txtbDescription.Text = _selectedCommand.Description;
                txtbURL.Text = _selectedCommand.URL;
                fctxtbCommand.Text = _selectedCommand.CommandText ?? "";
                fctxtbVariables.Text = _selectedCommand.Variables ?? "";
            }
            else
            {
                gbCommand.Enabled=false;
                tsbtnDeleteSelectedCommand.Enabled = false;
                deleteSelectedToolStripMenuItem.Enabled = false;
                txtbName.Text = "";
                txtbDescription.Text = "";
                txtbURL.Text = "";
                fctxtbCommand.Text = "";
                fctxtbVariables.Text = "";
            }
        }

        private void SetCommands(List<Command> commands)
        {
            _selectedCommand = null;
            _commands = commands;
            lbxCommands.Items.Clear();
            if(_commands != null)
            {
                lbxCommands.Items.AddRange(_commands.ToArray());
                lbxCommands.SelectedIndex = 0;
            }
            SetCommand();
        }

        private void txtbName_Leave(object sender, EventArgs e)
        {       
            _isDirty = false;
            var command = _selectedCommand;
            command.Name = txtbName.Text.Trim();
            SetCommands(_commands);
            lbxCommands.SelectedItem = command;
        }

        private void txtbDescription_Leave(object sender, EventArgs e)
        {
            _isDirty = false;
            _selectedCommand.Description = txtbDescription.Text.Trim();
        }

        private void txtbURL_Leave(object sender, EventArgs e)
        {
            _isDirty = false;
            _selectedCommand.URL = txtbURL.Text.Trim();
        }

        private void fctxtbCommand_Leave(object sender, EventArgs e)
        {
            _isDirty = false;
            _selectedCommand.CommandText = fctxtbCommand.Text.Trim();   
        }

        private void fctxtbVariables_Leave(object sender, EventArgs e)
        {
            _isDirty = false;
            _selectedCommand.Variables = fctxtbVariables.Text.Trim();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(_isDirty)
            {
                _selectedCommand.Name = txtbName.Text.Trim();
                _selectedCommand.Description = txtbDescription.Text.Trim();
                _selectedCommand.URL = txtbURL.Text.Trim();
                _selectedCommand.CommandText = fctxtbCommand.Text.Trim();
                _selectedCommand.Variables = fctxtbVariables.Text.Trim();
                _isDirty = false;
            }
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "GraphQL");
            SaveFileDialog dialog = new SaveFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "Json files(*.json)|*.json"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                _fileName = dialog.FileName;
                tsbtnSaveCommandFile_Click(sender, e);
            }
        }

        private void CommandChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            _isDirty = true;
        }

        private void ValueChanged(object sender, EventArgs e)
        {
            _isDirty = true;
        }

        private void tsbtnCreateInput_Click(object sender, EventArgs e)
        {
            //Create the GraphQL
            StringBuilder command = new StringBuilder();
            if (_SelectedField != null)
            {
                if (tscmbsAction.SelectedItem as string == "Mutation")
                {
                    fctxtbCommand.Text = BuildQuery("mutation", _SelectedField);
                }
                if (tscmbsAction.SelectedItem as string == "Query")
                {
                    command.AppendLine("Query {");
                    fctxtbCommand.Text = BuildQuery("mutation", _SelectedField);
                }
            }
        }

        private void tscmbxActionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _SelectedField = tscmbxActionType.SelectedItem as SchemaField;
        }

        private void tscmbxAction_SelectedIndexChanged(object sender, EventArgs e)
        {
            tscmbxActionType.Items.Clear();
            if(tscmbsAction.SelectedItem as string == "Mutation")
            {
                var type = _Types.Where(t => t.Kind == "OBJECT" && t.Name == "Mutation").FirstOrDefault();
                var filtered = type.Fields.ToArray();
                tscmbxActionType.Items.AddRange(filtered);
            }
            else if (tscmbsAction.SelectedItem as string == "Query")
            {
                var type = _Types.Where(t => t.Kind == "OBJECT" && t.Name == "Query").FirstOrDefault();
                var filtered = type.Fields.ToArray();
                tscmbxActionType.Items.AddRange(filtered);
            }

        }

        private void dgvUrls_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            _graphQLCommands.URLs[e.RowIndex] = dgvUrls[0, e.RowIndex].Value.ToString();
            cmsUrls.Items[e.RowIndex].Text = dgvUrls[0, e.RowIndex].Value.ToString();

        }

        private void dgvUrls_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (!_loading)
            {
                _graphQLCommands.URLs.Add("");
                cmsUrls.Items.Add("");
            }
        }

        private void cmsUrls_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            txtbURL.Text = e.ClickedItem.Text;
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.Paste();
        }

        private void insertGuidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.InsertText(Guid.NewGuid().ToString());
        }

        private void insertDatenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.InsertText($"{DateTime.Now:yyyy-MM-dd}");
        }

        private void insertDateAndTimenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbCommand.InsertText($"{DateTime.Now:yyyy-MM-ddThh:mm:ss.fffZ}");
        }

        private void pasteFromVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var sharedVariable = VariablePasteDialog.GetVariable(Variables);
            if (sharedVariable != null)
            {
                (contextMenuStrip1.SourceControl as FastColoredTextBoxNS.FastColoredTextBox).InsertText(sharedVariable.Value?.ToString());
            }
        }

        private void addToVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SharedVariables.AddVariable(ContainerForm, (contextMenuStrip1.SourceControl as FastColoredTextBoxNS.FastColoredTextBox).SelectedText);
        }

        private string BuildQuery(string type, SchemaField queryDef)
        {
            var query = new StringBuilder();
            var alias = new StringBuilder();
            var parameters = new StringBuilder();
            var variables = new StringBuilder();
            if (queryDef.Args.Any())
            {
                variables.AppendLine("{");
                alias.Append($"{queryDef.Name} (");
                bool isFirst = true;
                foreach (var arg in queryDef.Args)
                {
                    if (isFirst)
                        isFirst = false;
                    else
                    {
                        alias.Append(',');
                        variables.AppendLine(",");
                    }
                    parameters.AppendLine($"\t{arg.Name}: ${arg.Name},");
                    var typeName = arg.Type.Name ?? arg.Type.OfType?.Name ?? "";
                    var param = _Types.Where(t => t.Kind == "INPUT_OBJECT" && t.Name == typeName).FirstOrDefault();
                    if (param != null)
                    {
                        variables.AppendLine($"\t\"{param.Name}\": ");
                        if (param.InputFields.Any())
                        {
                            bool isFirstField = true;
                            variables.AppendLine("\t{");
                            foreach (var field in param.InputFields)
                            {
                                if (isFirstField)
                                    isFirstField = false;
                                else
                                    variables.AppendLine(",");
                                variables.Append($"\t\t\"{field.Name}\":");
                            }
                            variables.Append("\n\t}");
                        }
                    }
                    alias.Append($"${arg.Name}: {typeName}");
                }
                variables.AppendLine("\n}");
                alias.Append(") ");
            }
            query.AppendLine($"query {alias}{{ {queryDef.Name}(");
            query.AppendLine($"{parameters}\t) {{");
            SchemaType queryType;
            if (queryDef.Type.Name != null)
                queryType = _Types.Where(t => t.Kind == "OBJECT" && t.Name == queryDef.Type.Name).FirstOrDefault();
            else
                queryType = _Types.Where(t => t.Kind == "OBJECT" && t.Name == queryDef.Type.OfType.Name).FirstOrDefault();

            var availableFields = new List<string>();
            foreach (var field in queryType.Fields)
            {
                availableFields.Add(field.Name);
            }
            var fields = GetFields.SelectFields(availableFields);
            foreach (var field in fields)
            {
                query.AppendLine($"\t\t{field}");
            }
            query.AppendLine("\t}");
            query.AppendLine("}");
            fctxtbVariables.Text = variables.ToString();
            return query.ToString();
        }
    }
}
