using GiaSach.Domain.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiaSach.Infrastructure.Persistence.Configurations;

public sealed class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
{
    public void Configure(EntityTypeBuilder<StoredFile> builder)
    {
        builder.ToTable("stored_files");
        builder.HasKey(file => file.Id);
        builder.Property(file => file.Id).HasColumnName("id");
        builder.Property(file => file.OwnerUserId).HasColumnName("owner_user_id");
        builder.Property(file => file.FileName).HasColumnName("file_name").HasMaxLength(255).IsRequired();
        builder.Property(file => file.ContentType).HasColumnName("content_type").HasMaxLength(120).IsRequired();
        builder.Property(file => file.StoragePath).HasColumnName("storage_path").IsRequired();
        builder.Property(file => file.PublicUrl).HasColumnName("public_url").IsRequired();
        builder.Property(file => file.SizeBytes).HasColumnName("size_bytes");
        builder.Property(file => file.CreatedAt).HasColumnName("created_at");
        builder.Property(file => file.UpdatedAt).HasColumnName("updated_at");
        builder.HasOne(file => file.OwnerUser).WithMany().HasForeignKey(file => file.OwnerUserId);
    }
}
