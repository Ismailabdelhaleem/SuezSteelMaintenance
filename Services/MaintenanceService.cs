
using Oracle.ManagedDataAccess.Client;
using SuezSteelMaintenance.Data;
using SuezSteelMaintenance.Models;

namespace SuezSteelMaintenance.Services;

public class MaintenanceService
{
    public List<MaintenanceRecord> GetAll()
    {
        var list = new List<MaintenanceRecord>();

        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            SELECT m.MAINTENANCE_ID, m.EQUIPMENT_ID,
                   e.EQUIPMENT_NAME, m.MAINTENANCE_TYPE,
                   m.DESCRIPTION, m.TECHNICIAN_NAME
            FROM MAINTENANCE_RECORDS m
            JOIN EQUIPMENT e
                ON m.EQUIPMENT_ID = e.EQUIPMENT_ID
            ORDER BY m.MAINTENANCE_ID
            """;

        using var command = new OracleCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new MaintenanceRecord
            {
                MaintenanceId = Convert.ToInt32(reader["MAINTENANCE_ID"]),
                EquipmentId = Convert.ToInt32(reader["EQUIPMENT_ID"]),
                EquipmentName = reader["EQUIPMENT_NAME"].ToString()!,
                MaintenanceType = reader["MAINTENANCE_TYPE"].ToString()!,
                Description = reader["DESCRIPTION"].ToString()!,
                TechnicianName = reader["TECHNICIAN_NAME"].ToString()!
            });
        }

        return list;
    }

    public void Add(
        int equipmentId, string type,
        string description, string technician)
    {
        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            INSERT INTO MAINTENANCE_RECORDS
                (EQUIPMENT_ID, MAINTENANCE_TYPE, DESCRIPTION,
                 TECHNICIAN_NAME, MAINTENANCE_DATE)
            VALUES
                (:equipmentId, :type, :description,
                 :technician, SYSDATE)
            """;

        using var command = new OracleCommand(sql, connection);

        command.Parameters.Add("equipmentId", OracleDbType.Int32).Value = equipmentId;
        command.Parameters.Add("type", OracleDbType.Varchar2).Value = type;
        command.Parameters.Add("description", OracleDbType.Varchar2).Value = description;
        command.Parameters.Add("technician", OracleDbType.Varchar2).Value = technician;

        command.ExecuteNonQuery();
    }
}
