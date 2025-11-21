using EverestCourier.Models;
using EverestCourier.Services;
using System.Collections.Generic;
using Xunit;

public class SchedulerTests
{
    [Fact]
    public void Scheduler_AssignsDeliveryTimes_ForSimpleScenario()
    {
        var pkgs = new List<Package>
        {
            new Package { Id = "PKG1", Weight = 50, Distance = 30 },
            new Package { Id = "PKG2", Weight = 75, Distance = 125 },
            new Package { Id = "PKG3", Weight = 175, Distance = 100 }
        };

        var scheduler = new Scheduler(2, 70, 200);
        scheduler.Schedule(pkgs);

        Assert.All(pkgs, p => Assert.NotNull(p.EstimatedDeliveryTimeHours));
    }
}
