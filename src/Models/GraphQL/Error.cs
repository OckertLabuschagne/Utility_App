using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.GraphQL
{
    public class Error
    {
        public List<Location> Locations { get; set; }
        public string Message { get; set; }
        public List<string> Path { get; set; }
        public dynamic Extensions { get; set; }
    }
}
