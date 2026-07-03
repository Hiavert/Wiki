using CorpWiki.Application.DTOs;
using CorpWiki.Application.Interfaces;

namespace CorpWiki.Application.Services;

/// <summary>Filtros activos en la página /buscar y en el Command Palette.</summary>
public class SearchFilters
{
    public List<string> Types { get; set; } = new();
    public string SortBy { get; set; } = "relevance";
}

/// <summary>Resultado de una ejecución de búsqueda.</summary>
public class SearchQueryResult
{
    public string Query { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public List<SearchResultDto> Results { get; set; } = new();
}

/// <summary>
/// SearchService: Scoped = una instancia por circuito de Blazor Server, así
/// el historial y la frecuencia de búsquedas son personales y no se
/// comparten entre usuarios. Delega la búsqueda cruda en IWikiDataService.
/// </summary>
public class SearchService
{
    private readonly IWikiDataService _data;
    private readonly List<string> _history = new();
    private readonly Dictionary<string, int> _frequency = new(StringComparer.OrdinalIgnoreCase);

    private static readonly string[] DefaultSuggestionsList =
    {
        "VPN", "Onboarding", "Políticas de seguridad", "Reembolsos", "Vacaciones", "Correo corporativo"
    };

    public SearchService(IWikiDataService data)
    {
        _data = data;
    }

    public IReadOnlyList<string> History => _history;

    public SearchQueryResult Execute(string? query, SearchFilters filters)
    {
        query = (query ?? string.Empty).Trim();

        var results = string.IsNullOrWhiteSpace(query)
            ? new List<SearchResultDto>()
            : _data.Search(query, 100).ToList();

        if (filters.Types.Count > 0)
        {
            results = results.Where(r => filters.Types.Contains(r.Type)).ToList();
        }

        results = filters.SortBy switch
        {
            "az" => results.OrderBy(r => r.Title, StringComparer.OrdinalIgnoreCase).ToList(),
            "type" => results.OrderBy(r => r.Type, StringComparer.OrdinalIgnoreCase)
                              .ThenBy(r => r.Title, StringComparer.OrdinalIgnoreCase).ToList(),
            _ => results
        };

        if (!string.IsNullOrWhiteSpace(query))
        {
            RegisterHistory(query);
        }

        return new SearchQueryResult
        {
            Query = query,
            TotalCount = results.Count,
            Results = results
        };
    }

    private void RegisterHistory(string query)
    {
        _history.RemoveAll(h => string.Equals(h, query, StringComparison.OrdinalIgnoreCase));
        _history.Insert(0, query);
        if (_history.Count > 10) _history.RemoveAt(_history.Count - 1);

        _frequency[query] = _frequency.GetValueOrDefault(query) + 1;
    }

    public void ClearHistory() => _history.Clear();

    public IReadOnlyList<string> FrequentSearches() =>
        _frequency.OrderByDescending(kv => kv.Value)
                  .Select(kv => kv.Key)
                  .Take(6)
                  .ToList();

    public IReadOnlyList<string> DefaultSuggestions() => DefaultSuggestionsList;
}
