using System.Collections.Generic;

namespace DebugMe.Shared.Dtos;

public class CodeAnalysisRequestDto
{
    public string Code { get; set; } = string.Empty;
}

public class CodeAnalysisResultDto
{
    public bool IsValid { get; set; }
    public List<string> Diagnostics { get; set; } = new List<string>();
    public AnalysisMetricsDto Metrics { get; set; } = new AnalysisMetricsDto();
    public string? AiExplanation { get; set; }
    public List<string> AiSuggestions { get; set; } = new List<string>();
}

public class AnalysisMetricsDto
{
    public int LinesOfCode { get; set; }
    public int MethodCount { get; set; }
    public int ClassCount { get; set; }
}
