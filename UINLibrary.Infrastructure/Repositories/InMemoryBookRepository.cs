using UINLibrary.Domain.Entities;
using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Infrastructure.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books = new();

    public Task<IEnumerable<Book>> GetAllAsync(int page, int pageSize)
    {
        var result = _books
            .Skip((page - 1) * pageSize)
            .Take(pageSize);
        return Task.FromResult(result);
    }

    public Task<Book?> GetByIdAsync(Guid id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        return Task.FromResult(book);
    }

    public Task<Book> AddAsync(Book book)
    {
        _books.Add(book);
        return Task.FromResult(book);
    }

    public Task<Book> UpdateAsync(Book book)
    {
        var index = _books.FindIndex(b => b.Id == book.Id);
        if (index != -1)
            _books[index] = book;
        return Task.FromResult(book);
    }

    public Task DeleteAsync(Guid id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book != null)
            _books.Remove(book);
        return Task.CompletedTask;
    }
}
