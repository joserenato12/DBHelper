using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbHelper.Interfaces
{
    public interface IDbHelperParameters
    {
        IDbHelperParameter Add(string name, object type);
        IDbHelperParameter AddWithValue(string name, object value);
        void Clear();
        int Count { get; }
    }
}
