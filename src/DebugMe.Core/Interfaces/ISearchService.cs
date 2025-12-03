using DebugMe.Shared.Dtos;

namespace DebugMe.Core.Interfaces;

public interface ISearchService
{
    Task IndexBugReportAsync(BugReportDto bugReport);
    Task<IEnumerable<BugReportDto>> SearchBugReportsAsync(string query);
}
