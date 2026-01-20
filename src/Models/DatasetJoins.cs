using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models
{
    public class DatasetJoins
    {
        public string PrimaryDataset { get; set; }
        public string PrimaryColumn { get; set; }
        public string ForeignDataset { get; set; }
        public string ForeignColumn { get; set; }
    }
}
