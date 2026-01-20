using FastColoredTextBoxNS;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities.Enums;
using Utilities.Models;

namespace Utilities.Dialogs
{
    public partial class QueryFromDB : Form
    {
        public QueryFromDB()
        {
            InitializeComponent();
            tscmbxConnections.ComboBox.DisplayMember = "Name";
            foreach (ConnectionStringSettings connectionString in ConfigurationManager.ConnectionStrings)
            {
                if (connectionString.ElementInformation.Source != null)
                    tscmbxConnections.Items.Add(connectionString);
            }
        }

        IDbConnection _connection;

        public DataTable Data
        {
            get
            {
                DataTable retVal = new DataTable(tstxtbName.Text);
                foreach(DataGridViewColumn column in dgvData.Columns)
                {
                    retVal.Columns.Add(column.HeaderText);
                }
                foreach(DataGridViewRow row in dgvData.Rows)
                {
                    List<object> values = new List<object>();
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        values.Add(cell.Value);
                    }
                    retVal.Rows.Add(values.ToArray());
                }
                return retVal;
            }
        }

        public string DatasetName => tstxtbName.Text;

        private void tscmbxConnections_SelectedIndexChanged(object sender, EventArgs e)
        {
            var connectionStringSettings = tscmbxConnections.SelectedItem as ConnectionStringSettings;
            //get the schema
            lbxTables.Items.Clear();
            try
            {
                _connection = new NpgsqlConnection(connectionStringSettings.ConnectionString);
                _connection.Open();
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
            lbxFields.Items.Clear();
            if (lbxTables.SelectedItem == null)
            {
                return;
            }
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
                            lbxFields.Items.Add(tables.GetValue(0));
                        }
                    }
                }
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message, "Open Connection Error");
            }
        }

        private void lbxTables_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ListBox source = sender as ListBox;
                string dataValue;
                dataValue = source == lbxFields ? $"{lbxTables.SelectedItem}.{source.SelectedItem}" :
                    source.SelectedItem as string;

                DataObject data = new DataObject(dataValue);
                source.DoDragDrop(data, DragDropEffects.Copy);
            }
        }

        private void fastColoredTextBox1_DragDrop(object sender, DragEventArgs e)
        {
            FastColoredTextBox target = sender as FastColoredTextBox;
            target.InsertText(e.Data.GetData("value") as string);
        }

        private void tsbtnRun_Click(object sender, EventArgs e)
        {
            dgvData.Columns.Clear();
            try
            {
                var connectionStringSettings = tscmbxConnections.SelectedItem as ConnectionStringSettings;
                using (NpgsqlConnection npgsqlConnection = new NpgsqlConnection(connectionStringSettings.ConnectionString))
                {
                    npgsqlConnection.Open();
                    var command = npgsqlConnection.CreateCommand();
                    command.CommandText = fastColoredTextBox1.Text;
                    using (var reader = command.ExecuteReader())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var columnName = reader.GetName(i);
                            int columnIndex = dgvData.Columns.Add($"col_{columnName}", columnName);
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void fastColoredTextBox1_TextChanged(object sender, TextChangedEventArgs e)
        {
            tsbtnRun.Enabled = fastColoredTextBox1.Text.Length > 0 && tscmbxConnections.SelectedItem != null;
        }
    }
}
