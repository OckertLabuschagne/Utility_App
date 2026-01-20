using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.AIM
{
    public class PolicyDetail
    {
        public Guid Id { get; set; }
        public Guid? PermissionId { get; set; }
        public Guid? PolicyId { get; set; }
        public string PermissionIdVariable { get; set; }
        public string PolicyIdVariable { get; set; }
        public bool Delete { get; set; }

        public string ToValueString()
        {
            return $"('{Id}', (now() at time zone 'utc'), (now() at time zone 'utc'), {PermissionIdVariable}, {PolicyIdVariable})";
        }

        public string ToInsertStatement()
        {
            return $"IF NOT EXISTS(SELECT 1 FROM iamhub.policy_detail WHERE permission_id = {PermissionIdVariable} AND policy_id = {PolicyIdVariable})  THEN\nINSERT INTO iamhub.policy_detail (id, created_at, modified_at, permission_id, policy_id)\nVALUES {ToValueString()};\nEND IF;";
        }

        public object[] Values
        {
            get
            {
                return new object[]{
                    Id,
                    PermissionId,
                    PolicyId,
                    Delete
                };
            }
        }
    }
}
