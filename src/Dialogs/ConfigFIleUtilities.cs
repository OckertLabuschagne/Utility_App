using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

using CsvHelper;

using SharpSvn;
using SharpSvn.UI;

using Utilities.Extensions;
using Utilities.Models.Config;

namespace Utilities.Dialogs
{
    public partial class ConfigFIleUtilities : Form
    {

        List<ConfigValue> _values;
        SvnClient _svnClient;
        List<string> _paths;
        StringBuilder _log = new StringBuilder();
        int _errors = 0;

        public ConfigFIleUtilities()
        {
            InitializeComponent();
            uicSVNBaseUrl.Value = Properties.Settings.Default.SVNBaseUrl;
            uicSVNFilePath.Value = Properties.Settings.Default.SVNFilePath;
            uicTarget.Value = Properties.Settings.Default.SVNTargetPath;
            _svnClient = new SvnClient();
            _svnClient.Authentication.Clear();
            _svnClient.Authentication.DefaultCredentials = new System.Net.NetworkCredential(Properties.Settings.Default.SVNUserName
                , Properties.Settings.Default.SVNPassword);
            _svnClient.Authentication.SslServerTrustHandlers += delegate (object sender, SharpSvn.Security.SvnSslServerTrustEventArgs e)
            {
                e.AcceptedFailures = e.Failures;
                e.Save = true; // save acceptance to authentication store
            };
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tsbtnOpenClientList_Click(object sender, EventArgs e)
        {
            chbxClient.Items.Clear();
            var dialog = new OpenFileDialog()
            {
                Filter = "Client List (*.csv)|*.csv",
                Title = "Open client CSV list"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                using (var sr = new StreamReader(dialog.FileName))
                {
                    using (var csvReader = new CsvDataReader(new CsvReader(sr, CultureInfo.InvariantCulture)))
                    {
                        while (csvReader.Read())
                        {
                            chbxClient.Items.Add(csvReader.GetString(0));
                        }
                    }
                }
            }
        }

        private void uicTarget_ButtonClicked(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Filter = "Config File (*.config)|*.config",
                Title = "Open config file"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                uicTarget.Value = dialog.FileName;
                LoadXml();
            }
        }

        private void LoadXml()
        {
            if (uicTarget.Value != null)
            {
                XDocument document = XDocument.Load(uicTarget.Value as string);
                xmlvDocument.Document = document;
            }
        }

        private void tsbtnAxtract_Click(object sender, EventArgs e)
        {
            _values = new List<ConfigValue>();
            _paths = xmlvDocument.CheckedPaths;
            ExtractValue();
        }

        private void ExtractValue()
        {
            foreach (string path in _paths)
            {
                var xml = xmlvDocument.GetSelectedXmlNode(path);
                if (xml is XAttribute)
                {
                    var attribute = (XAttribute)xml;
                    _values.Add(new ConfigValue() { Key = attribute.Name.LocalName, Value = attribute.Value });
                }
            }
            fctxtbExtractedValues.Text = JsonSerializer.Serialize(_values).ToFormattedJson();
        }

        private void tsbtnExtractAll_Click(object sender, EventArgs e)
        {
            _paths = xmlvDocument.CheckedPaths;
            _values = new List<ConfigValue>();
            tspbProgress.Value = 0;
            tspbProgress.Maximum = chbxClient.CheckedItems.Count;
            foreach (string key in chbxClient.CheckedItems)
            {
                tspbProgress.Value++;
                try
                {
                    _svnClient.Switch(uicTarget.Value as string
                        , new SvnUriTarget($"{uicSVNBaseUrl.Value}/{key}/{uicSVNFilePath.Value}"));
                    LoadXml();
                    ExtractValue();
                }
                catch (Exception excp)
                {
                    _log.AppendLine($"Unable to switch branches. {excp.Message}");
                    _errors++;
                }
                tsslblProgress.Text = $"Processing {tspbProgress.Value} of {tspbProgress.Maximum}";
                tsslblErrors.Text = $"{_errors}";
                statusStrip1.Refresh();
            }
            fctxtbExtractedValues.Text = JsonSerializer.Serialize(_values).ToFormattedJson();
        }

        private void uicSVNFilePath_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SVNFilePath = uicSVNFilePath.Value;
            Properties.Settings.Default.Save();
        }

        private void uicTarget_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SVNTargetPath = uicTarget.Value;
            Properties.Settings.Default.Save();
            LoadXml();
        }

        private void cbxCheckAll_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < chbxClient.Items.Count; i++)
            {
                chbxClient.SetItemChecked(i, cbxCheckAll.Checked);
            }
        }

        private void tsbtnSaveExtracts_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog()
            {
                DefaultExt = "json",
                Filter = "Values File (*.json)|*.json",
                Title = "Save values"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                fctxtbExtractedValues.SaveToFile(dialog.FileName, Encoding.ASCII);
            }
        }
    }
}
