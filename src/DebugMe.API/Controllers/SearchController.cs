using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DebugMe.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BugReportDto>>> Search([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Search query cannot be empty");
        }

        var results = await _searchService.SearchBugReportsAsync(query);
        return Ok(results);
    }

    [HttpPost("index/{id}")]
    public async Task<IActionResult> IndexBugReport(Guid id, [FromServices] IBugReportService bugReportService)
    {
        var bugReport = await bugReportService.GetBugByIdAsync(id);
        if (bugReport == null)
        {
            return NotFound();
        }

        await _searchService.IndexBugReportAsync(bugReport);
        return Ok("Indexed successfully");
    }
}
