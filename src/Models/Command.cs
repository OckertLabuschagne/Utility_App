using Utilities.Enums;

namespace Utilities.Models
{
    public class Command
    {
        public string Name { get; set; }    
        public string Description { get; set; }
        public string URL { get; set; }
        public string CommandText { get;set; }
        public string Variables { get; set; }
        public string OperationName { get; set; }
    }
}
