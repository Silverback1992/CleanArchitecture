using Microsoft.Extensions.DependencyInjection;
using SRP.Problem;
using SRP.Problem.Interfaces;
using SRP.Solution;
using SRP.Solution.Interfaces;

var services = new ServiceCollection();
services.AddTransient<IHourCalculatorService, HourCalculatorService>();
services.AddTransient<IEmployeeFacade, EmployeeFacade>();
services.AddTransient<IPayCalculator, PayCalculator>();
services.AddTransient<IHourReporter, HourReporter>();
services.AddTransient<IEmployeeSaver, EmployeeSaver>();
services.AddTransient<IRegularHoursForPayroll, RegularHoursForPayroll>();
services.AddTransient<IRegularHoursForReporting, RegularHoursForReporting>();

var serviceProvider = services.BuildServiceProvider();

//Problem

var employee = new Employee(serviceProvider.GetRequiredService<IHourCalculatorService>())
{
    Name = "John Doe",
    Age = 30,
    HourlyWage = 20,
};

employee.CalculatePay();
employee.ReportHours();
employee.Save();

//Solution

var employeeData = new EmployeeData
{
    Name = "Jane Doe",
    Age = 50,
    HourlyWage = 40,
};

var employeeFacade = serviceProvider.GetRequiredService<IEmployeeFacade>();

employeeFacade.CalculatePay(employeeData);
employeeFacade.ReportHours(employeeData);
employeeFacade.Save(employeeData);
