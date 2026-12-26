
using Oracle.ManagedDataAccess.Client;
using SuezSteelMaintenance.Data;
using SuezSteelMaintenance.Models;

namespace SuezSteelMaintenance.Services;

public class FaultService
{
    public List<Fault> GetAll()
    {
        var list = new List<Fault>();

        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            SELECT f.FAULT_ID, f.EQUIPMENT_ID,
                   e.EQUIPMENT_NAME, f.DESCRIPTION,
                   f.SEVERITY, f.FAULT_STATUS
            FROM FAULTS f
            JOIN EQUIPMENT e
                ON f.EQUIPMENT_ID = e.EQUIPMENT_ID
            ORDER BY f.FAULT_ID
            """;

        using var command = new OracleCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Fault
            {
                FaultId = Convert.ToInt32(reader["FAULT_ID"]),
                EquipmentId = Convert.ToInt32(reader["EQUIPMENT_ID"]),
                EquipmentName = reader["EQUIPMENT_NAME"].ToString()!,
                Description = reader["DESCRIPTION"].ToString()!,
                Severity = reader["SEVERITY"].ToString()!,
                FaultStatus = reader["FAULT_STATUS"].ToString()!
            });
        }

        return list;
    }

    public void Add(
        int equipmentId, string description, string severity)
    {
        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            INSERT INTO FAULTS
                (EQUIPMENT_ID, DESCRIPTION, SEVERITY, FAULT_STATUS)
            VALUES
                (:equipmentId, :description, :severity, 'OPEN')
            """;

        using var command = new OracleCommand(sql, connection);

        command.Parameters.Add("equipmentId", OracleDbType.Int32).Value = equipmentId;
        command.Parameters.Add("description", OracleDbType.Varchar2).Value = description;
        command.Parameters.Add("severity", OracleDbType.Varchar2).Value = severity;

        command.ExecuteNonQuery();
    }

    public bool UpdateStatus(int faultId, string newStatus)
    {
        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            UPDATE FAULTS
            SET FAULT_STATUS = :status,
                RESOLVED_AT =
                    CASE WHEN :resolvedStatus = 'RESOLVED'
                         THEN SYSDATE
                         ELSE NULL
                    END
            WHERE FAULT_ID = :id
            """;

        using var command = new OracleCommand(sql, connection);

        command.Parameters.Add("status", OracleDbType.Varchar2).Value = newStatus;
        command.Parameters.Add("resolvedStatus", OracleDbType.Varchar2).Value = newStatus;
        command.Parameters.Add("id", OracleDbType.Int32).Value = faultId;

        return command.ExecuteNonQuery() == 1;
    }
}
