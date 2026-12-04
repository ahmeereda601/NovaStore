using System.Linq;

namespace NovaStore.DataAccess.ViewModels;

public class RatingSummary
{
    public double Average { get; set; }
    public int Total { get; set; }
    public int[] Counts { get; set; } = new int[5];
    public double[] Percentages => Counts.Select(count => Total == 0 ? 0 : count * 100.0 / Total).ToArray();
}
