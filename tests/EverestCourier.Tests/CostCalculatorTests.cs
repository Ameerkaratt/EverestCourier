using EverestCourier.Models;
using EverestCourier.Services;
using System.Collections.Generic;
using Xunit;

public class CostCalculatorTests
{
    [Fact]
    public void ComputesCostAndDiscount_WhenOfferApplicable()
    {
        var offers = new Dictionary<string, Offer>
        {
            ["OFRX"] = new Offer { Code = "OFRX", DiscountPercent = 10, MinWeight = 1, MaxWeight = 1000, MinDistance = 1, MaxDistance = 1000 }
        };
        var calc = new CostCalculator(100, offers);
        var pkg = new Package { Id = "P1", Weight = 10, Distance = 10, OfferCode = "OFRX" };
        calc.Compute(pkg);
        Assert.True(pkg.DeliveryCost > 0);
        Assert.True(pkg.Discount > 0);
        Assert.Equal(System.Math.Round(pkg.DeliveryCost - pkg.Discount, 2), pkg.TotalCost);
    }

    [Fact]
    public void NoDiscount_WhenOfferNotApplicable()
    {
        var offers = new Dictionary<string, Offer>();
        var calc = new CostCalculator(100, offers);
        var pkg = new Package { Id = "P2", Weight = 5, Distance = 5, OfferCode = "" };
        calc.Compute(pkg);
        Assert.Equal(0, pkg.Discount);
        Assert.Equal(System.Math.Round(pkg.DeliveryCost, 2), pkg.TotalCost);
    }
}
