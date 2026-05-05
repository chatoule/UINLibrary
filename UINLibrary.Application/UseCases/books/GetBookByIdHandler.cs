using UINLibrary.Domain.Entities;
using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Application.UseCases.Books;

public class GetBookByIdHandler
{
    private readonly IBookRepository _repository;

    public GetBookByIdHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<Book?> HandleAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
