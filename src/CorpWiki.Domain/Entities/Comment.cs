namespace CorpWiki.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public Guid ArticleId { get; set; }
    public Guid AuthorId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Likes { get; set; }
    public Guid? ParentCommentId { get; set; }
}
