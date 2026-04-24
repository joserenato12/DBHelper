using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbHelper.Util
{
    using NpgsqlTypes;
using System.Data.OleDb;

public static class OleDbToNpgsqlMapper
{
    public static NpgsqlDbType Map(OleDbType type)
    {
        switch (type)
        {
            case OleDbType.Char:
                return NpgsqlDbType.Char;

            case OleDbType.VarChar:
            case OleDbType.LongVarChar:
                return NpgsqlDbType.Text;

            case OleDbType.Integer:
                return NpgsqlDbType.Integer;

            case OleDbType.SmallInt:
                return NpgsqlDbType.Smallint;

            case OleDbType.BigInt:
                return NpgsqlDbType.Bigint;

            case OleDbType.Boolean:
                return NpgsqlDbType.Boolean;

            case OleDbType.Date:
            case OleDbType.DBDate:
                return NpgsqlDbType.Date;

            case OleDbType.DBTime:
                return NpgsqlDbType.Time;

            case OleDbType.DBTimeStamp:
                return NpgsqlDbType.Timestamp;

            case OleDbType.Decimal:
            case OleDbType.Numeric:
                return NpgsqlDbType.Numeric;

            case OleDbType.Double:
                return NpgsqlDbType.Double;

            case OleDbType.Single:
                return NpgsqlDbType.Real;

            case OleDbType.Binary:
            case OleDbType.VarBinary:
            case OleDbType.LongVarBinary:
                return NpgsqlDbType.Bytea;

            default:
                throw new NotSupportedException("Tipo não suportado: " + type);
        }
    }
}
}
