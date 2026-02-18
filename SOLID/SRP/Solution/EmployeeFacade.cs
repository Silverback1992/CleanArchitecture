using SRP.Solution.Interfaces;

namespace SRP.Solution;

public class EmployeeFacade : IEmployeeFacade
{
    private readonly IPayCalculator _payCalculator;
    private readonly IHourReporter _hourReporter;
    private readonly IEmployeeSaver _employeeSaver;

    public EmployeeFacade(IPayCalculator payCalculator, IHourReporter hourReporter, IEmployeeSaver employeeSaver)
    {
        _payCalculator = payCalculator;
        _hourReporter = hourReporter;
        _employeeSaver = employeeSaver;
    }

    public void CalculatePay(EmployeeData employee)
    {
        _payCalculator.CalculatePay(employee);
    }

    public void ReportHours(EmployeeData employee)
    {
        _hourReporter.ReportHours(employee);
    }

    public void Save(EmployeeData employee)
    {
        _employeeSaver.Save(employee);
    }
}
