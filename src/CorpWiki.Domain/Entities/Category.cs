namespace CorpWiki.Domain.Entities;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = "folder"; // nombre de icono Lucide
    public string Color { get; set; } = "#6366f1";
    public Guid? ParentCategoryId { get; set; }
    public int ArticlesCount { get; set; }
    public bool IsFeatured { get; set; }
}
