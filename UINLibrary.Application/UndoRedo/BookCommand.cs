using Microsoft.Extensions.DependencyInjection;
using UINLibrary.Domain.Entities;
using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Application.UndoRedo;

public class CreateBookCommand : ICommand
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Book _book;

    public CreateBookCommand(IServiceScopeFactory scopeFactory, Book book)
    {
        _scopeFactory = scopeFactory;
        _book = book;
    }

    public async Task ExecuteAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBookRepository>();
        await repo.AddAsync(_book);
    }

    public async Task UnExecuteAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBookRepository>();
        await repo.DeleteAsync(_book.Id);
    }
}

public class DeleteBookCommand : ICommand
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Book _book;

    public DeleteBookCommand(IServiceScopeFactory scopeFactory, Book book)
    {
        _scopeFactory = scopeFactory;
        _book = book;
    }

    public async Task ExecuteAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBookRepository>();
        await repo.DeleteAsync(_book.Id);
    }

    public async Task UnExecuteAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBookRepository>();
        await repo.AddAsync(_book);
    }
}

public class UpdateBookCommand : ICommand
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Book _oldBook;
    private readonly Book _newBook;

    public UpdateBookCommand(IServiceScopeFactory scopeFactory, Book oldBook, Book newBook)
    {
        _scopeFactory = scopeFactory;
        _oldBook = oldBook;
        _newBook = newBook;
    }

    public async Task ExecuteAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBookRepository>();
        await repo.UpdateAsync(_newBook);
    }

    public async Task UnExecuteAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBookRepository>();
        await repo.UpdateAsync(_oldBook);
    }
}