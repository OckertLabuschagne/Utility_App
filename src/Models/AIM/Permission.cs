using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NPOI.SS.Formula.Functions.LinearRegressionFunction;

namespace Utilities.Models.AIM
{
    public class Permission
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public bool ExternalAccessAllowed { get; set; }
        public string LineOfBusiness { get; set; }
        public string Feature { get; set; }
        public string Function { get; set; }
        public string Name { get; set; }
        public bool Delete { get; set; }

        public string ToValueString()
        {
            return $"('{Id}', '{DisplayName}', '{Description}',{ExternalAccessAllowed.ToString().ToUpper()}, '{LineOfBusiness}', '{Feature}', '{Function}', '{Name}', (now() at time zone 'utc'), (now() at time zone 'utc'))";
        }

        public string VariableName => $"per_{Name.Replace('.', '_')}_id";

        public string ToGetId()
        {
            return $"SELECT id INTO {VariableName} FROM iamhub.permission WHERE name ilike '{Name}';";
        }

        public string ToInsertStatement()
        {
            if (Delete)
                return $"IF EXISTS(SELECT name FROM iamhub.permission WHERE name ilike '{Name}') THEN" + 
                    $"\nDELETE FROM iamhub.policy_detail pd \nWHERE pd.id IN (\nSELECT ipd.id \nFROM iamhub.policy_detail ipd\nJOIN iamhub.permission p ON p.id = ipd.permission_id\nWHERE p.name = '{Name}';\n" +
                    $"\nDELETE FROM iamhub.user_effective_permission uep\n;WHERE uep.permission_id IN (\nSELECT p.id \nFROM iamhub.permission p\nWHERE p.name = '{Name}';\n" +
                    $"\nDELETE FROM iamhub.permission where iamhub.permission.name = '{Name}'" +
                    "\nEND IF;";
            else
                return $"IF NOT EXISTS(SELECT name FROM iamhub.permission WHERE name ilike '{Name}') THEN\nINSERT INTO iamhub.permission(id, display_name, description, external_access_allowed, line_of_business, feature, function, name, created_at, modified_at)\nVALUES {ToValueString()};\nEND IF;";
        }

        public object[] Values
        {
            get
            { 
                return new object[]{
                    Id, 
                    DisplayName,
                    Description,
                    ExternalAccessAllowed,
                    LineOfBusiness,
                    Feature,
                    Function,
                    Name,
                    Delete
                }; 
            }
        }
    }
}
