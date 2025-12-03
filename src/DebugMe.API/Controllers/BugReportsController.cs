using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DebugMe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BugReportsController : ControllerBase
{
    private readonly IBugReportService _bugReportService;

    public BugReportsController(IBugReportService bugReportService)
    {
        _bugReportService = bugReportService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BugReportDto>>> GetAll()
    {
        var bugs = await _bugReportService.GetAllBugsAsync();
        return Ok(bugs);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BugReportDto>> GetById(Guid id)
    {
        var bug = await _bugReportService.GetBugByIdAsync(id);
        if (bug == null) return NotFound();
        return Ok(bug);
    }

    [HttpPost]
    public async Task<ActionResult<BugReportDto>> Create(BugReportDto bugDto)
    {
        var createdBug = await _bugReportService.CreateBugAsync(bugDto);
        return CreatedAtAction(nameof(GetById), new { id = createdBug.Id }, createdBug);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BugReportDto>> Update(Guid id, BugReportDto bugDto)
    {
        if (id != bugDto.Id && bugDto.Id != Guid.Empty) return BadRequest();

        var updatedBug = await _bugReportService.UpdateBugAsync(id, bugDto);
        if (updatedBug == null) return NotFound();

        return Ok(updatedBug);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _bugReportService.DeleteBugAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
