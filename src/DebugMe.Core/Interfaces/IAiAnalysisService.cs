using System.Collections.Generic;
using System.Threading.Tasks;

namespace DebugMe.Core.Interfaces;

public interface IAiAnalysisService
{
    Task<string> ExplainCodeAsync(string code);
    Task<List<string>> SuggestImprovementsAsync(string code, List<string> diagnostics);
}
