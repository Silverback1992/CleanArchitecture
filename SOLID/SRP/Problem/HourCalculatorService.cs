using SRP.Problem.Interfaces;

namespace SRP.Problem;

public class HourCalculatorService : IHourCalculatorService
{
    public int RegularHours()
    {
        return 5 * 8;
    }
}
