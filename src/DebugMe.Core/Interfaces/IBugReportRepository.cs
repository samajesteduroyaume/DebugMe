using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DebugMe.Core.Models;

namespace DebugMe.Core.Interfaces;

public interface IBugReportRepository
{
    Task<IEnumerable<BugReport>> GetAllAsync();
    Task<BugReport?> GetByIdAsync(Guid id);
    Task<BugReport> AddAsync(BugReport bugReport);
    Task UpdateAsync(BugReport bugReport);
    Task DeleteAsync(Guid id);
}
