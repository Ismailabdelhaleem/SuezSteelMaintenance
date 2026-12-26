using Oracle.ManagedDataAccess.Client;

namespace SuezSteelMaintenance.Data;

public static class OracleDb
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ORACLE_CONNECTION_STRING")
        ?? throw new InvalidOperationException(
            "Oracle connection string is not configured."
        );

    public static OracleConnection CreateConnection()
    {
        return new OracleConnection(ConnectionString);
    }
}