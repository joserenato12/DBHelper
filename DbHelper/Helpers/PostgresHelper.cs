using Npgsql;
using System.Data;
using System.Collections.Generic;
using DbHelper.Interfaces;
using System;
using DbHelper.Helpers;
using DbHelper.Models;

public class PostgresHelper : IDbHelper
{
    private NpgsqlConnection _connection;
    private NpgsqlTransaction _transaction;
    private NpgsqlCommand _command;

    private List<ParameterInfo> _parameters = new List<ParameterInfo>();

    public IDbHelperParameters Parameters { get; private set; }

    public void Dispose()
    {
        if (_command != null)
        {
            _command.Parameters.Clear();
            _command.Dispose();
            _command = null;
        }

        if (_parameters != null)
        {
            _parameters.Clear();
        }
    }

    public object ExecuteScalar()
    {
        ApplyParameters();
        return _command.ExecuteScalar();
    }

    public IDataReader ExecuteReader()
    {
        ApplyParameters();
        return _command.ExecuteReader();
    }

    public int ExecuteNonQuery()
    {
        ApplyParameters();
        return _command.ExecuteNonQuery();
    }

    public DataTable Fill()
    {
        ApplyParameters();

        var dt = new DataTable();

        using (var da = new NpgsqlDataAdapter(_command))
        {
            da.Fill(dt);
        }

        return dt;
    }

    public IDbCommand GetCommand()
    {
        ApplyParameters();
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
            _connection = (NpgsqlConnection)value;
            if (_command != null)
            {
                _command.Connection = _connection;
            }
        }
    }

    public IDbTransaction Transaction
    {
        get { return _transaction; }
        set
        {
            _transaction = (NpgsqlTransaction)value;

            if (_command != null && _transaction != null)
            {
                _command.Transaction = _transaction;
            }
        }
    }

    public void SetCommand(string commandText, IDbConnection connection, IDbTransaction transaction)
    {
        _transaction = (NpgsqlTransaction)transaction;
        SetCommand(commandText, connection);
    }

    public void SetCommand(string commandText, IDbConnection connection)
    {
        _connection = (NpgsqlConnection)connection;

        string converted = ConvertParameters(commandText);

        _command = new NpgsqlCommand(converted, _connection);

        if (_transaction != null)
            _command.Transaction = _transaction;

        Parameters = new PostgresHelperParameters(_parameters);
    }
    
    private string ConvertParameters(string query)
    {
        int index = 1;

        while (query.Contains("?"))
        {
            query = ReplaceFirst(query, "?", "@p" + index);
            index++;
        }

        return query;
    }

    private string ReplaceFirst(string text, string search, string replace)
    {
        int pos = text.IndexOf(search);
        if (pos < 0) return text;

        return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
    }

    private void ApplyParameters()
    {
        _command.Parameters.Clear();

        for (int i = 0; i < _parameters.Count; i++)
        {
            var info = _parameters[i];

            var param = new NpgsqlParameter();
            param.ParameterName = "@p" + (i + 1);
            param.Value = info.Value ?? DBNull.Value;

            if (info.NpgsqlDbType.HasValue)
            {
                param.NpgsqlDbType = info.NpgsqlDbType.Value;
            }

            _command.Parameters.Add(param);
        }
    }

    public void SetCommandText(string commandText)
    {
        throw new NotImplementedException();
    }

    public void Fill(DataTable dt)
    {
        throw new NotImplementedException();
    }
}
