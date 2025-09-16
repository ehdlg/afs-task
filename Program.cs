using afs.Services;
using afs.Models;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<LeetTranslatorService>(client =>
{
    client.BaseAddress = new Uri("https://api.funtranslations.com/translate/");
});
builder.Services.AddScoped<ITranslatorService>(sp =>
    sp.GetRequiredService<LeetTranslatorService>());
builder.Services.AddScoped<ITranslationRecordService, TranslationRecordService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Ensure SQL Server stored procedures exist (no-op for SQLite/InMemory)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsSqlServer())
    {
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
