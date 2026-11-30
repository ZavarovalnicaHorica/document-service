using DocumentService.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.DataAccess.Data;

public sealed class DocumentDbContext(DbContextOptions<DocumentDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("documents");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ClaimId).HasColumnName("claim_id").HasMaxLength(64).IsRequired();
            entity.Property(x => x.FileName).HasColumnName("file_name").HasMaxLength(255).IsRequired();
            entity.Property(x => x.ContentType).HasColumnName("content_type").HasMaxLength(128).IsRequired();
            entity.Property(x => x.FileSize).HasColumnName("file_size").IsRequired();
            entity.Property(x => x.FileData).HasColumnName("file_data").HasColumnType("bytea").IsRequired();
            entity.Property(x => x.UploadedById).HasColumnName("uploaded_by_id").HasMaxLength(128).IsRequired();
            entity.Property(x => x.UploadedAt).HasColumnName("uploaded_at").IsRequired();

            entity.HasIndex(x => x.ClaimId).HasDatabaseName("ix_documents_claim_id");
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("outbox_messages");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Topic).HasColumnName("topic").HasMaxLength(128).IsRequired();
            entity.Property(x => x.Key).HasColumnName("key").HasMaxLength(128).IsRequired();
            entity.Property(x => x.PayloadJson).HasColumnName("payload_json").IsRequired();
            entity.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(128).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.Property(x => x.ProcessedAt).HasColumnName("processed_at");
            entity.Property(x => x.RetryCount).HasColumnName("retry_count").IsRequired();
            entity.Property(x => x.LastError).HasColumnName("last_error");

            entity.HasIndex(x => x.CreatedAt)
                .HasDatabaseName("ix_outbox_pending")
                .HasFilter("processed_at IS NULL");
        });
    }
}