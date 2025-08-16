using ECommerceApp.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Nest;

namespace ECommerceApp.Infrastructure.Services;

public class ElasticSearchService : ISearchService
{
    private readonly IElasticClient _elasticClient;
    private readonly ILogger<ElasticSearchService> _logger;

    public ElasticSearchService(IConfiguration configuration, ILogger<ElasticSearchService> logger)
    {
        _logger = logger;

        var connectionString = configuration.GetConnectionString("ElasticSearch") ?? "http://localhost:9200";
        var settings = new ConnectionSettings(new Uri(connectionString))
            .DefaultIndex("ecommerce")
            .DisableDirectStreaming();

        _elasticClient = new ElasticClient(settings);

        // Test connection
        var pingResponse = _elasticClient.Ping();
        if (!pingResponse.IsValid)
        {
            _logger.LogWarning("Không thể kết nối ElasticSearch: {Error}", pingResponse.OriginalException?.Message);
        }
    }

    public async Task<IEnumerable<T>> SearchAsync<T>(string index, string searchTerm) where T : class
    {
        try
        {
            var searchResponse = await _elasticClient.SearchAsync<T>(s => s
                .Index(index)
                .Query(q => q
                    .QueryString(qs => qs
                        .Query(searchTerm)
                        .DefaultOperator(Operator.And)
                    )
                )
                .Size(100)
            );

            if (!searchResponse.IsValid)
            {
                _logger.LogError("ElasticSearch query failed: {Error}", searchResponse.OriginalException?.Message);
                return Enumerable.Empty<T>();
            }

            return searchResponse.Documents;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching in ElasticSearch for term: {SearchTerm}", searchTerm);
            return Enumerable.Empty<T>();
        }
    }

    public async Task IndexDocumentAsync<T>(string index, string id, T document) where T : class
    {
        try
        {
            var indexResponse = await _elasticClient.IndexAsync(document, idx => idx
                .Index(index)
                .Id(id)
                .Refresh(Elasticsearch.Net.Refresh.WaitFor)
            );

            if (!indexResponse.IsValid)
            {
                _logger.LogError("Failed to index document: {Error}", indexResponse.OriginalException?.Message);
            }
            else
            {
                _logger.LogInformation("Document indexed successfully: {Id}", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing document: {Id}", id);
        }
    }

    public async Task DeleteDocumentAsync(string index, string id)
    {
        try
        {
            var deleteResponse = await _elasticClient.DeleteAsync<object>(id, d => d
                .Index(index)
                .Refresh(Elasticsearch.Net.Refresh.WaitFor)
            );

            if (!deleteResponse.IsValid)
            {
                _logger.LogError("Failed to delete document: {Error}", deleteResponse.OriginalException?.Message);
            }
            else
            {
                _logger.LogInformation("Document deleted successfully: {Id}", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document: {Id}", id);
        }
    }
}
