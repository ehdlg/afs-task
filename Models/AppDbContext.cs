using Microsoft.EntityFrameworkCore;

namespace afs.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TranslationRecord> TranslationRecords { get; set; }
    }
}
