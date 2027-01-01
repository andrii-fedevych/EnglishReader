using System;
using EnglishVocabulary.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishVocabulary.Api.Data.EntityTypeConfiguration;

public class TranslateEntityTypeConfiguration : IEntityTypeConfiguration<Translate>
{
    public void Configure(EntityTypeBuilder<Translate> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.TranslateText)
            .IsRequired()
            .HasMaxLength(500);
    }
}
