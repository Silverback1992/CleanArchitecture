using SRP.Solution.Interfaces;

namespace SRP.Solution;

public class HourReporter : IHourReporter
{
    private readonly IRegularHoursForReporting _calculator;

    public HourReporter(IRegularHoursForReporting calculator)
    {
        _calculator = calculator;
    }

    public void ReportHours(EmployeeData employee)
    {
        Console.WriteLine($"Employee {employee.Name} aged {employee.Age} worked {_calculator.Calculate()} hours this week");
    }
}
