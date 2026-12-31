using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnglishReader.Api.Date;
using EnglishReader.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishReader.Api.Repositories;

public class VocabularyRepository : IVocabularyRepository
{
    private readonly EnglishReaderDbContext _context;
    
    public VocabularyRepository(EnglishReaderDbContext context)
    {
        _context = context;
    }

    public async Task<IQueryable<Word>> GetVocabulary()
    {
        return _context.Words.Include(w => w.Translates).AsQueryable();
    }

    public async Task<bool> WordExistsAsync(string wordText)
    {
        return await _context.Words.AnyAsync(w => w.WordText == wordText);
    }

    public async Task AddWordAsync(Word word)
    {
        _context.Words.Add(word);
        await _context.SaveChangesAsync();
    }
    
    public async Task<Word> GetWordByIdAsync(int id)
    {
        return await _context.Words.FirstOrDefaultAsync(w => w.Id == id);
    }

    // усі слова (з відстеженням змін) за текстом слова
    public async Task<Dictionary<string, Word>> GetWordsByTextAsync()
    {
        return await _context.Words.ToDictionaryAsync(w => w.WordText);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
