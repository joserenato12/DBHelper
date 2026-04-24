using DbHelper.Interfaces;
using DbHelper.Models;
using DbHelper.Util;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace DbHelper.Helpers
{
    public class PostgresHelperParameters : IDbHelperParameters
    {
        private List<ParameterInfo> _parameters;

        public PostgresHelperParameters(List<ParameterInfo> parameters)
        {
            _parameters = parameters;
        }

        public IDbHelperParameter Add(string name, object type)
        {
            var param = new ParameterInfo
            {
                NpgsqlDbType = OleDbToNpgsqlMapper.Map((OleDbType)type)
            };

            _parameters.Add(param);
            return new PostgresHelperParameter(_parameters, _parameters.Count - 1);
        }

        public IDbHelperParameter AddWithValue(string name, object value)
        {
            var param = new ParameterInfo
            {
                Value = value
            };

            _parameters.Add(param);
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
