using Books.Api.Services;

// ===== BOSHLANISH: ilovani sozlash =====
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();                         // Controller'larni yoqish
builder.Services.AddEndpointsApiExplorer();                // Swagger uchun
builder.Services.AddSwaggerGen();                          // Swagger hujjatini yaratish
builder.Services.AddSingleton<IBookService, BookService>(); // Servisni ro'yxatdan o'tkazish

var app = builder.Build();


// ===== Ilova ishlashi =====
app.UseSwagger();       // /swagger/v1/swagger.json
app.UseSwaggerUI();     // /swagger sahifasi
app.MapControllers();   // /api/books manzillarini ulash

app.Run();              // ===== TUGASH: server ishga tushadi =====
