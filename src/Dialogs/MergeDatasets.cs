using CsvHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

using Utilities.Models;
using static Npgsql.Replication.PgOutput.Messages.RelationMessage;
using GraphQL.Validation.Errors;

namespace Utilities.Dialogs
{
    public partial class MergeDatasets : Form
    {
        public MergeDatasets()
        {
            InitializeComponent();
        }

        Dictionary<string, DataTable> _datasets = new Dictionary<string, DataTable>();
        DataTable _primaryDataset;
        DatasetJoins _join;
        string _primaryDatasetName;
        List<DataMergeSpecifications> _mergeSpecification = new List<DataMergeSpecifications>();
        List<DatasetJoins> _joins = new List<DatasetJoins>();
        private void tsbtnAddFileDataset_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Filter = "CSV Files(*.csv)|*.csv|Text Files(*.txt)|*.txt|All Files(*.*)|*.*",
                Title = "Open data file"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                DataGridView dgvData = new DataGridView();
                DataTable dataTable = new DataTable();
                CheckedListBox clbColumns = new CheckedListBox();

                dgvData.DataSource = dgvData;

                using (var sr = new StreamReader(dialog.FileName))
                {
                    using (var csvReader = new CsvDataReader(new CsvReader(sr, CultureInfo.InvariantCulture)))
                    {
                        for (var i = 0; i < csvReader.FieldCount; i++)
                        {
                            dataTable.Columns.Add($"{csvReader.GetName(i)}");
                            clbColumns.Items.Add($"{csvReader.GetName(i)}");
                        }
                        while (csvReader.Read())
                        {
                            var data = new List<string>();
                            for (var i = 0; i < csvReader.FieldCount; i++)
                            {
                                data.Add($"{csvReader.GetValue(i)}");
                            }
                            dataTable.Rows.Add(data.ToArray());
                        }
                    }
                }
                TabPage tpData = new TabPage(Path.GetFileName(dialog.FileName));
                tpData.Controls.Add(dgvData);
                dgvData.Dock = DockStyle.Fill;
                dgvData.DataSource = dataTable;
                tcData.TabPages.Add(tpData);
                _datasets.Add(Path.GetFileName(dialog.FileName), dataTable);
                cmbxMaster.Items.Add(Path.GetFileName(dialog.FileName));

                tpData = new TabPage(Path.GetFileName(dialog.FileName));
                tpData.Controls.Add(clbColumns);
                clbColumns.Dock = DockStyle.Fill;
                tcColumns.TabPages.Add(tpData);
            }
        }

        private void tsbtnAddDatabaseDataset_Click(object sender, EventArgs e)
        {
            var dialog = new QueryFromDB();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                DataGridView dgvData = new DataGridView();
                dgvData.DataSource = dialog.Data;
                TabPage tpData = new TabPage(Path.GetFileName(dialog.DatasetName));
                tpData.Controls.Add(dgvData);
                dgvData.Dock = DockStyle.Fill;
                tcData.TabPages.Add(tpData);
                _datasets.Add(Path.GetFileName(dialog.DatasetName), dialog.Data);
                cmbxMaster.Items.Add(Path.GetFileName(dialog.DatasetName));
                CheckedListBox clbColumns = new CheckedListBox();

                tpData = new TabPage(Path.GetFileName(dialog.DatasetName));
                foreach(DataColumn column in dialog.Data.Columns)
                {
                    clbColumns.Items.Add(column.ColumnName);
                }
                tpData.Controls.Add(clbColumns);
                clbColumns.Dock = DockStyle.Fill;
                clbColumns.ItemCheck += clbColumns_ItemCheck;
                tcColumns.TabPages.Add(tpData);
            }

        }

        private void clbColumns_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            CheckedListBox clbColumns = sender as CheckedListBox;
            string dataset = clbColumns.Parent.Text;
            string column = clbColumns.Items[e.Index] as string;
            if (e.NewValue == CheckState.Unchecked)
            {
                var spec = _mergeSpecification.FirstOrDefault(s => s.SourceColumnName == column && s.SourceDatasetName == dataset);
                if(spec != null)
                {
                    _mergeSpecification.Remove(spec);
                }
                foreach(DataGridViewRow row in dgvSpecifications.Rows)
                {
                    if (row.Cells[0].Value as string == dataset && row.Cells[1].Value as string == column)
                    {
                        dgvSpecifications.Rows.Remove(row);
                        continue;
                    }
                }
            }
            else
            {
                _mergeSpecification.Add(new DataMergeSpecifications()
                {
                    SourceColumnName = column,
                    SourceDatasetName = dataset,
                    ColumnName = column
                });
                dgvSpecifications.Rows.Add(dataset, column, column);
            }
        }

        private void tsbtnMerge_Click(object sender, EventArgs e)
        {

            //Set up the columns
            foreach (var mergeSpec in _mergeSpecification)
            {
                dgvMerged.Columns.Add($"col{mergeSpec.ColumnName}", mergeSpec.ColumnName);
            }
            //For each row in the primary dataset
            foreach (DataRow row in _primaryDataset.Rows)
            {
                //build the merged data row
                List<string> values = new List<string>();
                foreach (var mergeSpec in _mergeSpecification)
                {
                    var dataset = _datasets[mergeSpec.SourceDatasetName];
                    if (mergeSpec.SourceDatasetName != _primaryDatasetName)
                    {
                        var foreignDataset = _datasets[mergeSpec.SourceDatasetName];
                        var joins = _joins.Where(j => j.ForeignDataset == mergeSpec.SourceDatasetName);
                        string rowFilter = "";
                        bool isFirst = true;
                        foreach (var join in joins)
                        {
                            string value = row[join.PrimaryColumn] as string;
                            if (isFirst)
                                isFirst = false;
                            else
                                rowFilter += " and ";
                            rowFilter += $"{join.ForeignColumn} = '{value}'";
                        }
                        var foreignRow = foreignDataset.Select(rowFilter).FirstOrDefault();
                        if(foreignRow != null) 
                            values.Add(foreignRow[mergeSpec.SourceColumnName] as string);
                    }
                    else
                    {
                        values.Add(row[mergeSpec.SourceColumnName] as string);
                    }
                }
                dgvMerged.Rows.Add(values.ToArray());
            }
        }

        private void cmbxMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvJoins.Rows.Clear();
            _joins.Clear();
            colPrimaryColumn.Items.Clear();
            colForeignDataset.Items.Clear();
            if(cmbxMaster.SelectedItem != null)
            {
                _primaryDatasetName = cmbxMaster.SelectedItem as string;
                _primaryDataset = _datasets[_primaryDatasetName];
                foreach (DataColumn column in _primaryDataset.Columns)
                {
                    colPrimaryColumn.Items.Add(column.ColumnName);
                }
                foreach(var key in _datasets.Keys)
                {
                    if(key != cmbxMaster.SelectedItem as string)
                    {
                        colForeignDataset.Items.Add(key);
                    }
                }
            }
        }

        private void tsbtnSaveData_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog()
            {
                Title = "Save Dataset",
                Filter = "CSV File(*.csv)|*.csv"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                //Save the data to a file
                using (StreamWriter file = new StreamWriter(dialog.FileName, false))
                {
                    bool isFirst = true;
                    foreach (DataGridViewColumn col in dgvMerged.Columns)
                    {
                        if (isFirst)
                            isFirst = false;
                        else
                            file.Write(",");
                        file.Write($"\"{col.HeaderText}\"");
                    }
                    file.WriteLine();
                    foreach (DataGridViewRow row in dgvMerged.Rows)
                    {
                        isFirst = true;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (isFirst)
                                isFirst = false;
                            else
                                file.Write(",");
                            file.Write($"\"{cell.Value}\"");
                        }
                        file.WriteLine();
                    }
                    file.Flush();
                    file.Close();
                }
            }
        }

        private void dgvSpecifications_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == 2)
            {
                string dataset = dgvSpecifications[0, e.RowIndex].Value as string;
                string column = dgvSpecifications[1, e.RowIndex].Value as string;
                var spec = _mergeSpecification.FirstOrDefault(s => s.SourceColumnName == column && s.SourceDatasetName == dataset);
                spec.ColumnName = dgvSpecifications[2, e.RowIndex].Value as string;
            }
        }

        private void dgvJoins_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_join != null)
            {
                switch (e.ColumnIndex)
                {
                    case 0:
                        _join.PrimaryColumn = dgvJoins[e.ColumnIndex, e.RowIndex].Value as string;
                        break;
                    case 1:
                        var datasetName = dgvJoins[e.ColumnIndex, e.RowIndex].Value as string;
                        if (datasetName != null)
                        {
                            _join.ForeignDataset = datasetName;
                            var foreignDataset = _datasets[datasetName];
                            colForeignColumn.Items.Clear();
                            foreach (DataColumn col in foreignDataset.Columns)
                            {
                                colForeignColumn.Items.Add(col.ColumnName);
                            }
                        }
                        break;
                    case 2:
                        _join.ForeignColumn = dgvJoins[e.ColumnIndex, e.RowIndex].Value as string;
                        break;
                }
            }
        }

        private void dgvJoins_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if(dgvJoins.CurrentRow != null)
            {
                _join = new DatasetJoins()
                {
                    PrimaryDataset = _primaryDatasetName
                };
                _joins.Add(_join);
            }
        }

        private void dgvJoins_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            
        }

        private void dgvJoins_CurrentCellChanged(object sender, EventArgs e)
        {
            if(dgvJoins.CurrentRow != null)
            {
                _join = _joins.FirstOrDefault(j => j.PrimaryColumn == dgvJoins.CurrentRow.Cells[0].Value as string 
                && j.ForeignDataset == dgvJoins.CurrentRow.Cells[1].Value as string
                && j.ForeignColumn == dgvJoins.CurrentRow.Cells[2].Value as string);
            }
        }

        private void tsbtnRemoveDataset_Click(object sender, EventArgs e)
        {
            string dataset = tcData.SelectedTab.Text;
            _datasets.Remove(dataset);
            tcData.TabPages.Remove(tcData.SelectedTab);
            TabPage toRemove = null;
            foreach(TabPage tp in tcColumns.TabPages)
            {
                if(tp.Text == dataset)
                {
                    toRemove = tp;
                }
                var clb = tp.Controls[0] as CheckedListBox;
                if(clb != null)
                {
                    foreach (int index in clb.CheckedIndices)
                        clb.SetSelected(index, false);
                }
            }
            if(toRemove != null)
                tcColumns.TabPages.Remove(toRemove);
            cmbxMaster.Items.Remove(dataset);
            dgvSpecifications.Rows.Clear();
            _mergeSpecification.Clear();
            dgvJoins.Rows.Clear();
            _joins.Clear();
        }

        private void tcData_SelectedIndexChanged(object sender, EventArgs e)
        {
            tsbtnRemoveDataset.Enabled = tcData.SelectedIndex > 0;
        }
    }
}
