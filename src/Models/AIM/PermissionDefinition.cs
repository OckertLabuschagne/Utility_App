using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.AIM
{
    public class PermissionDefinition
    {
        public PermissionDefinition()
        {
            Permissions = new List<Permission>();
            Policies = new List<Policy>();
            PoliciesUsed = new List<Policy>();
            PolicyDetails = new List<PolicyDetail>();
            RolePolicyMaps = new List<RolePolicyMap>();
            Roles = new List<Role>();
            RolesUsed = new List<Role>();
        }

        public List<Permission> Permissions { get; set; }   
        public List<Policy> Policies { get; set; }
        public List<Policy> PoliciesUsed { get; set; }
        public List<PolicyDetail> PolicyDetails { get; set; }
        public List<RolePolicyMap> RolePolicyMaps { get; set; }
        public List<Role> Roles { get; set; }
        public List<Role> RolesUsed { get; set; }
        public string TicketNumber { get; set; }
    }
}
