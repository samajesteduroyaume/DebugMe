using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Shared.Dtos;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Configuration;

namespace DebugMe.Infrastructure.Search;

public class ElasticsearchService : ISearchService
{
    private readonly ElasticsearchClient _client;
    private const string IndexName = "bugreports";

    public ElasticsearchService(IConfiguration configuration)
    {
        var url = configuration["ConnectionStrings:Elasticsearch"] ?? "http://localhost:9200";
        var settings = new ElasticsearchClientSettings(new Uri(url))
            .DefaultIndex(IndexName);
        
        _client = new ElasticsearchClient(settings);
    }

    public async Task IndexBugReportAsync(BugReportDto bugReport)
    {
        var response = await _client.IndexAsync(bugReport, idx => idx.Index(IndexName));
        if (!response.IsValidResponse)
        {
            // Log error or handle failure
            Console.WriteLine($"Failed to index bug report: {response.DebugInformation}");
        }
    }

    public async Task<IEnumerable<BugReportDto>> SearchBugReportsAsync(string query)
    {
        var response = await _client.SearchAsync<BugReportDto>(s => s
            .Indices(IndexName)
            .Query(q => q
                .MultiMatch(m => m
                    .Fields(new[] { "title", "description" })
                    .Query(query)
                )
            )
        );

        if (!response.IsValidResponse)
        {
            Console.WriteLine($"Failed to search bug reports: {response.DebugInformation}");
            return Enumerable.Empty<BugReportDto>();
        }

        return response.Documents;
    }
}
