using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text;

using Npgsql;

using Newtonsoft.Json;

using Utilities.Models;
using Utilities.Dialogs;
using Utilities.Enums;
using Utilities.Extensions;
using System.Diagnostics;

namespace Utilities.Dialogs
{
    public partial class QueryForm : Form
    {
        List<Query> _queries;
        ConnectionStringSettings _currentConnectionString;
        IDbConnection _connection;
        string _queryFileName;
        DataTable _schemaTable;
        Query _query;
        string _selectedField;
        FastColoredTextBoxNS.Language _language;
        public QueryForm()
        {
            InitializeComponent();
            tscmbxConnections.ComboBox.DisplayMember = "Name";
            tscmbxQueries.ComboBox.DisplayMember = "Name";
            foreach (ConnectionStringSettings connectionString in ConfigurationManager.ConnectionStrings)
            {
                if (connectionString.ElementInformation.Source != null)
                    tscmbxConnections.Items.Add(connectionString);
            }
            if (Properties.Settings.Default.LastConnectionIndex < tscmbxConnections.Items.Count)
                tscmbxConnections.SelectedIndex = Properties.Settings.Default.LastConnectionIndex;
            _queryFileName = Properties.Settings.Default.QueryFile;
            if (!string.IsNullOrEmpty(_queryFileName))
                LoadQueries();
            _selectedField = Properties.Settings.Default.SelectedField;
            _language = (FastColoredTextBoxNS.Language)Enum.Parse(typeof(FastColoredTextBoxNS.Language), Properties.Settings.Default.SelectedLanguage);
        }


        public ContainerForm ContainerForm { get; set; }

        protected override void OnLoad(EventArgs e)
        {
            ContainerForm = MdiParent as ContainerForm;
        }

        private void tscmbxConnections_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentConnectionString = tscmbxConnections.SelectedItem as ConnectionStringSettings;
            tsbtnExecuteQuery.Enabled = _currentConnectionString != null && !string.IsNullOrEmpty(queryBuilder.SQL);
            Properties.Settings.Default.LastConnectionIndex = tscmbxConnections.SelectedIndex;
            Properties.Settings.Default.Save();
            _connection = new NpgsqlConnection(_currentConnectionString.ConnectionString);
            queryBuilder.Connection = _connection;
            queryBuilder.LoadSchema();
        }

        private void tsbtnExecuteQuery_Click(object sender, EventArgs e)
        {
            dgvData.Columns.Clear();
            fctxtbCellViewer.Text = "";
            Stopwatch stopwatch = new Stopwatch();
            try
            {
                using (NpgsqlConnection npgsqlConnection = new NpgsqlConnection(_currentConnectionString.ConnectionString))
                {
                    npgsqlConnection.Open();
                    tscmbxFields.Items.Clear();
                    var command = npgsqlConnection.CreateCommand();
                    command.CommandText = queryBuilder.SQL;
                    if (_query != null)
                    {
                        if (_query.QueryType == QueryType.Query)
                        {
                            if (dgvParameters.Rows.Count > 0)
                            {
                                if (dgvParameters[0, 0].Value != null)
                                {
                                    foreach (DataGridViewRow row in dgvParameters.Rows)
                                    {
                                        if (row.Cells[0].Value != null)
                                            command.Parameters.Add(row.Cells[0].Value.ToString());
                                        else
                                            command.Parameters.Add(new NpgsqlParameter() { Value = null });
                                    }
                                }
                            }
                            stopwatch.Start();
                            using (var reader = command.ExecuteReader())
                            {
                                stopwatch.Stop();
                                lblDuration.Text = $"{stopwatch.Elapsed.TotalSeconds:#0.000}s";
                                _schemaTable = reader.GetSchemaTable();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var columnName = reader.GetName(i);
                                    int columnIndex = dgvData.Columns.Add($"col_{columnName}", columnName);
                                    dgvData.Columns[columnIndex].Tag = _schemaTable.Rows[i][24];
                                    tscmbxFields.Items.Add(columnName);
                                }
                                tscmbxFields.SelectedItem = _selectedField;
                                tscmbxDataType.SelectedItem = _language == FastColoredTextBoxNS.Language.JSON ? "Json" : "Text";
                                while (reader.Read())
                                {
                                    var rowIndex = dgvData.Rows.Add();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        dgvData[i, rowIndex].Value = reader.GetValue(i);
                                    }
                                }
                                lblNumberOfRecords.Text = $"{dgvData.RowCount} resords";
                            }
                        }
                        else
                        {
                            var results = command.ExecuteNonQuery();
                            MessageBox.Show($"{results} records, effected");
                        }
                    }
                    else
                    {
                        if (tsbtnQuery.Checked)
                        {
                            stopwatch.Start();
                            using (var reader = command.ExecuteReader())
                            {
                                stopwatch.Stop();
                                lblDuration.Text = $"{stopwatch.Elapsed.TotalSeconds:#0.000}s";
                                _schemaTable = reader.GetSchemaTable();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var columnName = reader.GetName(i);
                                    int columnIndex = dgvData.Columns.Add($"col_{columnName}", columnName);
                                    dgvData.Columns[columnIndex].Tag = _schemaTable.Rows[i][24];
                                    tscmbxFields.Items.Add(columnName);
                                }
                                tscmbxFields.SelectedItem = _selectedField;
                                tscmbxDataType.SelectedItem = _language == FastColoredTextBoxNS.Language.JSON ? "Json" : "Text";
                                while (reader.Read())
                                {
                                    var rowIndex = dgvData.Rows.Add();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        dgvData[i, rowIndex].Value = reader.GetValue(i);
                                    }
                                }
                                lblNumberOfRecords.Text = $"{dgvData.RowCount} resords";
                            }
                        }
                        else
                        {
                            var results = command.ExecuteNonQuery();
                            MessageBox.Show($"{results} records, effected");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void tsbtnOpenQueries_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Queries");
            if(!Directory.Exists(rootPath))
                Directory.CreateDirectory(rootPath);
            OpenFileDialog dialog = new OpenFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "Json files(*.json)|*.json|All files(*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _queryFileName = dialog.FileName;
                LoadQueries();
                Properties.Settings.Default.QueryFile = _queryFileName;
            }
        }

        private void LoadQueries()
        {
            if (File.Exists(_queryFileName))
            {
                using (var reader = new StreamReader(_queryFileName))
                {
                    _queries = JsonConvert.DeserializeObject<List<Query>>(reader.ReadToEnd());
                    reader.Close();
                }
                tscmbxQueries.Items.Clear();
                tscmbxQueries.Items.AddRange(_queries.ToArray());
                tsslblFileName.Text = _queryFileName;
            }
        }

        private void tscmbxQueries_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvData.Rows.Clear();
            dgvData.Columns.Clear();
            _query = tscmbxQueries.SelectedItem as Query;
            if (_query == null)
            {
                queryBuilder.SQL = "";
                Text = $"Query";
                tsbtnExecuteQuery.Enabled = false;
                dgvParameters.Rows.Clear();
                gbParameters.Width = 20;
                btnToggleParameters.Image = Properties.Resources.LeftArrow_16;
            }
            else
            {
                dgvParameters.Rows.Clear();
                queryBuilder.SQL = _query.CommandText;
                Text = $"Query ({_query.Name})";
                int count = queryBuilder.SQL.Where(c => c == '?').Count();
                if (count > 0)
                {
                    if (queryBuilder.SQL.ToUpper().Contains("INSERT"))
                    {
                        //find the first open parenthesis
                        int start = queryBuilder.SQL.IndexOf('(');
                        //find the first close parenthesis
                        int end = queryBuilder.SQL.IndexOf(')', start);
                        var fieldList = queryBuilder.SQL.Substring(start + 1, end - start - 1);
                        //split the field numes between the parenthesis
                        var fields = fieldList.Split(',');
                        dgvParameters.Columns.Insert(0, new DataGridViewTextBoxColumn() { HeaderText = "Column", ReadOnly = true });
                        //Add a row in the parameter data grid view for each field
                        for (int x = 0; x < fields.Length; x++)
                        {
                            dgvParameters.Rows.Add(fields[x]);
                        }
                    }
                    else
                    {
                        dgvParameters.Rows.Add(count);
                    }
                    gbParameters.Width = 400;
                }
                else
                {
                    gbParameters.Width = 20;
                }
                tsbtnQuery.Checked = _query.QueryType == QueryType.Query;
                tsbtnCommand.Checked = !tsbtnQuery.Checked;
                tsbtnExecuteQuery.Enabled = _currentConnectionString != null && !string.IsNullOrEmpty(queryBuilder.SQL);
            }
        }

        private void tsbtnEditQueries_Click(object sender, EventArgs e)
        {
            var dialog = new QueryEditor()
            {
                QueryList = _queries,
                FileName = _queryFileName,
                Connection = new NpgsqlConnection(_currentConnectionString.ConnectionString)
            };
            dialog.FormClosed += Dialog_FormClosed;
            dialog.Show();
        }

        private void Dialog_FormClosed(object sender, FormClosedEventArgs e)
        {
            var selectedQuery = _query;
            if (_queryFileName == (sender as QueryEditor).FileName)
            {
                using (var reader = new StreamReader(_queryFileName))
                {
                    _queries = JsonConvert.DeserializeObject<List<Query>>(reader.ReadToEnd());
                    reader.Close();
                }
                tscmbxQueries.Items.Clear();
                tscmbxQueries.Items.AddRange(_queries.ToArray());
            }
            if (selectedQuery != null)
                tscmbxQueries.SelectedItem = _queries.Where(q => q.Name == selectedQuery.Name).FirstOrDefault();
        }

        private void tsbtnCreateInsertScript_Click(object sender, EventArgs e)
        {
            //create the script
            //find the table name
            string expression = "(?<=from )\\w+.\\w+";
            Regex regex = new Regex(expression);
            var match = regex.Match(queryBuilder.SQL);
            //build the script
            var script = new StringBuilder();
            var columnsNames = "\"";
            var isFirst = true;
            foreach (DataGridViewColumn column in dgvData.Columns)
            {
                if (isFirst)
                    isFirst = false;
                else
                    columnsNames += "\", \"";
                columnsNames += column.HeaderText;
            }
            script.AppendLine($"INSERT INTO {match.Value} ({columnsNames}\")");
            script.AppendLine($"VALUES");
            foreach (DataGridViewRow row in dgvData.Rows)
            {
                var values = "";
                isFirst = true;
                for (int i = 0; i < dgvData.Columns.Count; i++)
                {
                    if (isFirst)
                        isFirst = false;
                    else
                        values += ", ";
                    if (row.Cells[i].Value.GetType() == typeof(DBNull))
                        values += "null";
                    else
                        values += $"'{row.Cells[i].Value}'";
                }
                if (row.Index < dgvData.Rows.Count - 1)
                {
                    script.AppendLine($"({values}),");
                }
                else
                {
                    script.AppendLine($"({values})");
                }
            }
            //show the script form
            var dialog = new SQLScripts();
            dialog.SQLScript = script.ToString();
            dialog.ShowDialog();
        }

        private void tscmbxFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedField = tscmbxFields.SelectedItem as string;
            Properties.Settings.Default.SelectedField = _selectedField;
            Properties.Settings.Default.Save();
            ShowData();
        }

        private void tscmbxDataType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var dataType = tscmbxDataType.SelectedItem as string;
            switch (dataType)
            {
                case "Json":
                    fctxtbCellViewer.Language = FastColoredTextBoxNS.Language.JSON;
                    break;
                default:
                    fctxtbCellViewer.Language = FastColoredTextBoxNS.Language.Custom;
                    break;
            }
            _language = fctxtbCellViewer.Language;
            Properties.Settings.Default.SelectedLanguage = Enum.GetName(typeof(FastColoredTextBoxNS.Language), _language);
            Properties.Settings.Default.Save();
            ShowData();
        }

        private void dgvData_CurrentCellChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        private void ShowData()
        {
            if (dgvData.CurrentCell != null)
            {
                fctxtbCellViewer.Language = _language;
                var rowIndex = dgvData.CurrentCell.RowIndex;
                if (_selectedField != null)
                {
                    var columnIndex = 0;
                    if (!string.IsNullOrEmpty(_selectedField) && dgvData.Columns[$"col_{_selectedField}"] != null)
                    {
                        columnIndex = dgvData.Columns[$"col_{_selectedField}"].Index;
                        switch (_language)
                        {
                            case FastColoredTextBoxNS.Language.JSON:
                                fctxtbCellViewer.Text = dgvData[columnIndex, rowIndex].Value?.ToString().ToFormattedJson();
                                break;
                            default:
                                fctxtbCellViewer.Text = dgvData[columnIndex, rowIndex].Value?.ToString();
                                break;
                        }
                    }
                }
            }
        }

        private void tsbtnGetSchema_Click(object sender, EventArgs e)
        {
            var dialog = new DatabaseSchema()
            {
                WindowState = FormWindowState.Normal,
                Connection = new NpgsqlConnection(_currentConnectionString.ConnectionString)
            };
            dialog.Show();
        }

        private void btnToggleParameters_Click(object sender, EventArgs e)
        {
            if (gbParameters.Width > 20)
            {
                gbParameters.Width = 20;
                btnToggleParameters.Image = Properties.Resources.LeftArrow_16;
                pnlMask.Visible = true;
            }
            else
            {
                gbParameters.Width = 400;
                btnToggleParameters.Image = Properties.Resources.RightArrow_16;
                pnlMask.Visible = false;
            }
        }

        private void gbParameters_Resize(object sender, EventArgs e)
        {
            btnToggleParameters.Image = gbParameters.Width == 20 ? Properties.Resources.LeftArrow_16 : Properties.Resources.RightArrow_16;
        }

        private void pasteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            dgvParameters.CurrentCell.Value = Clipboard.GetText();
        }

        private void newGuidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvParameters.CurrentCell.Value = Guid.NewGuid().ToString();
        }

        private void todayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvParameters.CurrentCell.Value = DateTime.Now.ToShortDateString();
        }

        private void nowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvParameters.CurrentCell.Value = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.fff Z");
        }

        private void nullToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvParameters.CurrentCell.Value = DBNull.Value;
        }

        private void tsbtnAddValues_Click(object sender, EventArgs e)
        {
            //find the values clause
            var values = queryBuilder.SQL.Substring(queryBuilder.SQL.ToUpper().IndexOf("VALUES") + 6);
            //If there are ? mark after the vlaule clause - replace everything after the values clause with the values from the gridview
            var newValues = new StringBuilder();
            bool isfirst = true;
            foreach (DataGridViewRow row in dgvParameters.Rows)
            {
                if (isfirst)
                    isfirst = false;
                else
                    newValues.Append(", ");
                newValues.Append(row.Cells[1].Value == DBNull.Value ? "NULL" : $"'{row.Cells[1].Value}'");
            }
            string command;
            if (queryBuilder.SQL.Any(c => c == '?'))
            {
                command = queryBuilder.SQL.Substring(0, queryBuilder.SQL.ToUpper().IndexOf("VALUES") + 6);
            }
            //Else add a new set of values
            else
                command = queryBuilder.SQL + ",\r\n";
            var valueString = $"({newValues})";
            command += valueString;
            queryBuilder.SQL = command;
            //clear the data grid views values
            foreach (DataGridViewRow row in dgvParameters.Rows)
            {
                row.Cells[1].Value = DBNull.Value;
            }
        }

        private void queryBuilder_SQLChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            tsbtnExecuteQuery.Enabled = _currentConnectionString != null && !string.IsNullOrEmpty(queryBuilder.SQL);
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvData.CurrentCell != null)
            {
                Clipboard.SetText(dgvData.CurrentCell.Value.ToString());
            }
        }

        private void tsbtnZoomIn_Click(object sender, EventArgs e)
        {
            fctxtbCellViewer.Zoom += 10;
            dgvData.Font = new System.Drawing.Font(dgvData.Font.FontFamily, 8.25f * fctxtbCellViewer.Zoom / 100);
            queryBuilder.Zoom += 10;
            tslblZoom.Text = $"Zoom {fctxtbCellViewer.Zoom}%";
        }

        private void tsbtnZoomOut_Click(object sender, EventArgs e)
        {
            fctxtbCellViewer.Zoom -= 10;
            dgvData.Font = new System.Drawing.Font(dgvData.Font.FontFamily, 8.25f * fctxtbCellViewer.Zoom / 100);
            queryBuilder.Zoom -= 10;
            tslblZoom.Text = $"Zoom {fctxtbCellViewer.Zoom}%";
        }

        private void tsbtnCommand_Click(object sender, EventArgs e)
        {
            tsbtnCommand.Checked = !tsbtnCommand.Checked;
            tsbtnQuery.Checked = !tsbtnCommand.Checked;
        }

        private void tsbtnQuery_Click(object sender, EventArgs e)
        {
            tsbtnQuery.Checked = !tsbtnQuery.Checked;
            tsbtnCommand.Checked = !tsbtnQuery.Checked;
        }

        private void queryBuilder_AddToSharedVariables(object sender, StringEventArgs e)
        {
            if (ContainerForm == null)
            {
                return;
            }
            SharedVariables.AddVariable(ContainerForm, e.Value);
        }

        private void queryBuilder_PasteFromSharedVariables(object sender, EventArgs e)
        {
            if (ContainerForm == null)
            {
                return;
            }
            var sharedVariable = VariablePasteDialog.GetVariable(ContainerForm.Variables);
            if (sharedVariable != null)
            {
                queryBuilder.PasteValue(sharedVariable.Value?.ToString());
            }
        }

        private void addToSharedVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ContainerForm == null)
            {
                return;
            }
            SharedVariables.AddVariable(ContainerForm, dgvData.CurrentCell.Value.ToString());
        }
    }
}
