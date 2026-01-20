using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Enums;

namespace Utilities.Models.GraphQL
{
    public class QueryTree
    {
        public QueryType GraphQLType { get; set; }
        public SchemaField Field { get; set; }
        public string Alias { get; set; }

    }
}
