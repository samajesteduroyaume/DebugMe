using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Core.Models;
using DebugMe.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DebugMe.Infrastructure.Repositories;

public class BugReportRepository : IBugReportRepository
{
    private readonly ApplicationDbContext _context;

    public BugReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BugReport>> GetAllAsync()
    {
        return await _context.BugReports.ToListAsync();
    }

    public async Task<BugReport?> GetByIdAsync(Guid id)
    {
        return await _context.BugReports.FindAsync(id);
    }

    public async Task<BugReport> AddAsync(BugReport bugReport)
    {
        await _context.BugReports.AddAsync(bugReport);
        await _context.SaveChangesAsync();
        return bugReport;
    }

    public async Task UpdateAsync(BugReport bugReport)
    {
        _context.BugReports.Update(bugReport);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var bugReport = await _context.BugReports.FindAsync(id);
        if (bugReport != null)
        {
            _context.BugReports.Remove(bugReport);
            await _context.SaveChangesAsync();
        }
    }
}
