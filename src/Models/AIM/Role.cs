using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.AIM
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public bool ExternalAccessAllowed { get; set; }
        public string Name { get; set; }
        public Guid? CustomerId { get; set; }
        public bool IsVisible { get; set; }
        public bool Delete { get; set; }

        public string ToValueString()
        {
            return $"('{Id}', '{Name}', '{Description}', {ExternalAccessAllowed.ToString().ToUpper()}, (now() at time zone 'utc'), (now() at time zone 'utc'))";
        }

        public string ToInsertStatement()
        {
            return $"IF NOT EXISTS(SELECT name FROM iamhub.role WHERE name ilike '{Name}') THEN\nINSERT INTO iamhub.role (id, name, description, external_access_allowed, created_at, modified_at)\nVALUES {ToValueString()};\nEND IF;";
        }

        public string VariableName => $"role_{Name.Replace(", ", "_").Replace('.', '_').Replace(' ', '_').Replace(',', '_')}_id";

        public string ToGetId()
        {
            return $"SELECT id INTO {VariableName} FROM iamhub.role WHERE name ilike '{Name}' and customer_id is null;";
        }

        public object[] Values
        {
            get
            {
                return new object[]{
                    Id,
                    Description,
                    ExternalAccessAllowed,
                    Name,
                    IsVisible,
                    Delete
                };
            }
        }
    }
}
