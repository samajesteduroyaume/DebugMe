using System.Linq;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Shared.Dtos;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DebugMe.Core.Services;

public class RoslynAnalysisService : ICodeAnalysisService
{
    public Task<CodeAnalysisResultDto> AnalyzeCSharpAsync(string code)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var root = syntaxTree.GetRoot();
        var diagnostics = syntaxTree.GetDiagnostics();

        var result = new CodeAnalysisResultDto
        {
            IsValid = !diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error),
            Diagnostics = diagnostics.Select(d => d.ToString()).ToList(),
            Metrics = new AnalysisMetricsDto
            {
                LinesOfCode = code.Split('\n').Length,
                MethodCount = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Count(),
                ClassCount = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Count()
            }
        };

        return Task.FromResult(result);
    }
}
