using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Dapper;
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
        if (_db.Database.IsSqlServer())
        {
            var connection = _db.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }
            var parameters = new DynamicParameters();
            parameters.Add("@Search", search, DbType.String);
            parameters.Add("@Translator", translator, DbType.String);
            parameters.Add("@FromDate", fromDate, DbType.DateTime2);
            parameters.Add("@ToDate", toDate, DbType.DateTime2);

            var results = await connection.QueryAsync<TranslationRecord>(
                sql: "usp_GetTranslationRecords",
                param: parameters,
                commandType: CommandType.StoredProcedure);
            return results.ToList();
        }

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
        if (_db.Database.IsSqlServer())
        {
            var connection = _db.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }
            var parameters = new DynamicParameters();
            parameters.Add("@OriginalText", record.OriginalText, DbType.String);
            parameters.Add("@TranslatedText", record.TranslatedText, DbType.String);
            parameters.Add("@Translator", record.Translator, DbType.String);

            await connection.ExecuteAsync(
                sql: "usp_SaveTranslationRecord",
                param: parameters,
                commandType: CommandType.StoredProcedure);
            return;
        }

        _db.TranslationRecords.Add(record);
        await _db.SaveChangesAsync();
    }
}
