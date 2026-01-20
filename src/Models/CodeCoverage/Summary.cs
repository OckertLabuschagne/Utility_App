using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Utilities.Models.CodeCoverage
{
    //  <Summary numSequencePoints="4509"
    //  visitedSequencePoints="1203"
    //  numBranchPoints="532"
    //  visitedBranchPoints="286"
    //  sequenceCoverage="26.67"
    //  branchCoverage="53.75"
    //  maxCyclomaticComplexity="953"
    //  minCyclomaticComplexity="953"
    //  visitedClasses="95"
    //  numClasses="235"
    //  visitedMethods="254"
    //  numMethods="514" />

    public class Summary
    {
        public int NumSequencePoints { get; set; }
        public int VisitedSequencePoints { get; set; }
        public int NumBranchPoints { get; set; }
        public int VisitedBranchPoints { get; set; }
        public decimal SequenceCoverage { get; set; }
        public decimal BranchCoverage { get; set; }
        public int MaxCyclomaticComplexity { get; set; }
        public int MinCyclomaticComplexity { get; set; }
        public int VisitedClasses { get; set; }
        public int NumClasses { get; set; }
        public int VisitedMethods { get; set; }
        public int NumMethods { get; set; }

        public static Summary Parse(XElement xml)
        {
            Summary summary = new Summary();
            summary.NumSequencePoints = int.Parse(xml.Attribute("numSequencePoints").Value);
            summary.VisitedSequencePoints = int.Parse(xml.Attribute("visitedSequencePoints").Value);
            summary.NumBranchPoints = int.Parse(xml.Attribute("numBranchPoints").Value);
            summary.VisitedBranchPoints = int.Parse(xml.Attribute("visitedBranchPoints").Value);
            summary.SequenceCoverage = decimal.Parse(xml.Attribute("sequenceCoverage").Value);
            summary.BranchCoverage = decimal.Parse(xml.Attribute("branchCoverage").Value);
            summary.MaxCyclomaticComplexity = int.Parse(xml.Attribute("maxCyclomaticComplexity").Value);
            summary.MinCyclomaticComplexity = int.Parse(xml.Attribute("minCyclomaticComplexity").Value);
            summary.VisitedClasses = int.Parse(xml.Attribute("visitedClasses").Value);
            summary.NumClasses = int.Parse(xml.Attribute("numClasses").Value);
            summary.VisitedMethods = int.Parse(xml.Attribute("visitedMethods").Value);
            summary.NumMethods = int.Parse(xml.Attribute("numMethods").Value);

            return summary;
        }
    }
}
