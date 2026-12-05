using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamTier.API.Dtos.Responses;
using StreamTier.API.Models;
using StreamTier.API.Services.Caching;
using StreamTier.API.Services.SubscriptionPlanService;

namespace StreamTier.API.Controllers;

[ApiController]
public class TierController : ControllerBase
{
    private readonly ISubscriptionPlanService _planService;
    private readonly IRedisCacheService _cacheService;

    public TierController(ISubscriptionPlanService planService, IRedisCacheService cacheService)
    {
        _planService = planService;
        _cacheService = cacheService;
    }

    [Authorize(Roles = "User")]
    [HttpGet]
    [Route("/plans")]
    public async Task<IActionResult> GetPlans()
    {
        var plans = await _cacheService.GetDataAsync<IEnumerable<PlanResponseDto>>("plans");

        if (plans is not null)
        {
            return Ok(plans);
        }
        
        plans = await _planService.GetAvailablePlans();
        
        await _cacheService.SetDataAsync("plans", plans);
        
        return Ok(plans);
    }
}