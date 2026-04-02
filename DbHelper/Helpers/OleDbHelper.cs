using DbHelper.Interfaces;
using System;
using System.Data;
using System.Data.OleDb;

namespace DbHelper.Helpers
{
    public class OleDbHelper : IDbHelper
    {
        private IDbConnection _connection;
        private IDbTransaction _transaction;
        private IDbCommand _command;
        private OleDbHelperParameters _parametersWrapper;
        
        public void SetCommand(string commandText, IDbConnection connection, IDbTransaction transaction)
        {
            _transaction = transaction;

            SetCommand(commandText, connection);
        }

        public void SetCommand(string commandText, IDbConnection connection)
        {
            _connection = connection;

            _command = new OleDbCommand(commandText, (OleDbConnection)_connection);

            if (_transaction != null)
            {
                _command.Transaction = (OleDbTransaction)_transaction;
            }

            _parametersWrapper = new OleDbHelperParameters((OleDbCommand)_command);
        }

        public void SetCommandText(string commandText)
        {
            if (_connection == null)
            {
                throw new Exception("Connection não definida.");
            }

            _command = new OleDbCommand(commandText, (OleDbConnection)_connection);

            if (_transaction != null)
            {
                _command.Transaction = (OleDbTransaction)_transaction;
            }

            _parametersWrapper = new OleDbHelperParameters((OleDbCommand)_command);
        }

        public IDbCommand GetCommand()
        {
            return _command;
        }

        public int CommandTimeout
        {
            get
            {
                return _command != null ? _command.CommandTimeout : 30;
            }
            set
            {
                if (_command != null)
                {
                    _command.CommandTimeout = value;
                }
            }
        }

        public IDbConnection Connection
        {
            get { return _connection; }
            set
            {
                _connection = value;
                if (_command != null)
                {
                    _command.Connection = (OleDbConnection)_connection;
                }
            }
        }

        public IDbTransaction Transaction
        {
            get { return _transaction; }
            set
            {
                _transaction = value;

                if (_command != null && _transaction != null)
                {
                    _command.Transaction = (OleDbTransaction)_transaction;
                }
            }
        }

        public void Fill(DataTable dt)
        {
            using (var adapter = new OleDbDataAdapter((OleDbCommand)_command))
            {
                adapter.Fill(dt);
            }
        }

        public IDbHelperParameters Parameters
        {
            get { return _parametersWrapper; }
        }

        public object ExecuteScalar()
        {
            if (_command == null)
            {
                throw new Exception("Command não inicializado.");
            }

            object result = _command.ExecuteScalar();

            return result;
        }

        public IDataReader ExecuteReader()
        {
            if (_command == null)
            {
                throw new Exception("Command não inicializado.");
            }

            return _command.ExecuteReader();
        }

        public int ExecuteNonQuery()
        {
            if (_command == null)
            {
                throw new Exception("Command não inicializado.");
            }

            return _command.ExecuteNonQuery();
        }

        public DataTable Fill()
        {
            if (_command == null)
            {
                throw new Exception("Command não inicializado.");
            }

            using (var adapter = new OleDbDataAdapter((OleDbCommand)_command))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public void Dispose()
        {
            if (_command != null)
            {
                _command.Parameters.Clear();
                _command.Dispose();
            }

            _command = null;
        }
    }
}
