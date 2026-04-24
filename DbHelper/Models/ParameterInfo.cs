using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbHelper.Models
{
    public class ParameterInfo
    {
        public object Value { get; set; }
        public NpgsqlTypes.NpgsqlDbType? NpgsqlDbType { get; set; }
    }
}
