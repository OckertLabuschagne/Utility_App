using Confluent.Kafka;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using Utilities.Models.Kafka;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Utilities.Dialogs
{
    public partial class KafkaProducer : Form
    {
        KafkaMessageDefinitions _MessageDefinitions;
        string _Topic;

        public KafkaProducer()
        {
            InitializeComponent();
            txtbGroupId.Text = Properties.Settings.Default.GroupId;
            txtbUserName.Text = Properties.Settings.Default.UserName;
            txtbPassword.Text = Properties.Settings.Default.Password;
            txtbServer.Text = Properties.Settings.Default.KafkaServerUrl;
            if(!string.IsNullOrEmpty(Properties.Settings.Default.SettngsFile))
            {
                tsslblFileName.Text = Properties.Settings.Default.SettngsFile;
                using (var sr = new StreamReader(Properties.Settings.Default.SettngsFile))
                {
                    _MessageDefinitions = JsonConvert.DeserializeObject<KafkaMessageDefinitions>(sr.ReadToEnd());
                    cmbxTopics.Items.AddRange(_MessageDefinitions.Topics.ToArray());
                }
            }
            cmbxTopics.SelectedItem = Properties.Settings.Default.Topic;
        }

        private async void tsbtnSend_Click(object sender, EventArgs e)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = txtbServer.Text,
                SaslUsername = txtbUserName.Text,
                SaslPassword = txtbPassword.Text,
                SaslMechanism = SaslMechanism.Plain,
                SecurityProtocol = SecurityProtocol.SaslSsl,
            };

            var key = "Messge";
            var val = fctxtbMessage.Text;
            using (var producer = new ProducerBuilder<string, string>(config).Build())
            {
                await producer.ProduceAsync(cmbxTopics.Text, new Message<string, string> { Key = key, Value = val });
            }
        }

        private void txtbServer_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.KafkaServerUrl = txtbServer.Text;
            Properties.Settings.Default.Save();
        }

        private void txtbUserName_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.UserName = txtbUserName.Text;
            Properties.Settings.Default.Save();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.GroupId = txtbGroupId.Text;
            Properties.Settings.Default.Save();
        }

        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Password = txtbPassword.Text;
            Properties.Settings.Default.Save();
        }

        private void txtbTopic_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Topic = cmbxTopics.Text;
            Properties.Settings.Default.Save();
        }

        private void tsbtnOpenKafkaFile_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Messages");
            var dialog = new OpenFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "JSON files(*.json)|*.json|All files(*.*)|*.*",
                Title = "Open Kafka Message Definitions"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                cmbxTopics.Items.Clear();
                Properties.Settings.Default.SettngsFile = dialog.FileName;
                tsslblFileName.Text = dialog.FileName;
                using (var sr = new StreamReader(dialog.FileName))
                {
                    _MessageDefinitions = JsonConvert.DeserializeObject<KafkaMessageDefinitions>(sr.ReadToEnd());
                    cmbxTopics.Items.AddRange(_MessageDefinitions.Topics.ToArray());
                }
            }
        }

        private void tsbtnEditKafkaDefinitions_Click(object sender, EventArgs e)
        {
            if (_MessageDefinitions == null)
                _MessageDefinitions = new KafkaMessageDefinitions();
            var dialog = new KafkaDefinitionEditor()
            {
                MessageDefinitions = _MessageDefinitions
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                cmbxTopics.Items.Clear();
                cmbxMessages.Items.Clear();
                fctxtbMessage.Text = "";
                _MessageDefinitions = dialog.MessageDefinitions;
                cmbxTopics.Items.AddRange(_MessageDefinitions.Topics.ToArray());
            }
        }

        private void cmbxTopics_SelectedIndexChanged(object sender, EventArgs e)
        {
            fctxtbMessage.Text = "";
            Text = "Kafka Producer";
            if (cmbxTopics.SelectedItem != null)
            {
                _Topic = cmbxTopics.SelectedItem as string;
                Properties.Settings.Default.Topic = _Topic;
                Properties.Settings.Default.Save();
                fctxtbMessage.Text = _MessageDefinitions.Schemas[_Topic];
                cmbxMessages.Items.Clear();
                cmbxMessages.Items.AddRange(_MessageDefinitions.Messages.Where(m => m.Topic == _Topic).ToArray());
                Text = $"Kafka Producer ({_Topic})";
            }
        }

        private void tstnSave_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(tsslblFileName.Text))
            {
                var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Messages");
                var dialog = new SaveFileDialog()
                {
                    InitialDirectory = rootPath,
                    Filter = "JSON files(*.json)|*.json",
                    DefaultExt = "*.json"
                };
                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    tsslblFileName.Text = dialog.FileName;
                }
            }
            using(var sw = new StreamWriter(tsslblFileName.Text))
            {
                sw.Write(JsonConvert.SerializeObject(_MessageDefinitions));
                sw.Flush();
                sw.Close();
            }
        }

        private void tsbtnZoomIn_Click(object sender, EventArgs e)
        {
            fctxtbMessage.Zoom += 10;
            var zoom = fctxtbMessage.Zoom;
            tslblZoom.Text = $"Zoom {fctxtbMessage.Zoom}%";
            cmbxTopics.Font = new Font(cmbxTopics.Font.FontFamily, 8.25f * zoom / 100);
            cmbxMessages.Font = new Font(cmbxMessages.Font.FontFamily, 8.25f * zoom / 100);
            gbTopic.Height = 42 * zoom / 100;
            gbMessage.Height = 42 * zoom / 100;
            gbTopic.Font = new Font(gbTopic.Font.FontFamily, 8.25f * zoom / 100);
            gbMessage.Font = new Font(gbMessage.Font.FontFamily, 8.25f * zoom / 100);
            gbTopic.Height = 42 * zoom / 100;
            gbMessage.Height = 42 * zoom / 100;
        }

        private void tsbtnZoomOut_Click(object sender, EventArgs e)
        {
            fctxtbMessage.Zoom -= 10;
            var zoom = fctxtbMessage.Zoom;
            tslblZoom.Text = $"Zoom {zoom}%";
            cmbxTopics.Font = new Font(cmbxTopics.Font.FontFamily, 8.25f * zoom / 100);
            cmbxMessages.Font = new Font(cmbxMessages.Font.FontFamily, 8.25f * zoom / 100);
            gbTopic.Font = new Font(gbTopic.Font.FontFamily, 8.25f * zoom / 100);
            gbMessage.Font = new Font(gbMessage.Font.FontFamily, 8.25f * zoom / 100);
            gbTopic.Height = 42 * zoom / 100;
            gbMessage.Height = 42 * zoom / 100;
        }

        private void cmbxMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbxMessages.SelectedIndex != -1)
            {
                fctxtbMessage.Text = (cmbxMessages.SelectedItem as KafkaMessage).Message;
                Text = $"Kafka Producer ({_Topic})";
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "Messages");
            var dialog = new SaveFileDialog()
            {
                InitialDirectory = rootPath,
                Filter = "JSON files(*.json)|*.json",
                DefaultExt = "*.json"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                tsslblFileName.Text = dialog.FileName;
            }
            using (var sw = new StreamWriter(tsslblFileName.Text))
            {
                sw.Write(JsonConvert.SerializeObject(_MessageDefinitions));
                sw.Flush();
                sw.Close();
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _MessageDefinitions = new KafkaMessageDefinitions();
            tsslblFileName.Text = "";
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.Paste();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.Text = fctxtbMessage.Text.Remove(fctxtbMessage.SelectionStart, fctxtbMessage.SelectionLength);
        }

        private void insertGuidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.InsertText($"{Guid.NewGuid()}");
        }

        private void insertDatenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.InsertText($"{DateTime.Now:yyyy-MM-dd}");
        }

        private void insertDateAndTimenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbMessage.InsertText($"{DateTime.Now:yyyy-MM-dd hh:mm:ss.fff Z}");
        }
    }
}
