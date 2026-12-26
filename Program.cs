
using SuezSteelMaintenance.Services;

var equipmentService = new EquipmentService();
var faultService = new FaultService();
var maintenanceService = new MaintenanceService();

while (true)
{
    Console.WriteLine("\n=== Suez Steel Maintenance System ===");
    Console.WriteLine("1. View Equipment");
    Console.WriteLine("2. Add Equipment");
    Console.WriteLine("3. Update Equipment Status");
    Console.WriteLine("4. View Faults");
    Console.WriteLine("5. Add Fault");
    Console.WriteLine("6. Update Fault Status");
    Console.WriteLine("7. View Maintenance Records");
    Console.WriteLine("8. Add Maintenance Record");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
            {
                var equipment = equipmentService.GetAll();

                Console.WriteLine(
                    "\nID    | Code       | Equipment Name            | Status");
                Console.WriteLine(new string('-', 75));

                foreach (var item in equipment)
                    item.Display();

                Console.WriteLine($"Total equipment: {equipment.Count}");
                break;
            }

            case "2":
            {
                Console.Write("Equipment code: ");
                string code = (Console.ReadLine() ?? "").Trim();

                Console.Write("Equipment name: ");
                string name = (Console.ReadLine() ?? "").Trim();

                Console.Write("Equipment type: ");
                string type = (Console.ReadLine() ?? "").Trim();

                Console.Write("Location: ");
                string location = (Console.ReadLine() ?? "").Trim();

                string? status = ReadChoice(
                    "Status: 1.RUNNING  2.STOPPED  3.FAULT  4.UNDER_MAINTENANCE",
                    new[] { "RUNNING", "STOPPED", "FAULT", "UNDER_MAINTENANCE" });

                if (string.IsNullOrWhiteSpace(code) ||
                    string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(type) ||
                    string.IsNullOrWhiteSpace(location) || status is null)
                {
                    Console.WriteLine("Invalid input. All fields are required.");
                    break;
                }

                equipmentService.Add(code, name, type, location, status);
                Console.WriteLine("Equipment added successfully.");
                break;
            }

            case "3":
            {
                int id = ReadPositiveInt("Equipment ID: ");
                string? status = ReadChoice(
                    "New status: 1.RUNNING  2.STOPPED  3.FAULT  4.UNDER_MAINTENANCE",
                    new[] { "RUNNING", "STOPPED", "FAULT", "UNDER_MAINTENANCE" });

                if (status is null)
                {
                    Console.WriteLine("Invalid status.");
                    break;
                }

                Console.WriteLine(equipmentService.UpdateStatus(id, status)
                    ? "Equipment status updated."
                    : "Equipment ID not found.");
                break;
            }

            case "4":
            {
                var faults = faultService.GetAll();

                Console.WriteLine(
                    "\nID    | Equipment                 | Severity   | Status       | Description");
                Console.WriteLine(new string('-', 105));

                foreach (var fault in faults)
                    fault.Display();

                Console.WriteLine($"Total faults: {faults.Count}");
                break;
            }

            case "5":
            {
                int equipmentId = ReadPositiveInt("Equipment ID: ");

                Console.Write("Fault description: ");
                string description = (Console.ReadLine() ?? "").Trim();

                string? severity = ReadChoice(
                    "Severity: 1.LOW  2.MEDIUM  3.HIGH  4.CRITICAL",
                    new[] { "LOW", "MEDIUM", "HIGH", "CRITICAL" });

                if (description.Length == 0 || severity is null)
                {
                    Console.WriteLine("Invalid input.");
                    break;
                }

                faultService.Add(equipmentId, description, severity);
                Console.WriteLine("Fault registered with status OPEN.");
                break;
            }

            case "6":
            {
                int faultId = ReadPositiveInt("Fault ID: ");

                string? status = ReadChoice(
                    "New fault status: 1.OPEN  2.IN_PROGRESS  3.RESOLVED",
                    new[] { "OPEN", "IN_PROGRESS", "RESOLVED" });

                if (status is null)
                {
                    Console.WriteLine("Invalid status.");
                    break;
                }

                Console.WriteLine(faultService.UpdateStatus(faultId, status)
                    ? "Fault status updated."
                    : "Fault ID not found.");
                break;
            }

            case "7":
            {
                var records = maintenanceService.GetAll();

                Console.WriteLine(
                    "\nID    | Equipment                 | Type         | Technician           | Description");
                Console.WriteLine(new string('-', 110));

                foreach (var record in records)
                    record.Display();

                Console.WriteLine($"Total maintenance records: {records.Count}");
                break;
            }

            case "8":
            {
                int equipmentId = ReadPositiveInt("Equipment ID: ");

                string? type = ReadChoice(
                    "Type: 1.PREVENTIVE  2.CORRECTIVE  3.INSPECTION",
                    new[] { "PREVENTIVE", "CORRECTIVE", "INSPECTION" });

                Console.Write("Description: ");
                string description = (Console.ReadLine() ?? "").Trim();

                Console.Write("Technician name: ");
                string technician = (Console.ReadLine() ?? "").Trim();

                if (type is null ||
                    string.IsNullOrWhiteSpace(description) ||
                    string.IsNullOrWhiteSpace(technician))
                {
                    Console.WriteLine("Invalid input.");
                    break;
                }

                maintenanceService.Add(
                    equipmentId, type, description, technician);

                Console.WriteLine("Maintenance record added.");
                break;
            }

            case "0":
                Console.WriteLine("Goodbye!");
                return;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Operation failed: {ex.Message}");
    }
}

static int ReadPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            return value;

        Console.WriteLine("Please enter a positive number.");
    }
}

static string? ReadChoice(string prompt, string[] options)
{
    Console.WriteLine(prompt);
    Console.Write("Choose: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
        return null;

    if (choice < 1 || choice > options.Length)
        return null;

    return options[choice - 1];
}
