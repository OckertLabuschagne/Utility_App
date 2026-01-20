using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Repositories.AWS
{
    public interface IS3ClientServiceRepository
    {
        Task<bool> UploadFile(Stream fileStream, string keyName);
        Task<bool> CopyFile(string oldKeyName, string newKeyName);
        Task<string> GetFileUrl(string keyName);
        Task<byte[]> GetFile(string keyName);
        Task<bool> DeleteObject(string objectKey);
    }
}
