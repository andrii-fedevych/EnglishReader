using System;
using EnglishVocabulary.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishVocabulary.Api.Data.EntityTypeConfiguration;

public class WordEntityTypeConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.WordText)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(w => w.Transcription)
            .IsRequired()
            .HasMaxLength(350);
        builder.Property(w => w.DateAdded)
            .IsRequired();
        builder.HasMany(w => w.Translates)
            .WithOne(t => t.Word)
            .HasForeignKey(t => t.WordId);
        builder.Property(w => w.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
        builder.Property(w => w.Kind)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
        builder.HasIndex(w => w.WordText).IsUnique();
    }
}
