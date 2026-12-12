namespace Books.Api.Models;

// Book - kitob modeli. JSON faylda va API'da shu shaklda yuradi.
public class Book
{
    // Kitobning noyob raqami (servis o'zi yaratadi)
    public Guid BookId { get; set; }

    // Kitob nomi
    public string Title { get; set; } = string.Empty;

    // Muallif
    public string Author { get; set; } = string.Empty;

    // Nashr yili
    public int Year { get; set; }

    // Narxi
    public decimal Price { get; set; }
}
