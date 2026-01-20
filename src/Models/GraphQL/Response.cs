using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.GraphQL
{
    public class Response
    {
         public dynamic Data { get; set; }

        public dynamic Errors { get; set; }
    }
}
