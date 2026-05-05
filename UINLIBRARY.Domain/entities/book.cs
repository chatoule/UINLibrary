namespace UINLibrary.Domain.Entities;

public enum Categorie
{
    Science,
    Litterature,
    Histoire,
    Technique,
    Autre
}

public class Book
{
    public Guid Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Auteur { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int AnneePublication { get; set; }
    public Categorie Categorie { get; set; }
    public bool Disponible { get; set; } = true;
    public DateTime DateAjout { get; set; } = DateTime.UtcNow;
    public string AjouteParUserId { get; set; } = string.Empty;
}
