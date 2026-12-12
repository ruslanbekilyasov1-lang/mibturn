using Books.Api.Models;

namespace Books.Api.Services;

// IBookService - servis "shartnomasi".
// Controller faqat shu interfeysni biladi, ichkarida nima bo'layotganini (JSON fayl) bilmaydi.
public interface IBookService
{
    // Yangi kitob qo'shadi va uning yangi BookId sini qaytaradi
    Guid Add(Book book);

    // Id bo'yicha kitobni tahrirlaydi
    void Update(Guid id, Book book);

    // Id bo'yicha kitobni o'chiradi 
    void Delete(Guid id);

    // Barcha kitoblarni qaytaradi
    List<Book> GetAll();

    // Id bo'yicha bitta kitobni qaytaradi (topilmasa null)
    Book? GetById(Guid id);
}
