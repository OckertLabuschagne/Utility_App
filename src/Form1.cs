using System;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Configuration;
using System.Net.Http.Headers;
using System.Data;

using Microsoft.IdentityModel;

using Newtonsoft.Json;

using Npgsql;

using Utilities.Models;
using Utilities.Dialogs;
using Utilities.Enums;
using Utilities.Extensions;

namespace Utilities
{
    public partial class Form1 : Form
    {
        List<Command> _commands;
        List<Query> _queries;
        Command _selectedCommand;
        Query _query;
        ConnectionStringSettings _currentConnectionString;
        string _queryFileName;
        DataTable _schemaTable;
        public Form1()
        {
            InitializeComponent();
            tscmbxCommands.ComboBox.DisplayMember = "Name";
            tscmbxConnections.ComboBox.DisplayMember = "Name";
            tscmbxQueries.ComboBox.DisplayMember = "Name";
            foreach (ConnectionStringSettings connectionString in ConfigurationManager.ConnectionStrings)
            {
                if (connectionString.ElementInformation.Source != null)
                    tscmbxConnections.Items.Add(connectionString);
            }
        }

        private void btnToUpper_Click(object sender, EventArgs e)
        {
            txtbUpper.Text = txtbLower.Text.ToUpper();
        }

        private void btnToLower_Click(object sender, EventArgs e)
        {
            txtbLower.Text = txtbUpper.Text.ToLower();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            fctxtbSQL.Text = $"({fctxtbData.Text.Replace("  ", ",").Replace('\"', '\'').Replace("\r\n", "),\r\n(").Replace(",,", ", NULL,").Replace(",,", ", NULL,").Replace(", )", ", NULL)").Replace("' '", "', '")})";
        }

        private void tsbtnLogIn_Click(object sender, EventArgs e)
        {
        }

        private void tscmbxCommands_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedCommand = tscmbxCommands.SelectedItem as Command;
            SetCommand();
        }

        private async void tsbtnRunCommand_Click(object sender, EventArgs e)
        {
            string requestString = $"{{\r\n\"query\":\"{fctxtbPayload.Text}\",\r\n\"variables\":{fctxtbVariables.Text}\n\r}}";
            StringContent content = new StringContent(requestString,
                Encoding.UTF8,
                "application/json");


            using(HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {rtbToken.Text}");
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.BaseAddress = new Uri(txtbUrl.Text);
                var response = await httpClient.PostAsync(txtbUrl.Text, content);
            }
        }

        private void tsbtnEditCommands_Click(object sender, EventArgs e)
        {
            CommandEditor dialog = new CommandEditor();
            dialog.ShowDialog();
        }

        private void tsbtnOpenCommandFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog()
            {
                Filter = "Json files(*.json)|*.json|All files(*.*)|*.*"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                gbRequest.Text = $"Request ({dialog.FileName})";
                StreamReader sr = new StreamReader(dialog.FileName);
               _commands = JsonConvert.DeserializeObject<List<Command>>(sr.ReadToEnd());
                SetCommands();
            }
        }

        private void SetCommands()
        {
            tscmbxCommands.Items.Clear();
            if(_commands != null)
            {
                tscmbxCommands.Items.AddRange(_commands.ToArray());
            }
        }
        private void SetCommand()
        {
            if(_selectedCommand != null)
            {
                txtbUrl.Text = _selectedCommand.URL;
                txtbDescription.Text = _selectedCommand.Description;
                fctxtbPayload.Text = _selectedCommand.CommandText;
                fctxtbVariables.Text = _selectedCommand.Variables;
            }
            else
            {
                txtbUrl.Text = "";
                txtbDescription.Text = "";
                fctxtbPayload.Text = "";
            }
        }

        private void tscmbxConnections_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentConnectionString = tscmbxConnections.SelectedItem as ConnectionStringSettings;
            tsbtnExecuteQuery.Enabled = _currentConnectionString != null && !string.IsNullOrEmpty(fctxtbQuery.Text);
        }

        private void tsbtnExecuteQuery_Click(object sender, EventArgs e)
        {
            dgvData.Columns.Clear();
            fctxtbCellViewer.Text = "";
            using (NpgsqlConnection npgsqlConnection = new NpgsqlConnection(_currentConnectionString.ConnectionString))
            {
                npgsqlConnection.Open();
                tscmbxFields.Items.Clear();
                var command = npgsqlConnection.CreateCommand();
                command.CommandText = fctxtbQuery.Text;
                if (_query.QueryType == QueryType.Query)
                {
                    using (var reader = command.ExecuteReader())
                    {
                        _schemaTable = reader.GetSchemaTable();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var columnName = reader.GetName(i);
                            dgvData.Columns.Add($"col_{columnName}", columnName);
                            tscmbxFields.Items.Add(columnName);
                        }
                        while (reader.Read())
                        {
                            var rowIndex = dgvData.Rows.Add();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                dgvData[i, rowIndex].Value = reader.GetValue(i);
                            }
                        }
                    }
                }
                else
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private void dgvData_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dgvData.CurrentCell != null)
            {
                var rowIndex = dgvData.CurrentCell.RowIndex;
                if (tscmbxFields.SelectedItem != null)
                {
                    var columnIndex = dgvData.Columns[$"col_{tscmbxFields.SelectedItem}"].Index;
                    var dataType = tscmbxDataType.SelectedItem as string;
                    switch (dataType)
                    {
                        case "Json":
                            fctxtbCellViewer.Text = Format_json(dgvData[columnIndex, rowIndex].Value?.ToString());
                            break;
                        default:
                            fctxtbCellViewer.Text = dgvData[columnIndex, rowIndex].Value?.ToString();
                            break;
                    }
                }
            }
        }

        private void tscmbxDataType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var dataType = tscmbxDataType.SelectedItem as string;
            switch(dataType)
            {
                case "Json":
                    fctxtbCellViewer.Language = FastColoredTextBoxNS.Language.JSON;
                    break;
                default:
                    fctxtbCellViewer.Language = FastColoredTextBoxNS.Language.Custom;
                    break;
            }
        }
        private string Format_json(string json)
        {
            if(json == null)
                return null;
            dynamic parsedJson = JsonConvert.DeserializeObject(json);
            return JsonConvert.SerializeObject(parsedJson, Formatting.Indented);
        }

        private void fctxtbQuery_Leave(object sender, EventArgs e)
        {
            tsbtnExecuteQuery.Enabled = _currentConnectionString != null && !string.IsNullOrEmpty(fctxtbQuery.Text);
        }

        private void tsbtnEditQueries_Click(object sender, EventArgs e)
        {
            var dialog = new QueryEditor()
            {
                QueryList = _queries,
                FileName = _queryFileName
            };
            dialog.ShowDialog();
            var selectedQuery = tscmbxQueries.SelectedIndex;
            if (_queryFileName == dialog.FileName)
            {
                using (var reader = new StreamReader(_queryFileName))
                {
                    _queries = JsonConvert.DeserializeObject<List<Query>>(reader.ReadToEnd());
                    reader.Close();
                }
                tscmbxQueries.Items.Clear();
                tscmbxQueries.Items.AddRange(_queries.ToArray());
            }
            tscmbxQueries.SelectedIndex = selectedQuery < tscmbxQueries.Items.Count ? selectedQuery : 0;
        }

        private void tsbtnOpenQueries_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog()
            {
                Filter = "Json files(*.json)|*.json|All files(*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _queryFileName = dialog.FileName;
                using (var reader = new StreamReader(dialog.FileName))
                {
                    _queries = JsonConvert.DeserializeObject<List<Query>>(reader.ReadToEnd());
                    reader.Close();
                }
                tscmbxQueries.Items.Clear();
                tscmbxQueries.Items.AddRange(_queries.ToArray());   
            }
        }

        private void tscmbxQueries_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvData.Rows.Clear();
            dgvData.Columns.Clear();
            _query = tscmbxQueries.SelectedItem as Query;
            if(_queries == null)
            {
                fctxtbQuery.Text = "";
                tsbtnExecuteQuery.Enabled = false;
            }
            else
            {
                fctxtbQuery.Text = _query.CommandText;
                tslblQueryType.Text = _query.QueryType == QueryType.Query ? "Query" : "Command";
                tsbtnExecuteQuery.Enabled = _currentConnectionString != null && !string.IsNullOrEmpty(fctxtbQuery.Text);
            }
        }

        private void tsbtnCreateInsertScript_Click(object sender, EventArgs e)
        {
            StringBuilder command = new StringBuilder();
        }
    }
}
