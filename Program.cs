using afs.Services;
using afs.Models;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
var dbProvider = builder.Configuration["DB_PROVIDER"] ?? "Sqlite";

if (string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
{
    var raw = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
    var csb = new SqlConnectionStringBuilder(raw);
    var targetDb = string.IsNullOrWhiteSpace(csb.InitialCatalog) ? "afs" : csb.InitialCatalog;
    var masterCsb = new SqlConnectionStringBuilder(csb.ConnectionString) { InitialCatalog = "master" };
    await using (var master = new SqlConnection(masterCsb.ConnectionString))
    {
        await master.OpenAsync();
        await master.ExecuteAsync($"IF DB_ID(@name) IS NULL CREATE DATABASE [{targetDb}]", new { name = targetDb });
    }
    csb.InitialCatalog = targetDb;
    builder.Configuration["ConnectionStrings:DefaultConnection"] = csb.ConnectionString;
}
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
    else
    {
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});

builder.Services.AddHttpClient<LeetTranslatorService>(client =>
{
    client.BaseAddress = new Uri("https://api.funtranslations.com/translate/");
});
builder.Services.AddScoped<ITranslatorService>(sp =>
    sp.GetRequiredService<LeetTranslatorService>());
builder.Services.AddScoped<ITranslationRecordService, TranslationRecordService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
{
    var connString = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
    var csb = new SqlConnectionStringBuilder(connString);
    var targetDb = csb.InitialCatalog;
    var masterCsb = new SqlConnectionStringBuilder(csb.ConnectionString) { InitialCatalog = "master" };
    await using (var master = new SqlConnection(masterCsb.ConnectionString))
    {
        await master.OpenAsync();
        await master.ExecuteAsync($"IF DB_ID(@name) IS NULL CREATE DATABASE [{targetDb}]", new { name = targetDb });
    }

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        try
        {
            await db.Database.MigrateAsync();
        }
        catch
        {
            await db.Database.EnsureCreatedAsync();
        }

        var connection = db.Database.GetDbConnection();
        await connection.OpenAsync();

        var sqlPath = Path.Combine(app.Environment.ContentRootPath, "Models", "Sql", "StoredProcedures.sql");
        if (File.Exists(sqlPath))
        {
            var script = await File.ReadAllTextAsync(sqlPath);
            var batches = Regex.Split(script, @"^\s*GO\s*;?$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            foreach (var batch in batches)
            {
                var trimmed = batch.Trim();
                if (trimmed.Length == 0) continue;
                await connection.ExecuteAsync(trimmed, commandType: CommandType.Text);
            }
        }
    }
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
