namespace CorpWiki.Domain.Entities;

public class ArticleVersion
{
    public Guid Id { get; set; }
    public Guid ArticleId { get; set; }
    public string VersionLabel { get; set; } = "v1.0";
    public Guid EditedByAuthorId { get; set; }
    public DateTime EditedAt { get; set; }
    public string ChangeSummary { get; set; } = string.Empty;
}
