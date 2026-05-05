using UINLibrary.Domain.Entities;
using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Application.UseCases.Books;

public class CreateBookHandler
{
    private readonly IBookRepository _repository;

    public CreateBookHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<Book> HandleAsync(Book book)
    {
        book.Id = Guid.NewGuid();
        book.DateAjout = DateTime.UtcNow;
        book.Disponible = true;
        return await _repository.AddAsync(book);
    }
}
