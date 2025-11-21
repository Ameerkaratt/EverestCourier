namespace EverestCourier.Models
{
    public class Offer
    {
        public string Code { get; init; } = string.Empty;
        public double DiscountPercent { get; init; }
        public double MinWeight { get; init; }
        public double MaxWeight { get; init; }
        public double MinDistance { get; init; }
        public double MaxDistance { get; init; }

        public bool IsApplicable(Package p)
            => p.Weight >= MinWeight && p.Weight <= MaxWeight &&
               p.Distance >= MinDistance && p.Distance <= MaxDistance;
    }
}
