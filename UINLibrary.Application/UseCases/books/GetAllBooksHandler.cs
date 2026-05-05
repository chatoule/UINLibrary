using UINLibrary.Domain.Entities;
using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Application.UseCases.Books;

public class GetAllBooksHandler
{
    private readonly IBookRepository _repository;

    public GetAllBooksHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Book>> HandleAsync(int page = 1, int pageSize = 10)
    {
        return await _repository.GetAllAsync(page, pageSize);
    }
}
