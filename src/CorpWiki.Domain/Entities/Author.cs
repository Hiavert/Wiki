namespace CorpWiki.Domain.Entities;

public class Author
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AvatarColorFrom { get; set; } = "#6366f1";
    public string AvatarColorTo { get; set; } = "#8b5cf6";
    public string Bio { get; set; } = string.Empty;
    public int ArticlesCount { get; set; }
    public DateTime JoinedAt { get; set; }
    public List<string> Badges { get; set; } = new();
}
