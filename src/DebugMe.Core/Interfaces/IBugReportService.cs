using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DebugMe.Shared.Dtos;

namespace DebugMe.Core.Interfaces;

public interface IBugReportService
{
    Task<IEnumerable<BugReportDto>> GetAllBugsAsync();
    Task<BugReportDto?> GetBugByIdAsync(Guid id);
    Task<BugReportDto> CreateBugAsync(BugReportDto bugDto);
    Task<BugReportDto?> UpdateBugAsync(Guid id, BugReportDto bugDto);
    Task<bool> DeleteBugAsync(Guid id);
}
