using DbHelper.Interfaces;
using System;
using System.Collections.Generic;

namespace DbHelper.Helpers
{
    public class PostgresHelperParameter : IDbHelperParameter
    {
        private List<object> _parameters;
        private int _index;

        public PostgresHelperParameter(List<object> parameters, int index)
        {
            _parameters = parameters;
            _index = index;
        }

        public object Value
        {
            get
            {
                return _parameters[_index];
            }
            set
            {
                _parameters[_index] = value ?? DBNull.Value;
            }
        }
    }
}
