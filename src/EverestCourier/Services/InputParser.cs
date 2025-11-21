using EverestCourier.Models;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace EverestCourier.Services
{
    public static class InputParser
    {
        public static (double baseCost, List<Package> packages, (int vehicles, double speed, double capacity)? vehicleInfo) Parse(IEnumerable<string> lines)
        {
            var trimmed = lines.Select(l => l?.Trim()).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
            if (!trimmed.Any()) throw new InvalidDataException("Input is empty");

            var first = trimmed[0].Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            var baseCost = double.Parse(first[0], CultureInfo.InvariantCulture);
            var numPackages = int.Parse(first[1], CultureInfo.InvariantCulture);

            var packages = new List<Package>();
            for (int i = 0; i < numPackages; i++)
            {
                var parts = trimmed[1 + i].Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                var id = parts[0];
                var weight = double.Parse(parts[1], CultureInfo.InvariantCulture);
                var distance = double.Parse(parts[2], CultureInfo.InvariantCulture);
                var offer = parts.Length > 3 ? parts[3] : string.Empty;
                packages.Add(new Package { Id = id, Weight = weight, Distance = distance, OfferCode = offer });
            }

            (int, double, double)? vehicleInfo = null;
            if (trimmed.Count > 1 + numPackages)
            {
                var parts = trimmed[1 + numPackages].Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 3)
                {
                    vehicleInfo = (int.Parse(parts[0], CultureInfo.InvariantCulture),
                                   double.Parse(parts[1], CultureInfo.InvariantCulture),
                                   double.Parse(parts[2], CultureInfo.InvariantCulture));
                }
            }

            return (baseCost, packages, vehicleInfo);
        }
    }
}
