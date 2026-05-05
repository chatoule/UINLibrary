using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Application.UseCases.Books;

public class DeleteBookHandler
{
    private readonly IBookRepository _repository;

    public DeleteBookHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            throw new KeyNotFoundException($"Livre avec l'id {id} introuvable.");

        await _repository.DeleteAsync(id);
    }
}