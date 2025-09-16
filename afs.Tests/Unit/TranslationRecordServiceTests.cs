using System;
using System.Linq;
using System.Threading.Tasks;
using afs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;

namespace afs.Tests.Unit;

public class TranslationRecordServiceTests
{
    private static AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task SaveRecordAsync_Persists_Record()
    {
        using var db = CreateInMemoryDb(Guid.NewGuid().ToString());
        var service = new TranslationRecordService(db);

        var record = new TranslationRecord
        {
            OriginalText = "hello",
            TranslatedText = "h3ll0",
            Translator = "Leet",
            Timestamp = DateTime.UtcNow
        };

        await service.SaveRecordAsync(record);

        Assert.Equal(1, db.TranslationRecords.Count());
        var stored = await db.TranslationRecords.FirstAsync();
        Assert.Equal("hello", stored.OriginalText);
        Assert.Equal("h3ll0", stored.TranslatedText);
        Assert.Equal("Leet", stored.Translator);
    }

    [Fact]
    public async Task GetRecordsAsync_Filters_By_Search_Translator_And_Date_Range()
    {
        using var db = CreateInMemoryDb(Guid.NewGuid().ToString());
        db.TranslationRecords.AddRange(
            new TranslationRecord { OriginalText = "hello", TranslatedText = "h3ll0", Translator = "Leet", Timestamp = new DateTime(2025, 1, 1) },
            new TranslationRecord { OriginalText = "world", TranslatedText = "w0rld", Translator = "Leet", Timestamp = new DateTime(2025, 2, 1) },
            new TranslationRecord { OriginalText = "foo", TranslatedText = "f00", Translator = "Other", Timestamp = new DateTime(2025, 3, 1) }
        );
        await db.SaveChangesAsync();

        var service = new TranslationRecordService(db);

        var results = await service.GetRecordsAsync(
            search: "or",
            translator: "Leet",
            fromDate: new DateTime(2025, 1, 15),
            toDate: new DateTime(2025, 2, 15));

        Assert.Single(results);
        Assert.Equal("world", results[0].OriginalText);
    }
}


