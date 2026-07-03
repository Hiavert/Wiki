using CorpWiki.Application.DTOs;
using CorpWiki.Application.Interfaces;
using CorpWiki.Domain.Entities;
using CorpWiki.Infrastructure.MockData.Seed;

namespace CorpWiki.Infrastructure.MockData;

public class MockWikiDataService : IWikiDataService
{
    private readonly Random _rng = new(42);
    private readonly List<Category>    _categories  = new();
    private readonly List<Tag>         _tags        = new();
    private readonly List<Author>      _authors     = new();
    private readonly List<Article>     _articles    = new();
    private readonly List<MediaFile>   _media       = new();
    private readonly List<Comment>     _comments    = new();
    private readonly List<Collection>  _collections = new();
    private readonly List<NewsItem>    _news        = new();
    private readonly List<ActivityItem> _activity   = new();
    private readonly List<HistoryEntry>  _history   = new();
    private readonly List<FavoriteEntry> _favorites = new();

    public MockWikiDataService()
    {
        GenerateAuthors();
        GenerateCategories();
        GenerateTags();
        GenerateMediaFiles();
        GenerateArticles();
        GenerateComments();
        GenerateCollections();
        GenerateNews();
        GenerateActivity();
        GenerateHistoryAndFavorites();
        RecalculateCounters();
    }

    // ─────────────────────────────────────────────────────────────────
    // GENERACIÓN
    // ─────────────────────────────────────────────────────────────────

    private void GenerateAuthors()
    {
        // Paleta de avatares en rojo corporativo y grises oscuros
        var gradients = new[]
        {
            ("#C41230","#8B0E25"), ("#8B0E25","#5C0919"), ("#1A2E4A","#0D1E30"),
            ("#2D3A5C","#1A2440"), ("#3A3A3A","#1A1A1A"), ("#5C1A2D","#3A0F1C"),
            ("#1A3A4A","#0D1E27"), ("#4A2D1A","#2D1A0D")
        };
        var badges = new[] { "Referente Técnico", "Mentor de Equipo", "Early Adopter", "Documentador", "Revisor" };

        for (int i = 0; i < SeedData.Authors.Length; i++)
        {
            var (name, role, dept) = SeedData.Authors[i];
            var (from, to) = gradients[i % gradients.Length];
            var parts = name.Split(' ');
            var initials = $"{parts[0][0]}{parts[^1][0]}";

            _authors.Add(new Author
            {
                Id = Guid.NewGuid(),
                FullName = name,
                Initials = initials.ToUpperInvariant(),
                Role = role,
                Department = dept,
                AvatarColorFrom = from,
                AvatarColorTo = to,
                Bio = $"{role} del equipo de {dept}. Contribuidor activo a la documentación técnica interna del banco.",
                JoinedAt = DateTime.UtcNow.AddDays(-_rng.Next(180, 1800)),
                Badges = badges.OrderBy(_ => _rng.Next()).Take(_rng.Next(0, 3)).ToList()
            });
        }
    }

    private void GenerateCategories()
    {
        for (int i = 0; i < SeedData.CategoryDefinitions.Length; i++)
        {
            var name = SeedData.CategoryDefinitions[i];
            _categories.Add(new Category
            {
                Id = Guid.NewGuid(),
                Name = name,
                Slug = Slugify(name),
                Description = $"Documentación técnica sobre {name.ToLowerInvariant()} utilizada por los equipos internos del banco.",
                Icon = SeedData.CategoryIcons[i % SeedData.CategoryIcons.Length],
                Color = SeedData.CategoryColors[i % SeedData.CategoryColors.Length],
                IsFeatured = i < 6
            });
        }
    }

    private void GenerateTags()
    {
        foreach (var word in SeedData.TagWords.Distinct())
        {
            _tags.Add(new Tag { Id = Guid.NewGuid(), Name = word, Slug = Slugify(word), UsageCount = 0 });
        }
    }

    private void GenerateMediaFiles()
    {
        var types = Enum.GetValues<MediaType>();
        for (int i = 0; i < 220; i++)
        {
            var type = types[_rng.Next(types.Length)];
            var baseName = SeedData.MediaBaseNames[_rng.Next(SeedData.MediaBaseNames.Length)];
            var ext = type switch
            {
                MediaType.Image       => "png",
                MediaType.Video       => "mp4",
                MediaType.Pdf         => "pdf",
                MediaType.Word        => "docx",
                MediaType.Excel       => "xlsx",
                MediaType.PowerPoint  => "pptx",
                MediaType.Audio       => "mp3",
                MediaType.Gif         => "gif",
                MediaType.Svg         => "svg",
                MediaType.Zip         => "zip",
                _                     => "bin"
            };

            _media.Add(new MediaFile
            {
                Id = Guid.NewGuid(),
                FileName = $"{baseName}-{i:D3}.{ext}",
                Type = type,
                ThumbnailUrl = string.Empty,   // Sin URLs externas — MediaThumb genera el placeholder.
                SizeInBytes = _rng.Next(30, 1500) * 1024L * (type is MediaType.Video or MediaType.Zip ? _rng.Next(2, 30) : 1),
                AuthorId = _authors[_rng.Next(_authors.Count)].Id,
                UploadedAt = DateTime.UtcNow.AddDays(-_rng.Next(1, 400)),
                CategoryId = _categories[_rng.Next(_categories.Count)].Id,
                Tags = _tags.OrderBy(_ => _rng.Next()).Take(_rng.Next(1, 4)).Select(t => t.Name).ToList()
            });
        }
    }

    private void GenerateArticles()
    {
        var topics = SeedData.ArticleTopicPool.ToList();

        for (int i = 0; i < 120; i++)
        {
            var baseTopic = topics[i % topics.Count];
            var template = SeedData.ArticleTopicTemplates[_rng.Next(SeedData.ArticleTopicTemplates.Length)];
            var title = template == "{0}" ? baseTopic : string.Format(template, baseTopic);

            var category = _categories[_rng.Next(_categories.Count)];
            var author   = _authors[_rng.Next(_authors.Count)];
            var createdAt = DateTime.UtcNow.AddDays(-_rng.Next(1, 720));
            var updatedAt = createdAt.AddDays(_rng.Next(0, 180));
            var tagIds    = _tags.OrderBy(_ => _rng.Next()).Take(_rng.Next(2, 6)).Select(t => t.Id).ToList();
            var attachments = _media.OrderBy(_ => _rng.Next()).Take(_rng.Next(1, 4)).ToList();

            var article = new Article
            {
                Id = Guid.NewGuid(),
                Title = title,
                Slug = Slugify($"{title}-{i}"),
                Summary = $"Documentación técnica sobre {baseTopic.ToLowerInvariant()}, orientada a los equipos de {category.Name} del banco. Incluye procedimientos, ejemplos y mejores prácticas validadas internamente.",
                CoverImageUrl = string.Empty,     // Sin URLs externas — CoverPlaceholder genera el SVG.
                CategoryId = category.Id,
                AuthorId = author.Id,
                TagIds = tagIds,
                AttachmentMediaIds = attachments.Select(m => m.Id).ToList(),
                Status = ArticleStatus.Published,
                IsFeatured = _rng.NextDouble() < 0.10,
                CreatedAt = createdAt,
                UpdatedAt = updatedAt,
                ReadingTimeMinutes = _rng.Next(3, 20),
                ViewCount = _rng.Next(15, 6000),
                Rating = Math.Round(3.4 + _rng.NextDouble() * 1.6, 1),
                RatingCount = _rng.Next(2, 180),
                Content = BuildContentBlocks(title, baseTopic, category.Name, attachments)
            };

            article.Versions.Add(new ArticleVersion
            {
                Id = Guid.NewGuid(), ArticleId = article.Id, VersionLabel = "v1.0",
                EditedByAuthorId = author.Id, EditedAt = createdAt,
                ChangeSummary = "Publicación inicial del documento."
            });
            if (updatedAt > createdAt.AddDays(10))
            {
                article.Versions.Add(new ArticleVersion
                {
                    Id = Guid.NewGuid(), ArticleId = article.Id, VersionLabel = "v1.1",
                    EditedByAuthorId = _authors[_rng.Next(_authors.Count)].Id,
                    EditedAt = updatedAt, ChangeSummary = "Actualización de procedimientos y corrección de ejemplos."
                });
            }
            _articles.Add(article);
        }

        foreach (var article in _articles)
        {
            article.RelatedArticleIds = _articles
                .Where(a => a.Id != article.Id && a.CategoryId == article.CategoryId)
                .OrderBy(_ => _rng.Next()).Take(_rng.Next(2, 5)).Select(a => a.Id).ToList();
        }
    }

    private List<ArticleContentBlock> BuildContentBlocks(string title, string topic, string category, List<MediaFile> attachments)
    {
        int order = 0;
        var slug = Slugify(title);
        var blocks = new List<ArticleContentBlock>
        {
            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Paragraph,
                Text = $"Este documento describe el procedimiento y las consideraciones técnicas para {topic.ToLowerInvariant()} en el contexto del banco. Aplica a todos los equipos del área de {category}." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.CalloutNote,
                Text = "Este documento es de uso interno exclusivo. No debe compartirse fuera de los equipos autorizados del área de Tecnología." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Heading, Meta = "2", Text = "Contexto y alcance" },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Paragraph,
                Text = $"El presente estándar fue definido por el equipo de {category} como parte del proceso de estandarización de prácticas internas. Se aplica a todos los proyectos que involucren {topic.ToLowerInvariant()}." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Quote,
                Text = "La documentación técnica rigurosa es la base de la operación confiable de los sistemas financieros." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Heading, Meta = "2", Text = "Procedimiento" },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Paragraph,
                Text = "Siga los pasos indicados a continuación de manera secuencial. Ante cualquier desviación, detenga el proceso y contacte al referente técnico del equipo." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Code, Meta = "csharp",
                Text = $"// Ejemplo de implementación: {topic}\n// Validado en ambientes DEV y QA del banco\npublic class {Pascalize(topic)}Service\n{{\n    private readonly ILogger<{Pascalize(topic)}Service> _logger;\n\n    public {Pascalize(topic)}Service(ILogger<{Pascalize(topic)}Service> logger)\n    {{\n        _logger = logger;\n    }}\n\n    public async Task EjecutarAsync()\n    {{\n        _logger.LogInformation(\"Iniciando proceso: {topic}\");\n        // Implementar lógica aquí\n        await Task.CompletedTask;\n    }}\n}}" },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.CalloutWarning,
                Text = "Validar en ambiente QA antes de ejecutar en producción. Todo despliegue requiere aprobación del líder técnico y del equipo de certificación." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Heading, Meta = "2", Text = "Ambientes" },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Table,
                TableRows = new List<List<string>>
                {
                    new() { "Ambiente", "URL Base", "Acceso", "Estado" },
                    new() { "DEV",  "http://dev.interno/",  "Equipo Desarrollo", "Disponible" },
                    new() { "QA",   "http://qa.interno/",   "QA + Desarrollo",   "Disponible" },
                    new() { "UAT",  "http://uat.interno/",  "Negocio + TI",      "Controlado" },
                    new() { "PROD", "http://prod.interno/", "Solo operaciones",  "Restringido" }
                }},

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Heading, Meta = "2", Text = "Diagrama de referencia" },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Gallery,
                Urls = new List<string> { string.Empty, string.Empty, string.Empty } },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Heading, Meta = "2", Text = "Video tutorial" },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.Video,
                Text = $"Tutorial: {topic}",
                Urls = new List<string> { string.Empty } },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.CalloutDanger,
                Text = "No almacene credenciales, contraseñas ni datos sensibles en el código fuente ni en esta documentación." },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.ExternalLink,
                Text = "Documentación técnica oficial de referencia (Repositorio interno Gitea)",
                Urls = new List<string> { "http://gitea.interno/" } },

            new() { Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.CalloutNote,
                Text = "Si detecta información desactualizada, notifique al autor para su revisión." }
        };

        var doc = attachments.FirstOrDefault(m => m.Type is MediaType.Pdf or MediaType.Word or MediaType.Excel);
        if (doc is not null)
        {
            blocks.Add(new ArticleContentBlock
            {
                Id = Guid.NewGuid(), Order = order++, Type = ContentBlockType.FileAttachment,
                Text = doc.FileName, Meta = doc.Type.ToString(),
                Urls = new List<string> { "#", doc.SizeLabel }
            });
        }

        return blocks;
    }

    private void GenerateComments()
    {
        var phrases = new[]
        {
            "Procedimiento validado, funcionó en QA sin inconvenientes.",
            "¿Este estándar aplica también al ambiente de contingencia?",
            "Muy clara la sección de ambientes, ayuda bastante al equipo.",
            "Faltaría agregar el paso de notificación al equipo de DBA.",
            "Aplicamos este procedimiento en el último release sin problemas.",
            "¿Cuándo se actualiza la versión para .NET 9?",
            "Excelente documentación, la compartí con el equipo de infraestructura."
        };

        foreach (var article in _articles.OrderBy(_ => _rng.Next()).Take(80))
        {
            for (int c = 0; c < _rng.Next(1, 4); c++)
            {
                _comments.Add(new Comment
                {
                    Id = Guid.NewGuid(), ArticleId = article.Id,
                    AuthorId = _authors[_rng.Next(_authors.Count)].Id,
                    Content = phrases[_rng.Next(phrases.Length)],
                    CreatedAt = article.UpdatedAt.AddDays(_rng.Next(0, 60)),
                    Likes = _rng.Next(0, 18)
                });
            }
        }
    }

    private void GenerateCollections()
    {
        var defs = new[]
        {
            ("Estándares .NET",         "code-2",        "#C41230", "#8B0E25"),
            ("Guías DevOps",            "infinity",      "#1A4A2E", "#0D2E1A"),
            ("Seguridad y Compliance",  "shield-check",  "#5C1A2D", "#3A0F1C"),
            ("Core Bancario",           "database",      "#8B0E25", "#5C0919"),
            ("Certificación y QA",      "check-circle",  "#1A3A4A", "#0D1E27"),
            ("Infraestructura",         "server",        "#1A2E4A", "#0D1E30"),
            ("APIs y Microservicios",   "file-json",     "#2D3A5C", "#1A2440"),
            ("Soporte Técnico",         "headset",       "#3A3A3A", "#1A1A1A"),
            ("Frontend Blazor",         "monitor",       "#4A2D1A", "#2D1A0D"),
            ("Bases de Datos",          "database",      "#1A3040", "#0D1E27"),
        };

        foreach (var (name, icon, from, to) in defs)
        {
            var relatedCat = _categories.FirstOrDefault(c =>
                name.Contains(c.Name.Split(' ')[0], StringComparison.OrdinalIgnoreCase))
                ?? _categories[_rng.Next(_categories.Count)];

            var articleIds = _articles
                .Where(a => a.CategoryId == relatedCat.Id)
                .Select(a => a.Id)
                .Concat(_articles.OrderBy(_ => _rng.Next()).Take(4).Select(a => a.Id))
                .Distinct().Take(_rng.Next(6, 14)).ToList();

            _collections.Add(new Collection
            {
                Id = Guid.NewGuid(), Name = name, Slug = Slugify(name),
                Description = $"Colección de documentación técnica sobre {name.ToLowerInvariant()} para los equipos del banco.",
                CoverImageUrl = string.Empty,
                Icon = icon, ArticleIds = articleIds,
                IsFeatured = _rng.NextDouble() < 0.6
            });
        }
    }

    private void GenerateNews()
    {
        for (int i = 0; i < 12; i++)
        {
            var template = SeedData.NewsTemplates[_rng.Next(SeedData.NewsTemplates.Length)];
            var topic = SeedData.ArticleTopicPool[_rng.Next(SeedData.ArticleTopicPool.Length)];
            _news.Add(new NewsItem
            {
                Id = Guid.NewGuid(),
                Title = string.Format(template, topic),
                Summary = $"Actualización técnica relacionada con {topic.ToLowerInvariant()}.",
                PublishedAt = DateTime.UtcNow.AddDays(-_rng.Next(0, 30)),
                Icon = i % 3 == 0 ? "megaphone" : i % 3 == 1 ? "bell-ring" : "info"
            });
        }
    }

    private void GenerateActivity()
    {
        var types = Enum.GetValues<ActivityType>();
        for (int i = 0; i < 60; i++)
        {
            var type   = types[_rng.Next(types.Length)];
            var author = _authors[_rng.Next(_authors.Count)];
            var relArt = (type is ActivityType.ArticleCreated or ActivityType.ArticleUpdated or ActivityType.CommentAdded)
                ? _articles[_rng.Next(_articles.Count)] : null;
            var relMedia = type == ActivityType.FileUploaded ? _media[_rng.Next(_media.Count)] : null;

            var desc = type switch
            {
                ActivityType.ArticleCreated  => $"{author.FullName} publicó \"{relArt!.Title}\"",
                ActivityType.ArticleUpdated  => $"{author.FullName} actualizó \"{relArt!.Title}\"",
                ActivityType.CommentAdded    => $"{author.FullName} comentó en \"{relArt!.Title}\"",
                ActivityType.FileUploaded    => $"{author.FullName} subió \"{relMedia!.FileName}\"",
                ActivityType.CategoryCreated => $"{author.FullName} creó una nueva categoría",
                _                            => $"{author.FullName} realizó una acción en Wiki"
            };

            _activity.Add(new ActivityItem
            {
                Id = Guid.NewGuid(), Type = type, AuthorId = author.Id,
                RelatedArticleId = relArt?.Id, RelatedMediaId = relMedia?.Id,
                Description = desc, OccurredAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 720))
            });
        }
    }

    private void GenerateHistoryAndFavorites()
    {
        foreach (var a in _articles.OrderBy(_ => _rng.Next()).Take(25))
            _history.Add(new HistoryEntry { Id = Guid.NewGuid(), ArticleId = a.Id, VisitedAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 480)) });

        foreach (var a in _articles.OrderBy(_ => _rng.Next()).Take(15))
            _favorites.Add(new FavoriteEntry { Id = Guid.NewGuid(), ArticleId = a.Id, AddedAt = DateTime.UtcNow.AddDays(-_rng.Next(1, 60)) });
    }

    private void RecalculateCounters()
    {
        foreach (var c in _categories) c.ArticlesCount = _articles.Count(a => a.CategoryId == c.Id);
        foreach (var t in _tags)       t.UsageCount    = _articles.Count(a => a.TagIds.Contains(t.Id));
        foreach (var a in _authors)    a.ArticlesCount  = _articles.Count(x => x.AuthorId == a.Id);
    }

    // ─────────────────────────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────────────────────────

    private static string Slugify(string v)
    {
        var s = v.ToLowerInvariant()
            .Replace("á","a").Replace("é","e").Replace("í","i").Replace("ó","o").Replace("ú","u")
            .Replace("ñ","n").Replace("#","sharp").Replace("/","-").Replace(".","-");
        var chars = s.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }

    private static string Pascalize(string v)
    {
        var words = v.Split([' ', '-', '_', '.', '/'], StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(words.Select(w => char.ToUpperInvariant(w[0]) + (w.Length > 1 ? w[1..] : "")));
    }

    // ─────────────────────────────────────────────────────────────────
    // IWikiDataService — Artículos
    // ─────────────────────────────────────────────────────────────────

    public IReadOnlyList<Article> GetArticles()                       => _articles;
    public Article? GetArticleById(Guid id)                           => _articles.FirstOrDefault(a => a.Id == id);
    public Article? GetArticleBySlug(string slug)                     => _articles.FirstOrDefault(a => a.Slug == slug);
    public IReadOnlyList<Article> GetArticlesByCategory(Guid id)      => _articles.Where(a => a.CategoryId == id).OrderByDescending(a => a.UpdatedAt).ToList();
    public IReadOnlyList<Article> GetArticlesByTag(Guid id)           => _articles.Where(a => a.TagIds.Contains(id)).OrderByDescending(a => a.UpdatedAt).ToList();
    public IReadOnlyList<Article> GetArticlesByAuthor(Guid id)        => _articles.Where(a => a.AuthorId == id).OrderByDescending(a => a.UpdatedAt).ToList();
    public IReadOnlyList<Article> GetFeaturedArticles(int count = 6)  => _articles.Where(a => a.IsFeatured).OrderByDescending(a => a.UpdatedAt).Take(count).ToList();
    public IReadOnlyList<Article> GetRecentArticles(int count = 8)    => _articles.OrderByDescending(a => a.UpdatedAt).Take(count).ToList();
    public IReadOnlyList<Article> GetPopularArticles(int count = 8)   => _articles.OrderByDescending(a => a.ViewCount).Take(count).ToList();
    public IReadOnlyList<Article> GetRelatedArticles(Guid id)         => (_articles.FirstOrDefault(a => a.Id == id)?.RelatedArticleIds ?? []).Select(GetArticleById).Where(a => a != null).Select(a => a!).ToList();

    public ArticleCardDto ToCardDto(Article article) => new()
    {
        Article  = article,
        Author   = GetAuthorById(article.AuthorId)   ?? _authors[0],
        Category = GetCategoryById(article.CategoryId) ?? _categories[0],
        Tags     = article.TagIds.Select(GetTagById).Where(t => t != null).Select(t => t!).ToList()
    };
    public IReadOnlyList<ArticleCardDto> ToCardDtos(IEnumerable<Article> articles) => articles.Select(ToCardDto).ToList();

    // ─────────────────────────────────────────────────────────────────
    // Categorías / Tags / Autores
    // ─────────────────────────────────────────────────────────────────

    public IReadOnlyList<Category> GetCategories()                    => _categories;
    public Category? GetCategoryById(Guid id)                         => _categories.FirstOrDefault(c => c.Id == id);
    public Category? GetCategoryBySlug(string slug)                   => _categories.FirstOrDefault(c => c.Slug == slug);
    public IReadOnlyList<Category> GetFeaturedCategories(int n = 8)   => _categories.Where(c => c.IsFeatured).Take(n).ToList();

    public IReadOnlyList<Tag> GetTags()                               => _tags;
    public Tag? GetTagById(Guid id)                                   => _tags.FirstOrDefault(t => t.Id == id);
    public Tag? GetTagBySlug(string slug)                             => _tags.FirstOrDefault(t => t.Slug == slug);
    public IReadOnlyList<Tag> GetPopularTags(int n = 30)              => _tags.OrderByDescending(t => t.UsageCount).Take(n).ToList();

    public IReadOnlyList<Author> GetAuthors()                         => _authors;
    public Author? GetAuthorById(Guid id)                             => _authors.FirstOrDefault(a => a.Id == id);

    // ─────────────────────────────────────────────────────────────────
    // Multimedia / Comentarios / Colecciones
    // ─────────────────────────────────────────────────────────────────

    public IReadOnlyList<MediaFile> GetMediaFiles()                   => _media;
    public MediaFile? GetMediaFileById(Guid id)                       => _media.FirstOrDefault(m => m.Id == id);
    public IReadOnlyList<MediaFile> GetMediaFilesByType(MediaType t)  => _media.Where(m => m.Type == t).ToList();

    public IReadOnlyList<Comment> GetCommentsByArticle(Guid id)       => _comments.Where(c => c.ArticleId == id).OrderByDescending(c => c.CreatedAt).ToList();

    public IReadOnlyList<Collection> GetCollections()                 => _collections;
    public Collection? GetCollectionBySlug(string slug)               => _collections.FirstOrDefault(c => c.Slug == slug);
    public IReadOnlyList<Collection> GetFeaturedCollections(int n=6)  => _collections.Where(c => c.IsFeatured).Take(n).ToList();

    // ─────────────────────────────────────────────────────────────────
    // Noticias / Actividad / Historial / Favoritos
    // ─────────────────────────────────────────────────────────────────

    public IReadOnlyList<NewsItem> GetNews(int n = 5)                 => _news.OrderByDescending(x => x.PublishedAt).Take(n).ToList();
    public IReadOnlyList<ActivityItem> GetRecentActivity(int n = 20)  => _activity.OrderByDescending(x => x.OccurredAt).Take(n).ToList();
    public IReadOnlyList<Article> GetHistoryArticles(int n = 20)      => _history.OrderByDescending(h => h.VisitedAt).Take(n).Select(h => GetArticleById(h.ArticleId)).Where(a => a != null).Select(a => a!).ToList();
    public IReadOnlyList<Article> GetFavoriteArticles()               => _favorites.OrderByDescending(f => f.AddedAt).Select(f => GetArticleById(f.ArticleId)).Where(a => a != null).Select(a => a!).ToList();

    // ─────────────────────────────────────────────────────────────────
    // Estadísticas
    // ─────────────────────────────────────────────────────────────────

    public StatsSnapshot GetStats()
    {
        var days = new[] { "Lun","Mar","Mié","Jue","Vie","Sáb","Dom" };
        return new StatsSnapshot
        {
            TotalArticles    = _articles.Count,
            TotalCategories  = _categories.Count,
            TotalTags        = _tags.Count,
            TotalMediaFiles  = _media.Count,
            TotalAuthors     = _authors.Count,
            TotalViews       = _articles.Sum(a => a.ViewCount),
            FeaturedArticles = _articles.Count(a => a.IsFeatured),
            WeeklyActivity   = days.Select(d => new WeeklyActivityPoint
            {
                DayLabel = d,
                ArticlesViewed  = _rng.Next(60, 400),
                ArticlesCreated = _rng.Next(0, 5)
            }).ToList()
        };
    }

    // ─────────────────────────────────────────────────────────────────
    // Búsqueda
    // ─────────────────────────────────────────────────────────────────

    public IReadOnlyList<SearchResultDto> Search(string query, int maxResults = 20)
    {
        if (string.IsNullOrWhiteSpace(query)) return [];
        var q = query.Trim();
        var results = new List<SearchResultDto>();

        results.AddRange(_articles
            .Where(a => a.Title.Contains(q, StringComparison.OrdinalIgnoreCase) || a.Summary.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(a => new SearchResultDto { Type = "article", Title = a.Title, Subtitle = GetCategoryById(a.CategoryId)?.Name ?? "", Icon = "file-text", Url = $"/articulo/{a.Slug}" }));

        results.AddRange(_categories
            .Where(c => c.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(c => new SearchResultDto { Type = "category", Title = c.Name, Subtitle = $"{c.ArticlesCount} artículos", Icon = c.Icon, Url = $"/categorias/{c.Slug}" }));

        results.AddRange(_tags
            .Where(t => t.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(t => new SearchResultDto { Type = "tag", Title = t.Name, Subtitle = $"{t.UsageCount} artículos", Icon = "tag", Url = $"/etiquetas/{t.Slug}" }));

        results.AddRange(_authors
            .Where(a => a.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) || a.Department.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(a => new SearchResultDto { Type = "author", Title = a.FullName, Subtitle = a.Role, Icon = "user", Url = $"/autores/{a.Id}" }));

        return results.Take(maxResults).ToList();
    }

    // ─────────────────────────────────────────────────────────────────
    // Creación (soporta los flujos "Nueva Categoría" / "Nuevo Artículo")
    // ─────────────────────────────────────────────────────────────────

    public Category CreateCategory(string name, string description, string icon, string color)
    {
        var baseSlug = Slugify(name);
        var slug = baseSlug;
        var i = 2;
        while (_categories.Any(c => c.Slug == slug))
        {
            slug = $"{baseSlug}-{i++}";
        }

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Slug = slug,
            Description = description?.Trim() ?? string.Empty,
            Icon = string.IsNullOrWhiteSpace(icon) ? "folder" : icon,
            Color = string.IsNullOrWhiteSpace(color) ? "#DA1F3D" : color,
            ArticlesCount = 0,
            IsFeatured = false
        };
        _categories.Add(category);

        _activity.Insert(0, new ActivityItem
        {
            Id = Guid.NewGuid(),
            Type = ActivityType.CategoryCreated,
            AuthorId = _authors.Count > 0 ? _authors[0].Id : Guid.Empty,
            Description = $"Se creó la categoría \"{category.Name}\"",
            OccurredAt = DateTime.Now
        });

        return category;
    }

    public Article CreateArticle(
        string title,
        string summary,
        Guid categoryId,
        Guid authorId,
        IEnumerable<Guid> tagIds,
        string coverImageUrl = "",
        bool isFeatured = false,
        ArticleStatus status = ArticleStatus.Draft)
    {
        var baseSlug = Slugify(title);
        var slug = baseSlug;
        var i = 2;
        while (_articles.Any(a => a.Slug == slug))
        {
            slug = $"{baseSlug}-{i++}";
        }

        var resolvedTagIds = (tagIds ?? Enumerable.Empty<Guid>())
            .Where(id => _tags.Any(t => t.Id == id))
            .Distinct()
            .ToList();

        var article = new Article
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Slug = slug,
            Summary = summary?.Trim() ?? string.Empty,
            CoverImageUrl = coverImageUrl ?? string.Empty,
            CategoryId = categoryId,
            AuthorId = authorId,
            TagIds = resolvedTagIds,
            RelatedArticleIds = new List<Guid>(),
            AttachmentMediaIds = new List<Guid>(),
            Content = new List<ArticleContentBlock>(),
            Versions = new List<ArticleVersion>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    VersionLabel = "v1.0",
                    EditedByAuthorId = authorId,
                    EditedAt = DateTime.Now,
                    ChangeSummary = "Creación del artículo."
                }
            },
            Status = status,
            IsFeatured = isFeatured,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            ReadingTimeMinutes = Math.Max(1, (summary?.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length ?? 0) / 40),
            ViewCount = 0,
            Rating = 0,
            RatingCount = 0
        };
        _articles.Add(article);

        var category = GetCategoryById(categoryId);
        if (category is not null) category.ArticlesCount++;

        var author = GetAuthorById(authorId);
        if (author is not null) author.ArticlesCount++;

        foreach (var tagId in resolvedTagIds)
        {
            var tag = GetTagById(tagId);
            if (tag is not null) tag.UsageCount++;
        }

        _activity.Insert(0, new ActivityItem
        {
            Id = Guid.NewGuid(),
            Type = ActivityType.ArticleCreated,
            AuthorId = authorId,
            RelatedArticleId = article.Id,
            Description = $"Se creó el artículo \"{article.Title}\"",
            OccurredAt = DateTime.Now
        });

        return article;
    }
}
