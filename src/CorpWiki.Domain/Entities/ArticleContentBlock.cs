namespace CorpWiki.Domain.Entities;

/// <summary>
/// Tipos de bloque que puede tener el contenido enriquecido de un artículo.
/// El renderizador visual completo (ArticleBody) se construye en la Parte 6,
/// pero el modelo se define aquí para que el Mock Data ya sea realista.
/// </summary>
public enum ContentBlockType
{
    Heading,
    Paragraph,
    Code,
    Table,
    CalloutNote,
    CalloutTip,
    CalloutWarning,
    CalloutDanger,
    Image,
    Gallery,
    Video,
    FileAttachment,
    ExternalLink,
    Quote,
    DividerLine
}

public class ArticleContentBlock
{
    public Guid Id { get; set; }
    public ContentBlockType Type { get; set; }
    public int Order { get; set; }

    /// <summary>Texto principal del bloque (markdown simple, código, cita, etc.)</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Usado en Heading (1-4) y en Code (lenguaje, ej. "csharp")</summary>
    public string Meta { get; set; } = string.Empty;

    /// <summary>URLs para Image/Gallery/Video/FileAttachment/ExternalLink</summary>
    public List<string> Urls { get; set; } = new();

    /// <summary>Filas de una tabla: cada fila es una lista de celdas</summary>
    public List<List<string>> TableRows { get; set; } = new();
}
