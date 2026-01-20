using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

using Npgsql;

namespace Utilities.Dialogs
{
    public partial class SQLScripts : Form
    {
        ConnectionStringSettings _currentConnectionString;

        public SQLScripts()
        {
            InitializeComponent();
            tscmbxConnections.ComboBox.DisplayMember = "Name";
            foreach (ConnectionStringSettings connectionString in ConfigurationManager.ConnectionStrings)
            {
                if (connectionString.ElementInformation.Source != null)
                    tscmbxConnections.Items.Add(connectionString);
            }
        }

        public string SQLScript { get => fctxtbScript.Text; set => fctxtbScript.Text = value; }
        private void tscmbxConnections_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentConnectionString = tscmbxConnections.SelectedItem as ConnectionStringSettings;
            tsbtnRun.Enabled = !string.IsNullOrEmpty(fctxtbScript.Text) && tscmbxConnections.SelectedItem != null;
        }

        private void tsbtnRun_Click(object sender, EventArgs e)
        {
            try
            {
                using (NpgsqlConnection npgsqlConnection = new NpgsqlConnection(_currentConnectionString.ConnectionString))
                {
                    npgsqlConnection.Open();
                    var command = npgsqlConnection.CreateCommand();
                    command.CommandText = fctxtbScript.Text;
                    int recordsEffected = command.ExecuteNonQuery();
                    MessageBox.Show($"{recordsEffected} records effected.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void fctxtbScript_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            tsbtnRun.Enabled = !string.IsNullOrEmpty(fctxtbScript.Text) && tscmbxConnections.SelectedItem != null;
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Title = "",
                Filter = "SQL files(*.sql)|*.sql|All files(*.*)|*.*"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                fctxtbScript.SaveToFile(dialog.FileName, Encoding.ASCII);
            }
        }
    }
}
