using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Npgsql;
using Utilities.Repositories.Database.Models;

namespace Utilities.Repositories.Database
{
    public class FileRepository : IFileRepository
    {
        private readonly NpgsqlConnection _connection;

        public FileRepository() { }

        public FileRepository(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        public Task<File> AddFile(File file)
        {
            throw new NotImplementedException();
        }

        public Task<FileAccessHistory> AddFileAccessHistory(FileAccessHistory downloadHistory)
        {
            throw new NotImplementedException();
        }

        public Task<List<FileAccessHistory>> AddFileAccessHistory(List<FileAccessHistory> downloadHistory)
        {
            throw new NotImplementedException();
        }

        public Task DeleteFiles(params FileAccessHistory[] files)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteFiles(params File[] files)
        {
            foreach (var file in files)
            {
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    _connection.Open();
                }
                //Delete file access history
                using (NpgsqlCommand cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = $"DELETE FROM public.\"FileAccessHistory\" WHERE \"FileId\" = '{file.Id}'";
                    await cmd.ExecuteNonQueryAsync();
                }
                //Delete customers
                using (NpgsqlCommand cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = $"DELETE FROM public.\"AllowedCustomer\" WHERE \"FileId\" = '{file.Id}'";
                    await cmd.ExecuteNonQueryAsync();
                }
                //delete users
                using (NpgsqlCommand cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = $"DELETE FROM public.\"AllowedUser\" WHERE \"FileId\" = '{file.Id}'";
                    await cmd.ExecuteNonQueryAsync();
                }
                //Delete file
                using (NpgsqlCommand cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = $"DELETE FROM public.\"File\" WHERE \"Id\" = '{file.Id}'";
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public IQueryable<File> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<File> GetById(Guid id)
        {
            File file = null;
            using (NpgsqlCommand cmd = _connection.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM public.\"File\" WHERE \"Id\" = '{id}'";
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    _connection.Open();
                }
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if(reader.Read())
                        file = new File(reader);
                }
            }
            return file;
        }

        public async Task<File> GetByPath(string path)
        {
            File file = null;
            using (NpgsqlCommand cmd = _connection.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM public.\"File\" WHERE \"Path\" = '{path}'";
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    _connection.Open();
                }
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (reader.Read())
                        file = new File(reader);
                }
            }
            return file;
        }

        public Task<List<FileAccessHistory>> GetFileAccessHistory(DateTime fromDate)
        {
            throw new NotImplementedException();
        }

        public Task<List<File>> GetNotAccessed(DateTime lifeStart)
        {
            throw new NotImplementedException();
        }

        public Task<File> UpdateFile(File file)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<File>> GetFiles(params Guid[] ids)
        {
           var idsString = string.Join("','", ids);
            List<File> files = new List<File>();
            using (NpgsqlCommand cmd = _connection.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM public.\"File\" WHERE \"Id\" IN('{idsString}'";
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    _connection.Open();
                }
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        files.Add(new File(reader));
                    }
                }
            }
            return files;
        }
    }
}
