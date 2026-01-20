using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.AIM
{
    public class RolePolicyMap
    {
        public Guid Id { get; set; }
        public Guid? PolicyId { get; set; }
        public Guid? RoleId { get; set; }
        public string RoleIdVariable { get; set; }
        public string PolicyIdVariable { get; set; }
        public bool Delete { get; set; }

        public string ToValueString()
        {
            return $"('{Id}', (now() at time zone 'utc'), (now() at time zone 'utc'), {PolicyIdVariable}, {RoleIdVariable})";
        }

        public string ToInsertStatement()
        {
            return $"IF NOT EXISTS(SELECT 1 FROM iamhub.role_policy_map WHERE policy_id = {PolicyIdVariable} AND role_id = {RoleIdVariable}) THEN\nINSERT INTO iamhub.role_policy_map (id, created_at, modified_at, policy_id, role_id)\nVALUES {ToValueString()};\nEND IF;";
        }

        public object[] Values
        {
            get
            {
                return new object[]{
                    Id,
                    PolicyId,
                    RoleId,
                    Delete
                };
            }
        }
    }
}
