using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using GraphQLParser.AST;

using Utilities.Repositories.Database.Models;

namespace Utilities.Repositories.Database
{
    public interface IFileRepository
    {
        IQueryable<File> GetAll();
        Task<IEnumerable<File>> GetFiles(params Guid[] ids);
        Task<File> GetById(Guid id);
        Task<File> GetByPath(string path);
        Task<File> AddFile(File file);
        Task<File> UpdateFile(File file);
        Task<FileAccessHistory> AddFileAccessHistory(FileAccessHistory downloadHistory);
        Task<List<FileAccessHistory>> AddFileAccessHistory(List<FileAccessHistory> downloadHistory);
        Task<List<FileAccessHistory>> GetFileAccessHistory(DateTime fromDate);
        Task DeleteFiles(params FileAccessHistory[] files);
        Task DeleteFiles(params File[] files);
        Task<List<File>> GetNotAccessed(DateTime lifeStart);
    }
}
