using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Utilities.Models.Kafka;
namespace Utilities.Dialogs
{
    public partial class KafkaDefinitionEditor : Form
    {
        public KafkaDefinitionEditor()
        {
            InitializeComponent();
        }

        KafkaMessageDefinitions _MessageDefinitions;
        string _topicName;
        KafkaMessage _selectedMessage;

        public KafkaMessageDefinitions MessageDefinitions
        {
            get => _MessageDefinitions; 
            set
            {
                _MessageDefinitions = value;
                lbxTopics.Items.Clear();
                if(_MessageDefinitions != null )
                {
                    lbxTopics.Items.AddRange(_MessageDefinitions.Topics.ToArray());
                }
            }
        }

        private void tsbtnAddTopic_Click(object sender, EventArgs e)
        {
            var dialog = new InputDialog()
            {
                Text = "Text Input",
                Caption = "Please enter topic",
            };
            if(dialog.ShowDialog() == DialogResult.OK )
            {
                MessageDefinitions.Topics.Add(dialog.TextValue);
                MessageDefinitions.Schemas.Add(dialog.TextValue, "");
                lbxTopics.Items.Add(dialog.TextValue);
                lbxTopics.SelectedIndex = lbxTopics.Items.Count - 1;
            }
        }

        private void lbxTopics_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbxMessages.Items.Clear();
            if(lbxTopics.SelectedItem != null)
            {
                _topicName = lbxTopics.SelectedItem as string;
                fctxtbSchema.Text = MessageDefinitions.Schemas[_topicName];
                lbxMessages.Items.AddRange(MessageDefinitions.Messages.Where(m => m.Topic == _topicName).ToArray());
            }
            else
            {
                fctxtbSchema.Text = "";
            }
        }

        private void fctxtbSchema_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            if (MessageDefinitions?.Schemas != null && _topicName != null)
                MessageDefinitions.Schemas[_topicName] = fctxtbSchema.Text;
        }

        private void tsbtnAddMesage_Click(object sender, EventArgs e)
        {
            var dialog = new InputDialog()
            {
                Text = "Text Input",
                Caption = "Please enter message name",
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var message = new KafkaMessage()
                {
                    Name = dialog.TextValue,
                    Topic = lbxTopics.SelectedItem as string,
                    Message = fctxtbSchema.Text
                };

                int index = lbxMessages.Items.Add(message);
                MessageDefinitions.Messages.Add(message);
                lbxMessages.SelectedIndex = index;
            }
        }

        private void lbxMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
            tsbtnDeleteMessage.Enabled = lbxMessages.SelectedItem != null;

            if (lbxMessages.SelectedItem != null)
            {
                _selectedMessage = lbxMessages.SelectedItem as KafkaMessage;
                fctxtbPayload.Text = _selectedMessage.Message;
            }
        }

        private void fctxtbPayload_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            if (_selectedMessage != null)
                _selectedMessage.Message = fctxtbPayload?.Text;
        }

        private void tsbtnDeleteMessage_Click(object sender, EventArgs e)
        {
            MessageDefinitions.Messages.Remove(_selectedMessage);
            _selectedMessage = null;
            fctxtbPayload.Text = "";
            lbxMessages.Items.Remove(_selectedMessage.Name);
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.Paste();
        }

        private void insertGuidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.InsertText($"{Guid.NewGuid()}");
        }

        private void insertDatenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.InsertText($"{DateTime.Now:yyyy-MM-dd}");
        }

        private void insertDateAndTimenowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctxtbPayload.InsertText($"{DateTime.Now:yyyy-MM-dd hh:mm:ss.fff Z}");
        }
    }
}
