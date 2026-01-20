using GraphQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NPOI.SS.UserModel.MissingCellPolicy;

namespace Utilities.Models.AIM
{
    public class Policy
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool ExternalAccessAllowed { get; set; }
        public bool Delete { get; set; }

        public string ToValueString()
        {
            return $"('{Id}', '{Name}', {ExternalAccessAllowed.ToString().ToUpper()}, (now() at time zone 'utc'), (now() at time zone 'utc'))";
        }

        public string VariableName
        {
            get
            {
                var name = Name.Replace(", ", "_").Replace('.', '_').Replace(' ', '_').Replace(',', '_');
                name = name.Length > 56 ? name.Substring(0, 56) : name;
                return $"pol_{name}_id";
            }
        }

        public string ToGetId()
        {
            return $"SELECT id INTO {VariableName} FROM iamhub.policy WHERE name ilike '{Name}' and customer_id is null;";
        }

        public string ToInsertStatement()
        {
            return $"IF NOT EXISTS(SELECT name FROM iamhub.policy WHERE name ilike '{Name}') THEN\nINSERT INTO iamhub.policy (id, name, external_access_allowed, created_at, modified_at)\nVALUES {ToValueString()};\nEND IF;";
        }

        public object[] Values
        {
            get
            {
                return new object[]{
                    Id,
                    Name,
                    ExternalAccessAllowed,
                    Delete,
                };
            }
        }
    }
}
