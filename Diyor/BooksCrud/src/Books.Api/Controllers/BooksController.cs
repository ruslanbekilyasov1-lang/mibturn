using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers;

// Manzil: /api/books
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    // Servis Program.cs da ro'yxatdan o'tgan, shu yerga o'zi keladi
    public BooksController(IBookService service)
    {
        _service = service;
    }

    // GET /api/books - barcha kitoblar
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET /api/books/{id} - bitta kitob
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var book = _service.GetById(id);
        if (book == null) return NotFound("Kitob topilmadi");
        return Ok(book);
    }

    // POST /api/books - yangi kitob qo'shish
    [HttpPost]
    public IActionResult Add(Book book)
    {
        var newId = _service.Add(book);
        return Ok(newId);
    }

    // PUT /api/books/{id} - kitobni tahrirlash
    [HttpPut("{id}")]
    public IActionResult Update(Guid id, Book book)
    {
        // Avval kitob bormi, tekshiramiz
        if (_service.GetById(id) == null) return NotFound("Kitob topilmadi");

        _service.Update(id, book);
        return Ok("Kitob yangilandi");
    }

    // DELETE /api/books/{id} - kitobni o'chirish
    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        // Avval kitob bormi, tekshiramiz
        if (_service.GetById(id) == null) return NotFound("Kitob topilmadi");

        _service.Delete(id);
        return Ok("Kitob o'chirildi");
    }
}
