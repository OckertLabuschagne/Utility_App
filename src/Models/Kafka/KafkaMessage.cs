using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.Kafka
{
    public class KafkaMessage
    {
        public string Name { get; set; }
        public string Topic { get; set; }
        public string Message { get; set; }
    }
}
