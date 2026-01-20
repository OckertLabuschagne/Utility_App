using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.GraphQL
{
    public class SchemaType
    {
        public string Kind { get; set; }
        public string Name { get; set; }
        public List<SchemaField> Fields { get; set; }
        public SchemaType OfType { get; set; }
        public List<EnumValue> EnumValues { get; set; }
        public List<SchemaField> InputFields { get; set; }
    }
}
