using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoodNews.Domain;

namespace MoodNews.Persistance
{
    public class NewsArticleConfiguration : IEntityTypeConfiguration<NewsArticle>
    {
        public void Configure(EntityTypeBuilder<NewsArticle> builder)
        {
            builder.ToTable("News_Table");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title).IsRequired(); 

            builder.Property(x =>x.OriginalUrl).IsRequired();

            builder.Property(x=>x.OriginalText).IsRequired();

            builder.Property(x=>x.PublishedAt).IsRequired();

            builder.Property<uint>("Version").IsConcurrencyToken()
                .ValueGeneratedOnUpdate()
                .HasDefaultValue(1)
                .IsRequired();

            builder.Property(x => x.MoodText).HasColumnType("jsonb")
                .IsRequired();
        }
    }
}
