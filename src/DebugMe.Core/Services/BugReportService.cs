using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Core.Models;
using DebugMe.Shared.Dtos;
using DebugMe.Shared.Enums;

namespace DebugMe.Core.Services;

public class BugReportService : IBugReportService
{
    private readonly IBugReportRepository _repository;

    public BugReportService(IBugReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BugReportDto>> GetAllBugsAsync()
    {
        var bugs = await _repository.GetAllAsync();
        return bugs.Select(MapToDto);
    }

    public async Task<BugReportDto?> GetBugByIdAsync(Guid id)
    {
        var bug = await _repository.GetByIdAsync(id);
        return bug == null ? null : MapToDto(bug);
    }

    public async Task<BugReportDto> CreateBugAsync(BugReportDto bugDto)
    {
        var bug = new BugReport
        {
            Title = bugDto.Title,
            Description = bugDto.Description,
            Severity = bugDto.Severity,
            Status = BugStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        var createdBug = await _repository.AddAsync(bug);
        return MapToDto(createdBug);
    }

    public async Task<BugReportDto?> UpdateBugAsync(Guid id, BugReportDto bugDto)
    {
        var existingBug = await _repository.GetByIdAsync(id);
        if (existingBug == null) return null;

        existingBug.Title = bugDto.Title;
        existingBug.Description = bugDto.Description;
        existingBug.Severity = bugDto.Severity;
        existingBug.Status = bugDto.Status;
        existingBug.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existingBug);
        return MapToDto(existingBug);
    }

    public async Task<bool> DeleteBugAsync(Guid id)
    {
        var existingBug = await _repository.GetByIdAsync(id);
        if (existingBug == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    private static BugReportDto MapToDto(BugReport bug)
    {
        return new BugReportDto
        {
            Id = bug.Id,
            Title = bug.Title,
            Description = bug.Description,
            Severity = bug.Severity,
            Status = bug.Status,
            CreatedAt = bug.CreatedAt,
            UpdatedAt = bug.UpdatedAt
        };
    }
}
