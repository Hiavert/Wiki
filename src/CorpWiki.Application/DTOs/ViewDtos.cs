using CorpWiki.Domain.Entities;

namespace CorpWiki.Application.DTOs;

/// <summary>
/// Vista combinada de un artículo + su autor + su categoría, lista para
/// pintar en ArticleCard sin que cada página tenga que resolver relaciones.
/// </summary>
public class ArticleCardDto
{
    public Article Article { get; set; } = default!;
    public Author Author { get; set; } = default!;
    public Category Category { get; set; } = default!;
    public List<Tag> Tags { get; set; } = new();
}

public class SearchResultDto
{
    public string Type { get; set; } = "article"; // article | media | tag | author | category
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Icon { get; set; } = "file-text";
    public string Url { get; set; } = "/";
}

public class StatCardDto
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Icon { get; set; } = "bar-chart-3";
    public string AccentColor { get; set; } = "#6366f1";
    public double? TrendPercent { get; set; } // positivo o negativo, null = sin tendencia
}
