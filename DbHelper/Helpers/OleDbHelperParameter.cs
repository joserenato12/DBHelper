using DbHelper.Interfaces;
using System;
using System.Data.OleDb;

namespace DbHelper.Helpers
{
    public class OleDbHelperParameter : IDbHelperParameter
    {
        private OleDbParameter _parameter;

        public OleDbHelperParameter(OleDbParameter parameter)
        {
            _parameter = parameter;
        }

        public object Value
        {
            get { return _parameter.Value; }
            set { _parameter.Value = value ?? DBNull.Value; }
        }
    }
}
