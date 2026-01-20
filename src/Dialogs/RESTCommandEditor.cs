using Microsoft.IdentityModel.Tokens;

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
using Utilities.Models.HTTP;

namespace Utilities.Dialogs
{
    public partial class RESTCommandEditor : Form
    {
        Command _currentCommand;
        List<Command> _commands;
        string FileName;
        bool _loading;

        public RESTCommandEditor()
        {
            InitializeComponent();
        }


        public static DialogResult Show(List<Command> commands, string fileName)
        {
            var dialog = new RESTCommandEditor();
            dialog.FileName = fileName;
            dialog._commands = commands;
            dialog.FillCommandList();
            return dialog.ShowDialog();
        }

        private void lbCommands_SelectedIndexChanged(object sender, EventArgs e)
        {
            _loading = true;
            dgvForm.Rows.Clear();
            dgvHeaders.Rows.Clear();
            dgvParameters.Rows.Clear();
            if (lbCommands.SelectedItem != null)
            {
                _currentCommand = (Command)lbCommands.SelectedItem;
                txtbName.Text = _currentCommand.Name;
                txtbDescription.Text = _currentCommand.Note;
                txtbUrl.Text = _currentCommand.URL;
                cmbxVerb.SelectedItem = Enum.GetName(typeof(Verb), _currentCommand.Action);
                fctxtbPayload.Text = _currentCommand.Raw;
                rbtnJson.Checked = !string.IsNullOrEmpty(_currentCommand.Raw);
                if (_currentCommand.Form.Count > 0)
                {
                    rbtnForm.Checked = true;
                    foreach (var key in _currentCommand.Form.Keys)
                    {
                        dgvForm.Rows.Add(key, _currentCommand.Form[key]);
                    }
                }
                foreach (var key in _currentCommand.Headers.Keys)
                {
                    dgvHeaders.Rows.Add(key, _currentCommand.Headers[key]);
                }
                foreach (var key in _currentCommand.Parameters.Keys)
                {
                    dgvParameters.Rows.Add(key, _currentCommand.Parameters[key]);
                }
                if(!string.IsNullOrEmpty(_currentCommand.FilePath))
                {
                    rbtnFile.Checked = true;
                    txtbFilePath.Text = _currentCommand.FilePath;
                }
                tscmbxAuthType.SelectedItem = _currentCommand.Authentication;
                txtbDescription.Text = _currentCommand.Note;
                txtbUrl.Text = _currentCommand.URL;
                rbtnEmpty.Checked = true;
                rbtnFile.Checked = !string.IsNullOrEmpty(_currentCommand.FilePath);
                rbtnForm.Checked = !_currentCommand.Form.IsNullOrEmpty();

                EnableUI(true);
            }
            else
            {
                txtbName.Text = "";
                txtbDescription.Text = "";
                txtbUrl.Text = "";
                fctxtbPayload.Text = "";
                EnableUI(false);
            }
            _loading = false;
        }

        private void cmbxVerb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentCommand != null)
                _currentCommand.Action = (Verb)Enum.Parse(typeof(Verb), cmbxVerb.SelectedItem as string);
        }

        private void txtbUrl_TextChanged(object sender, EventArgs e)
        {
            if (_currentCommand != null)
                _currentCommand.URL = txtbUrl.Text;
        }

        private void txtbDescription_TextChanged(object sender, EventArgs e)
        {
            if (_currentCommand != null)
                _currentCommand.Note = txtbDescription.Text;
        }

        private void rbtnPayloadType_CheckedChanged(object sender, EventArgs e)
        {
            fctxtbPayload.Visible = rbtnJson.Checked;
            dgvForm.Visible = rbtnForm.Checked;
            gbFileMetadata.Visible = rbtnFile.Checked;
        }

        private void fctxtbPayload_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            if (_currentCommand != null)
                _currentCommand.Raw = fctxtbPayload.Text;
        }

        private void txtbName_TextChanged(object sender, EventArgs e)
        {
            if (!_loading)
            {
                if (_currentCommand != null)
                    _currentCommand.Name = txtbName.Text;
                FillCommandList();
            }
        }

        private void tscmbxAuthType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentCommand.Authentication = tscmbxAuthType.SelectedItem as string;
        }

        private void dgvHeaders_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var newKey = dgvHeaders[0, e.RowIndex].Value as string;
            switch (e.ColumnIndex)
            {
                case 0:
                    if (dgvHeaders[e.ColumnIndex, e.RowIndex].Value != null)
                    {
                        if (dgvHeaders.Rows[e.RowIndex].Tag == null)
                        {
                            _currentCommand.Headers.Add(newKey, null);
                            dgvHeaders.Rows[e.RowIndex].Tag = newKey;
                        }
                        else
                        {
                            var key = dgvHeaders.Rows[e.RowIndex].Tag as string;
                            var value = _currentCommand.Headers[key];
                            _currentCommand.Headers.Remove(key);
                            _currentCommand.Headers.Add(newKey, value);
                            dgvHeaders.Rows[e.RowIndex].Tag = newKey;
                        }
                        dgvHeaders[1, e.RowIndex].ReadOnly = false;
                    }
                    break;
                case 1:
                    _currentCommand.Headers[newKey] = dgvHeaders[0, e.RowIndex].Value as string;
                    break;
            }
        }

        private void dgvHeaders_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgvHeaders.Rows[e.RowIndex].Cells[1].ReadOnly = true;
        }

        private void dgvHeaders_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvHeaders.Rows[e.RowIndex].Tag == null)
            {
                dgvHeaders[1, e.RowIndex].ReadOnly = true;
            }
        }

        private void dgvParameters_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var newKey = dgvParameters[0, e.RowIndex].Value as string;
            switch (e.ColumnIndex)
            {
                case 0:
                    if (dgvParameters[e.ColumnIndex, e.RowIndex].Value != null)
                    {
                        if (dgvParameters.Rows[e.RowIndex].Tag == null)
                        {
                            _currentCommand.Headers.Add(newKey, null);
                            dgvParameters.Rows[e.RowIndex].Tag = newKey;
                        }
                        else
                        {
                            var key = dgvParameters.Rows[e.RowIndex].Tag as string;
                            var value = _currentCommand.Headers[key];
                            _currentCommand.Headers.Remove(key);
                            _currentCommand.Headers.Add(newKey, value);
                            dgvParameters.Rows[e.RowIndex].Tag = newKey;
                        }
                        dgvParameters[1, e.RowIndex].ReadOnly = false;
                    }
                    break;
                case 1:
                    _currentCommand.Headers[newKey] = dgvParameters[0, e.RowIndex].Value as string;
                    break;
            }
        }

        private void dgvParameters_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgvParameters.Rows[e.RowIndex].Cells[1].ReadOnly = true;
        }

        private void dgvParameters_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvParameters.Rows[e.RowIndex].Tag == null)
            {
                dgvParameters[1, e.RowIndex].ReadOnly = true;
            }
        }

        private void dgvForm_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var newKey = dgvForm[0, e.RowIndex].Value as string;
            switch (e.ColumnIndex)
            {
                case 0:
                    if (dgvForm[e.ColumnIndex, e.RowIndex].Value != null)
                    {
                        if (dgvForm.Rows[e.RowIndex].Tag == null)
                        {
                            _currentCommand.Form.Add(newKey, null);
                            dgvForm.Rows[e.RowIndex].Tag = newKey;
                        }
                        else
                        {
                            var key = dgvForm.Rows[e.RowIndex].Tag as string;
                            var value = _currentCommand.Form[key];
                            _currentCommand.Form.Remove(key);
                            _currentCommand.Form.Add(newKey, value);
                            dgvForm.Rows[e.RowIndex].Tag = newKey;
                        }
                        dgvForm[1, e.RowIndex].ReadOnly = false;
                    }
                    break;
                case 1:
                    _currentCommand.Form[newKey] = dgvForm[0, e.RowIndex].Value as string;
                    break;
            }
        }

        private void dgvForm_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgvForm.Rows[e.RowIndex].Cells[1].ReadOnly = true;
        }

        private void dgvForm_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvForm.Rows[e.RowIndex].Tag == null)
            {
                dgvForm[1, e.RowIndex].ReadOnly = true;
            }
        }

        private void tsbtnAddCommand_Click(object sender, EventArgs e)
        {
            _currentCommand = new Command()
            {
                Name = "New Command",
            };
            _commands.Add(_currentCommand);
            EnableUI(true);
            FillCommandList();
        }

        private void tsbtnDeleteCommand_Click(object sender, EventArgs e)
        {

        }

        private void tsbtnSaveCommands_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(FileName))
            {
                var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "REST Commands");
                if (!Directory.Exists(rootPath))
                    Directory.CreateDirectory(rootPath);
                var dialog = new SaveFileDialog()
                {
                    Title = "REST Command File",
                    Filter = "JSON (*.json)|*.json)",
                    InitialDirectory = rootPath
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    FileName = dialog.FileName;
                }
                else
                {
                    return;
                }
            }
            using (var writer = new StreamWriter(FileName))
            {
                writer.Write(JsonConvert.SerializeObject(_commands));
                writer.Flush();
            }
        }

        private void tsbtnNewCommands_Click(object sender, EventArgs e)
        {
            _commands = new List<Command>();
            gbCommands.Enabled = true;
        }

        private void RESTCommandEditor_Shown(object sender, EventArgs e)
        {
            FillCommandList();
        }

        private void tsbtnOpenCommands_Click(object sender, EventArgs e)
        {
            var rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Utilities", "REST Commands");
            var dialog = new OpenFileDialog()
            {
                Title = "REST Command File",
                Filter = "JSON (*.json)|*.json",
                InitialDirectory = rootPath
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                SetFileName(dialog.FileName);
                using (var reader = new StreamReader(FileName))
                {
                    _commands = JsonConvert.DeserializeObject<List<Command>>(reader.ReadToEnd());
                    reader.Close();
                }
                FillCommandList();
            }
        }

        private void SetFileName(string value)
        {
            FileName = value;
            tsbslblFileName.Text = Path.GetFileName(value);
        }

        private void EnableUI(bool enable)
        {
            gbUrl.Enabled = enable;
            gbDescription.Enabled = enable;
            tabControl1.Enabled = enable;
            gbName.Enabled = enable;
        }

        private void FillCommandList()
        {
            int currentCommandIndex = lbCommands.SelectedIndex;
            lbCommands.Items.Clear();
            if (_commands != null)
            {
                tsbtnAddCommand.Enabled = true;
                foreach (Command command in _commands)
                {
                    lbCommands.Items.Add(command);
                }
                if (currentCommandIndex >= lbCommands.Items.Count)
                {
                    lbCommands.SelectedIndex = 0;
                }
                else 
                {
                    lbCommands.SelectedIndex = currentCommandIndex == -1 && _commands.Count > 0 ? 0 : currentCommandIndex;
                }
                gbCommands.Enabled = true;
            }
            EnableUI(_currentCommand != null);
        }

        private void btnGetFilePath_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Filter = "All Files(*.*)|*.*",
                Title = "Select Opload File"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtbFilePath.Text = dialog.FileName;
                _currentCommand.FilePath = dialog.FileName;
            }

        }
    }
}