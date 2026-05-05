using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using UINLibrary.Application.UseCases.Books;
using UINLibrary.Application.UndoRedo;
using UINLibrary.Domain.Entities;

namespace UINLibrary.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly GetAllBooksHandler _getAllHandler;
    private readonly GetBookByIdHandler _getByIdHandler;
    private readonly UpdateBookHandler _updateHandler;
    private readonly DeleteBookHandler _deleteHandler;
    private readonly UndoRedoManager _undoRedoManager;
    private readonly IServiceScopeFactory _scopeFactory;

    public BooksController(
        GetAllBooksHandler getAllHandler,
        GetBookByIdHandler getByIdHandler,
        UpdateBookHandler updateHandler,
        DeleteBookHandler deleteHandler,
        UndoRedoManager undoRedoManager,
        IServiceScopeFactory scopeFactory)
    {
        _getAllHandler = getAllHandler;
        _getByIdHandler = getByIdHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _undoRedoManager = undoRedoManager;
        _scopeFactory = scopeFactory;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        var books = await _getAllHandler.HandleAsync(page, pageSize);
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var book = await _getByIdHandler.HandleAsync(id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Book book)
    {
        book.Id = Guid.NewGuid();
        book.DateAjout = DateTime.UtcNow;
        book.Disponible = true;
        var command = new CreateBookCommand(_scopeFactory, book);
        await _undoRedoManager.ExecuteAsync(command);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Book updatedBook)
    {
        var oldBook = await _getByIdHandler.HandleAsync(id);
        if (oldBook == null) return NotFound();

        updatedBook.Id = id;
        var command = new UpdateBookCommand(_scopeFactory, oldBook, updatedBook);
        await _undoRedoManager.ExecuteAsync(command);
        return Ok(updatedBook);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var book = await _getByIdHandler.HandleAsync(id);
        if (book == null) return NotFound();

        var command = new DeleteBookCommand(_scopeFactory, book);
        await _undoRedoManager.ExecuteAsync(command);
        return NoContent();
    }

    [HttpPost("undo")]
    public async Task<IActionResult> Undo()
    {
        if (!_undoRedoManager.CanUndo)
            return BadRequest("Rien à annuler.");
        await _undoRedoManager.UndoAsync();
        return Ok("Opération annulée.");
    }

    [HttpPost("redo")]
    public async Task<IActionResult> Redo()
    {
        if (!_undoRedoManager.CanRedo)
            return BadRequest("Rien à refaire.");
        await _undoRedoManager.RedoAsync();
        return Ok("Opération refaite.");
    }
}