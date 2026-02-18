using SRP.Solution.Interfaces;

namespace SRP.Solution;

public class RegularHoursForReporting : IRegularHoursForReporting
{
    public int Calculate() => 6 * 5;
}
