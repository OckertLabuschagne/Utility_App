using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using Utilities.Extensions;
using Utilities.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Utilities.Dialogs
{
    public partial class JsonLogFileViewer : Form
    {
        Dictionary<DateTime, string> _logEntries;
        public JsonLogFileViewer()
        {
            InitializeComponent();
        }

        private void stbtnOpen_Click(object sender, EventArgs e)
        {
            _logEntries = new Dictionary<DateTime, string>();
            lbxLogEntries.Items.Clear();
            OpenFileDialog dialog = new OpenFileDialog()
            {
                Title = "Open Log File",
                Filter = "Text File(*.txt)|*.txt|All files(*.*)|*.*"
            };
            if (Settings.Default.LogFolder != null)
                dialog.InitialDirectory = Settings.Default.LogFolder;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Settings.Default.LogFolder = Path.GetDirectoryName(dialog.FileName);
                Settings.Default.Save();
                var logFileWatcher = new FileSystemWatcher();
                logFileWatcher.Path = Path.GetDirectoryName(dialog.FileName);
                logFileWatcher.Filter = Path.GetFileName(dialog.FileName);
                logFileWatcher.EnableRaisingEvents = true;
                logFileWatcher.Changed += LogFileWatcher_Changed;
                using (FileStream fs = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        string line;
                        do
                        {
                            line = sr.ReadLine();
                            var json = JObject.Parse(line);
                            var timeStamp = (DateTime?)json.GetValue("@t");
                            if (timeStamp != null)
                            {
                                _logEntries[timeStamp.Value] =  line;
                                lbxLogEntries.Items.Add(timeStamp.Value);
                            }
                        }
                        while (!sr.EndOfStream);
                    }
                }
                tsslblCount.Text = $"{lbxLogEntries.Items.Count}";
            }
        }

        private void LogFileWatcher_Changed(object sender, FileSystemEventArgs e)
        {
            if(e.ChangeType == WatcherChangeTypes.Changed)
            {
                _logEntries.Clear();
                lbxLogEntries.Items.Clear();
                using (FileStream fs = new FileStream(e.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        string line;
                        do
                        {
                            line = sr.ReadLine();
                            var json = JObject.Parse(line);
                            var timeStamp = (DateTime?)json.GetValue("@t");
                            if (timeStamp != null)
                            {
                                _logEntries[timeStamp.Value] = line;
                                lbxLogEntries.Items.Add(timeStamp.Value);
                            }
                        }
                        while (!sr.EndOfStream);
                    }
                }
                tsslblCount.Text = $"{lbxLogEntries.Items.Count}";
            }
        }

        private void lbxLogEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            var line = _logEntries[(DateTime)lbxLogEntries.SelectedItem];
            fctxtbLogDetail.Text = line.ToFormattedJson();
            var json = JObject.Parse(line);
            var message = (string)json.GetValue("@mt");
            if(message != null)
            {
                fctxtbErrorMessage.Text = message;
            }
        }

        private void tsbtnApplyFilter_Click(object sender, EventArgs e)
        {
            lbxLogEntries.Items.Clear();

            if (string.IsNullOrEmpty(tstxtbFilter.Text))
            {
                foreach(var entry in _logEntries)
                {
                    lbxLogEntries.Items.Add(entry.Key);
                }
            }
            else
            {
                foreach (var entry in _logEntries.Where(en => en.Value.ToLower().Contains(tstxtbFilter.Text.ToLower())))
                {
                    lbxLogEntries.Items.Add(entry.Key);
                }
            }
            tsslblCount.Text = $"{lbxLogEntries.Items.Count}";
        }
    }
}
