using DbHelper.Enums;
using DbHelper.Helpers;
using DbHelper.Interfaces;
using Npgsql;
using System;
using System.Data;
using System.Data.OleDb;

namespace DbHelper.Factory
{
    public static class DbFactory
    {
        public static IDbHelper Create(DatabaseType tipo)
        {
            switch (tipo)
            {
                case DatabaseType.Postgres:
                    return new PostgresHelper();

                default:
                    return new OleDbHelper();
            }
        }

        public static IDbHelper Create(string commandText, IDbConnection connection, IDbTransaction transaction)
        {
            DatabaseType tipo = ResolveDatabaseType(connection);
            IDbHelper helper = Create(tipo);

            helper.SetCommand(commandText, connection, transaction);
            return helper;
        }

        public static IDbHelper Create(string commandText, IDbConnection connection)
        {
            DatabaseType tipo = ResolveDatabaseType(connection);
            IDbHelper helper = Create(tipo);

            helper.SetCommand(commandText, connection);
            return helper;
        }
                
        private static DatabaseType ResolveDatabaseType(IDbConnection connection)
        {
            if (connection is Npgsql.NpgsqlConnection)
            {
                return DatabaseType.Postgres;
            }

            return DatabaseType.OleDb;
        }

        public static IDbHelperAdapter CreateAdapter(IDbHelper helper)
        {
            var command = helper.GetCommand();

            if (command is OleDbCommand)
            {
                return new OleDbHelperAdapter((OleDbCommand)command);
            }

            return new PostgresHelperAdapter((NpgsqlCommand)command);
        }
    }
}
