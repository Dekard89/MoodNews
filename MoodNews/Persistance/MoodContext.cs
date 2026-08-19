using Microsoft.EntityFrameworkCore;
using MoodNews.Domain;

namespace MoodNews.Persistance
{
    public class MoodContext(IConfiguration configuration) : DbContext
    {
        private readonly IConfiguration _configuration = configuration;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_configuration.GetConnectionString("Postgress"));
        }

        public DbSet<NewsArticle> NewsArticles { get; set; }
    }
}
