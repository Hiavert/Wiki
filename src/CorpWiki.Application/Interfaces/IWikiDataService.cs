using CorpWiki.Application.DTOs;
using CorpWiki.Domain.Entities;

namespace CorpWiki.Application.Interfaces;

/// <summary>
/// Contrato del servicio de datos de la Wiki. En esta fase está respaldado
/// por Mock Data (CorpWiki.Infrastructure.MockData.MockWikiDataService).
/// Cuando exista una API/Base de Datos real, se reemplaza la implementación
/// registrada en Program.cs sin tocar ninguna página de la UI.
/// </summary>
public interface IWikiDataService
{
    // ---------- Artículos ----------
    IReadOnlyList<Article> GetArticles();
    Article? GetArticleById(Guid id);
    Article? GetArticleBySlug(string slug);
    IReadOnlyList<Article> GetArticlesByCategory(Guid categoryId);
    IReadOnlyList<Article> GetArticlesByTag(Guid tagId);
    IReadOnlyList<Article> GetArticlesByAuthor(Guid authorId);
    IReadOnlyList<Article> GetFeaturedArticles(int count = 6);
    IReadOnlyList<Article> GetRecentArticles(int count = 8);
    IReadOnlyList<Article> GetPopularArticles(int count = 8);
    IReadOnlyList<Article> GetRelatedArticles(Guid articleId);

    ArticleCardDto ToCardDto(Article article);
    IReadOnlyList<ArticleCardDto> ToCardDtos(IEnumerable<Article> articles);

    // ---------- Categorías ----------
    IReadOnlyList<Category> GetCategories();
    Category? GetCategoryById(Guid id);
    Category? GetCategoryBySlug(string slug);
    IReadOnlyList<Category> GetFeaturedCategories(int count = 8);

    // ---------- Etiquetas ----------
    IReadOnlyList<Tag> GetTags();
    Tag? GetTagById(Guid id);
    Tag? GetTagBySlug(string slug);
    IReadOnlyList<Tag> GetPopularTags(int count = 30);

    // ---------- Autores ----------
    IReadOnlyList<Author> GetAuthors();
    Author? GetAuthorById(Guid id);

    // ---------- Multimedia ----------
    IReadOnlyList<MediaFile> GetMediaFiles();
    MediaFile? GetMediaFileById(Guid id);
    IReadOnlyList<MediaFile> GetMediaFilesByType(MediaType type);

    // ---------- Comentarios ----------
    IReadOnlyList<Comment> GetCommentsByArticle(Guid articleId);

    // ---------- Colecciones ----------
    IReadOnlyList<Collection> GetCollections();
    Collection? GetCollectionBySlug(string slug);
    IReadOnlyList<Collection> GetFeaturedCollections(int count = 6);

    // ---------- Noticias / Actividad / Historial / Favoritos ----------
    IReadOnlyList<NewsItem> GetNews(int count = 5);
    IReadOnlyList<ActivityItem> GetRecentActivity(int count = 20);
    IReadOnlyList<Article> GetHistoryArticles(int count = 20);
    IReadOnlyList<Article> GetFavoriteArticles();

    // ---------- Estadísticas ----------
    StatsSnapshot GetStats();

    // ---------- Búsqueda ----------
    IReadOnlyList<SearchResultDto> Search(string query, int maxResults = 20);

    // ---------- Creación ----------
    // Habilitan el flujo "Nueva Categoría" / "Nuevo Artículo" pedido en la
    // auditoría de UI. Devuelven la entidad creada (con Id y Slug ya
    // asignados) para poder redirigir o refrescar el listado.
    Category CreateCategory(string name, string description, string icon, string color);

    Article CreateArticle(
        string title,
        string summary,
        Guid categoryId,
        Guid authorId,
        IEnumerable<Guid> tagIds,
        string coverImageUrl = "",
        bool isFeatured = false,
        ArticleStatus status = ArticleStatus.Draft);
}
