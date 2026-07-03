namespace CorpWiki.Domain.Entities;

public class WeeklyActivityPoint
{
    public string DayLabel { get; set; } = string.Empty;
    public int ArticlesViewed { get; set; }
    public int ArticlesCreated { get; set; }
}

public class StatsSnapshot
{
    public int TotalArticles { get; set; }
    public int TotalCategories { get; set; }
    public int TotalTags { get; set; }
    public int TotalMediaFiles { get; set; }
    public int TotalAuthors { get; set; }
    public int TotalViews { get; set; }
    public int FeaturedArticles { get; set; }
    public List<WeeklyActivityPoint> WeeklyActivity { get; set; } = new();
}
