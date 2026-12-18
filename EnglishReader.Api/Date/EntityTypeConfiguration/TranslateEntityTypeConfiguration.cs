using System;
using EnglishReader.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishReader.Api.Date.EntityTypeConfiguration;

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
