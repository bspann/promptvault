using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Configurations;

public class PromptConfiguration : IEntityTypeConfiguration<Prompt>
{
    public void Configure(EntityTypeBuilder<Prompt> builder)
    {
        builder.ToTable("Prompts");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Content)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        // ModelType value object: convert to/from string
        builder.Property(p => p.ModelType)
            .HasConversion(
                v => v.Value,                              // To database
                v => new ModelType(v))                     // From database
            .HasMaxLength(50)
            .IsRequired();

        // Tags collection: store as JSON
        builder.Property(p => p.Tags)
            .HasConversion(
                v => JsonSerializer.Serialize(
                    v.Select(t => t.Value).ToList(),
                    (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(
                    v,
                    (JsonSerializerOptions?)null)!
                    .Select(s => new Tag(s)).ToList())
            .HasColumnType("nvarchar(max)");

        // Configure relationship to PromptVersions
        builder.HasMany(p => p.Versions)
            .WithOne()
            .HasForeignKey(v => v.PromptId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tell EF to use the backing fields for collections
        builder.Navigation(p => p.Versions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(p => p.Tags)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Indexes for common queries
        builder.HasIndex(p => p.Title);
        builder.HasIndex(p => p.CreatedAt);
        builder.HasIndex(p => p.OwnerId);
    }
}
