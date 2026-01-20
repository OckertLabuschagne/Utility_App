using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Repositories.Database.Models
{
    public class AllowedCustomers
    {
        public Guid Id { get; set; }
        public Guid CustomerXID { get; set; }
    }
}
