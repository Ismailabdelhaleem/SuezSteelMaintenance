
namespace SuezSteelMaintenance.Models;

public class Equipment
{
    public int EquipmentId { get; set; }
    public string EquipmentCode { get; set; } = "";
    public string EquipmentName { get; set; } = "";
    public string Status { get; set; } = "";

    public void Display()
    {
        Console.WriteLine(
            $"{EquipmentId,-5} | {EquipmentCode,-10} | " +
            $"{EquipmentName,-25} | {Status}");
    }
}
