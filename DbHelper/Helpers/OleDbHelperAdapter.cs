using DbHelper.Interfaces;
using System.Data;
using System.Data.OleDb;

namespace DbHelper.Helpers
{
    public class OleDbHelperAdapter : IDbHelperAdapter
    {
        private OleDbCommand _command;

        public OleDbHelperAdapter(OleDbCommand command)
        {
            _command = command;
        }

        public void Fill(DataTable dt)
        {
            using (var adapter = new OleDbDataAdapter(_command))
            {
                adapter.Fill(dt);
            }
        }

        public void Dispose()
        {
            //Não tenho nada pra limpar aqui, só coloquei porque a interface exige
        }
    }
}
