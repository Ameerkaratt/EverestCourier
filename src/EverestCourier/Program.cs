using EverestCourier.Models;
using EverestCourier.Services;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        IEnumerable<string> lines;
        if (args.Length > 0 && File.Exists(args[0]))
        {
            lines = File.ReadAllLines(args[0]);
        }
        else
        {
            var all = new List<string>();
            string? ln;
            while ((ln = Console.ReadLine()) != null) all.Add(ln);
            lines = all;
        }

        var (baseCost, packages, vehicleInfo) = InputParser.Parse(lines);

        var offers = new Dictionary<string, Offer>
        {
            ["OFR001"] = new Offer { Code = "OFR001", DiscountPercent = 10, MinWeight = 70, MaxWeight = 200, MinDistance = 10, MaxDistance = 200 },
            ["OFR002"] = new Offer { Code = "OFR002", DiscountPercent = 7, MinWeight = 100, MaxWeight = 250, MinDistance = 50, MaxDistance = 150 },
            ["OFR003"] = new Offer { Code = "OFR003", DiscountPercent = 5, MinWeight = 10, MaxWeight = 150, MinDistance = 50, MaxDistance = 250 }
        };

        var calculator = new CostCalculator(baseCost, offers);
        foreach (var p in packages)
            calculator.Compute(p);

        if (vehicleInfo.HasValue)
        {
            var (numVehicles, speed, capacity) = vehicleInfo.Value;
            var scheduler = new Scheduler(numVehicles, speed, capacity);
            scheduler.Schedule(packages);
        }

        var outp = OutputFormatter.Format(packages);
        Console.WriteLine(outp);
    }
}
