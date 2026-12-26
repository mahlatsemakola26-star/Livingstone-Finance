using Microsoft.Data.Sqlite;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var app = builder.Build();

var dataDirectory = Path.Combine(app.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);
var databasePath = Path.Combine(dataDirectory, "LivingStoneFinance.db");
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = databasePath,
    ForeignKeys = true,
    Mode = SqliteOpenMode.ReadWriteCreate
}.ToString();

await using (var connection = new SqliteConnection(connectionString))
{
    await connection.OpenAsync();
    var command = connection.CreateCommand();
    command.CommandText = """
        PRAGMA journal_mode=WAL;
        CREATE TABLE IF NOT EXISTS AppState (
            Id INTEGER NOT NULL PRIMARY KEY CHECK (Id = 1),
            StateJson TEXT NOT NULL,
            UpdatedUtc TEXT NOT NULL
        );
        """;
    await command.ExecuteNonQueryAsync();
}

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", database = "SQLite" }));

app.MapGet("/api/state", async Task<IResult> () =>
{
    await using var connection = new SqliteConnection(connectionString);
    await connection.OpenAsync();
    var command = connection.CreateCommand();
    command.CommandText = "SELECT StateJson FROM AppState WHERE Id = 1;";
    var result = await command.ExecuteScalarAsync();
    if (result is null || result is DBNull) return Results.Ok((object?)null);
    using var document = JsonDocument.Parse(Convert.ToString(result)!);
    return Results.Json(document.RootElement.Clone());
});

app.MapPut("/api/state", async Task<IResult> (HttpRequest request) =>
{
    using var document = await JsonDocument.ParseAsync(request.Body);
    var root = document.RootElement;
    if (root.ValueKind != JsonValueKind.Object ||
        !root.TryGetProperty("transactions", out var transactions) || transactions.ValueKind != JsonValueKind.Array ||
        !root.TryGetProperty("categories", out var categories) || categories.ValueKind != JsonValueKind.Array ||
        !root.TryGetProperty("users", out var users) || users.ValueKind != JsonValueKind.Array)
    {
        return Results.BadRequest(new { error = "State must contain transactions, categories and users arrays." });
    }

    var json = root.GetRawText();
    await using var connection = new SqliteConnection(connectionString);
    await connection.OpenAsync();
    var command = connection.CreateCommand();
    command.CommandText = """
        INSERT INTO AppState (Id, StateJson, UpdatedUtc)
        VALUES (1, $json, $updated)
        ON CONFLICT(Id) DO UPDATE SET StateJson = excluded.StateJson, UpdatedUtc = excluded.UpdatedUtc;
        """;
    command.Parameters.AddWithValue("$json", json);
    command.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O"));
    await command.ExecuteNonQueryAsync();
    return Results.NoContent();
});

app.MapGet("/api/backup", async Task<IResult> () =>
{
    await using var connection = new SqliteConnection(connectionString);
    await connection.OpenAsync();
    var command = connection.CreateCommand();
    command.CommandText = "SELECT StateJson FROM AppState WHERE Id = 1;";
    var result = await command.ExecuteScalarAsync();
    if (result is null || result is DBNull) return Results.NotFound(new { error = "There is no saved data to back up yet." });
    var bytes = System.Text.Encoding.UTF8.GetBytes(Convert.ToString(result)!);
    return Results.File(bytes, "application/json", $"LivingStone-Finance-Backup-{DateTime.Now:yyyy-MM-dd}.json");
});

app.MapFallbackToFile("index.html");
app.Run("http://localhost:5086");
