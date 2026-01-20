using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Amazon.S3;

using Microsoft.Extensions.Logging;
using Utilities.Repositories.Database;
using System.Windows.Forms;

namespace Utilities.Repositories.AWS
{
    public class S3ClientServiceRepository : IS3ClientServiceRepository
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;
        private readonly ITransferUtility _transferUtility;
        private readonly double _timeoutDuration;
        private readonly IFileRepository _fileRepository;
        public S3ClientServiceRepository(IAmazonS3 s3Client
            , IFileRepository fileRepository
            , string bucketName
            , double timeoutDuration
            , ITransferUtility transferUtility)
        {
            _s3Client = s3Client;
            _transferUtility = transferUtility;

            _timeoutDuration = timeoutDuration;
            _fileRepository = fileRepository;
            _bucketName = bucketName;
        }

        public async Task<bool> UploadFile(Stream fileStream, string keyName)
        {
            try
            {
                await _transferUtility.UploadAsync(fileStream, _bucketName, keyName);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing the files: {ex.Message} at : {DateTimeOffset.Now}", "Error", MessageBoxButtons.OK);
                return false;
            }
        }

        public async Task<bool> CopyFile(string oldKeyName, string newKeyName)
        {
            try
            {
                await _s3Client.CopyObjectAsync(_bucketName, oldKeyName, _bucketName, newKeyName);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing the files: {ex.Message} at : {DateTimeOffset.Now}", "Error", MessageBoxButtons.OK);
                return false;
            }
        }

        public async Task<string> GetFileUrl(string objectKey)
        {
            string urlString = "";

            try
            {
                var file = await _fileRepository.GetByPath(objectKey);
                //Add an override to pass the file name to which the download will happen.
                if (file == null)
                {
                    var overrides = new ResponseHeaderOverrides()
                    {
                        ContentDisposition = $"attachment; filename=\"{Uri.EscapeDataString(file.FileName)}\""
                    };
                    GetPreSignedUrlRequest urlRequest = new GetPreSignedUrlRequest
                    {
                        BucketName = _bucketName,
                        Key = objectKey,
                        Expires = DateTime.UtcNow.AddHours(_timeoutDuration),
                        ResponseHeaderOverrides = overrides
                    };

                    urlString = _s3Client.GetPreSignedURL(urlRequest);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing the files: {ex.Message} at : {DateTimeOffset.Now}", "Error", MessageBoxButtons.OK);

            }

            return urlString;
        }

        public async Task<byte[]> GetFile(string keyName)
        {
            MemoryStream ms = null;
            try
            {
                var file = await _fileRepository.GetByPath(keyName);
                var overrides = new ResponseHeaderOverrides()
                {
                    ContentDisposition = $"attachment; filename=\"{Uri.EscapeDataString(file.FileName)}\""
                };
                GetObjectRequest getObjectRequest = new GetObjectRequest
                {
                    BucketName = _bucketName,
                    Key = keyName,
                    ResponseHeaderOverrides = overrides
                };

                using (var response = await _s3Client.GetObjectAsync(getObjectRequest))
                {
                    if (response.HttpStatusCode == HttpStatusCode.OK && response.ResponseStream != null)
                    {
                        using (ms = new MemoryStream())
                        {
                            await response.ResponseStream.CopyToAsync(ms);
                        }
                        return ms.ToArray();
                    }
                    else
                    {
                        MessageBox.Show($"Failed to retrieve file {keyName}, {response.HttpStatusCode}", "Warning", MessageBoxButtons.OK);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing the files: {ex.Message} at : {DateTimeOffset.Now}", "Error", MessageBoxButtons.OK);
                return null;
            }
        }

        public async Task<bool> DeleteObject(string objectKey)
        {
            try
            {
                var repsonse = await _s3Client.DeleteObjectAsync(_bucketName, objectKey);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing the files: {ex.Message} at : {DateTimeOffset.Now}", "Error", MessageBoxButtons.OK);
                return false;

            }
        }
    }
}
