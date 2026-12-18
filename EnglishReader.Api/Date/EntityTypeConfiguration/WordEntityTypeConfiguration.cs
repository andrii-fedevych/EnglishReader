using System;
using EnglishReader.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishReader.Api.Date.EntityTypeConfiguration;

public class WordEntityTypeConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.WordText)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(w => w.EnglishSentences)
            .IsRequired()
            .HasMaxLength(1500);
        builder.Property(w => w.UkrainianSentences)
            .IsRequired()
            .HasMaxLength(1500);
        builder.Property(w => w.Transcription)
            .IsRequired()
            .HasMaxLength(350);
        builder.Property(w => w.Audio);
        builder.Property(w => w.IsPracticed)
            .IsRequired()
            .HasDefaultValue(false);
        builder.Property(w => w.DateAdded)
            .IsRequired();
        builder.HasMany(w => w.Translates)
            .WithOne(t => t.Word)
            .HasForeignKey(t => t.WordId);
        builder.HasIndex(w => w.WordText).IsUnique();
    }
}
