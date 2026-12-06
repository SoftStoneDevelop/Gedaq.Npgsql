using System;

namespace Gedaq.Npgsql.Enums
{
    [Flags]
    public enum SourceType
    {
        Connection = 1 << 0,

        NpgsqlDataSource = 1 << 1
    }
}