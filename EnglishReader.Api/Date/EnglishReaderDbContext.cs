using System;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using EnglishReader.Api.Models;

namespace EnglishReader.Api.Date;

public class EnglishReaderDbContext : DbContext
{
    public EnglishReaderDbContext(DbContextOptions<EnglishReaderDbContext> options) 
        : base(options) { }
    
    public DbSet<Word> Words => Set<Word>();
    public DbSet<Translate> Translates => Set<Translate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        //modelBuilder.Seed();
    }
}
