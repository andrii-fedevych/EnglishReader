using System;
using System.Threading.Tasks;
using EnglishReader.Api.Date;
using EnglishReader.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EnglishReader.Api.Services;

public class PracticedServices : IPracticedServices
{
    private readonly EnglishReaderDbContext _context;
    
    public PracticedServices(EnglishReaderDbContext context)
    {
        _context = context;
    }
    
    public async Task<Word> SetPracticedAsync(Word word)
    {
        if (word == null)
            throw new ArgumentException($"Word with ID {word.Id} not found.");

        word.IsPracticed = !word.IsPracticed;
            
        await _context.SaveChangesAsync();

        return word;
    }
}