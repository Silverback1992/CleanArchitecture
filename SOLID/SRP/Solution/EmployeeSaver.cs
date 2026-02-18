using SRP.Solution.Interfaces;

namespace SRP.Solution;

public class EmployeeSaver : IEmployeeSaver
{
    public void Save(EmployeeData employee)
    {
        Console.WriteLine($"Employee {employee.Name} has been saved.");
    }
}
