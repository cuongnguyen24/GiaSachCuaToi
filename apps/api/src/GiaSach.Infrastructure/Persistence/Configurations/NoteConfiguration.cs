using GiaSach.Domain.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiaSach.Infrastructure.Persistence.Configurations;

public sealed class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("notes");
        builder.HasKey(note => note.Id);
        builder.Property(note => note.Id).HasColumnName("id");
        builder.Property(note => note.BookId).HasColumnName("book_id");
        builder.Property(note => note.Page).HasColumnName("page");
        builder.Property(note => note.Content).HasColumnName("content").IsRequired();
        builder.Property(note => note.CreatedAt).HasColumnName("created_at");
        builder.Property(note => note.UpdatedAt).HasColumnName("updated_at");
        builder.HasOne(note => note.Book).WithMany(book => book.Notes).HasForeignKey(note => note.BookId);
    }
}
