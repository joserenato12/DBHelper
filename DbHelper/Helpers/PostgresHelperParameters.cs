using DbHelper.Interfaces;
using System.Collections.Generic;

namespace DbHelper.Helpers
{
    public class PostgresHelperParameters : IDbHelperParameters
    {
        private List<object> _parameters;

        public PostgresHelperParameters(List<object> parameters)
        {
            _parameters = parameters;
        }

        public IDbHelperParameter Add(string name, object type)
        {
            _parameters.Add(null);
            return new PostgresHelperParameter(_parameters, _parameters.Count - 1);
        }

        public IDbHelperParameter AddWithValue(string name, object value)
        {
            _parameters.Add(value);
            return new PostgresHelperParameter(_parameters, _parameters.Count - 1);
        }

        public int Count
        {
            get { return _parameters.Count; }
        }

        public void Clear()
        {
            _parameters.Clear();
        }
    }
}
