using PatientTracking.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PatientTracking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AscleonController : ControllerBase
{
    private readonly IAscleonService _ascleonService;

    public AscleonController(IAscleonService ascleonService)
    {
        _ascleonService = ascleonService;
    }

    /// <summary>
    /// Ask to AI service with patient diagnoses
    /// </summary>
    /// <returns>AI prediction result</returns>
    [HttpPost("askToAscleon")]
    public async Task<ActionResult<ApiResponseDto<AscleonResponseDto>>> AskToAscleon(
        [FromBody] AscleonRequestDto request)
    {
        try
        {
            var response = await _ascleonService.AskToAscleon(request);
            return new ApiResponseDto<AscleonResponseDto>(true, string.Empty, response);
        }
        catch (Exception ex)
        {
            return new ApiResponseDto<AscleonResponseDto>(false, ex.Message, null);
        }
    }
}
