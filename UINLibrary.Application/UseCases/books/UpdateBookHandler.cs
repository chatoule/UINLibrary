using UINLibrary.Domain.Entities;
using UINLibrary.Domain.Interfaces;

namespace UINLibrary.Application.UseCases.Books;

public class UpdateBookHandler
{
    private readonly IBookRepository _repository;

    public UpdateBookHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<Book?> HandleAsync(Guid id, Book updatedBook)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return null;

        existing.Titre = updatedBook.Titre;
        existing.Auteur = updatedBook.Auteur;
        existing.ISBN = updatedBook.ISBN;
        existing.AnneePublication = updatedBook.AnneePublication;
        existing.Categorie = updatedBook.Categorie;
        existing.Disponible = updatedBook.Disponible;

        return await _repository.UpdateAsync(existing);
    }
}
