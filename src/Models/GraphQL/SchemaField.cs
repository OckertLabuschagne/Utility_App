using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.GraphQL
{
    public class SchemaField
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Argument> Args { get; set; }
        public SchemaType Type { get; set; }
        public bool IsDepreciated { get; set; }
        public string DeprecationReason { get; set; }
    }
}
