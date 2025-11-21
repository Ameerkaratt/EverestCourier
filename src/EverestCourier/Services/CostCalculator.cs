using EverestCourier.Models;
using System.Collections.Generic;

namespace EverestCourier.Services
{
    public class CostCalculator
    {
        private readonly double _baseCost;
        private readonly double _weightFeePerKg = 10.0;
        private readonly double _distanceFeePerKm = 5.0;
        private readonly IDictionary<string, Offer> _offers;

        public CostCalculator(double baseCost, IDictionary<string, Offer> offers)
        {
            _baseCost = baseCost;
            _offers = offers;
        }

        public void Compute(Package p)
        {
            var deliveryCost = _baseCost + (p.Weight * _weightFeePerKg) + (p.Distance * _distanceFeePerKm);
            p.DeliveryCost = deliveryCost;

            var discount = 0.0;
            if (!string.IsNullOrWhiteSpace(p.OfferCode) && _offers.TryGetValue(p.OfferCode, out var offer))
            {
                if (offer.IsApplicable(p))
                    discount = (offer.DiscountPercent / 100.0) * deliveryCost;
            }

            p.Discount = System.Math.Round(discount, 2);
            p.TotalCost = System.Math.Round(deliveryCost - discount, 2);
        }
    }
}
