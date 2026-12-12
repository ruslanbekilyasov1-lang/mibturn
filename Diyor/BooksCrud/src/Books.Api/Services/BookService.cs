using System.Text.Json;
using Books.Api.Models;

namespace Books.Api.Services;

// BookService - kitoblarni Data/Books.json faylida saqlaydi.
public class BookService : IBookService
{
    private readonly string _filePath;

    // JSON chiroyli (tushunarli) yozilishi uchun
    private static readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public BookService(IWebHostEnvironment env)
    {
        // Fayl yo'li: <loyiha papkasi>/Data/Books.json
        _filePath = Path.Combine(env.ContentRootPath, "Data", "Books.json");

        // Fayl yo'q bo'lsa, bo'sh ro'yxat bilan yaratamiz
        if (!File.Exists(_filePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, "[]");
        }
    }

    // ---------- Yordamchi metodlar: faylni o'qish va yozish ----------

    private List<Book> Read()
    {
        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json)) return new List<Book>();
        return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
    }

    private void Write(List<Book> books)
    {
        File.WriteAllText(_filePath, JsonSerializer.Serialize(books, _options));
    }

    // ---------- CRUD ----------

    public Guid Add(Book book)
    {
        var books = Read();
        book.BookId = Guid.NewGuid();   // yangi Id
        books.Add(book);
        Write(books);
        return book.BookId;
    }

    public void Update(Guid id, Book book)
    {
        var books = Read();
        var old = books.FirstOrDefault(b => b.BookId == id);
        if (old == null) return;        // topilmadi - hech narsa qilmaymiz

        old.Title = book.Title;
        old.Author = book.Author;
        old.Year = book.Year;
        old.Price = book.Price;
        Write(books);
    }

    public void Delete(Guid id)
    {
        var books = Read();
        var book = books.FirstOrDefault(b => b.BookId == id);
        if (book == null) return;       // topilmadi - hech narsa qilmaymiz

        books.Remove(book);
        Write(books);
    }

    public List<Book> GetAll()
    {
        return Read();
    }

    public Book? GetById(Guid id)
    {
        return Read().FirstOrDefault(b => b.BookId == id);
    }
}
