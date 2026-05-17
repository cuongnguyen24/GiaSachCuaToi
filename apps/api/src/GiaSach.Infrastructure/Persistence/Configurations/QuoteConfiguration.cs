using GiaSach.Domain.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiaSach.Infrastructure.Persistence.Configurations;

public sealed class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        builder.ToTable("quotes");
        builder.HasKey(quote => quote.Id);
        builder.Property(quote => quote.Id).HasColumnName("id");
        builder.Property(quote => quote.BookId).HasColumnName("book_id");
        builder.Property(quote => quote.Page).HasColumnName("page");
        builder.Property(quote => quote.Content).HasColumnName("content").IsRequired();
        builder.Property(quote => quote.CreatedAt).HasColumnName("created_at");
        builder.Property(quote => quote.UpdatedAt).HasColumnName("updated_at");
        builder.HasOne(quote => quote.Book).WithMany(book => book.Quotes).HasForeignKey(quote => quote.BookId);
    }
}
