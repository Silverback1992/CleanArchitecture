using SRP.Problem.Interfaces;

namespace SRP.Problem;

/// <summary>
/// This class violates the Single Responsibility Principle (SRP) because it has multiple responsibilities:
/// CalculatePay reports to CFO
/// ReportHours reports to COO
/// Save reports to CTO
/// Each of these responsibilities should be handled by separate classes to adhere to SRP.
/// 
/// The problem is that both CalculatePay and ReportHours use the same IHourCalculatorService, 
/// which means that if we change the way hours are calculated, we might affect both methods.
/// 
/// </summary>
public class Employee
{
    private readonly IHourCalculatorService _hourCalculatorService;

    public required string Name { get; set; }
    public required int Age { get; set; }
    public required int HourlyWage { get; set; }

    public Employee(IHourCalculatorService hourCalculatorService)
    {
        _hourCalculatorService = hourCalculatorService;
    }

    public void CalculatePay()
    {
        Console.WriteLine($"Employee {Name} aged {Age} got payed {HourlyWage * _hourCalculatorService.RegularHours()} this week");
    }

    public void ReportHours()
    {
        Console.WriteLine($"Employee {Name} aged {Age} programmed for {_hourCalculatorService.RegularHours()} this week");
    }

    public void Save()
    {
        Console.WriteLine("Employee saved to database!");
    }
}
