using System;
using System.Data.Common;

using Npgsql;

namespace Utilities.Extensions
{
    public static class DataReaderExtensions
    {
        public static dynamic GetValue<T>(this NpgsqlDataReader reader, string name)
        {
            var index = reader.GetOrdinal(name);
            return Convert.ChangeType(reader.GetValue(index), typeof(T)); 
        }

        public static dynamic GetValue<T>(this DbDataReader reader, string name)
        {
            var index = reader.GetOrdinal(name);
            return Convert.ChangeType(reader.GetValue(index), typeof(T));
        }
    }
}
