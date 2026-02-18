using SRP.Solution.Interfaces;

namespace SRP.Solution;

public class RegularHoursForPayroll : IRegularHoursForPayroll
{
    public int Calculate() => 8 * 5;
}
