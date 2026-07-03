namespace CorpWiki.Domain.Entities;

public enum ArticleStatus
{
    Published,
    Draft,
    InReview
}

public class Article
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;

    public Guid CategoryId { get; set; }
    public Guid AuthorId { get; set; }
    public List<Guid> TagIds { get; set; } = new();
    public List<Guid> RelatedArticleIds { get; set; } = new();
    public List<Guid> AttachmentMediaIds { get; set; } = new();

    public List<ArticleContentBlock> Content { get; set; } = new();
    public List<ArticleVersion> Versions { get; set; } = new();

    public ArticleStatus Status { get; set; } = ArticleStatus.Published;
    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int ReadingTimeMinutes { get; set; }
    public int ViewCount { get; set; }
    public double Rating { get; set; } // 0.0 - 5.0
    public int RatingCount { get; set; }
}
