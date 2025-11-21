using EverestCourier.Models;
using System.Collections.Generic;
using System.Text;

namespace EverestCourier.Services
{
    public static class OutputFormatter
    {
        public static string Format(IEnumerable<Package> packages)
        {
            var sb = new StringBuilder();
            foreach (var p in packages)
            {
                var discountInt = (int)System.Math.Round(p.Discount);
                var totalInt = (int)System.Math.Round(p.TotalCost);
                var time = p.EstimatedDeliveryTimeHours.HasValue ? p.EstimatedDeliveryTimeHours.Value.ToString("0.00") : "NA";
                sb.AppendLine($"{p.Id} {discountInt} {totalInt} {time}");
            }
            return sb.ToString().TrimEnd();
        }
    }
}
