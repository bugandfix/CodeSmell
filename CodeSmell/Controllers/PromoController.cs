using CodeSmell.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeSmell.Controllers;

public interface IClock { DateTime UtcNow { get; } }
public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

[ApiController]
[Route("api/promo")]
public class PromoController : ControllerBase
{
    //Bad and has a code smell
    [HttpGet("is-promo-active")]
    public IActionResult IsPromoActive()
    {
        var now = DateTime.Now;
        if (now.Hour >= 9 && now.Hour < 17) return Ok(true);
        return Ok(false);
    }


    //Fixed version without code smell
    private readonly IClock _clock;
    public PromoController(IClock clock) => _clock = clock;

    [HttpGet("is-active")]
    public IActionResult IsActive()
    {
        var now = _clock.UtcNow;
        var active = now.Hour is >= 9 and < 17;
        return Ok(active);
    }
}