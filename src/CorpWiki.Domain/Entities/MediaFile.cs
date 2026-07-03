namespace CorpWiki.Domain.Entities;

public enum MediaType
{
    Image,
    Video,
    Pdf,
    Word,
    Excel,
    PowerPoint,
    Audio,
    Gif,
    Svg,
    Zip
}

public class MediaFile
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public MediaType Type { get; set; }
    public string ThumbnailUrl { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
    public Guid AuthorId { get; set; }
    public DateTime UploadedAt { get; set; }
    public List<string> Tags { get; set; } = new();
    public Guid? CategoryId { get; set; }
    public string SizeLabel =>
        SizeInBytes >= 1024 * 1024
            ? $"{SizeInBytes / (1024.0 * 1024.0):0.#} MB"
            : $"{SizeInBytes / 1024.0:0.#} KB";
}
