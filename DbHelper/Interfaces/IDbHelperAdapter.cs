using System;
using System.Data;

namespace DbHelper.Interfaces
{
    public interface IDbHelperAdapter : IDisposable
    {
        void Fill(DataTable dt);
    }
}
