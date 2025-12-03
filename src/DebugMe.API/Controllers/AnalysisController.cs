using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DebugMe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalysisController : ControllerBase
{
    private readonly ICodeAnalysisService _analysisService;
    private readonly IAiAnalysisService _aiAnalysisService;

    public AnalysisController(ICodeAnalysisService analysisService, IAiAnalysisService aiAnalysisService)
    {
        _analysisService = analysisService;
        _aiAnalysisService = aiAnalysisService;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<CodeAnalysisResultDto>> Analyze([FromBody] CodeAnalysisRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest("Code cannot be empty");
        }

        var result = await _analysisService.AnalyzeCSharpAsync(request.Code);
        
        // Add AI analysis
        result.AiExplanation = await _aiAnalysisService.ExplainCodeAsync(request.Code);
        result.AiSuggestions = await _aiAnalysisService.SuggestImprovementsAsync(request.Code, result.Diagnostics);
        
        return Ok(result);
    }
}
