using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using afs.Models;
using Microsoft.EntityFrameworkCore;

public class TranslationRecordService : ITranslationRecordService
{
    private readonly AppDbContext _db;
    public TranslationRecordService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TranslationRecord>> GetRecordsAsync(string? search = null, string? translator = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _db.TranslationRecords.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r => r.OriginalText.Contains(search) || r.TranslatedText.Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(translator))
        {
            query = query.Where(r => r.Translator == translator);
        }
        if (fromDate.HasValue)
        {
            query = query.Where(r => r.Timestamp >= fromDate.Value);
        }
        if (toDate.HasValue)
        {
            query = query.Where(r => r.Timestamp <= toDate.Value);
        }
        return await query.OrderByDescending(r => r.Timestamp).ToListAsync();
    }

    public async Task SaveRecordAsync(TranslationRecord record)
    {
        _db.TranslationRecords.Add(record);
        await _db.SaveChangesAsync();
    }
}
