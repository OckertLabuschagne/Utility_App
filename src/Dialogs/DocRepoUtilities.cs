using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

using Amazon.S3;
using Amazon;

using CsvHelper;

using Utilities.Extensions;
using Utilities.Repositories.AWS;
using Utilities.Repositories.Database;
using Utilities.Services;

using Command = Utilities.Models.HTTP.Command;
using System.Drawing;
using File = Utilities.Repositories.Database.Models.File;
using NPOI.SS.Formula.Functions;

namespace Utilities.Dialogs
{
    public partial class DocRepoUtilities : Form
    {
        string _jwt = null;
        IFileRepository _fileRepository = null;
        IS3ClientServiceRepository _S3ClientServiceRepository = null;
        public DocRepoUtilities()
        {
            InitializeComponent();
            cAccelerate.UserName = Properties.Settings.Default.SystemUserName;
            cAccelerate.Password = Properties.Settings.Default.SystemUserPassword;
            uicAWSId.Value = Properties.Settings.Default.AWSId;
            uicRegion.Value = Properties.Settings.Default.AWSRegion;
            uicAWSSecret.Value = Properties.Settings.Default.AWSSecret;
            uicDocRepoServer.Value = Properties.Settings.Default.DocRepoDbServer;
            uicDocRepoDatabase.Value = Properties.Settings.Default.DocRepoDatabase;
            cbxUseWindowsSecurity.Checked = Properties.Settings.Default.DocRepoUseWindowsCredentials;
            cDatabase.UserName = Properties.Settings.Default.DocRepoDbUserName;
            cDatabase.Password = Properties.Settings.Default.DocRepoDbPassword;
            uicAWSBucket.Value = Properties.Settings.Default.AWSBucket;
            CreateFileRepository();
        }

        private void cbxUseWindowsSecurity_CheckedChanged(object sender, EventArgs e)
        {
            cDatabase.Visible = !cbxUseWindowsSecurity.Checked;
            Properties.Settings.Default.DocRepoUseWindowsCredentials = cbxUseWindowsSecurity.Checked;
            Properties.Settings.Default.Save();
        }

        private void uicRegion_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AWSRegion = uicRegion.Value;
            Properties.Settings.Default.Save();
        }

        private void uicAWSId_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AWSId = uicAWSId.Value;
            Properties.Settings.Default.Save();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            CreateFileRepository();
        }

        private void cAccelerate_PasswordChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SystemUserPassword = cAccelerate.Password;
            Properties.Settings.Default.Save();
        }

        private void cAccelerate_UserNameChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.SystemUserName = cAccelerate.Password;
            Properties.Settings.Default.Save();
        }

        private void uicServer_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DocRepoDbServer = uicDocRepoServer.Value;
            Properties.Settings.Default.Save();
        }

        private void uicDocRepoDatabase_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DocRepoDatabase = uicDocRepoDatabase.Value;
            Properties.Settings.Default.Save();
        }

        private void cDatabase_PasswordChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DocRepoDbPassword = cDatabase.Password;
            Properties.Settings.Default.Save();
        }

        private void cDatabase_UserNameChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DocRepoDbUserName = cDatabase.UserName;
            Properties.Settings.Default.Save();
        }

        private void uicFile_ButtonClicked(object sender, EventArgs e)
        {
            //Open the open file dialog
            //based on the extension determine the file type.
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            //Ensure a valid token
            EnsureToken();
            //Compile command
            var command = new Command()
            {

            };
            //Make the REST POST call.
            command.Post(_jwt);
        }

        private async void btnGetUrls_Click(object sender, EventArgs e)
        {
            //Ensure a valid token
            EnsureToken();
            //Compile command
            var command = new Command()
            {
                URL = Properties.Settings.Default.DocRepoURL,
            };
            command.Parameters.Add("customerId", uicGetCustomerId.Value);
            command.Parameters.Add("keys", GetDocumentIds());
            //Make the REST GET call
            var response = await command.GetAsync(_jwt);
            if (response.Item1)
            {
                var httpResponse = response.Item2 as HttpResponseMessage;
                var responseTextContent = httpResponse.Content.ReadAsStringAsync();
                responseTextContent.Wait();
                fctxtbGetResponse.Text = responseTextContent.Result.ToFormattedJson();
            }
        }


        public string GetDocumentIds()
        {
            var ids = new StringBuilder();

            bool isFirst = false;

            foreach(DataGridViewRow row in dgvDocIds.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    if (isFirst)
                    {
                        isFirst = false;
                    }
                    else
                    {
                        ids.Append(",");
                    }
                    ids.Append(row.Cells[0].Value);
                }
            }
            return ids.ToString();
        }

        private void EnsureToken()
        {
            if (!JWTService.IsValid(_jwt))
            {
                _jwt = JWTService.GetToken(Properties.Settings.Default.AccelerateAuthPath
                    , Properties.Settings.Default.Domain
                    , Properties.Settings.Default.SystemUserName
                    , Properties.Settings.Default.SystemUserPassword
                    , Properties.Settings.Default.UserAgent
                    , Properties.Settings.Default.RedirectURL
                    , Properties.Settings.Default.ClientId
                    , Properties.Settings.Default.ClientSecret);
            }
        }

        private void tsbtnCheckAll_Click(object sender, EventArgs e)
        {
            if (tsbtnCheckAll.Checked)
            {
                tsbtnCheckAll.Image = global::Utilities.Properties.Resources.Checkbox_Checked;
                foreach(DataGridViewRow row in dgvIds.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        row.Cells[0].Value = true;
                    }
                }
            }
            else
            {
                tsbtnCheckAll.Image = global::Utilities.Properties.Resources.Checkbox_Unchecked;
                foreach (DataGridViewRow row in dgvIds.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        row.Cells[0].Value = false;
                    }
                }
            }
        }

        private async void tsbtnLoadFile_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvIds.CurrentRow;
            if (!row.IsNewRow)
            {
                if (_S3ClientServiceRepository == null)
                {
                    CreateS3Repository();
                }
                if (_S3ClientServiceRepository != null)
                {
                    var file = await _S3ClientServiceRepository.GetFile(row.Cells[2].Value as string);
                    if (file != null)
                    {
                        MemoryStream stream = new MemoryStream(file);
                        switch (Path.GetExtension(row.Cells[2].Value as string).ToUpper())
                        {
                            case ".JPG":
                            case ".PNG":
                            case ".TIFF":
                            case ".IMG":
                                pnlFileView.BackgroundImage = Image.FromStream(stream);
                                break;
                        }
                    }
                }
            }
        }

        private async void tsbtnLoadPaths_Click(object sender, EventArgs e)
        {
            tslblProgress.Visible = true;
            tspb.Visible = true;
            tslblProgress.Text = $"Paths loaded: {tspb.Value} out of {dgvIds.RowCount - 1}:";
            tspb.Maximum = dgvIds.RowCount - 1;
            tspb.Value = 0;
            Cursor = Cursors.WaitCursor;
            foreach (DataGridViewRow row in dgvIds.Rows)
            {
                if (!row.IsNewRow)
                {
                    if(_fileRepository != null)
                    {
                        var file = await _fileRepository.GetById(Guid.Parse(row.Cells[1].Value as string));
                        if (file != null)
                        {
                            row.Tag = file;
                            row.Cells[2].Value = file.Path;
                        }
                    }
                }
                tspb.Value++;
                tslblProgress.Text = $"Paths loaded: {tspb.Value} out of {dgvIds.RowCount - 1}:";
                toolStrip2.Refresh();
            }
            tslblProgress.Visible = true;
            tspb.Visible = true;
            Cursor = Cursors.Default;
        }

        private void tsbtnOpenFile_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Title = "Open CSV File",
                Filter = "(*.CSV)|*.csv"
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                dgvIds.Rows.Clear();
                using (var sr = new StreamReader(dialog.FileName))
                {
                    using (var csvReader = new CsvDataReader(new CsvReader(sr, CultureInfo.InvariantCulture)))
                    {
                        while (csvReader.Read())
                        {
                            var data = new List<object>();
                            data.Add(false);
                            for (var i = 0; i < csvReader.FieldCount; i++)
                            {
                                data.Add($"{csvReader.GetValue(i)}");
                            }
                            dgvIds.Rows.Add(data.ToArray());
                        }
                    }
                }

            }
        }

        private void CreateS3Repository()
        {
            RegionEndpoint region = RegionEndpoint.GetBySystemName(Properties.Settings.Default.AWSRegion);
            IAmazonS3 s3Client = new AmazonS3Client(Properties.Settings.Default.AWSId, Properties.Settings.Default.AWSSecret, region);
            _S3ClientServiceRepository = new S3ClientServiceRepository(s3Client
                , _fileRepository
                , Properties.Settings.Default.AWSBucket
                , 30
                , null);
        }

        private void CreateFileRepository()
        {
            if (!string.IsNullOrWhiteSpace(Properties.Settings.Default.DocRepoDbServer)
                && !string.IsNullOrWhiteSpace(Properties.Settings.Default.DocRepoDbServer))
            {
                _fileRepository = new FileRepository(new Npgsql.NpgsqlConnection($"Host={Properties.Settings.Default.DocRepoDbServer};Username={Properties.Settings.Default.DocRepoDbUserName};Password={Properties.Settings.Default.DocRepoDbPassword};Database={Properties.Settings.Default.DocRepoDatabase};Persist Security Info=true;"));
            }
        }

        private void uicAWSBucket_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AWSBucket = uicAWSBucket.Value;
            Properties.Settings.Default.Save();
        }

        private void uicAWSSecret_ValueChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AWSSecret = uicAWSSecret.Value;
            Properties.Settings.Default.Save();
        }

        private async void tsbtnDelete_Click(object sender, EventArgs e)
        {
            int count = 0;
            if (_S3ClientServiceRepository == null)
            {
                CreateS3Repository();
            }

            foreach (DataGridViewRow row in dgvIds.Rows)
            {
                if ((bool)(row.Cells[0].Value?? false))
                {
                    count++;
                }
            }
            if (MessageBox.Show($"You are about to delete {count} file from tha Document repository. Are you sure you want to continue?", "Data Loss Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                tslblProgress.Visible = true;
                tspb.Visible = true;
                tslblProgress.Text = $"Files Deleted: {tspb.Value} out of {count}:";
                tspb.Maximum = count;
                tspb.Value = 0;
                foreach (DataGridViewRow row in dgvIds.Rows)
                {
                    if ((bool)(row.Cells[0].Value ?? false))
                    {
                        File file = row.Tag as File;
                        if (await _S3ClientServiceRepository.DeleteObject(file.Path))
                        {
                            await _fileRepository.DeleteFiles(file);
                            row.Cells[0].Value = false;
                        }
                    }
                    tspb.Value++;
                    tslblProgress.Text = $"Files Deleted: {tspb.Value} out of {count}:";
                    toolStrip2.Refresh();
                }
                tslblProgress.Visible = false;
                tspb.Visible = false;
            }
        }

        private async void tsbtnValidate_Click(object sender, EventArgs e)
        {
            if (_S3ClientServiceRepository == null)
            {
                CreateS3Repository();
            }
            if (dgvIds.CurrentRow != null && dgvIds.CurrentRow.Tag != null)
            {
                File file = dgvIds.CurrentRow.Tag as File;
                var url = await _S3ClientServiceRepository.GetFileUrl(file.Path);
                if (!string.IsNullOrWhiteSpace(url))
                {
                    MessageBox.Show(url, "File URL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
