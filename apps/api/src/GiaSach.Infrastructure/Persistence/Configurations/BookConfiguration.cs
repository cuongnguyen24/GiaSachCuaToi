using GiaSach.Domain.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiaSach.Infrastructure.Persistence.Configurations;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");
        builder.HasKey(book => book.Id);
        builder.Property(book => book.Id).HasColumnName("id");
        builder.Property(book => book.UserId).HasColumnName("user_id");
        builder.Property(book => book.Title).HasColumnName("title").HasMaxLength(240).IsRequired();
        builder.Property(book => book.Author).HasColumnName("author").HasMaxLength(180).IsRequired();
        builder.Property(book => book.Description).HasColumnName("description");
        builder.Property(book => book.Publisher).HasColumnName("publisher").HasMaxLength(180);
        builder.Property(book => book.PublishYear).HasColumnName("publish_year");
        builder.Property(book => book.Isbn).HasColumnName("isbn").HasMaxLength(32);
        builder.Property(book => book.Category).HasColumnName("category").HasMaxLength(120);
        builder.Property(book => book.Language).HasColumnName("language").HasMaxLength(64);
        builder.Property(book => book.CoverImageUrl).HasColumnName("cover_image_url");
        builder.Property(book => book.SpineImageUrl).HasColumnName("spine_image_url");
        builder.Property(book => book.Status).HasColumnName("status").HasConversion<int>();
        builder.Property(book => book.CurrentPage).HasColumnName("current_page");
        builder.Property(book => book.TotalPages).HasColumnName("total_pages");
        builder.Property(book => book.StartedAt).HasColumnName("started_at");
        builder.Property(book => book.FinishedAt).HasColumnName("finished_at");
        builder.Property(book => book.LastReadAt).HasColumnName("last_read_at");
        builder.Property(book => book.Rating).HasColumnName("rating");
        builder.Property(book => book.Thoughts).HasColumnName("thoughts");
        builder.Property(book => book.FavoriteQuote).HasColumnName("favorite_quote");
        builder.Property(book => book.MoodAfterReading).HasColumnName("mood_after_reading").HasMaxLength(120);
        builder.Property(book => book.CreatedAt).HasColumnName("created_at");
        builder.Property(book => book.UpdatedAt).HasColumnName("updated_at");
        builder.Ignore(book => book.ProgressPercent);
        builder.HasIndex(book => book.UserId);
        builder.HasIndex(book => new { book.UserId, book.Status });
        builder.HasOne(book => book.User).WithMany().HasForeignKey(book => book.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
