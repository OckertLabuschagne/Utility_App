using FastColoredTextBoxNS;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities.Models;

namespace Utilities.UserControls
{
    public partial class QueryBuilder : UserControl
    {
        public QueryBuilder()
        {
            InitializeComponent();
        }

        private int _Zoom = 100;

        public IDbConnection Connection { get; set; }

        public int Zoom
        {
            get => _Zoom; 
            set
            {
                _Zoom = value;
                fctxtbSQL.Zoom = _Zoom;
                float fontSize = 8.25f * _Zoom / 100;
                lbxTables.Font = new Font(lbxTables.Font.FontFamily, fontSize);
                lbxColumns.Font = new Font(lbxColumns.Font.FontFamily, fontSize);
            }
        }

        public string SQL { get => fctxtbSQL.Text; set => fctxtbSQL.Text = value; }

        public void LoadSchema()
        {
            if(Connection != null)
            {
                lbxTables.Items.Clear();
                try
                {
                    if (Connection.State != ConnectionState.Open)
                        Connection.Open();
                    using (var command = Connection.CreateCommand())
                    {
                        if (Connection is NpgsqlConnection)
                        {
                            command.CommandText = @"SELECT
    table_schema || '.' || table_name as show_tables
FROM
    information_schema.tables
WHERE
    table_type = 'BASE TABLE'
AND
    table_schema NOT IN('pg_catalog', 'information_schema')";
                        }
                        else if(Connection is SqlConnection)
                        {
                            command.CommandText = @"SELECT
    table_schema + '.' + table_name as show_tables
FROM
    information_schema.tables
WHERE
    table_type = 'BASE TABLE'
AND
    table_schema NOT IN('pg_catalog', 'information_schema')";
                        }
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
            else
            {
                MessageBox.Show("Connection cannot be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lbxColumns_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ListBox source = sender as ListBox;
                string dataValue;
                dataValue = source == lbxColumns ? $"\"{source.SelectedItem}\"" :
                    source.SelectedItem as string;

                DataObject data = new DataObject(dataValue);
                source.DoDragDrop(data, DragDropEffects.Copy);
            }

        }

        private void lbxColumns_DoubleClick(object sender, EventArgs e)
        {
            ListBox source = sender as ListBox;
            string dataValue;
            if (source == lbxColumns)
                dataValue = $"\"{source.SelectedItem}\"";
            else
            {
                var parts = (lbxTables.SelectedItem as string).Split('.');
                dataValue = parts.Length == 1 ? parts[0] : $"{parts[0]}.\"{parts[1]}\"";
            }
            fctxtbSQL.InsertText($"{dataValue}");
        }

        private void fctxtbSQL_DragDrop(object sender, DragEventArgs e)
        {
            FastColoredTextBox target = sender as FastColoredTextBox;
            var data = e.Data.GetData("System.String") as string;
            var parts = data.Split('.');
            var value = parts.Length == 1 ? parts[0] : $"{parts[0]}.\"{parts[1]}\"";
            target.InsertText(value);

        }

        private void lbxTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbxColumns.Items.Clear();
            if (lbxTables.SelectedItem == null)
            {
                return;
            }
            try
            {
                var tableName = lbxTables.SelectedItem as string;
                tableName = tableName.Substring(tableName.IndexOf(".") + 1);
                if (Connection.State != ConnectionState.Open)
                {
                    Connection.Open();
                }
                using (var command = Connection.CreateCommand())
                {
                    if (Connection is NpgsqlConnection)
                    {
                        command.CommandText = $"select column_name, data_type from INFORMATION_SCHEMA.COLUMNS where table_name ='{tableName}';";

                    }
                    using (var tables = command.ExecuteReader())
                    {
                        while (tables.Read())
                        {
                            lbxColumns.Items.Add(tables.GetValue(0));
                        }
                    }
                }
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message, "Open Connection Error");
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            fctxtbSQL.Paste();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbSQL.Copy();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            fctxtbSQL.InsertText($"{Guid.NewGuid()}");
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            fctxtbSQL.InsertText(DateTime.Now.ToShortDateString());
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            fctxtbSQL.InsertText(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.fff Z"));
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            fctxtbSQL.InsertText("NULL");
        }

        private void createSelectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(lbxTables.SelectedItem == null)
            {
                MessageBox.Show("Please select the table for which you want to generate the script."
                    , "Invalid Selection"
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                return;
            }
            StringBuilder script = new StringBuilder();
            script.Append("SELECT ");
            if(lbxColumns.SelectedItems.Count > 0)
            {
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                        isFirst = false;
                    else
                        script.AppendLine(",");
                    script.Append($"\"{column}\"");
                }
            }
            else
                script.Append("*");

            script.AppendLine();
            var parts = (lbxTables.SelectedItem as string).Split('.');
            var tableName = parts.Length == 1 ? parts[0] : $"{parts[0]}.\"{parts[1]}\"";
            script.AppendLine($"FROM {tableName}");
            fctxtbSQL.Text = script.ToString();
        }

        private void createUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxTables.SelectedItem == null)
            {
                MessageBox.Show("Please select the table for which you want to generate the script."
                    , "Invalid Selection"
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                return;
            }
            StringBuilder script = new StringBuilder();
            var parts = (lbxTables.SelectedItem as string).Split('.');
            var tableName = parts.Length == 1 ? parts[0] : $"{parts[0]}.\"{parts[1]}\"";
            script.AppendLine($"UPDATE {tableName}");
            script.AppendLine("SET");
            if (lbxColumns.SelectedItems.Count > 0)
            {
                foreach(var column in lbxColumns.SelectedItems)
                {
                    script.AppendLine($"\"{column}\" = ?");
                }
            }

            fctxtbSQL.Text = script.ToString();
            fctxtbSQL.Text = script.ToString();
        }

        private void createInsertScriptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxTables.SelectedItem == null)
            {
                MessageBox.Show("Please select the table for which you want to generate the script."
                    , "Invalid Selection"
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                return;
            }
            StringBuilder script = new StringBuilder();
            var parts = (lbxTables.SelectedItem as string).Split('.');
            var tableName = parts.Length == 1 ? parts[0] : $"{parts[0]}.\"{parts[1]}\"";
            script.AppendLine($"INSERT INTO {tableName}");
            StringBuilder values = new StringBuilder();
            script.Append("(");
            values.Append("(");
            if (lbxColumns.SelectedItems.Count > 0)
            {
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                        isFirst = false;
                    else
                    {
                        script.Append(", ");
                        values.Append(", ");
                    }
                    script.Append($"\"{column}\"");
                    values.Append("?");
                }
            }
            else
            {
                bool isFirst = true;
                foreach (var column in lbxColumns.Items)
                {
                    if (isFirst)
                        isFirst = false;
                    else
                    {
                        script.Append(", ");
                        values.Append(", ");
                    }
                    script.Append($"\"{column}\"");
                    values.Append("?");
                }
            }
            values.Append(")");
            script.AppendLine(")");
            script.AppendLine($"VALUES {values}");
            fctxtbSQL.Text = script.ToString();
        }

        private void createDeleteScriptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxTables.SelectedItem == null)
            {
                MessageBox.Show("Please select the table for which you want to generate the script."
                    , "Invalid Selection"
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                return;
            }
            StringBuilder script = new StringBuilder();
            var parts = (lbxTables.SelectedItem as string).Split('.');
            var tableName = parts.Length == 1 ? parts[0] : $"{parts[0]}.\"{parts[1]}\"";
            script.AppendLine($"DELETE FROM {tableName}");
            if (lbxColumns.SelectedItems.Count > 0)
            {
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                    {
                        script.Append("WHERE ");
                        isFirst = false;
                    }
                    else
                    {
                        script.Append("AND ");
                    }
                    script.AppendLine($"\"{column}\" = ?");
                }
            }
            fctxtbSQL.Text = script.ToString();
        }

        private void addWhereClauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxColumns.SelectedItems.Count > 0)
            {
                StringBuilder script = new StringBuilder();
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                    {
                        if(fctxtbSQL.Text.ToUpper().Contains("WHERE"))
                        {
                            script.Append("AND ");
                        }
                        else
                        {
                            script.Append("WHERE ");
                        }
                        isFirst = false;
                    }
                    else
                    {
                        script.Append("AND ");
                    }
                    script.AppendLine($"\"{column}\" = ?");
                }
                fctxtbSQL.InsertText(script.ToString());
            }
        }

        private void addWhereClauseORToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxColumns.SelectedItems.Count > 0)
            {
                StringBuilder script = new StringBuilder();
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                    {
                        if (fctxtbSQL.Text.ToUpper().Contains("WHERE "))
                        {
                            script.Append("OR ");
                        }
                        else
                        {
                            script.Append("WHERE ");
                        }
                        isFirst = false;
                    }
                    else
                    {
                        script.Append("OR ");
                    }
                    script.AppendLine($"\"{column}\" = ?");
                }
                fctxtbSQL.InsertText(script.ToString());
            }
        }

        private void addGroupByClauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxColumns.SelectedItems.Count > 0)
            {
                StringBuilder script = new StringBuilder();
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                    {
                        if (fctxtbSQL.Text.ToUpper().Contains("GROUP BY "))
                        {
                            script.Append(", ");
                        }
                        else
                        {
                            script.Append("GROUP BY ");
                        }
                        isFirst = false;
                    }
                    else
                    {
                        script.Append(", ");
                    }
                    script.AppendLine($"\"{column}\"");
                }
                fctxtbSQL.InsertText(script.ToString());
            }
        }

        private void insertColumnsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbxColumns.SelectedItems.Count > 0)
            {
                StringBuilder script = new StringBuilder();
                bool isFirst = true;
                foreach (var column in lbxColumns.SelectedItems)
                {
                    if (isFirst)
                    {
                        isFirst = false;
                    }
                    else
                    {
                        script.Append("\r\n\t, ");
                    }
                    script.Append($"\"{column}\"");
                }
                fctxtbSQL.InsertText(script.ToString());
            }
        }

        private void fctxtbSQL_TextChanged(object sender, TextChangedEventArgs e)
        {
            SQLChanged?.Invoke(sender, e);
        }

        private void btnToggleParameters_Click(object sender, EventArgs e)
        {
            if(gbSchema.Width == 20)
            {
                btnToggleParameters.Image = Properties.Resources.RightArrow_16;
                gbSchema.Width = 400;
                pnlMask.Visible = false;
            }
            else
            {
                gbSchema.Width = 20;
                btnToggleParameters.Image = Properties.Resources.LeftArrow_16;
                pnlMask.Visible = true;
            }
        }

        public void PasteValue(string value)
        {
            fctxtbSQL.InsertText(value);
        }

        private void addToSharedVarialesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddToSharedVariables?.Invoke(sender, new StringEventArgs(fctxtbSQL.SelectedText));
        }

        private void pasteFromSharedVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteFromSharedVariables?.Invoke(sender, e);
        }

        public event EventHandler<FastColoredTextBoxNS.TextChangedEventArgs> SQLChanged;
        public event EventHandler<EventArgs> PasteFromSharedVariables;
        public event EventHandler<StringEventArgs> AddToSharedVariables;
    }
}
