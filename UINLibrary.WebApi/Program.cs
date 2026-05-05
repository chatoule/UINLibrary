using Microsoft.EntityFrameworkCore;
using System;
using UINLibrary.Application.UndoRedo;
using UINLibrary.Application.UseCases.Books;
using UINLibrary.Domain.Interfaces;
using UINLibrary.Infrastructure.Data;
using UINLibrary.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ===== REPOSITORIES =====
// ✅ EF Core (base de données)
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// builder.Services.AddScoped<IBookRepository, BookRepository>();

builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

// ❌ Pour switcher en mémoire, commentez les 2 lignes au-dessus
// et décommentez cette ligne :
// builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

// ===== USE CASES =====
builder.Services.AddScoped<GetAllBooksHandler>();
builder.Services.AddScoped<GetBookByIdHandler>();
builder.Services.AddScoped<CreateBookHandler>();
builder.Services.AddScoped<UpdateBookHandler>();
builder.Services.AddScoped<DeleteBookHandler>();

// ===== UNDO/REDO =====
builder.Services.AddScoped<UndoRedoManager>();

// ===== API =====
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();



app.Run();
