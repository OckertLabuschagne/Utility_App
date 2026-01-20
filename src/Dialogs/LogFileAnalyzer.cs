using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

using CsvHelper;

namespace Utilities.Dialogs
{
    public partial class LogFileAnalyzer : Form
    {
        int _sets = 0;
        public LogFileAnalyzer()
        {
            InitializeComponent();
        }

        private void tsbtnOpenFile_Click(object sender, EventArgs e)
        {
            dgvData.Rows.Clear();
            dgvData.Columns.Clear();
            var dialog = new OpenFileDialog()
            {
                Filter = "CSV files(*.csv)|*.csv|Text files(*.txt)|*.txt|Log files(*.log)|*.log|All files(*.*)|*.*",
                Title = "Open log file"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                using (var sr = new StreamReader(dialog.FileName))
                {
                    using (var csvReader = new CsvDataReader(new CsvReader(sr, CultureInfo.InvariantCulture)))
                    {
                        for(var i = 0; i < csvReader.FieldCount; i++)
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
            }
        }

        private void stbtnAddDuration_Click(object sender, EventArgs e)
        {
            int durationColIndex = 0;
            if (!dgvData.Columns.Contains("colDurations"))
                durationColIndex = dgvData.Columns.Add("colDurations", "Durations");
            else
                durationColIndex = dgvData.Columns["colDurations"].Index;

            int timeIndex = dgvData.Columns["col@timestamp"].Index;

            for(int i = 0; i < dgvData.Rows.Count - 1; i++)
            {
                var time1 = DateTime.Parse(dgvData.Rows[i].Cells[timeIndex].Value.ToString());
                var time2 = DateTime.Parse(dgvData.Rows[i+1].Cells[timeIndex].Value.ToString());
                dgvData.Rows[i].Cells[durationColIndex].Value = time1 - time2;
            }
        }

        private void tsbtnAnalyze_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count > 0)
            {
                int timeIndex = dgvData.Columns["col@timestamp"].Index;
                int messageIndex = dgvData.Columns["colmessage"].Index;
                var firstRow = dgvData.SelectedRows[0];
                int numRows = dgvData.SelectedRows.Count;
                var lastRow = dgvData.SelectedRows[numRows - 1];
                var time1 = DateTime.Parse(firstRow.Cells[timeIndex].Value.ToString());
                var time2 = DateTime.Parse(lastRow.Cells[timeIndex].Value.ToString());
                if (dgvResults.Rows.Count == 0)
                {
                    _sets = 1;
                    gbResults.Text = $"Results ({_sets})";
                    dgvResults.Rows.Add("Overall", time2.Subtract(time1).TotalMilliseconds);
                    for (int j = 0; j < numRows - 1; j++)
                    {
                        time1 = DateTime.Parse(dgvData.SelectedRows[j].Cells[timeIndex].Value.ToString());
                        time2 = DateTime.Parse(dgvData.SelectedRows[j + 1].Cells[timeIndex].Value.ToString());
                        dgvResults.Rows.Add(dgvData.SelectedRows[j].Cells[messageIndex].Value, time2.Subtract(time1).TotalMilliseconds);
                    }
                }
                else
                {
                    _sets++;
                    gbResults.Text = $"Results ({_sets})";
                    var overallTime = ((((double)dgvResults.Rows[0].Cells[1].Value) + time2.Subtract(time1).TotalMilliseconds) / 2);
                    dgvResults[1, 0].Value = overallTime;
                    for (int j = 0; j < numRows - 1; j++)
                    {
                        time1 = DateTime.Parse(dgvData.SelectedRows[j].Cells[timeIndex].Value.ToString());
                        time2 = DateTime.Parse(dgvData.SelectedRows[j + 1].Cells[timeIndex].Value.ToString());
                        dgvResults[1, j+1].Value= (((double)dgvResults.Rows[j + 1].Cells[1].Value) + time2.Subtract(time1).TotalMilliseconds) / 2;
                    }
                }
            }
        }

        private void tsbtnClearResults_Click(object sender, EventArgs e)
        {
            _sets = 0;
            dgvResults.Rows.Clear();
            gbResults.Text = "Results";
        }

        private void tsbtnRepearAdd_Click(object sender, EventArgs e)
        {
            var threadTimings = new Dictionary<Guid, Dictionary<string, DateTime>>();
            var timings = new Dictionary<string, List<double>>();
            timings.Add("Overall", new List<double>());
            int timeIndex = dgvData.Columns["col@timestamp"].Index;
            int messageIndex = dgvData.Columns["colmessage"].Index;
            if (dgvResults.Rows.Count == 0)
            {
                foreach(DataGridViewRow row in dgvData.Rows)
                {
                    int rowIndex = row.Index;
                    var message = row.Cells[messageIndex].Value.ToString();
                    message = message.Substring(message.IndexOf("Ref:"));
                    var refId = Guid.Parse(message.Substring(4, 36));
                    message = message.Substring(41).Trim();
                    if (!threadTimings.ContainsKey(refId))
                    {
                        threadTimings.Add(refId, new Dictionary<string, DateTime>());
                    }
                    threadTimings[refId].Add(message, DateTime.Parse(row.Cells[timeIndex].Value.ToString()));
                }
            }

            //get the sequence
            SortedDictionary<DateTime, string> sequence = new SortedDictionary<DateTime, string>();
            Dictionary<string, DateTime> group = new Dictionary<string, DateTime>();
            foreach (var key in threadTimings.Keys)
            {
                if (threadTimings[key].Count > group.Count)
                {
                    group = threadTimings[key];
                    sequence = new SortedDictionary<DateTime, string>();
                    foreach (var groupKey in group.Keys)
                    {
                        sequence.Add(group[groupKey], groupKey);
                    }
                }
            }
            var steps = sequence.Values.ToArray();
            foreach (string step in steps)
                timings.Add(step, new List<double>());

            //Add the timings
            foreach (var key in threadTimings.Keys)
            {
                group = threadTimings[key];
                if (group.ContainsKey(steps.Last()) && group.ContainsKey(steps.First()))
                {
                    var duration = group[steps.Last()].Subtract(group[steps.First()]).TotalMilliseconds;
                    timings["Overall"].Add(duration);
                }
                for (var i = 0; i < steps.Length - 2; i++)
                {
                    if (group.ContainsKey(steps[i]) && group.ContainsKey(steps[i + 1]))
                    {
                        var duration = group[steps[i + 1]].Subtract(group[steps[i]]).TotalMilliseconds;
                        timings[steps[i + 1]].Add(duration);
                    }
                }
            }

            //Add the statistics
            var n = timings["Overall"].Count + 1;
            timings["Overall"].Sort();
            var mean = (n) % 2 > 0 ? (timings["Overall"][n / 2 - 1] + timings["Overall"][n / 2]) / 2 : timings["Overall"][n / 2 - 1];
            dgvResults.Rows.Add("Overall", timings["Overall"].Average(), timings["Overall"].Min(), timings["Overall"].Max(), mean);
            foreach (var key in steps)
            {
                if (timings.ContainsKey(key) && timings[key].Count > 0)
                {
                    timings[key].Sort();
                    mean = (n) % 2 > 0 ? (timings[key][n / 2 - 1] + timings[key][n / 2]) / 2 : timings[key][n / 2 - 1];
                    dgvResults.Rows.Add(key, timings[key].Average(), timings[key].Min(), timings[key].Max(), mean);
                }
            }
        }
    }
}
