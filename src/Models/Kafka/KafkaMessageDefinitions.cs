using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models.Kafka
{
    public class KafkaMessageDefinitions
    {
        public KafkaMessageDefinitions()
        {
            Topics = new List<string>();
            Schemas = new Dictionary<string, string>();
            Messages = new List<KafkaMessage>();
        }
        public List<string> Topics { get; set; }
        public Dictionary<string, string> Schemas { get; set; }
        public List<KafkaMessage> Messages { get; set; }
    }
}
