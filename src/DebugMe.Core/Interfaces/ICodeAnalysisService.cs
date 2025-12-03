using System.Threading.Tasks;
using DebugMe.Shared.Dtos;

namespace DebugMe.Core.Interfaces;

public interface ICodeAnalysisService
{
    Task<CodeAnalysisResultDto> AnalyzeCSharpAsync(string code);
}
