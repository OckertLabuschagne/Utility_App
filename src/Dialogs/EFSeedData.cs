using CsvHelper;
using FastColoredTextBoxNS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Utilities.Models;
namespace Utilities.Dialogs
{
    public partial class EFSeedData : Form
    {
        public EFSeedData()
        {
            InitializeComponent();
        }

        List<DataGeneratorSpecification> _dataGeneratorSpecifications;
        Dictionary<string, DataGridView> _datasets = new Dictionary<string, DataGridView>();
        DataGeneratorSpecification _specification;
        int _counter = 0;
        string _lastGuidString;
        private void tsbtnOpenDataFile_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Filter = "CSV Files(*.csv)|*.csv|Text Files(*.txt)|*.txt|All Files(*.*)|*.*",
                Title = "Open data file",
                Multiselect = true,
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var filename in dialog.FileNames)
                {
                    DataGridView dgvData = new DataGridView()
                    {
                        AllowUserToAddRows = false,
                        AllowUserToDeleteRows = false,
                        ReadOnly = true,
                    };
                    using (var sr = new StreamReader(filename))
                    {
                        using (var csvReader = new CsvDataReader(new CsvReader(sr, CultureInfo.InvariantCulture)))
                        {
                            for (var i = 0; i < csvReader.FieldCount; i++)
                            {
                                dgvData.Columns.Add($"col{csvReader.GetName(i)}", $"{csvReader.GetName(i)}");
                            }
                            while (csvReader.Read())
                            {
                                var data = new List<string>();
                                for (var i = 0; i < csvReader.FieldCount; i++)
                                {
                                    data.Add($"{csvReader.GetValue(i)}");
                                }
                                dgvData.Rows.Add(data.ToArray());
                            }
                        }
                    }
                    TabPage tpData = new TabPage(Path.GetFileName(filename));
                    tpData.Controls.Add(dgvData);
                    dgvData.Dock = DockStyle.Fill;
                    tabControl1.TabPages.Add(tpData);
                    _datasets.Add(Path.GetFileName(filename), dgvData);
                    tscmbxPrimaryDataset.Items.Add(Path.GetFileName(filename));
                    cmbxDataSets.Items.Add(Path.GetFileName(filename));
                }
            }
        }

        private void tsbtnCreateCode_Click(object sender, EventArgs e)
        {
            _counter = 0;
            StringBuilder code = new StringBuilder();
            code.AppendLine("\t\t\tbuilder.HasData(");
            bool isfirst = true;
            if (tscmbxPrimaryDataset.SelectedItem != null)
            {
                var primaryData = _datasets[tscmbxPrimaryDataset.SelectedItem as string];
                foreach (DataGridViewRow row in primaryData.Rows)
                {
                    if (isfirst)
                        isfirst = false;
                    else
                        code.AppendLine(",");
                    code.AppendLine("\t\t\t\tnew");
                    code.AppendLine("\t\t\t\t{");
                    foreach (var spec in _dataGeneratorSpecifications)
                    {
                        code.AppendLine($"\t\t\t\t\t{spec.FieldName} = {GetValue(row, spec)},");
                    }
                    code.Append("\t\t\t\t}");
                    _counter++;
                }
                code.AppendLine();
                code.Append("\t\t\t);");
                fastColoredTextBox1.Text = code.ToString();
            }
        }
        private void tsbtnRunAll_Click(object sender, EventArgs e)
        {
            StringBuilder code = new StringBuilder();
            code.AppendLine("\t\t\tbuilder.HasData(");
            bool isfirst = true;
            var parseGuids = _dataGeneratorSpecifications.Where(s => s.Method == "Parse Guid");
            Dictionary<string, string> parseGuidSeeds = new Dictionary<string, string>();
            foreach(var spec in parseGuids)
            {
                parseGuidSeeds.Add(spec.FieldName, spec.GuidSeed);
            }
            foreach (var datasetName in _datasets.Keys)
            {
                foreach(var field in parseGuidSeeds.Keys)
                {
                    var spec = _dataGeneratorSpecifications.FirstOrDefault(s => s.FieldName == field);
                    spec.GuidSeed = parseGuidSeeds[field];
                }
                DataGridView dataset = _datasets[datasetName];
                _counter = 0;
                foreach (DataGridViewRow row in dataset.Rows)
                {
                    if (isfirst)
                        isfirst = false;
                    else
                        code.AppendLine(",");
                    code.AppendLine("\t\t\t\tnew");
                    code.AppendLine("\t\t\t\t{");
                    foreach (var spec in _dataGeneratorSpecifications)
                    {
                        var value = GetValue(row, spec);
                        code.AppendLine($"\t\t\t\t\t{spec.FieldName} = {value},");
                        if (parseGuidSeeds.ContainsKey(spec.FieldName))
                        {
                            parseGuidSeeds[spec.FieldName] = spec.GetGuidString(_counter + 1);
                        }
                    }
                    code.Append("\t\t\t\t}");
                    _counter++;
                }
            }
            code.AppendLine();
            code.Append("\t\t\t);");
            fastColoredTextBox1.Language = Language.CSharp;
            fastColoredTextBox1.Text = code.ToString();
        }

        private void tsbtnCreateSql_Click(object sender, EventArgs e)
        {
            StringBuilder code = new StringBuilder();
            string fieldNames = "";
            bool isfirst = true;
            var parseGuids = _dataGeneratorSpecifications.Where(s => s.Method == "Parse Guid");
            Dictionary<string, string> parseGuidSeeds = new Dictionary<string, string>();
            foreach (var spec in parseGuids)
            {
                parseGuidSeeds.Add(spec.FieldName, spec.GuidSeed);
            }
            foreach (var spec in _dataGeneratorSpecifications)
            {
                if (isfirst)
                    isfirst = false;
                else
                    fieldNames += ", ";
                fieldNames += $"\"{spec.FieldName}\"";
            }
            code.AppendLine($"insert into {tstxtbTableName.Text} ({fieldNames})");
            code.Append("\t\t\t);");
            fastColoredTextBox1.Text = code.ToString();
            code.AppendLine("values");
            foreach (var datasetName in _datasets.Keys)
            {
                foreach (var field in parseGuidSeeds.Keys)
                {
                    var spec = _dataGeneratorSpecifications.FirstOrDefault(s => s.FieldName == field);
                    spec.GuidSeed = parseGuidSeeds[field];
                }
                DataGridView dataset = _datasets[datasetName];
                _counter = 0;
                foreach (DataGridViewRow row in dataset.Rows)
                {
                    if (isfirst)
                        isfirst = false;
                    else
                        code.AppendLine(",");
                    code.Append("(");
                    bool isFirstField = true;
                    foreach (var spec in _dataGeneratorSpecifications)
                    {
                        if(isFirstField)
                            isFirstField = false;
                        else
                            code.AppendLine(",");
                        var value = GetSqlValue(row, spec);
                        code.Append(value);
                        if (parseGuidSeeds.ContainsKey(spec.FieldName))
                        {
                            parseGuidSeeds[spec.FieldName] = spec.GetGuidString(_counter + 1);
                        }
                    }
                    code.AppendLine(")");
                    _counter++;
                }
            }
            fastColoredTextBox1.Language = Language.SQL;
            fastColoredTextBox1.Text = code.ToString();
        }


        private string GetValue(DataGridViewRow row, DataGeneratorSpecification spec)
        {
            int colIndex;
            switch (spec.Method)
            {
                case "Parse Guid":
                    return $"Guid.Parse(\"{spec.GetGuidString(_counter + 1)}\")";
                case "New Guid":
                    return $"Guid.NewGuid()";
                case "True":
                    return "true";
                case "False":
                    return "false";
                case "Get Offset Date time":
                    return "_dateTimeProvider.GetCurrentOffsetDateTimeInUTC()";
                case "Data Column":
                    colIndex = row.DataGridView.Columns[$"col{spec.Field}"].Index;
                    return $"\"{row.Cells[colIndex].Value}\"";
                case "Parse Guid Data Column":
                    colIndex = row.DataGridView.Columns[$"col{spec.Field}"].Index;
                    return $"Guid.Parse(\"{row.Cells[colIndex].Value}\")";
                case "Sequence":
                    return $"{spec.GetSequence(_counter)}";
            }
            return null;
        }

        private string GetSqlValue(DataGridViewRow row, DataGeneratorSpecification spec)
        {
            int colIndex;
            switch (spec.Method)
            {
                case "Parse Guid":
                    return $"'{spec.GetGuidString(_counter + 1)}'";
                case "New Guid":
                    return $"'{Guid.NewGuid()}'";
                case "True":
                    return "true";
                case "False":
                    return "false";
                case "Get Offset Date time":
                    return $"'{DateTime.UtcNow.ToString("u")}'";
                case "Data Column":
                    colIndex = row.DataGridView.Columns[$"'col{spec.Field}'"].Index;
                    return $"\"{row.Cells[colIndex].Value}\"";
                case "Parse Guid Data Column":
                    colIndex = row.DataGridView.Columns[$"col{spec.Field}"].Index;
                    return $"'{row.Cells[colIndex].Value}'";
                case "Sequence":
                    return $"{spec.GetSequence(_counter)}";
            }
            return null;
        }

        private void tsbtnGetDataFromDatabase_Click(object sender, EventArgs e)
        {
            var dialog = new QueryFromDB();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                DataGridView dgvData = new DataGridView();
                dgvData.DataSource = dialog.Data;
                TabPage tpData = new TabPage(Path.GetFileName(dialog.DatasetName));
                tpData.Controls.Add(dgvData);
                dgvData.Dock = DockStyle.Fill;
                tabControl1.TabPages.Add(tpData);
                _datasets.Add(Path.GetFileName(dialog.DatasetName), dgvData);
                tscmbxPrimaryDataset.Items.Add(Path.GetFileName(dialog.DatasetName));
                cmbxDataSets.Items.Add(Path.GetFileName(dialog.DatasetName));
            }
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            gbParseGuid.Visible = false;
            gbFieldData.Visible = false;
            gbSequence.Visible = false;
            if(_dataGeneratorSpecifications == null)
            {
                _dataGeneratorSpecifications = new List<DataGeneratorSpecification>();
            }
            if (dataGridView1.CurrentRow != null)
            {
                _specification = _dataGeneratorSpecifications.FirstOrDefault(s => s.FieldName == dataGridView1[0, e.RowIndex].Value as string);
                gbFieldDetail.Text = $"Field Detail ({dataGridView1[0, e.RowIndex].Value as string})";
                switch (dataGridView1[1, e.RowIndex].Value as string)
                {
                    case "Parse Guid":
                        gbParseGuid.Visible = true;
                        txtbGuidSeed.Text = _specification.GuidSeed ?? Guid.Empty.ToString();
                        break;
                    case "Parse Guid Data Column":
                    case "Data Column":
                        gbFieldData.Visible = true;
                        cmbxDataSets.SelectedItem = _specification.Dataset;
                        cmbxFields.SelectedItem = _specification.Field;
                        break;
                    case "Sequence":
                        gbSequence.Visible = true;
                        txtbSequenceSeed.Text = _specification.SequenceBase.ToString();
                        txtbSequenceIncrement.Text = _specification.SequenceIncrement.ToString();
                        break;

                }
            }
        }

        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            _specification = new DataGeneratorSpecification();
            _dataGeneratorSpecifications.Add(_specification);
        }

        private void dataGridView1_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _dataGeneratorSpecifications.Remove(_specification);
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == 0)
            {
                _specification.FieldName = dataGridView1[e.ColumnIndex, e.RowIndex].Value as string;
            }
            else
            {
                _specification.Method = dataGridView1[e.ColumnIndex, e.RowIndex].Value as string;
            }
        }

        private void txtbGuidSeed_TextChanged(object sender, EventArgs e)
        {
            _specification.GuidSeed = txtbGuidSeed.Text;
        }

        private void cmbxDataSets_SelectedIndexChanged(object sender, EventArgs e)
        {
            _specification.Dataset = cmbxDataSets.SelectedItem as string;
            cmbxFields.Items.Clear();
            if (_specification.Dataset != null)
            {
                foreach (DataGridViewColumn column in _datasets[_specification.Dataset].Columns)
                {
                    cmbxFields.Items.Add(column.HeaderText);
                }
            }
        }

        private void cmbxFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            _specification.Field = cmbxFields.SelectedItem as string;
        }

        private void txtbSequenceSeed_TextChanged(object sender, EventArgs e)
        {
            int seed;
            if (int.TryParse(txtbSequenceSeed.Text, out seed))
            {
                _specification.SequenceBase = seed;
            }
        }

        private void txtbSequenceIncrement_TextChanged(object sender, EventArgs e)
        {
            int increment;
            if (int.TryParse(txtbSequenceIncrement.Text, out increment))
            {
                _specification.SequenceIncrement = increment;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            tsbtnRemoveDataset.Enabled = tabControl1.SelectedIndex > 0;
        }

        private void tsbtnRemoveDataset_Click(object sender, EventArgs e)
        {
            string dataset = tabControl1.SelectedTab.Text;
            _datasets.Remove(dataset);
            tscmbxPrimaryDataset.Items.Remove(dataset);
            cmbxDataSets.Items.Remove(dataset);
            tabControl1.TabPages.Remove(tabControl1.SelectedTab);
        }

        private void tscmbxPrimaryDataset_SelectedIndexChanged(object sender, EventArgs e)
        {
            tsbtnCreateCode.Enabled = tscmbxPrimaryDataset.SelectedItem != null;
            tsbtnRunAll.Enabled= tscmbxPrimaryDataset.SelectedItem != null;
        }
    }
}
