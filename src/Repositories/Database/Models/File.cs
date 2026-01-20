using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using MassTransit;
using Utilities.Extensions;
namespace Utilities.Repositories.Database.Models
{
    public class File 
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string ClientKey { get; set; }
        public string Path { get; set; }
        public DateTime UploadedDate { get; set; }
        public Guid UploadedByUserXID { get; set; }
        public string Status { get; set; }
        public long SizeInBytes { get; set; }
        public List<AllowedUsers> AllowedUsers { get; set; }
        public List<AllowedCustomers> AllowedCustomers { get; set; }
        public bool ThreatDetectionOnly { get; set; }
        public string ContentType { get; set; }
        public string SourceSystem { get; set; }
        public string ProcessorId { get; set; }
        public DateTime ProcessingDate { get; set; }
        public int NumRetries { get; set; }
        public bool CanRetry { get; set; }

        public File() { }
        public File(DbDataReader dataReader)
        {
            Id = dataReader.GetValue<Guid>("Id");
            FileName = dataReader.GetValue<string>("FileName");
            ClientKey = dataReader.GetValue<string>("ClientKey");
            Path = dataReader.GetValue<string>("Path");
            Status = dataReader.GetValue<string>("Status");
            ContentType = dataReader.GetValue<string>("ContentType");
            SourceSystem = dataReader.GetValue<string>("SourceSystem");
            ProcessorId = dataReader.GetValue<string>("ProcessorId");
            UploadedByUserXID = dataReader.GetValue<Guid>("UploadedByUserXID");
            UploadedDate = dataReader.GetValue<DateTime>("UploadedDate");
            ProcessingDate = dataReader.GetValue<DateTime>("ProcessingDate");
            CanRetry = dataReader.GetValue<bool>("CanRetry");
            ThreatDetectionOnly = dataReader.GetValue<bool>("ThreatDetectionOnly");
            NumRetries = dataReader.GetValue<int>("NumRetries");
            SizeInBytes = dataReader.GetValue<long>("SizeInBytes");
        }
    }
}
