using Microsoft.AspNetCore.Mvc;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"));
});

WebApplication app = builder.Build();

// Создаёт базу songs_demo_db, таблицу songs и начальные песни, если их ещё нет
using (IServiceScope scope = app.Services.CreateScope())
{
    AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/songs", async (AppDbContext db) =>
{
    List<Song> songs = await db.Songs.OrderBy(s => s.Id).ToListAsync();

    return Results.Ok(songs);
});

app.MapGet("/api/songs/{id:int}", async (int id, AppDbContext db) =>
{
    Song? song = await db.Songs.FindAsync(id);

    if (song == null)
        return Results.NotFound();

    return Results.Ok(song);
});

app.MapPost("/api/songs", async (Song song, AppDbContext db) =>
{
    song.Id = 0; // Id выдаёт база

    db.Songs.Add(song);
    await db.SaveChangesAsync();

    return Results.Created($"/api/songs/{song.Id}", song);
});

app.MapPut("/api/songs/{id:int}", async (
    [FromRoute] int id,
    [FromBody] Song song,
    [FromServices] AppDbContext db) =>
{
    Song? currentSong = await db.Songs.FindAsync(id);

    if (currentSong == null)
        return Results.NotFound();

    currentSong.Title = song.Title;
    currentSong.Artist = song.Artist;
    currentSong.Album = song.Album;
    currentSong.Genre = song.Genre;
    currentSong.ReleaseYear = song.ReleaseYear;
    currentSong.DurationSeconds = song.DurationSeconds;

    await db.SaveChangesAsync();

    return Results.Ok(currentSong);
});

app.MapDelete("/api/songs/{id:int}", async (int id, AppDbContext db) =>
{
    Song? song = await db.Songs.FindAsync(id);

    if (song == null)
        return Results.NotFound();

    db.Songs.Remove(song);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();
