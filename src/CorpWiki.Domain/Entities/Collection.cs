namespace CorpWiki.Domain.Entities;

public class Collection
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string Icon { get; set; } = "library";
    public List<Guid> ArticleIds { get; set; } = new();
    public bool IsFeatured { get; set; }
}
