using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Http;
using IdentityModel.Client;
using System.Security.Policy;

namespace Utilities.Models.HTTP
{
    public class Command
    {
        public Command()
        {
            Parameters = new Dictionary<string, string>();
            Form = new Dictionary<string, string>();
            Headers = new Dictionary<string, string>();
        }
        public string Name { get; set; }
        public string URL { get; set; }
        public Dictionary<string, string> Parameters { get; }
        public Dictionary<string, string> Form { get; }
        public Dictionary<string, string> Headers { get; }
        public string Raw { get; set; }
        public Verb Action { get; set; }
        public string FilePath { get; set; }
        public string UserId { get; set; }
        public string Note { get; set; }
        public string Authentication { get; set; }
        public JsonPayload JsonPayload { get; set; }

        public Command Clone()
        {
            Command retval = new Command
            {
                Name = $"{Name} (clone)",
                URL = URL,
                Raw = Raw,
                Action = Action,
                FilePath = FilePath,
                UserId = UserId,
                Note = Note
            };
            foreach (string key in Parameters.Keys)
                retval.Parameters.Add(key, Parameters[key]);
            foreach (string key in Form.Keys)
                retval.Form.Add(key, Form[key]);
            return retval;
        }

        public int PayloadSize
        {
            get
            {
                int size = 0;
                if (Parameters != null)
                {
                    foreach (string key in Parameters.Keys)
                    {
                        size += key.Length;
                        size++;
                        size += Parameters[key].Length;
                    }
                }
                if (Form != null)
                {
                    foreach (string key in Form.Keys)
                    {
                        size += key.Length;
                        size++;
                        size += Form[key].Length;
                    }
                }
                if (Raw != null)
                    size += Raw.Length;
                return size;
            }
        }

        public string Post(string token = null)
        {
            if (string.IsNullOrEmpty(URL))
                throw new ArgumentNullException(nameof(URL));
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                HttpContent content = null;
                if (JsonPayload != null)
                {
                    JsonPayload.NextValue();
                    content = new StringContent(JsonPayload.ToString());
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }
                else if (!string.IsNullOrEmpty(Raw))
                {
                    content = new StringContent(Raw);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }
                else if (!string.IsNullOrEmpty(FilePath))
                {
                    var formDataContent = new MultipartFormDataContent();
                    Stream file;
                    if (FilePath.Contains("http"))
                    {
                        HttpClientHandler httpClientHandler = new HttpClientHandler();
                        httpClientHandler.UseCookies = true;
                        using (HttpClient webClient = new HttpClient(httpClientHandler))
                        {
                            var bytes = webClient.GetByteArrayAsync(FilePath).GetAwaiter().GetResult();
                            file = new MemoryStream(bytes);
                        }
                    }
                    else
                    {
                        file = new FileStream(FilePath, FileMode.Open);
                    }
                    var fileContent = new StreamContent(file);
                    string mediaType = "";
                    switch (Path.GetExtension(FilePath).ToLower())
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
                    formDataContent.Add(fileContent, name: "file", fileName: Path.GetFileName(FilePath));
                    content = formDataContent;
                }
                else if (Form != null)
                {
                    content = new FormUrlEncodedContent(Form.ToList());
                    content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
                }
                string url = URL;
                if (Parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in Parameters)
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
                if (Headers != null)
                {
                    foreach (var key in Headers.Keys)
                    {
                        client.DefaultRequestHeaders.Add(key, Headers[key]);
                    }
                }
                try
                {
                    using (var response = client.PostAsync(new Uri(url), content))
                    {
                        StatusCodes = $"{(int)response.Result.StatusCode}";
                        ErrorMessage = response?.Result.ReasonPhrase;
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

        public async Task<(bool, object)> GetAsync(string token = null)
        {
            string url = URL;
            using (var client = new HttpClient())
            {
                if (!string.IsNullOrEmpty(token))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                if (Parameters != null)
                {
                    bool isFirst = true;
                    foreach (KeyValuePair<string, string> pair in Parameters)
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
                    return (response.IsSuccessStatusCode, response);
                }
                catch (Exception excp)
                {
                    MessageBox.Show($"{excp}", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return (false, null);
            }
        }

        public string StatusCodes { get; protected set; }
        public string ErrorMessage { get; protected set; }
    }
}
