using EverestCourier.Models;
using System.Collections.Generic;
using System.Linq;

namespace EverestCourier.Services
{
    public class Scheduler
    {
        private readonly int _numVehicles;
        private readonly double _speedKmph;
        private readonly double _maxCarriableKg;

        public Scheduler(int numVehicles, double speedKmph, double maxCarriableKg)
        {
            _numVehicles = numVehicles;
            _speedKmph = speedKmph;
            _maxCarriableKg = maxCarriableKg;
        }

        public void Schedule(IList<Package> packages)
        {
            var remaining = packages.ToList();
            var vehicleAvailable = Enumerable.Repeat(0.0, _numVehicles).ToList();

            while (remaining.Any())
            {
                vehicleAvailable.Sort();
                var availableAt = vehicleAvailable[0];

                var best = ChooseBestShipment(remaining, _maxCarriableKg);
                if (best == null)
                {
                    var heaviest = remaining.OrderByDescending(p => p.Weight).First();
                    remaining.Remove(heaviest);
                    continue;
                }

                var (shipment, maxDistance) = best;
                foreach (var p in shipment)
                {
                    p.EstimatedDeliveryTimeHours = System.Math.Round(availableAt + (p.Distance / _speedKmph), 2);
                }

                var roundTripTime = (2 * maxDistance) / _speedKmph;
                vehicleAvailable[0] = System.Math.Round(availableAt + roundTripTime, 2);

                var ids = shipment.Select(p => p.Id).ToHashSet();
                remaining = remaining.Where(p => !ids.Contains(p.Id)).ToList();
            }
        }

        private (List<Package>, double)? ChooseBestShipment(List<Package> packages, double maxWeight)
        {
            var n = packages.Count;
            (List<Package> subset, double weight, double dist)? best = null;

            var subsets = new List<(List<Package>, double, double)>();

            for (int mask = 1; mask < (1 << n); mask++)
            {
                var subset = new List<Package>();
                double weight = 0;
                double maxD = 0;

                for (int i = 0; i < n; i++)
                {
                    if ((mask & (1 << i)) != 0)
                    {
                        subset.Add(packages[i]);
                        weight += packages[i].Weight;
                        if (packages[i].Distance > maxD) maxD = packages[i].Distance;
                    }
                }

                if (weight <= maxWeight)
                    subsets.Add((subset, weight, maxD));
            }

            if (!subsets.Any()) return null;

            var ordered = subsets
                .OrderByDescending(s => s.Item1.Count)
                .ThenByDescending(s => s.Item2)
                .ThenBy(s => s.Item3)
                .ToList();

            var chosen = ordered.First();
            return (chosen.Item1, chosen.Item3);
        }
    }
}
