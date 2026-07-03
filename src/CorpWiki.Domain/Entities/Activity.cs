namespace CorpWiki.Domain.Entities;

public class NewsItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public string Icon { get; set; } = "megaphone";
}

public enum ActivityType
{
    ArticleCreated,
    ArticleUpdated,
    CommentAdded,
    FileUploaded,
    CategoryCreated
}

public class ActivityItem
{
    public Guid Id { get; set; }
    public ActivityType Type { get; set; }
    public Guid AuthorId { get; set; }
    public Guid? RelatedArticleId { get; set; }
    public Guid? RelatedMediaId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}

public class HistoryEntry
{
    public Guid Id { get; set; }
    public Guid ArticleId { get; set; }
    public DateTime VisitedAt { get; set; }
}

public class FavoriteEntry
{
    public Guid Id { get; set; }
    public Guid ArticleId { get; set; }
    public DateTime AddedAt { get; set; }
}
