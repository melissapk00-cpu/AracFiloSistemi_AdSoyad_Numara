
using AracFiloSistemi.Models; // Kendi namespace'iniz ile aynı olmalıdır
using Microsoft.EntityFrameworkCore;

namespace AracFiloSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Arac> Araclar { get; set; }
    }
}