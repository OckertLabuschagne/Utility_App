using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models
{
    public class DataGeneratorSpecification
    {
        public string FieldName { get; set; }
        public string Method { get; set; }
        public string GuidSeed { get; set; }
        public string Dataset { get; set; }
        public string Field { get; set; }
        public int SequenceBase { get; set; } = 1;
        public int SequenceIncrement { get; set; } = 1;
        public string GetGuidString(int counter)
        {
            string[] parts = GuidSeed.Split('-');
            long part0 = long.Parse(parts[0], System.Globalization.NumberStyles.HexNumber);
            long part1 = long.Parse(parts[1], System.Globalization.NumberStyles.HexNumber);
            long part2 = long.Parse(parts[2], System.Globalization.NumberStyles.HexNumber);
            long part3 = long.Parse(parts[3], System.Globalization.NumberStyles.HexNumber);
            long part4 = long.Parse(parts[4], System.Globalization.NumberStyles.HexNumber);
            var guidString = ($"{part0.ToString("X8")}-{part1.ToString("X4")}-{part2.ToString("X4")}-{part3.ToString("X4")}-{(part4 + counter).ToString("X12")}");
            var guid = new Guid(guidString);
            return guid.ToString();
        }
        public string GetSequence(int counter)
        {
            return ($"{SequenceBase + (SequenceIncrement * counter)}");
        }
    }
}
