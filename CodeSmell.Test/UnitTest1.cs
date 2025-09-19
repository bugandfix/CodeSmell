using CodeSmell.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading;

namespace CodeSmell.Test;

public class UnitTest1
{
    [Fact]
    public void IsActive_ReturnsTrue_Between9And17()
    {
        var clock = new Mock<IClock>();
        clock.Setup(c => c.UtcNow).Returns(new DateTime(2025, 1, 1, 10, 0, 0, 
            DateTimeKind.Utc));

        var controller = new PromoController(clock.Object);

        var result = controller.IsActive() as OkObjectResult;

        Assert.True((bool)result!.Value!);
    }
}
