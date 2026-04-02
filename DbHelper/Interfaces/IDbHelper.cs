using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbHelper.Interfaces
{
    public interface IDbHelper : IDisposable
    {
        IDbHelperParameters Parameters { get; }
        IDbCommand GetCommand();
        int CommandTimeout { get; set; }
        IDbConnection Connection { get; set; }
        IDbTransaction Transaction { get; set; }

        void SetCommand(string commandText, IDbConnection connection, IDbTransaction transaction);
        void SetCommand(string commandText, IDbConnection connection);
        void SetCommandText(string commandText);
        void Fill(DataTable dt);

        // Execução
        object ExecuteScalar();
        IDataReader ExecuteReader();
        int ExecuteNonQuery();

        // Fill (DataTable)
        DataTable Fill();
    }
}
