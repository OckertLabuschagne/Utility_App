using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Utilities.Enums;
namespace Utilities.Models
{
    public class Query
    {
        public string Name { get; set; }
        public string CommandText { get; set; }
        public QueryType QueryType { get; set; } = QueryType.Query;
    }
}
