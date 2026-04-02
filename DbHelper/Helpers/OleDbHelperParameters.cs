using DbHelper.Interfaces;
using System;
using System.Data.OleDb;

namespace DbHelper.Helpers
{
    public class OleDbHelperParameters : IDbHelperParameters
    {
        private OleDbCommand _command;

        public OleDbHelperParameters(OleDbCommand command)
        {
            _command = command;
        }

        public IDbHelperParameter Add(string name, object type)
        {
            OleDbParameter param = _command.Parameters.Add(name, (OleDbType)type);
            return new OleDbHelperParameter(param);
        }

        public IDbHelperParameter AddWithValue(string name, object value)
        {
            OleDbParameter param = _command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return new OleDbHelperParameter(param);
        }

        public int Count
        {
            get { return _command.Parameters.Count; }
        }

        public void Clear()
        {
            if (_command != null)
            {
                _command.Parameters.Clear();
            }
        }
    }
}
