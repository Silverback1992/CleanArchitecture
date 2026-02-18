namespace SRP.Solution.Interfaces;

public interface IEmployeeFacade
{
    void CalculatePay(EmployeeData employee);
    void ReportHours(EmployeeData employee);
    void Save(EmployeeData employee);
}
