using GiaSach.Domain.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiaSach.Infrastructure.Persistence.Configurations;

public sealed class ReadingSessionConfiguration : IEntityTypeConfiguration<ReadingSession>
{
    public void Configure(EntityTypeBuilder<ReadingSession> builder)
    {
        builder.ToTable("reading_sessions");
        builder.HasKey(session => session.Id);
        builder.Property(session => session.Id).HasColumnName("id");
        builder.Property(session => session.BookId).HasColumnName("book_id");
        builder.Property(session => session.FromPage).HasColumnName("from_page");
        builder.Property(session => session.ToPage).HasColumnName("to_page");
        builder.Property(session => session.DurationMinutes).HasColumnName("duration_minutes");
        builder.Property(session => session.ReadAt).HasColumnName("read_at");
        builder.Property(session => session.CreatedAt).HasColumnName("created_at");
        builder.Property(session => session.UpdatedAt).HasColumnName("updated_at");
        builder.HasIndex(session => new { session.BookId, session.ReadAt });
        builder.HasOne(session => session.Book).WithMany(book => book.ReadingSessions).HasForeignKey(session => session.BookId);
    }
}
