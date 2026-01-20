using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.AIM
{
    public class PolicyDeatilComparer : IComparer<PolicyDetail>
    {
        public int Compare(PolicyDetail x, PolicyDetail y)
        {
            return x.Id.CompareTo(y.Id);
        }
    }
}
