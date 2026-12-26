namespace SongsDemo.API.DataAccess;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Song> Songs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Song>(song =>
        {
            song.ToTable("songs");
            song.HasKey(s => s.Id);

            song.Property(s => s.Id).HasColumnName("id");
            song.Property(s => s.Title).HasColumnName("title").IsRequired().HasMaxLength(150);
            song.Property(s => s.Artist).HasColumnName("artist").IsRequired().HasMaxLength(100);
            song.Property(s => s.Album).HasColumnName("album").HasMaxLength(150);
            song.Property(s => s.Genre).HasColumnName("genre").IsRequired().HasMaxLength(50);
            song.Property(s => s.ReleaseYear).HasColumnName("release_year");
            song.Property(s => s.DurationSeconds).HasColumnName("duration_seconds");

            // Начальные данные: попадут в базу вместе с миграцией
            song.HasData(
                new Song { Id = 1, Title = "Чак-чаки борон", Artist = "Далер Назаров", Genre = "Pop", ReleaseYear = 1985, DurationSeconds = 240 },
                new Song { Id = 2, Title = "Ай ёрум биё", Artist = "Муборакшо Мирзошоев", Genre = "Rock", ReleaseYear = 1988, DurationSeconds = 270 },
                new Song { Id = 3, Title = "Ватан", Artist = "Ҷӯрабек Муродов", Genre = "Folk", ReleaseYear = 1980, DurationSeconds = 300 },
                new Song { Id = 4, Title = "Биё ки бурем боғ", Artist = "Шабнами Сурайё", Genre = "Pop", ReleaseYear = 2006, DurationSeconds = 255 },
                new Song { Id = 5, Title = "Ту биё", Artist = "Нигина Амонкулова", Genre = "Folk", ReleaseYear = 2013, DurationSeconds = 245 },
                new Song { Id = 6, Title = "Ошиқатам", Artist = "Садриддин Наҷмиддин", Genre = "Pop", ReleaseYear = 2023, DurationSeconds = 210 });
        });
    }
}
