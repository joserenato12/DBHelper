using DbHelper.Interfaces;
using Npgsql;
using System.Data;

namespace DbHelper.Helpers
{
    public class PostgresHelperAdapter : IDbHelperAdapter
    {
        private NpgsqlCommand _command;

        public PostgresHelperAdapter(NpgsqlCommand command)
        {
            _command = command;
        }

        public void Fill(DataTable dt)
        {
            using (var da = new NpgsqlDataAdapter(_command))
            {
                da.Fill(dt);
            }
        }

        public void Dispose()
        {
            //Não tenho nada pra limpar aqui, só coloquei porque a interface exige
        }
    }
}
