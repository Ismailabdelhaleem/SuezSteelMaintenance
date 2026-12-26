
using Oracle.ManagedDataAccess.Client;
using SuezSteelMaintenance.Data;
using SuezSteelMaintenance.Models;

namespace SuezSteelMaintenance.Services;

public class EquipmentService
{
    public List<Equipment> GetAll()
    {
        var list = new List<Equipment>();

        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            SELECT EQUIPMENT_ID, EQUIPMENT_CODE,
                   EQUIPMENT_NAME, STATUS
            FROM EQUIPMENT
            ORDER BY EQUIPMENT_ID
            """;

        using var command = new OracleCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Equipment
            {
                EquipmentId = Convert.ToInt32(reader["EQUIPMENT_ID"]),
                EquipmentCode = reader["EQUIPMENT_CODE"].ToString()!,
                EquipmentName = reader["EQUIPMENT_NAME"].ToString()!,
                Status = reader["STATUS"].ToString()!
            });
        }

        return list;
    }

    public void Add(
        string code, string name, string type,
        string location, string status)
    {
        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            INSERT INTO EQUIPMENT
                (EQUIPMENT_CODE, EQUIPMENT_NAME,
                 EQUIPMENT_TYPE, LOCATION, STATUS)
            VALUES
                (:code, :name, :type, :location, :status)
            """;

        using var command = new OracleCommand(sql, connection);

        command.Parameters.Add("code", OracleDbType.Varchar2).Value = code;
        command.Parameters.Add("name", OracleDbType.Varchar2).Value = name;
        command.Parameters.Add("type", OracleDbType.Varchar2).Value = type;
        command.Parameters.Add("location", OracleDbType.Varchar2).Value = location;
        command.Parameters.Add("status", OracleDbType.Varchar2).Value = status;

        command.ExecuteNonQuery();
    }

    public bool UpdateStatus(int equipmentId, string newStatus)
    {
        using var connection = OracleDb.CreateConnection();
        connection.Open();

        const string sql = """
            UPDATE EQUIPMENT
            SET STATUS = :status
            WHERE EQUIPMENT_ID = :id
            """;

        using var command = new OracleCommand(sql, connection);

        command.Parameters.Add("status", OracleDbType.Varchar2).Value = newStatus;
        command.Parameters.Add("id", OracleDbType.Int32).Value = equipmentId;

        return command.ExecuteNonQuery() == 1;
    }
}
