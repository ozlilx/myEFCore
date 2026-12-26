namespace SongsDemo.API.DataAccess.Entities;

public sealed class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Artist { get; set; } = null!;
    public string? Album { get; set; }
    public string Genre { get; set; } = null!;
    public int ReleaseYear { get; set; }
    public int DurationSeconds { get; set; }
}
