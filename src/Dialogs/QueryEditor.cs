using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

using Newtonsoft.Json;

using Utilities.Models;
using Utilities.Enums;
using GraphQL.Validation;

namespace Utilities.Dialogs
{
    public partial class QueryEditor : Form
    {
        List<Query> _queryList = new List<Query>();
        string _fileName;
        Query _selectedQuery;
        bool _isDirty;
        IDbConnection _connection;
        public List<Query> QueryList { get => _queryList; set => SetQueryList(value); }
        public string FileName { get => _fileName; set => SetFileName(value); }

        public ContainerForm ContainerForm { get; set; }

        public IDbConnection Connection
        {
            get => _connection;
            set
            {
                _connection = value;
                tsbtnRefreshSchema.Enabled = _connection != null;
                queryBuilder.Connection = _connection;
                queryBuilder.LoadSchema();
            }
        }

        public QueryEditor()
        {
            InitializeComponent();
        }

        private void SetQueryList(List<Query> queries)
        {
            _queryList = queries;
            FillList();
        }

        private void SetFileName(string value)
        {
            _fileName = value;
            tsbslblFileName.Text = value;
        }

        private void lbxQueries_SelectedIndexChanged(object sender, EventArgs e)
        {
            tsbtnDelete.Enabled = lbxQueries.SelectedItem != null;
            _selectedQuery = lbxQueries.SelectedItem as Query;
            if (_selectedQuery != null)
            {
                txtbName.Text = _selectedQuery.Name;
                queryBuilder.SQL = _selectedQuery.CommandText?? "";
                rbtnCommand.Checked = _selectedQuery.QueryType == Enums.QueryType.Command;
                rbtnQuery.Checked = _selectedQuery.QueryType == Enums.QueryType.Query;
            }
            else
            {
                txtbName.Text = "";
                queryBuilder.SQL = "";
                rbtnCommand.Checked = false;
                rbtnQuery.Checked = true;
            }
        }

        private void tsbtnOpen_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Queries");
            lbxQueries.Items.Clear();
            var dialog = new OpenFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "Json files(*.json)|*.json|All files(*.*)|*.*",
                Title = "Open Query Definitions"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                SetFileName(dialog.FileName);
                using (var reader = new StreamReader(dialog.FileName))
                {
                    QueryList = JsonConvert.DeserializeObject<List<Query>>(reader.ReadToEnd());
                    reader.Close();
                }
                FillList();
            }
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            if (_isDirty)
            {
                _selectedQuery.CommandText = queryBuilder.SQL;
                _selectedQuery.Name = txtbName.Text;
            }
            if (string.IsNullOrEmpty(FileName))
            {
                var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Queries");
                var dialog = new SaveFileDialog()
                {
                    InitialDirectory = rootPath,
                    Filter = "Json files(*.json)|*.json|All files(*.*)|*.*",
                    Title = "Save Query Definitions",
                    DefaultExt = "*.json"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    FileName = dialog.FileName;
                }
                else
                {
                    return;
                }
            }
            using (var writer = new StreamWriter(FileName))
            {
                writer.Write(JsonConvert.SerializeObject(QueryList));
                writer.Flush();
            }
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            _selectedQuery = new Query()
            {
                Name = "New Query",
                QueryType = Enums.QueryType.Query
            };
            if (QueryList == null)
                _queryList = new List<Query>();
            _queryList.Add(_selectedQuery);
            FillList();
            lbxQueries.SelectedItem = _selectedQuery;
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            QueryList.Remove(_selectedQuery);
            FillList();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileName = "";
            QueryList = new List<Query>();
            FillList();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileName = "";
            tsbtnSave_Click(sender, e);
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void rbtnQuery_CheckedChanged(object sender, EventArgs e)
        {
            _selectedQuery.QueryType = rbtnQuery.Checked ? QueryType.Query : QueryType.Command;
        }

        private void FillList()
        {
            lbxQueries.Items.Clear();
            if (QueryList != null)
                lbxQueries.Items.AddRange(QueryList.ToArray());
        }

        private void txtbName_Leave(object sender, EventArgs e)
        {
            if (_selectedQuery != null)
            {
                _selectedQuery.Name = txtbName.Text;
                FillList();
                lbxQueries.SelectedItem = _selectedQuery;
            }
        }

        private void fctxtbQuery_Leave(object sender, EventArgs e)
        {
            if (_selectedQuery != null)
            {
                _selectedQuery.CommandText = queryBuilder.SQL;
                _isDirty = false;
            }
        }

        private void addGuidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //fctxtbQuery.InsertText($"'{Guid.NewGuid()}'");
        }

        private void addDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //fctxtbQuery.InsertText($"'{DateTime.Now:yyyy-MM-dd}'");
        }

        private void addDateSelectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //var retVal = DateInputDialog.GetDate();
            //if (retVal.Item1 == DialogResult.OK)
            //    fctxtbQuery.InsertText($"'{retVal.Item2:yyyy-MM-dd}'");
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //fctxtbQuery.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //fctxtbQuery.Paste();
        }

        private void txtbName_TextChanged(object sender, EventArgs e)
        {
            _isDirty = true;
        }

        private void lbxTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvDetail.Rows.Clear();
            if (lbxTables.SelectedItem == null)
            {
                return;
            }
            tsbtnCreateInsertScript.Enabled = lbxTables.SelectedItem != null;
            tsbtnCreateUpdateScript.Enabled = lbxTables.SelectedItem != null;
            try
            {
                var tableName = lbxTables.SelectedItem as string;
                tableName = tableName.Substring(tableName.IndexOf(".") + 1);
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                using (var command = _connection.CreateCommand())
                {
                    command.CommandText = $"select column_name, data_type from INFORMATION_SCHEMA.COLUMNS where table_name ='{tableName}';";
                    using (var tables = command.ExecuteReader())
                    {
                        while (tables.Read())
                        {
                            dgvDetail.Rows.Add(tables.GetValue(0), tables.GetValue(1));
                        }
                    }
                }
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message, "Open Connection Error");
            }
        }


        private void tsbtnRefreshSchema_Click(object sender, EventArgs e)
        {
            lbxTables.Items.Clear();
            try
            {
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                using (var command = _connection.CreateCommand())
                {
                    command.CommandText = @"SELECT
    table_schema || '.' || table_name as show_tables
FROM
    information_schema.tables
WHERE
    table_type = 'BASE TABLE'
AND
    table_schema NOT IN('pg_catalog', 'information_schema')";
                    using (var tables = command.ExecuteReader())
                    {
                        while (tables.Read())
                        {
                            lbxTables.Items.Add(tables.GetString(0));
                        }
                    }
                }
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message, "Open Connection Error");
            }
        }

        private void QueryEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
            _connection.Dispose();
        }

        private void tsbtnCreateInsertScript_Click(object sender, EventArgs e)
        {
            StringBuilder script = new StringBuilder();
            var placeHolders = "";
            var columnsNames = "\"";
            var isFirst = true;
            foreach (DataGridViewRow row in dgvDetail.Rows)
            {
                if (isFirst)
                    isFirst = false;
                else
                {
                    columnsNames += "\", \"";
                    placeHolders += ", ";
                }
                columnsNames += row.Cells[0].Value;
                placeHolders += "?";
            }
            script.AppendLine($"INSERT INTO {lbxTables.SelectedItem} ({columnsNames}\")");
            script.AppendLine($"VALUES({placeHolders})");
            queryBuilder.SQL = script.ToString();
        }

        private void tsbtnCreateUpdateScript_Click(object sender, EventArgs e)
        {
            StringBuilder script = new StringBuilder();
            var isFirst = true;
            script.AppendLine($"UPDATE {lbxTables.SelectedItem}");
            script.AppendLine($"SET");
            foreach (DataGridViewRow row in dgvDetail.Rows)
            {
                if (isFirst)
                    isFirst = false;
                else
                    script.AppendLine(",");
                script.Append($"{row.Cells[0].Value} = ?");
            }
            queryBuilder.SQL = script.ToString();
        }

        private void queryBuilder_SQLChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            _isDirty = true;
        }

        private void queryBuilder_AddToSharedVariables(object sender, StringEventArgs e)
        {
            if(ContainerForm == null)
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
    }
}
