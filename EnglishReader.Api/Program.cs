using System;
using System.IO;
using System.Reflection;
using EnglishReader.Api.Date;
using EnglishReader.Api.Date;
using EnglishReader.Api.Repositories;
using EnglishReader.Api.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EnglishReader.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<EnglishReaderDbContext>(options => options.UseSqlServer(connectionString));

        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen(options =>
        {
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath);
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
        });
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<EnglishReaderDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IVocabularyRepository, VocabularyRepository>();
        builder.Services.AddScoped<IVocabularyService, VocabularyService>();
        builder.Services.AddScoped<IPracticedServices, PracticedServices>();
        builder.Services.AddHttpClient<IAnkiRepository, AnkiRepository>(option => option.BaseAddress = new Uri("http://localhost:8765"));
        builder.Services.AddScoped<IAnkiLoaderService, AnkiLoaderService>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                options.RoutePrefix = string.Empty;
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}