using SRP.Solution.Interfaces;

namespace SRP.Solution;

public class PayCalculator : IPayCalculator
{
    private readonly IRegularHoursForPayroll _calculator;

    public PayCalculator(IRegularHoursForPayroll calculator)
    {
        _calculator = calculator;
    }

    public void CalculatePay(EmployeeData employee)
    {
        Console.WriteLine($"Employee {employee.Name} aged {employee.Age} got payed {employee.HourlyWage * _calculator.Calculate()} this week");
    }
}
