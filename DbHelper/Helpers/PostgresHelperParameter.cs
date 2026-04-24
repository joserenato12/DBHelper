using DbHelper.Interfaces;
using DbHelper.Models;
using System;
using System.Collections.Generic;

namespace DbHelper.Helpers
{
    public class PostgresHelperParameter : IDbHelperParameter
    {
        private List<ParameterInfo> _parameters;
        private int _index;

        public PostgresHelperParameter(List<ParameterInfo> parameters, int index)
        {
            _parameters = parameters;
            _index = index;
        }

        public object Value
        {
            get
            {
                return _parameters[_index].Value;
            }
            set
            {
                _parameters[_index].Value = value ?? DBNull.Value;
            }
        }
    }
}
