
namespace SuezSteelMaintenance.Models;

public class MaintenanceRecord
{
    public int MaintenanceId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = "";
    public string MaintenanceType { get; set; } = "";
    public string Description { get; set; } = "";
    public string TechnicianName { get; set; } = "";

    public void Display()
    {
        Console.WriteLine(
            $"{MaintenanceId,-5} | {EquipmentName,-25} | " +
            $"{MaintenanceType,-12} | {TechnicianName,-20} | " +
            $"{Description}");
    }
}
