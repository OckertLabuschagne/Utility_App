using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace Utilities.Extensions
{
    public static class StringExtensions
    {
        public static string ToFormattedJson(this string json)
        {
            if (json == null)
                return null;
            dynamic parsedJson = JsonConvert.DeserializeObject(json);
            return JsonConvert.SerializeObject(parsedJson, Formatting.Indented);
        }

        //public static string ToCamelCase( this string input)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    bool caseFlag = false;
        //    for (int i = 0; i < input.Length; ++i)
        //    {
        //        char c = input[i];
        //        if (c == '-')
        //        {
        //            caseFlag = true;
        //        }
        //        else if (caseFlag)
        //        {
        //            sb.Append(char.ToUpper(c));
        //            caseFlag = false;
        //        }
        //        else
        //        {
        //            sb.Append(char.ToLower(c));
        //        }
        //    }
        //    return sb.ToString();
        //}

    }
}
