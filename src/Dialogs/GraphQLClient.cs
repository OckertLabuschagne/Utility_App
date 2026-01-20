using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities.Extensions;
using Utilities.Models;
using Utilities.Models.GraphQL;
using fctxtb = FastColoredTextBoxNS;

namespace Utilities.Dialogs
{
    public partial class GraphQLClientForm : Form
    {
        GraphQLCommands _graphQLCommands;
        List<Command> _commands;
        Command _selectedCommand;
        string _commandFile;
        List<SchemaType> _schemaTypes;
        JObject _SchemaObject;
        bool _isMutation = false;

        Dictionary<string, object> _lastObjectList = new Dictionary<string, object>();
        object _lastOject;
        Stack<object> _commandStack = new Stack<object>();

        SchemaField _command;
        List<Argument> _arguments;
        Dictionary<string, Dictionary<string, SchemaType>> _argumentHierarchy;
        SchemaType _returnType;

        ContainerForm _parent;

        string _CorrelationId;

        QueryTree _graphQLQuery;

        fctxtb.AutocompleteMenu popupMenu;

        public GraphQLClientForm()
        {
            InitializeComponent();

            tscmbxCommands.ComboBox.DisplayMember = "Name";
            timer1.Start();
            _commandFile = Properties.Settings.Default.CommandFile;
            if (!string.IsNullOrEmpty(_commandFile))
            {
                toolStripStatusLabel2.Text = _commandFile;
                LoadCommands(_commandFile);
            }
            popupMenu = new fctxtb.AutocompleteMenu(fctxtbPayload);
            //size of popupmenu
            popupMenu.Items.MaximumSize = new System.Drawing.Size(200, 300);
            popupMenu.Items.Width = 200;
            popupMenu.Selected += PopupMenu_Selected;

            if (tsbtnUseGuidCorrelationId.Checked)
            {
                _CorrelationId = Guid.NewGuid().ToString();
            }
            else if (!string.IsNullOrEmpty(tstxtbCorrelationId.Text))

            {
                _CorrelationId = $"{tstxtbCorrelationId.Text}.{DateTime.Now: ddMMyyHHmmss}";
            }
            else
            {
                _CorrelationId = $"CorrelationId.{DateTime.Now: ddMMyyHHmmss}";
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _parent = MdiParent as ContainerForm;
        }

        private void PopupMenu_Selected(object sender, fctxtb.SelectedEventArgs e)
        {
            if (_lastObjectList.ContainsKey(e.Item.Text))
            {
                _lastOject = _lastObjectList[e.Item.Text];
                if (_command == null)
                {
                    _command = _lastOject as SchemaField;
                    _arguments = new List<Argument>();
                    _argumentHierarchy = new Dictionary<string, Dictionary<string, SchemaType>>();
                    foreach (var arg in _arguments)
                    {
                        var hierarchy = new Dictionary<string, SchemaType>();
                        _argumentHierarchy.Add(arg.Name, hierarchy);
                        //var argType = _sc
                    }
                    _returnType = _schemaTypes.FirstOrDefault(t => t.Name == _command.Type.OfType.Name);
                    foreach (var argument in _command.Args)
                    {
                        _arguments.Add(argument);
                    }
                    _commandStack.Push(_command);
                }
            }
            else if (_lastOject != null)
            {
                if (_lastOject is SchemaField)
                {
                    var arg = (_lastOject as SchemaField).Args.FirstOrDefault(a => a.Name == e.Item.Text);
                    if (arg != null)
                    {
                        _lastObjectList.Clear();
                        if (popupMenu == null)
                            return;
                        if (popupMenu.Items.DataBindings != null)
                            popupMenu.Items.DataBindings.Clear();
                        var argType = _schemaTypes.FirstOrDefault(t => t.Name == arg.Type.OfType.Name);
                        List<string> fields = new List<string>();
                        if (argType.Kind == "INPUT_OBJECT")
                        {
                            _lastOject = argType;
                            _commandStack.Push(argType);
                            foreach (var field in argType.InputFields)
                            {
                                fields.Add(field.Name);
                                _lastObjectList.Add(field.Name, field);
                            }
                            popupMenu.Items.SetAutocompleteItems(fields);
                        }
                    }
                }
            }
        }

        private void BuildHierarchy(SchemaType type, Dictionary<string, SchemaType> hierarchy)
        {
        }
        public string Token
        {
            get => rtbToken.Text;
            set
            {
                rtbToken.Text = value;
                if (string.IsNullOrEmpty(value))
                    return;
                var handler = new JwtSecurityTokenHandler();
                var jwtSecurityToken = handler.ReadJwtToken(value);
                if (jwtSecurityToken != null)
                {
                    lblUserId.Text = $"{jwtSecurityToken.Claims.ToArray()[1]} {jwtSecurityToken.Claims.First()}";
                }
            }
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
                _commandFile = dialog.FileName;
                LoadCommands(dialog.FileName);
                Properties.Settings.Default.CommandFile = _commandFile;
                Properties.Settings.Default.Save();
                toolStripStatusLabel2.Text = dialog.FileName;
            }
        }

        private void LoadCommands(string fileName)
        {
            gbRequest.Text = $"Request ({Path.GetFileName(fileName)})";
            cmsUrls.Items.Clear();
            int selectedCommandIndex = tscmbxCommands.SelectedIndex;
            using (StreamReader sr = new StreamReader(fileName))
            {
                _graphQLCommands = JsonConvert.DeserializeObject<GraphQLCommands>(sr.ReadToEnd());
                _commands = _graphQLCommands.Commands;
                foreach (var url in _graphQLCommands.URLs)
                {
                    cmsUrls.Items.Add(url);
                }
                SetCommands();
            }
            if (selectedCommandIndex < tscmbxCommands.Items.Count)
                tscmbxCommands.SelectedIndex = selectedCommandIndex;
        }

        private void tscmbxCommands_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedCommand = tscmbxCommands.SelectedItem as Command;
            SetCommand();
        }

        private async void tsbtnRunCommand_Click(object sender, EventArgs e)
        {
            fctxtbResponse.Text = "";

            if (tsbtnUseGuidCorrelationId.Checked)
            {
                _CorrelationId = Guid.NewGuid().ToString();
            }
            else if (!string.IsNullOrEmpty(tstxtbCorrelationId.Text))

            {
                _CorrelationId = $"{tstxtbCorrelationId.Text}.{DateTime.Now: ddMMyyHHmmss}";
            }
            else
            {
                _CorrelationId = $"CorrelationId.{DateTime.Now: ddMMyyHHmmss}";
            }

            this.Cursor = Cursors.WaitCursor;
            using (var client = new GraphQLHttpClient(txtbUrl.Text, new NewtonsoftJsonSerializer()))
            {
                GraphQLResponse<dynamic> response;
                if (cbxRequireToken.Checked)
                    client.HttpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer\r\n {Token}");
                else
                    client.HttpClient.DefaultRequestHeaders.Add("Authorization", $"Basic");

                client.HttpClient.DefaultRequestHeaders.Add("X-Correlation-ID", _CorrelationId);

                var request = new GraphQLRequest()
                {
                    Query = fctxtbPayload.Text,
                };

                if (!string.IsNullOrEmpty(fctxtbVariables.Text))
                {
                    request.Variables = JsonConvert.DeserializeObject(fctxtbVariables.Text);
                }
                try
                {
                    string json = null;
                    response = await client.SendQueryAsync<dynamic>(request);
                    Response responseObject = new Response();
                    if (response.Data != null)
                    {
                        responseObject.Data = response.Data;
                        //var pageinfoString = ((JObject)responseObject.Data)["tags"]["pageInfo"];
                    }
                    if (response.Errors != null)
                        responseObject.Errors = response.Errors;

                    json = JsonConvert.SerializeObject(responseObject, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, ContractResolver = new CamelCasePropertyNamesContractResolver() });
                    fctxtbResponse.Text = json.ToFormattedJson();
                }
                catch (GraphQLHttpRequestException ex)
                {
                    string json = (ex as GraphQLHttpRequestException).Content.ToFormattedJson();
                    fctxtbResponse.Text = $"{json}";

                }
                catch (Exception ex)
                {
                    groupBox5.Text = $"Response Status";
                    fctxtbResponse.Text = $"{ex.Message}\r\n{ex.StackTrace}";
                }
            }
            this.Cursor = Cursors.Default;
        }

        private void tsbtnEditCommands_Click(object sender, EventArgs e)
        {
            CommandEditor dialog = new CommandEditor()
            {
                CommandFile = _commandFile,
                Types = _schemaTypes,
                ContainerForm = this.MdiParent as ContainerForm,
                Variables = (this.MdiParent as ContainerForm).Variables
            };
            dialog.FormClosed += Dialog_FormClosed;
            dialog.Show();
        }

        private void Dialog_FormClosed(object sender, FormClosedEventArgs e)
        {
            var dialog = sender as CommandEditor;
            if (dialog.DialogResult == DialogResult.OK)
            {
                _commandFile = dialog.CommandFile;
                LoadCommands(_commandFile);
            }
        }

        private void tsbtnGetToken_Click(object sender, EventArgs e)
        {
            var parent = MdiParent as ContainerForm;
            if (parent.TokenIsValid)
            {
                Token = parent.Token;
            }
            else
            {
                parent.GetToken();
                Token = parent.Token;
            }
            tsbtnRunCommand.Enabled = IsValidToken &&
                !string.IsNullOrEmpty(_selectedCommand?.URL) &&
                !string.IsNullOrEmpty(_selectedCommand?.CommandText);
        }

        private void SetCommands()
        {
            fctxtbResponse.Text = "";
            tscmbxCommands.Items.Clear();
            if (_commands != null)
            {
                tscmbxCommands.Items.AddRange(_commands.ToArray());
            }
        }

        private void SetCommand()
        {
            fctxtbResponse.Text = "";
            if (_selectedCommand != null)
            {
                Text = $"GraphQL Client ({_selectedCommand.Name})";
                txtbUrl.Text = _selectedCommand.URL;
                txtbDescription.Text = _selectedCommand.Description;
                fctxtbPayload.Text = _selectedCommand.CommandText;
                fctxtbVariables.Text = _selectedCommand.Variables;
                tsbtnRunCommand.Enabled = IsValidToken &&
                    !string.IsNullOrEmpty(_selectedCommand.URL) &&
                    !string.IsNullOrEmpty(_selectedCommand.CommandText);
            }
            else
            {
                txtbUrl.Text = "";
                Text = $"GraphQL Client";
                txtbDescription.Text = "";
                fctxtbVariables.Text = "";
                fctxtbPayload.Text = "";
                tsbtnRunCommand.Enabled = false;
            }
        }

        private void rtbToken_TextChanged(object sender, EventArgs e)
        {
            rtbToken.BackColor = IsValidToken ? Color.LightGreen : Color.LightCoral;
            if (string.IsNullOrEmpty(rtbToken.Text))
                return;
            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(rtbToken.Text);
            if (jwtSecurityToken != null)
            {
                lblUserId.Text = $"{jwtSecurityToken.Claims.ToArray()[1]} {jwtSecurityToken.Claims.First()}";
            }
        }

        private bool IsValidToken
        {
            get
            {
                if (cbxRequireToken.Checked)
                {
                    if (string.IsNullOrEmpty(Token))
                        return false;
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var token = tokenHandler.ReadToken(Token);
                    var validTo = token.ValidTo.ToLocalTime();
                    return validTo > DateTime.Now;
                }
                return true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            rtbToken.BackColor = IsValidToken ? Color.LightGreen : Color.LightCoral;
            tsbtnRunCommand.Enabled = IsValidToken;
        }

        private void tsbtnZoomIn_Click(object sender, EventArgs e)
        {
            tslblZoom.Text = $"Zoom {fctxtbPayload.Zoom}%";
            fctxtbPayload.Zoom += 10;
            fctxtbResponse.Zoom += 10;
            fctxtbSchema.Zoom += 10;
            lbxTypes.Font = new Font(family: lbxTypes.Font.FontFamily, emSize: lbxTypes.Font.Size * 1.1f);
            //txtbUrl.Height = (int)(txtbUrl.Height * 1.1);
            txtbUrl.Font = new Font(family: txtbUrl.Font.FontFamily, emSize: txtbUrl.Font.Size * 1.1f);
            lblUserId.Font = new Font(family: lblUserId.Font.FontFamily, emSize: lblUserId.Font.Size * 1.1f);
            propertyGrid1.Font = new Font(family: propertyGrid1.Font.FontFamily, emSize: propertyGrid1.Font.Size * 1.1f);
            lbxTypes.Font = new Font(family: propertyGrid1.Font.FontFamily, emSize: propertyGrid1.Font.Size * 1.1f);
            groupBox9.Height = (int)(groupBox9.Height * 1.1);
        }

        private void tsbtnZoomOut_Click(object sender, EventArgs e)
        {
            tslblZoom.Text = $"Zoom {fctxtbPayload.Zoom}%";
            fctxtbPayload.Zoom -= 10;
            fctxtbResponse.Zoom -= 10;
            fctxtbSchema.Zoom -= 10;
            lbxTypes.Font = new Font(family: lbxTypes.Font.FontFamily, emSize: lbxTypes.Font.Size * 0.9f);
            //txtbUrl.Height = (int)(txtbUrl.Height * 0.9);
            txtbUrl.Font = new Font(family: txtbUrl.Font.FontFamily, emSize: txtbUrl.Font.Size * 0.9f);
            lblUserId.Font = new Font(family: lblUserId.Font.FontFamily, emSize: lblUserId.Font.Size * 0.9f);
            propertyGrid1.Font = new Font(family: propertyGrid1.Font.FontFamily, emSize: propertyGrid1.Font.Size * 0.9f);
            lbxTypes.Font = new Font(family: propertyGrid1.Font.FontFamily, emSize: propertyGrid1.Font.Size * 0.9f);
            groupBox9.Height = (int)(groupBox9.Height * 0.9);
        }

        private async void tsbtnGetSchema_Click(object sender, EventArgs e)
        {
            string query = @"query IntrospectionQuery {
  __schema {
    queryType {
      name
    }
    mutationType {
      name
    }
    subscriptionType {
      name
    }
    types {
      ...FullType
    }
    directives {
      name
      description
      locations
      args {
        ...InputValue
      }
    }
  }
}

fragment FullType on __Type {
  kind
  name
  description
  fields(includeDeprecated: true) {
    name
    description
    args {
      ...InputValue
    }
    type {
      ...TypeRef
    }
    isDeprecated
    deprecationReason
  }
  inputFields {
    ...InputValue
  }
  interfaces {
    ...TypeRef
  }
  enumValues(includeDeprecated: true) {
    name
    description
    isDeprecated
    deprecationReason
  }
  possibleTypes {
    ...TypeRef
  }
}

fragment InputValue on __InputValue {
  name
  description
  type {
    ...TypeRef
  }
  defaultValue
}

fragment TypeRef on __Type {
  kind
  name
  ofType {
    kind
    name
    ofType {
      kind
      name
      ofType {
        kind
        name
        ofType {
          kind
          name
          ofType {
            kind
            name
            ofType {
              kind
              name
              ofType {
                kind
                name
              }
            }
          }
        }
      }
    }
  }
}";



            using (var client = new GraphQLHttpClient(txtbUrl.Text, new NewtonsoftJsonSerializer()))
            {
                GraphQLResponse<dynamic> response;
                if (cbxRequireToken.Checked)
                    client.HttpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer\r\n {Token}");
                else
                    client.HttpClient.DefaultRequestHeaders.Add("Authorization", $"Basic");

                var request = new GraphQLRequest()
                {
                    Query = query,
                };

                if (!string.IsNullOrEmpty(fctxtbVariables.Text))
                {
                    request.Variables = fctxtbVariables.Text;
                }
                try
                {
                    lbxTypes.Items.Clear();
                    string json = null;
                    response = await client.SendQueryAsync<dynamic>(request);
                    Response responseObject = new Response();
                    if (response.Data != null)
                        responseObject.Data = response.Data;
                    if (response.Errors != null)
                        responseObject.Errors = response.Errors;

                    _SchemaObject = response.Data as JObject;

                    var types = _SchemaObject["__schema"]["types"];

                    _schemaTypes = JsonConvert.DeserializeObject<List<SchemaType>>(types.ToString());

                    json = JsonConvert.SerializeObject(responseObject, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, ContractResolver = new CamelCasePropertyNamesContractResolver() });
                    fctxtbSchema.Text = json.ToFormattedJson();
                    var mutations = GetMutations();
                    var queries = GetQueries();
                    treeView1.Nodes.Clear();
                    if (mutations != null && mutations.Any())
                    {
                        var node = treeView1.Nodes.Add("Mutation");
                        foreach (var mutation in mutations)
                        {
                            node.Nodes.Add(BuildTreeview(mutation));
                        }
                    }
                    if (queries != null && queries.Any())
                    {
                        var node = treeView1.Nodes.Add("Queries");
                        foreach (var q in queries)
                        {
                            node.Nodes.Add(BuildTreeview(q));
                        }
                    }
                    lbxTypes.Items.Clear();
                    lbxTypes.Items.AddRange(_schemaTypes.ToArray());
                }
                catch (GraphQLHttpRequestException ex)
                {
                    string json = (ex as GraphQLHttpRequestException).Content.ToFormattedJson();
                    fctxtbSchema.Text = $"{json}";

                }
                catch (Exception ex)
                {
                    groupBox5.Text = $"Response Status";
                    fctxtbSchema.Text = $"{ex.Message}\r\n{ex.StackTrace}";
                }
            }
        }

        private TreeNode BuildTreeview(SchemaField field)
        {
            var treeNode = new TreeNode(field.Name);
            if (field.Args != null)
            {
                foreach (var arg in field.Args)
                {
                    treeNode.Nodes.Add(BuildTreeview(arg));
                }
            }
            if (field.Type.OfType != null)
            {
                var type = _schemaTypes.FirstOrDefault(t => t.Name == field.Type.OfType.Name);
                treeNode.Nodes.Add(BuildTreeview(type));
            }
            treeNode.Tag = field;
            return treeNode;
        }

        private TreeNode BuildTreeview(SchemaType type)
        {
            if (type != null)
            {
                var treeNode = new TreeNode(type.Name);
                if (type.InputFields != null)
                {
                    foreach (var field in type.InputFields)
                    {
                        var childNode = treeNode.Nodes.Add(field.Name);
                        childNode.Tag = field;
                    }
                }
                if (type.Fields != null)
                {
                    foreach (var field in type.Fields)
                    {
                        var childNode = treeNode.Nodes.Add(field.Name);
                        childNode.Tag = field;
                    }
                }
                treeNode.Tag = type;
                return treeNode;
            }
            return null;
        }

        private TreeNode BuildTreeview(Argument arg)
        {
            var treeNode = new TreeNode(arg.Name);
            if (arg.Type.OfType != null)
            {
                var argType = _schemaTypes.FirstOrDefault(t => t.Name == arg.Type.OfType.Name);
                treeNode.Nodes.Add(BuildTreeview(argType));
            }
            treeNode.Tag = arg;
            return treeNode;
        }

        private void txtbUrl_TextChanged(object sender, EventArgs e)
        {
            tsbtnGetSchema.Enabled = !string.IsNullOrEmpty(txtbUrl.Text);
            tsbtnRunCommand.Enabled = !string.IsNullOrEmpty(txtbUrl.Text) && !string.IsNullOrEmpty(fctxtbPayload.Text);
        }

        private void fctxtbPayload_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            fctxtbPayload.ClearHints();
            int currentPlace = fctxtbPayload.SelectionStart;
            tsbtnRunCommand.Enabled = !string.IsNullOrEmpty(txtbUrl.Text) && !string.IsNullOrEmpty(fctxtbPayload.Text);
        }

        private void tscmbxTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbxTypes.Items.Clear();
            if (tscmbxTypes.SelectedItem as string == "Mutation")
            {
                SchemaField[] filtered = GetMutations();
                lbxTypes.Items.AddRange(filtered);
            }
            else if (tscmbxTypes.SelectedItem as string == "Query")
            {
                SchemaField[] filtered = GetQueries();
                lbxTypes.Items.AddRange(filtered);
            }
            else
            {
                lbxTypes.Items.AddRange(_schemaTypes.ToArray());
            }
        }

        private SchemaField[] GetQueries()
        {
            addQueryToolStripMenuItem.DropDownItems.Clear();
            var type = _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == "Query").FirstOrDefault();
            var filtered = type.Fields.ToArray();
            _lastObjectList.Clear();
            foreach (var field in filtered)
            {
                _lastObjectList.Add(field.Name, field);
                var item = new ToolStripMenuItem(field.Name);
                item.Click += AddQuery_Click;
                addQueryToolStripMenuItem.DropDownItems.Add(item);
                item.Tag = field;
            }
            return filtered;
        }

        private void AddQuery_Click(object sender, EventArgs e)
        {
            _graphQLQuery = new QueryTree();
            _graphQLQuery.Field = (SchemaField)(sender as ToolStripMenuItem).Tag;

            fctxtbPayload.Text = BuildQuery("query", (SchemaField)(sender as ToolStripMenuItem).Tag);
        }

        private string BuildQuery(string type, SchemaField queryDef)
        {
            var query = new StringBuilder();
            var alias = new StringBuilder();
            var parameters = new StringBuilder();
            var variables = new StringBuilder();
            var useVariables = Properties.Settings.Default.UseGraphQLVariables;
            if (queryDef.Args.Any())
            {
                if (useVariables)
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
                    var param = _schemaTypes.Where(t => t.Kind == "INPUT_OBJECT" && t.Name == typeName).FirstOrDefault();
                    if (param != null)
                    {
                        if (useVariables)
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
                        else
                        {
                            variables.AppendLine($"\t{arg.Name.ToCamelCase()}:");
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
                                    variables.Append($"\t\t{field.Name.ToCamelCase()}: \"\"");
                                }
                                variables.Append("\n\t}");
                            }
                        }
                    }
                    alias.Append($"${arg.Name}: {typeName}");
                }
                if (useVariables)
                    variables.AppendLine("\n}");
                alias.Append(") ");
            }
            if (useVariables)
            {
                query.AppendLine($"{type} {alias}{{ {queryDef.Name}(");
                query.AppendLine($"{parameters}\t) {{");
            }
            else
            {
                query.AppendLine($"{type} {{ {queryDef.Name}(");
                query.AppendLine($"{variables.ToString()})");
                query.AppendLine("{");
            }
            SchemaType queryType;
            if (queryDef.Type.Name != null)
                queryType = _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == queryDef.Type.Name).FirstOrDefault();
            else
                queryType = _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == queryDef.Type.OfType.Name).FirstOrDefault();

            var availableFields = new List<string>();
            foreach (var field in queryType.Fields)
            {
                availableFields.Add(field.Name);
            }
            var fields = new List<string>();
            if (availableFields.Count > 1)
            {
                fields = GetFields.SelectFields(availableFields, $"Select the fields of the {queryType.Name} you want to query");
            }
            else if (availableFields.Any())
            {
                fields.Add(availableFields.First());
            }
            AddFields(query, "\t\t", queryType, fields);
            query.AppendLine("\t}");
            query.AppendLine("}");
            fctxtbVariables.Text = useVariables ? variables.ToString() : "";
            return query.ToString();
        }

        private void AddFields(StringBuilder query, string indent, SchemaType queryType, List<string> fields)
        {
            foreach (var field in fields)
            {
                var fieldType = queryType.Fields.Where(f => f.Name == field).FirstOrDefault();
                query.AppendLine($"{indent}{field}");
                var fieldValueType = fieldType.Type.OfType != null ?
                    _schemaTypes.Where(t => t.Name == fieldType.Type.OfType.Name).FirstOrDefault() :
                    _schemaTypes.Where(t => t.Name == fieldType.Type.Name).FirstOrDefault();
                if (fieldValueType != null)
                {
                    if (fieldValueType.Fields != null)
                    {
                        query.AppendLine($"{indent}\t{{");
                        var availableFields = new List<string>();
                        foreach (var fieldDef in fieldValueType.Fields)
                        {
                            availableFields.Add(fieldDef.Name);
                        }
                        List<string> childFields = new List<string>();
                        if (availableFields.Count > 1)
                        {
                            childFields = GetFields.SelectFields(availableFields, $"Select the fields of the {fieldValueType.Name} you want to query");
                        }
                        else if (availableFields.Any())
                        {
                            childFields.Add(availableFields.First());
                        }
                        AddFields(query, indent + "\t\t", fieldValueType, childFields);
                        query.AppendLine($"{indent}\t}}");
                    }
                }
            }
        }

        private SchemaField[] GetMutations()
        {
            addMutationToolStripMenuItem.DropDownItems.Clear();
            var typeResult = _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == "Mutation");
            if (typeResult != null && typeResult.Any())
            {
                var type = typeResult.FirstOrDefault();
                var filtered = type.Fields.ToArray();

                _lastObjectList.Clear();
                foreach (var field in filtered)
                {
                    _lastObjectList.Add(field.Name, field);
                    var item = new ToolStripMenuItem(field.Name);
                    item.Click += AddMutation_Click;
                    item.Tag = field;
                    addMutationToolStripMenuItem.DropDownItems.Add(item);
                }
                return filtered;
            }
            return new SchemaField[0];
        }

        private void AddMutation_Click(object sender, EventArgs e)
        {
            fctxtbPayload.Text = BuildQuery("mutation", (SchemaField)(sender as ToolStripMenuItem).Tag);
        }

        private void lbxTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            propertyGrid1.SelectedObject = null;
            tsbtnFindObject.Enabled = false;
            tsbtnViewCode.Enabled = false;
            if (lbxTypes.SelectedItem != null)
            {
                propertyGrid1.SelectedObject = lbxTypes.SelectedItem;
                tsbtnFindObject.Enabled = true;
                tsbtnViewCode.Enabled = true;
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.Paste();
        }

        private void insertGuidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.InsertText($"{Guid.NewGuid()}");
        }

        private void insertDatenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.InsertText($"{DateTime.Now:yyyy-MM-dd}");
        }

        private void insertDateAndTimenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.InsertText($"{DateTime.Now:yyyy-MM-ddThh:mm:ss.fffZ}");
        }

        private void fctxtbPayload_SelectionChanged(object sender, EventArgs e)
        {
            _isMutation = fctxtbPayload.Lines[0].ToLower().Contains("mutation");
            _lastObjectList.Clear();
            int lineIndex = fctxtbPayload.Selection.Start.iLine;
            if (popupMenu == null)
                return;
            if (popupMenu.Items.DataBindings != null)
                popupMenu.Items.DataBindings.Clear();
            var line = fctxtbPayload.Lines[lineIndex];
            //if it is the first line
            if (lineIndex == 0)
            {
                if (line.Length == 0)
                {
                    List<string> list = new List<string>()
                    {
                        "mutation",
                        "query"
                    };
                    if (_schemaTypes != null)
                    {
                        _lastObjectList.Add("mutation", _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == "Mutation").FirstOrDefault());
                        _lastObjectList.Add("query", _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == "Query").FirstOrDefault());

                    }
                    popupMenu.Items.SetAutocompleteItems(list);
                }
                //if the line contains "mutation"
                else if (_schemaTypes != null)
                {
                    //Add all the mutations to the autocomplete
                    if (line.Contains("mutation"))
                    {
                        var mutations = GetMutations();
                        List<string> list = new List<string>();
                        foreach (var mutation in mutations)
                        {
                            list.Add(mutation.Name);
                        }
                        popupMenu.Items.SetAutocompleteItems(list);
                    }
                    //Add all the queries to the autocomplete
                    else if (line.Contains("query"))
                    {
                        var uqeries = GetQueries();
                        List<string> list = new List<string>();
                        foreach (var mutation in uqeries)
                        {
                            list.Add(mutation.Name);
                        }
                        popupMenu.Items.SetAutocompleteItems(list);
                    }
                    else
                    {
                        //Add the mutation and query types to the last object list
                        _lastObjectList.Add("mutation", _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == "Mutation").FirstOrDefault());
                        _lastObjectList.Add("query", _schemaTypes.Where(t => t.Kind == "OBJECT" && t.Name == "Query").FirstOrDefault());
                    }
                }
            }
            //If the line has only white spaces - Find the last non empty line
            if (lineIndex > 0)
            {
                while (line.Trim().Length == 0)
                {
                    line = fctxtbPayload.Lines[lineIndex--];
                }
            }
            //If the line eds with closing parentheses
            if (line.EndsWith(")"))
            {
                //Find the schema object that is the return type of the command
                if (_command != null)
                {
                    var returnType = _schemaTypes.FirstOrDefault(t => t.Name == _command.Type.Name);
                    if (returnType != null)
                    {
                        _commandStack.Push(returnType);
                        List<string> list = new List<string>();
                        foreach (var field in returnType.Fields)
                        {
                            list.Add(field.Name);
                        }
                        popupMenu.Items.SetAutocompleteItems(list);
                    }
                }
            }
            //If the line ends with closing braces
            else if (line.EndsWith("}"))
            {
                if (_commandStack.Count > 0)
                {
                    _commandStack.Pop();
                    _lastOject = _commandStack.Peek();
                    if (_lastOject is SchemaType)
                    {
                        var schemaType = _lastOject as SchemaType;
                        if (schemaType != null && schemaType.Kind != "SCALAR")
                        {
                            List<string> list = new List<string>();
                            foreach (var field in schemaType.Fields)
                            {
                                list.Add(field.Name);
                            }
                            popupMenu.Items.SetAutocompleteItems(list);
                        }
                    }
                }
            }
            /*/find the last object name before the selection
            else if (line.Trim().Trim('{').Trim().Length > 0)
            {
                SetAutocomplete(line.Trim().Trim('{').Trim().Trim('(').Trim(':'));
            }
            else
            {
                int currentLine = lineIndex;

                while (currentLine-- > 0)
                {
                    var currentLineText = fctxtbPayload.Lines[currentLine].Trim().Trim('{').Trim();
                    if (currentLineText.Length > 0)
                    {
                        SetAutocomplete(currentLineText.Trim('(').Trim(':'));
                        break;
                    }
                    else
                    {
                        if (currentLine == 0)
                        {
                            if (line.Length == 0)
                            {
                                List<string> list = new List<string>()
                                {
                                    "mutation",
                                    "query"
                                };
                                popupMenu.Items.SetAutocompleteItems(list);
                            }
                            break;
                        }
                    }
                };
            }
            */
        }

        private void SetAutocomplete(string line)
        {
            if (_schemaTypes != null)
            {
                var lastSpace = line.Trim().LastIndexOf(' ');
                lastSpace = lastSpace == -1 ? 0 : lastSpace;
                var lastWord = line.Substring(lastSpace);
                // If the mutation is the last word - Add arguments
                if (_isMutation)
                {
                    if (GetMutations().Any(e => e.Name == lastWord))
                    {
                        var field = GetMutations().FirstOrDefault(e => e.Name == lastWord);
                        List<string> list = new List<string>();
                        foreach (var argument in field.Args)
                        {
                            list.Add(argument.Name);
                        }
                        popupMenu.Items.SetAutocompleteItems(list);
                        return;
                    }
                }
                //else if the query is the last word - Add Arguments
                else if (!_isMutation && GetQueries().Any(e => e.Name == lastWord))
                {
                    var field = GetQueries().FirstOrDefault(e => e.Name == lastWord);
                    List<string> list = new List<string>();
                    foreach (var argument in field.Args)
                    {
                        list.Add(argument.Name);
                    }
                    popupMenu.Items.SetAutocompleteItems(list);
                    return;
                }
                var schemaType = _schemaTypes.FirstOrDefault(t => t.Name.ToLower() == lastWord.Trim().ToLower());
                if (schemaType != null && schemaType.Kind != "SCALAR")
                {
                    List<string> list = new List<string>();
                    foreach (var field in schemaType.Fields)
                    {
                        list.Add(field.Name);
                    }
                    popupMenu.Items.SetAutocompleteItems(list);
                }
            }
        }

        private void fctxtbPayload_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {

            }
        }

        private void fctxtbPayload_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.K | Keys.Control))
            {
                popupMenu.Show(true);
                e.Handled = true;
            }
        }

        private void cmsUrls_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            txtbUrl.Text = e.ClickedItem.Text;
        }

        private void pasteFromVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var sharedVariable = VariablePasteDialog.GetVariable(_parent.Variables);
            if (sharedVariable != null)
            {
                (contextMenuStrip1.SourceControl as FastColoredTextBoxNS.FastColoredTextBox).InsertText(sharedVariable.Value?.ToString());
            }
        }

        private void addToVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SharedVariables.AddVariable(_parent, (contextMenuStrip1.SourceControl as FastColoredTextBoxNS.FastColoredTextBox).SelectedText);
        }

        private void pasteFromVariablesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var sharedVariable = VariablePasteDialog.GetVariable(_parent.Variables);
            if (sharedVariable != null)
            {
                (contextMenuStrip2.SourceControl as RichTextBox).Text = sharedVariable.Value?.ToString();
            }
        }

        private void addToVariablesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SharedVariables.AddVariable(_parent, (contextMenuStrip2.SourceControl as RichTextBox).Text);
        }

        private void insertGUIDToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fctxtbVariables.InsertText(Guid.NewGuid().ToString());
        }

        private void insertdateAndTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbVariables.InsertText($"{DateTime.Now:yyyy-MM-ddThh:mm:ss.fffZ}");
        }

        private void tsbtnFindObject_Click(object sender, EventArgs e)
        {
            fctxtbSchema.ShowFindDialog((lbxTypes.SelectedItem as SchemaType).Name);
        }

        private void tsbtnViewCode_Click(object sender, EventArgs e)
        {
            var json = JsonConvert.SerializeObject(lbxTypes.SelectedItem as SchemaType, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, ContractResolver = new CamelCasePropertyNamesContractResolver() });
            TextViewer.ShowTest(json.ToFormattedJson(), fctxtb.Language.JSON);

        }

        private void stbtnUseGuidCorrelationId_Click(object sender, EventArgs e)
        {
            tsbtnUseGuidCorrelationId.Checked = !tsbtnUseGuidCorrelationId.Checked;
            tstxtbCorrelationId.Enabled = !tsbtnEditCommands.Checked;

            if (tsbtnUseGuidCorrelationId.Checked)
            {
                _CorrelationId = Guid.NewGuid().ToString();
            }
            else if (!string.IsNullOrEmpty(tstxtbCorrelationId.Text))

            {
                _CorrelationId = $"{tstxtbCorrelationId.Text}.{DateTime.Now: ddMMyyHHmmss}";
            }
            else
            {
                _CorrelationId = $"CorrelationId.{DateTime.Now: ddMMyyHHmmss}";
            }
        }

        private void tsbtnCopyCorrelationId_Click(object sender, EventArgs e)
        {
            SharedVariables.AddVariable(_parent, _CorrelationId, "CorrelationId");
        }

        private void treeView1_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Nodes.Count > 0)
            {
                foreach (TreeNode node in e.Node.Nodes)
                {
                    var schemaElement = node.Tag;
                    if (schemaElement != null)
                    {
                        if (schemaElement is SchemaType)
                            BuildTreeLeaves(schemaElement as SchemaType, e.Node);
                        if (schemaElement is Argument)
                            BuildTreeLeaves(schemaElement as Argument, e.Node);
                    }
                }
            }
        }

        private void BuildTreeLeaves(SchemaType schemaElement, TreeNode node)
        {
            if (schemaElement.Kind.Contains("OBJECT"))
            {
                if (node.Nodes.Count == 0)
                {
                    var childNodes = BuildTreeview(schemaElement).Nodes;
                    foreach (TreeNode node2 in childNodes)
                        node.Nodes.Add(node2);
                }
                else
                {
                    foreach (TreeNode childNode in node.Nodes)
                    {
                        var childSchemaElement = childNode.Tag;
                        if (childSchemaElement is SchemaType)
                        {
                            BuildTreeLeaves(childSchemaElement as SchemaType, childNode);
                        }
                        else if (childSchemaElement is SchemaField)
                        {
                            BuildTreeLeaves(childSchemaElement as SchemaField, childNode);
                        }
                    }
                }
            }
        }

        private void BuildTreeLeaves(SchemaField schemaElement, TreeNode node)
        {
            if (schemaElement.Type.Kind.Contains("OBJECT"))
            {
                if (node.Nodes.Count == 0)
                {
                    var childNodes = BuildTreeview(schemaElement).Nodes;
                    foreach (TreeNode node2 in childNodes)
                        node.Nodes.Add(node2);
                }
                else
                {
                    foreach (TreeNode childNode in node.Nodes)
                    {
                        var childSchemaElement = childNode.Tag;
                        if (childSchemaElement is SchemaType)
                        {
                            BuildTreeLeaves(childSchemaElement as SchemaType, childNode);
                        }
                    }
                }
            }
            if(schemaElement.Type.Kind.Contains("LIST"))
            {
                if (node.Nodes.Count == 0)
                {
                    var childElement = _schemaTypes.FirstOrDefault(t => t.Name == schemaElement.Type.OfType.Name);
                    var childNodes = BuildTreeview(childElement);
                    node.Nodes.Add(childNodes);
                }
                else
                {
                    foreach (TreeNode childNode in node.Nodes)
                    {
                        var childSchemaElement = childNode.Tag;
                        if (childSchemaElement is SchemaType)
                        {
                            BuildTreeLeaves(childSchemaElement as SchemaType, childNode);
                        }
                    }
                }

            }
        }

        private void BuildTreeLeaves(Argument schemaElement, TreeNode node)
        {
            if (node.Nodes.Count == 0)
            {
                BuildTreeSubLeaves(schemaElement, node);
            }
            else
            {
                foreach (TreeNode childNode in node.Nodes)
                {
                    if (childNode.Nodes.Count == 0)
                    {
                        var childNodeElement = childNode.Tag as Argument; 
                        var childElement = _schemaTypes.FirstOrDefault(t => t.Name == (childNodeElement.Type.OfType?.Name ?? childNodeElement.Type.Name));
                        BuildTreeSubLeaves(childElement, childNode);
                    }
                }
            }
        }

        private void BuildTreeSubLeaves(Argument schemaElement, TreeNode node)
        {
            if (schemaElement.Type.Kind == "NON_NULL")
            {
                if (schemaElement.Type.OfType.Kind.Contains("OBJECT"))
                {
                    var childElement = _schemaTypes.FirstOrDefault(t => t.Name == schemaElement.Type.OfType.Name);
                    var childNodes = BuildTreeview(childElement);
                    node.Nodes.Add(childNodes);
                }
            }
            else
            {
                if (schemaElement.Type.Kind.Contains("OBJECT"))
                {
                    var childElement = _schemaTypes.FirstOrDefault(t => t.Name == schemaElement.Type.Name);
                    var childNodes = BuildTreeview(childElement);
                    node.Nodes.Add(childNodes);
                }
                else
                    node.Nodes.Add(new TreeNode(schemaElement.Type.Name));
            }
        }

        private void BuildTreeSubLeaves(SchemaType schemaElement, TreeNode node)
        {
            if (schemaElement.Kind == "NON_NULL")
            {
                if (schemaElement.OfType.Kind.Contains("OBJECT"))
                {
                    var childElement = _schemaTypes.FirstOrDefault(t => t.Name == schemaElement.OfType.Name);
                    var childNodes = BuildTreeview(childElement);
                    node.Nodes.Add(childNodes);
                }
            }
            else if (schemaElement.Kind.Contains("OBJECT"))
            {
                var childElement = _schemaTypes.FirstOrDefault(t => t.Name == schemaElement.Name);
                var childNodes = BuildTreeview(childElement);
                node.Nodes.Add(childNodes);
            }
        }
    }
}
