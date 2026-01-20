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
    public partial class DatabaseSchema : Form
    {
        IDbConnection _connection;

        public DatabaseSchema()
        {
            InitializeComponent();
        }
        public IDbConnection Connection
        {
            get => _connection;
            set
            {
                _connection = value;
                tsbtnRefreshSchema.Enabled = _connection != null;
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

        private void lbxTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvDetail.Rows.Clear();
            if (lbxTables.SelectedItem == null)
            {
                return;
            }
            tsbtnCreateInserScript.Enabled = lbxTables.SelectedItem != null;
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

        private void tsbtnCreateInserScript_Click(object sender, EventArgs e)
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
            Clipboard.SetText(script.ToString());

        }
    }
}
