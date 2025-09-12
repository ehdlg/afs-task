using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using afs.Models;

public interface ITranslationRecordService
{
    Task<List<TranslationRecord>> GetRecordsAsync(string? search = null, string? translator = null, DateTime? fromDate = null, DateTime? toDate = null);
    Task SaveRecordAsync(TranslationRecord record);
}
