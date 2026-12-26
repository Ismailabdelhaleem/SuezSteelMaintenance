
namespace SuezSteelMaintenance.Models;

public class Fault
{
    public int FaultId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = "";
    public string Description { get; set; } = "";
    public string Severity { get; set; } = "";
    public string FaultStatus { get; set; } = "";

    public void Display()
    {
        Console.WriteLine(
            $"{FaultId,-5} | {EquipmentName,-25} | " +
            $"{Severity,-10} | {FaultStatus,-12} | {Description}");
    }
}
