using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;

using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

using Utilities.Extensions;
using Utilities.Models.HTTP;

namespace Utilities.Dialogs
{
    public partial class HTTPClient : Form
    {
        string fileName;
        byte[] rawResponse;
        List<double> _Durations;
        Command _currentCommand = null;
        List<Command> _commands;
        List<KeyValuePair<string, string>> _parameters;
        public HTTPClient()
        {
            InitializeComponent();
            tscmbxAuthType.ComboBox.SelectedItem = "Bearer Token";
            cmbxVerb.SelectedIndex = 0;
            tscmbxCommands.ComboBox.DisplayMember = "Name";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        private void tsbtnGetToken_Click(object sender, EventArgs e)
        {
            GetToken();
        }

        private void tsbtnZoomIn_Click(object sender, EventArgs e)
        {
            
        }

        private void tsbtnZoomOut_Click(object sender, EventArgs e)
        {

        }

        private void tsbtnOpenCommandFile_Click(object sender, EventArgs e)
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
                using (var reader = new StreamReader(fileName))
                {
                    _commands = JsonConvert.DeserializeObject<List<Command>>(reader.ReadToEnd());
                    reader.Close();
                }
                FillCommandList();
                Properties.Settings.Default.RestCommandFile = fileName;
            }
        }

        private void tsbtnEditCommands_Click(object sender, EventArgs e)
        {
            RESTCommandEditor.Show(_commands, fileName);
            var currentIndex = tscmbxCommands.SelectedIndex;
            FillCommandList();
            tscmbxCommands.SelectedIndex = currentIndex < tscmbxCommands.Items.Count ? tscmbxCommands.SelectedIndex : -1;
        }

        private void FillCommandList()
        {
            tscmbxCommands.Items.Clear();
            if (_commands != null)
            {
                tscmbxCommands.Items.AddRange(_commands.ToArray());
            }
        }

        private void tsbtnUseGuidCorrelationId_Click(object sender, EventArgs e)
        {

        }

        private void tsbtnCopyCorrelationId_Click(object sender, EventArgs e)
        {

        }

        private async void tsbtnRunCommand_Click(object sender, EventArgs e)
        {
            switch (cmbxVerb.SelectedItem as string)
            {
                case "Get":
                    var response = await GetAsync(txtbUrl.Text, _parameters, rtbToken.Text);
                    var httpResponse = response.Item2 as HttpResponseMessage;
                    tsslblResultCode.Text = $"{httpResponse.StatusCode}";
                    tsslblResultCode.ForeColor = httpResponse.IsSuccessStatusCode ? Color.Green : Color.Red;
                    tsslblMessage.ForeColor = httpResponse.IsSuccessStatusCode ? Color.Green : Color.Red;
                    tsslblMessage.Text = httpResponse?.ReasonPhrase;
                    string mediaType = httpResponse.Content.Headers.ContentType?.MediaType;
                    fileName = httpResponse.Content.Headers.ContentDisposition?.FileName.Trim('"');
                    var responseRawContent = httpResponse.Content.ReadAsByteArrayAsync();
                    responseRawContent.Wait();
                    rawResponse = responseRawContent.Result;

                    switch (mediaType)
                    {
                        case "text/csv":
                        case "application/json":
                        case "text/xml":
                        case "text/html":
                            var responseTextContent = httpResponse.Content.ReadAsStringAsync();
                            responseTextContent.Wait();
                            fctxtbResponse.Text = responseTextContent.Result.ToFormattedJson();
                            break;
                        default:
                            var responseContent = httpResponse.Content.ReadAsByteArrayAsync();
                            responseContent.Wait();
                            rawResponse = responseContent.Result;
                            //return (mediaType, responseContent.Result);
                            break;
                    }
            break;
                case "Post":
                    var postResponse = Post(_currentCommand);
                    fctxtbResponse.Text = postResponse.ToFormattedJson();
                    break;
                default:
                    break;
            }
        }

        private void tscmbxAuthType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(tscmbxAuthType.SelectedItem)
            {
                case "Bearer Token":
                    GetToken();
                    break;
                default:
                    rtbToken.Text = "";
                    break;
            }
            if (_currentCommand != null)
                _currentCommand.Authentication = tscmbxAuthType.SelectedItem as string;
        }

        private void tscmbxCommands_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvForm.Rows.Clear();
            dgvHeaders.Rows.Clear();
            dgvParameters.Rows.Clear();
            if (tscmbxCommands.SelectedItem != null)
            {
                _currentCommand = (Command)tscmbxCommands.SelectedItem;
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
                txtbDescription.Text = _currentCommand.Note;
                txtbUrl.Text = _currentCommand.URL;
                tscmbxAuthType.SelectedItem = _currentCommand.Authentication;
                rbtnEmpty.Checked = true;
                rbtnFile.Checked = !string.IsNullOrEmpty(_currentCommand.FilePath);
                rbtnForm.Checked = _currentCommand.Form.IsNullOrEmpty();
                rbtnJson.Checked = !string.IsNullOrEmpty(_currentCommand.Raw);
            }
            else
            {
                txtbDescription.Text = "";
                txtbUrl.Text = "";
                fctxtbPayload.Text = "";
            }
        }

        private void cmbxVerb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(_currentCommand == null)
            {
                _currentCommand = new Command()
                {
                    Name = "New Command"
                };
            }
            _currentCommand.Action = (Verb)Enum.Parse(typeof(Verb), cmbxVerb.SelectedItem as string);
            txtbUrl.Enabled = true;
            tabControl1.Enabled = true;
        }

        private void fctxtbPayload_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            if (_currentCommand != null)
            {
                _currentCommand.Raw = fctxtbPayload.Text;
                tsbtnRunCommand.Enabled = CanRunCommand();
            }
        }

        private void txtbUrl_TextChanged(object sender, EventArgs e)
        {
            if(_currentCommand == null)
            {
                _currentCommand = new Command();
            }
            _currentCommand.URL = txtbUrl.Text;

            tsbtnRunCommand.Enabled = CanRunCommand();
        }

        private void rbtnJson_CheckedChanged(object sender, EventArgs e)
        {
            fctxtbPayload.Visible = rbtnJson.Checked;
            dgvForm.Visible = rbtnForm.Checked;
            tsbtnRunCommand.Enabled = CanRunCommand();
            gbFileMetadata.Visible = rbtnFile.Checked;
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
            tsbtnRunCommand.Enabled = CanRunCommand();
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

        private void btnGetFilePath_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Filter = "All Files(*.*)|*.*",
                Title = "Select Upload File"
            };
            if(dialog.ShowDialog() == DialogResult.OK )
            {
                txtbFilePath.Text = dialog.FileName;
                _currentCommand.FilePath = dialog.FileName;
            }
        }

        private void SetFileName(string value)
        {
            fileName = value;
            tsbslblFileName.Text = Path.GetFileName(value);
        }

        private bool CanRunCommand()
        {
            if (rbtnJson.Checked)
                return !string.IsNullOrEmpty(fctxtbPayload.Text) && !string.IsNullOrEmpty(txtbUrl.Text);
            if (rbtnForm.Checked)
            {
                var canRun = !string.IsNullOrEmpty(txtbUrl.Text);
                for (var cnt = 0; cnt < dgvForm.Rows.Count - 1; cnt++)
                {
                    canRun &= dgvForm[0, cnt].Value != null && dgvForm[1, cnt].Value != null;
                }
                return canRun;
            }
            if (rbtnFile.Checked)
                return true;
            return true;
        }

        private void GetToken()
        {
            if (Parent != null)
            {
                var parent = MdiParent as ContainerForm;
                if (parent.TokenIsValid)
                {
                    rtbToken.Text = parent.Token;
                }
                else
                {
                    parent.GetToken();
                    rtbToken.Text = parent.Token;
                }
            }
        }

        private string Post(Command command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            if (string.IsNullOrEmpty(command.URL))
                throw new ArgumentNullException(nameof(command.URL));
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", rtbToken.Text);
                HttpContent content = null;
                if (command.JsonPayload != null)
                {
                    command.JsonPayload.NextValue();
                    content = new StringContent(command.JsonPayload.ToString());
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }
                else if (!string.IsNullOrEmpty(command.Raw))
                {
                    content = new StringContent(command.Raw);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }
                else if(!string.IsNullOrEmpty(command.FilePath))
                {
                    var formDataContent = new MultipartFormDataContent();
                    Stream file;
                    if (command.FilePath.Contains("http"))
                    {
                        HttpClientHandler httpClientHandler = new HttpClientHandler();
                        httpClientHandler.UseCookies = true;
                        using (HttpClient webClient = new HttpClient(httpClientHandler))
                        {
                            var bytes = webClient.GetByteArrayAsync(command.FilePath).GetAwaiter().GetResult();
                            file = new MemoryStream(bytes);
                        }
                    }
                    else
                    {
                        file = new FileStream(command.FilePath, FileMode.Open);
                    }
                    var fileContent = new StreamContent(file);
                    string mediaType = "";
                    switch(Path.GetExtension(command.FilePath).ToLower())
                    {
                        case ".pdf":
                            mediaType = "application/pdf";
                            break;
                        case ".png":
                            mediaType = "image/png";
                            break;
                        case ".jpg":
                        case ".jpeg":
                            mediaType = "image/jpeg";
                            break;
                        case ".img":
                            mediaType = "image/img";
                            break;
                        case ".gif":
                            mediaType = "image/gif";
                            break;
                        case ".tiff":
                            mediaType = "image/tiff";
                            break;
                        case ".scv":
                            mediaType = "text/csv";
                            break;
                        case ".css":
                            mediaType = "text/css";
                            break;
                        case ".html":
                            mediaType = "text/html";
                            break;
                        case ".xml":
                            mediaType = "text/xml";
                            break;
                        case ".txt":
                            mediaType = "text/plain";
                            break;
                    }
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
                    formDataContent.Add(fileContent, name: "file", fileName: Path.GetFileName(command.FilePath));
                    content = formDataContent;
                }
                else if (command.Form != null)
                {
                    content = new FormUrlEncodedContent(command.Form.ToList());
                    content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
                }
                string url = command.URL;
                if (command.Parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in command.Parameters)
                    {
                        if (isFirst)
                        {
                            url += "?";
                            isFirst = false;
                        }
                        else
                            url += "&";
                        url += $"{pair.Key}={pair.Value}";
                    }
                }
                if(command.Headers != null)
                {
                    foreach(var key in command.Headers.Keys)
                    {
                        client.DefaultRequestHeaders.Add(key, command.Headers[key]);
                    }
                }
                try
                {
                    using (var response = client.PostAsync(new Uri(url), content))
                    {
                        tsslblResultCode.Text = $"{(int)response.Result.StatusCode}";
                        tsslblResultCode.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.Text = response?.Result.ReasonPhrase;
                        var responseContent = response.Result.Content.ReadAsStringAsync();
                        responseContent.Wait();
                        return responseContent.Result;
                    }
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return null;
            }
        }

        private string Put(Command command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            if (string.IsNullOrEmpty(command.URL))
                throw new ArgumentNullException(nameof(command.URL));
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", rtbToken.Text);
                HttpContent content = null;
                if (!string.IsNullOrEmpty(command.Raw))
                {
                    content = new StringContent(command.Raw);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }
                else if (command.Form != null)
                {
                    content = new FormUrlEncodedContent(command.Form.ToList());
                    content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
                }
                string url = command.URL;
                if (command.Parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in command.Parameters)
                    {
                        if (isFirst)
                        {
                            url += "?";
                            isFirst = false;
                        }
                        else
                            url += "&";
                        url += $"{pair.Key}={pair.Value}";
                    }
                }
                try
                {
                    using (var response = client.PutAsync(new Uri(url), content))
                    {
                        tsslblResultCode.Text = $"{(int)response.Result.StatusCode}";
                        tsslblResultCode.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.Text = response?.Result.ReasonPhrase;
                        var responseContent = response.Result.Content.ReadAsStringAsync();
                        responseContent.Wait();
                        return responseContent.Result;
                    }
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return null;
            }
        }

        private string Post(string url
            , List<KeyValuePair<string, string>> parameters = null
            , IEnumerable<KeyValuePair<string, string>> body = null
            , string bearerToken = null
            , string contentType = "text/plain")
        {
            using (var client = new HttpClient())
            {
                if (!string.IsNullOrEmpty(bearerToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                HttpContent content = null;
                if (body != null)
                {
                    content = new FormUrlEncodedContent(body);
                    content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                }
                if (parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in parameters)
                    {
                        if (isFirst)
                        {
                            url += "?";
                            isFirst = false;
                        }
                        else
                            url += "&";
                        url += $"{pair.Key}={pair.Value}";
                    }
                }
                try
                {
                    using (var response = client.PostAsync(new Uri(url), content))
                    {
                        tsslblResultCode.Text = $"{(int)response.Result.StatusCode}";
                        tsslblResultCode.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.Text = response?.Result.ReasonPhrase;
                        var responseContent = response.Result.Content.ReadAsStringAsync();
                        responseContent.Wait();
                        return responseContent.Result;
                    }
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return null;
            }
        }

        private string Put(string url, IEnumerable<KeyValuePair<string, string>> parameters = null, IEnumerable<KeyValuePair<string, string>> body = null, string textBody = null, string bearerToken = null, string contentType = "text/plain")
        {
            using (var client = new HttpClient())
            {
                if (!string.IsNullOrEmpty(bearerToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                HttpContent content = null;
                if (!string.IsNullOrEmpty(textBody))
                {
                    content = new StringContent(textBody);
                    content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                }
                if (body.Count() > 0)
                {
                    content = new FormUrlEncodedContent(body);
                    content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                }
                if (parameters.Count() > 0)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in parameters)
                    {
                        if (isFirst)
                        {
                            url += "?";
                            isFirst = false;
                        }
                        else
                            url += "&";
                        url += $"{pair.Key}={pair.Value}";
                    }
                }
                try
                {
                    using (var response = client.PutAsync(new Uri(url), content))
                    {
                        tsslblResultCode.Text = $"{(int)response.Result.StatusCode}";
                        tsslblResultCode.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.Text = response?.Result.ReasonPhrase;
                        var responseContent = response.Result.Content.ReadAsStringAsync();
                        responseContent.Wait();
                        return responseContent.Result;
                    }
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return null;
            }
        }

        //private string Patch(string url, IEnumerable<KeyValuePair<string, string>> parameters = null, IEnumerable<KeyValuePair<string, string>> body = null, string textBody = null, string bearerToken = null, string contentType = "text/plain")
        //{
        //    using (var client = new HttpClient())
        //    {
        //        if (!string.IsNullOrEmpty(bearerToken))
        //            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        //        HttpContent content = null;
        //        if (!string.IsNullOrEmpty(textBody))
        //        {
        //            content = new StringContent(textBody);
        //            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        //        }
        //        if (body.Count() > 0)
        //        {
        //            content = new FormUrlEncodedContent(body);
        //            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        //        }
        //        if (parameters.Count() > 0)
        //        {
        //            bool isFirst = true;
        //            foreach (KeyValuePair<string, string> pair in parameters)
        //            {
        //                if (isFirst)
        //                {
        //                    url += "?";
        //                    isFirst = false;
        //                }
        //                else
        //                    url += "&";
        //                url += $"{pair.Key}={pair.Value}";
        //            }
        //        }
        //        try
        //        {
        //            using (var response = client.PatchAsync(url, content))
        //            {
        //                tsslblResultCode.Text = $"{(int)response.Result.StatusCode}";
        //                tsslblResultCode.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
        //                tsslblMessage.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
        //                tsslblMessage.Text = response?.Result.ReasonPhrase;
        //                var responseContent = response.Result.Content.ReadAsStringAsync();
        //                responseContent.Wait();
        //                return responseContent.Result;
        //            }
        //        }
        //        catch (Exception excp)
        //        {
        //            MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //        return null;
        //    }
        //}

        private (string, object) Get(string url, List<KeyValuePair<string, string>> parameters = null, string bearerToken = null)
        {
            using (var client = new HttpClient())
            {
                if (!string.IsNullOrEmpty(bearerToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

                if (parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in parameters)
                    {
                        if (isFirst)
                        {
                            url += "?";
                            isFirst = false;
                        }
                        else
                            url += "&";
                        url += $"{pair.Key}={pair.Value}";
                    }
                }
                try
                {
                    using (var response = client.GetAsync(new Uri(url)))
                    {
                        tsslblResultCode.Text = $"{(int)response.Result.StatusCode}";
                        tsslblResultCode.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.ForeColor = response.Result.IsSuccessStatusCode ? Color.Green : Color.Red;
                        tsslblMessage.Text = response?.Result.ReasonPhrase;
                        string mediaType = response.Result.Content.Headers.ContentType?.MediaType;
                        fileName = response.Result.Content.Headers.ContentDisposition?.FileName.Trim('"');
                        var responseRawContent = response.Result.Content.ReadAsByteArrayAsync();
                        responseRawContent.Wait();
                        rawResponse = responseRawContent.Result;

                        switch (mediaType)
                        {
                            case "text/csv":
                            case "application/json":
                            case "text/xml":
                            case "text/html":
                                var responseTextContent = response.Result.Content.ReadAsStringAsync();
                                responseTextContent.Wait();
                                return (mediaType, responseTextContent.Result);
                            default:
                                var responseContent = response.Result.Content.ReadAsByteArrayAsync();
                                responseContent.Wait();
                                rawResponse = responseContent.Result;
                                return (mediaType, responseContent.Result);
                        }
                    }
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return ("", null);
            }
        }

        private async Task<(bool, object)> GetAsync(string url, List<KeyValuePair<string, string>> parameters = null, string bearerToken = null)
        {
            using (var client = new HttpClient())
            {
                if (!string.IsNullOrEmpty(bearerToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

                if (parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in parameters)
                    {
                        if (isFirst)
                        {
                            url += "?";
                            isFirst = false;
                        }
                        else
                            url += "&";
                        url += $"{pair.Key}={pair.Value}";
                    }
                }
                try
                {
                    DateTime startTime = DateTime.Now;
                    var response = await client.GetAsync(new Uri(url));
                    if (_Durations != null)
                        _Durations.Add(DateTime.Now.Subtract(startTime).TotalMilliseconds);
                    return (response.IsSuccessStatusCode, response);
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return (false, null);
            }
        }

        private void tsbtnAddRequest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(InputDialog.GetText("Please enter the name of the command", "")))
                return;
            if(_commands == null)
                _commands = new List<Command>();
            _commands.Add(_currentCommand);
            RESTCommandEditor.Show(_commands, fileName);
        }
    }
}
