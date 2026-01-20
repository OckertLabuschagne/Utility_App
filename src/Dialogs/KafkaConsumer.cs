using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using Confluent.Kafka;
using static Confluent.Kafka.ConfigPropertyNames;
using Utilities.Extensions;

namespace Utilities.Dialogs
{
    public partial class KafkaConsumer : Form
    {

        Task<Exception> _task;

        public KafkaConsumer()
        {
            InitializeComponent();
            txtbGroupId.Text = Properties.Settings.Default.GroupId;
            txtbUserName.Text = Properties.Settings.Default.UserName;
            txtbPassword.Text = Properties.Settings.Default.Password;
            txtbServer.Text = Properties.Settings.Default.KafkaServerUrl;
            txtbTopic.Text = Properties.Settings.Default.Topic;
        }

        bool _stopListening = false;
        bool _running = false;
        private void tsbtnConsume_Click(object sender, EventArgs e)
        {
            if (_running)
            {
                _running = false;
                _stopListening = true;
            }
            else
            {
                _stopListening = false;
            }
            var config = new ConsumerConfig
            {
                BootstrapServers = txtbServer.Text,
                SaslUsername= txtbUserName.Text,
                SaslPassword= txtbPassword.Text,
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.Plain,
                GroupId = txtbGroupId.Text,
                EnableAutoOffsetStore = false,
                EnableAutoCommit = true,
                StatisticsIntervalMs = 5000,
                SessionTimeoutMs = 6000,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnablePartitionEof = true,
                PartitionAssignmentStrategy = PartitionAssignmentStrategy.CooperativeSticky
            };

            if (_task == null)
            {
                _task = ConsumeMessages(config);
            }
            var status = _task.Status;
            if(status == TaskStatus.RanToCompletion)
            {
                _task.Dispose();
                _task = null;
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

        private void txtbGroupId_TextChanged(object sender, EventArgs e)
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
            Properties.Settings.Default.Topic = txtbTopic.Text;
            Properties.Settings.Default.Save();
        }

        private async Task<Exception> ConsumeMessages(ConsumerConfig config)
        {
            await Task.Run(() =>
            {
                try
                {
                    using (var consumer = new ConsumerBuilder<Ignore, string>(config)
                        .Build())
                    {
                        consumer.Subscribe(txtbTopic.Text);
                        fctxtbMessage.AppendText($"Subscribe to {txtbTopic.Text}\n");
                        Application.DoEvents();

                        try
                        {
                            while (!_stopListening)
                            {
                                _running = true;
                                try
                                {
                                    Application.DoEvents();
                                    var consumeResult = consumer.Consume();

                                    if (consumeResult.IsPartitionEOF)
                                    {
                                        fctxtbMessage.AppendText(
                                            $"Reached end of topic {consumeResult.Topic}, partition {consumeResult.Partition}, offset {consumeResult.Offset}.\n");
                                        Application.DoEvents();
                                        continue;
                                    }

                                    fctxtbMessage.AppendText($"Received message at {consumeResult.TopicPartitionOffset}: {consumeResult.Message.Value}\n");
                                    try
                                    {
                                        // Store the offset associated with consumeResult to a local cache. Stored offsets are committed to Kafka by a background thread every AutoCommitIntervalMs. 
                                        // The offset stored is actually the offset of the consumeResult + 1 since by convention, committed offsets specify the next message to consume. 
                                        // If EnableAutoOffsetStore had been set to the default value true, the .NET client would automatically store offsets immediately prior to delivering messages to the application. 
                                        // Explicitly storing offsets after processing gives at-least once semantics, the default behavior does not.
                                        consumer.StoreOffset(consumeResult);
                                    }
                                    catch (KafkaException exc)
                                    {
                                        fctxtbMessage.AppendText($"Store Offset error: {exc.Error.Reason}\n");
                                    }
                                }
                                catch (ConsumeException ex)
                                {
                                    fctxtbMessage.AppendText($"Consume error: {ex.Error.Reason}\n");
                                }
                                Application.DoEvents();
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            fctxtbMessage.AppendText("Closing consumer.\n");
                            consumer.Close();
                        }
                    }
                    fctxtbMessage.AppendText("Closed consumer.\n");
                }
                catch (Exception exc)
                {
                }
            });
            return null;
        }

        private void btnViewText_Click(object sender, EventArgs e)
        {
            txtbPassword.PasswordChar = txtbPassword.PasswordChar == '\0' ? '*' : '\0';
        }

        private void tsbtnViewMessage_Click(object sender, EventArgs e)
        {
            if (fctxtbMessage.Selection != null)
            {
                var selectedText = fctxtbMessage.Selection.Text;
                var message = selectedText.Substring(selectedText.IndexOf(':') + 2);
                TextViewer.ShowTest(message.ToFormattedJson(), FastColoredTextBoxNS.Language.JSON);
            }
        }
    }
}
