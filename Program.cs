using Microsoft.EntityFrameworkCore;

// Використовуємо using, щоб з'єднання з БД автоматично закрилося
await using var db = new AppDbContext();

// 0. Очистимо таблицю для чистоти експерименту
Console.WriteLine("Очищення таблиці...");
await db.Products.ExecuteDeleteAsync();

// 1. ДОДАТИ 1 ЗАПИС
Console.WriteLine("\n1. Додавання 1 запису (Apple)...");
var product1 = new Product { Name = "Apple", Price = 1.99m, Stock = 100 };
db.Products.Add(product1);
await db.SaveChangesAsync();

// 2. ДОДАТИ ДЕКІЛЬКА ЗАПИСІВ
Console.WriteLine("\n2. Додавання декількох записів (Banana, Orange)...");
var newProducts = new List<Product>
{
    new Product { Name = "Banana", Price = 0.99m, Stock = 150 },
    new Product { Name = "Orange", Price = 2.49m, Stock = 80 }
};
db.Products.AddRange(newProducts);
await db.SaveChangesAsync();

// 7. ОТРИМАТИ КІЛЬКІСТЬ ЗАПИСІВ В ТАБЛИЦІ
var count = await db.Products.CountAsync();
Console.WriteLine($"\n7. Кількість записів: {count}"); // Очікуємо 3

Console.WriteLine("--- Поточний стан таблиці ---");
await PrintAllProducts(db);

// 3. ОНОВИТИ 1 ЗАПИС
Console.WriteLine("\n3. Оновлення 1 запису (Apple ціна 2.15)...");
var productToUpdate = await db.Products.FirstOrDefaultAsync(p => p.Name == "Apple");
if (productToUpdate != null)
{
    productToUpdate.Price = 2.15m;
    await db.SaveChangesAsync();
}

// 4. ОНОВИТИ ДЕКІЛЬКА ЗАПИСІВ
Console.WriteLine("\n4. Оновлення декількох записів (всім додати 10 Stock)...");
await db.Products
    .Where(p => p.Price < 3.0m)
    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + 10));

// 8. ОТРИМАТИ 1 ЗАПИС ЗА УМОВОЮ
Console.WriteLine("\n8. Отримати 1 запис (Banana)...");
var banana = await db.Products.FirstOrDefaultAsync(p => p.Name == "Banana");
if (banana != null)
{
    Console.WriteLine($"Знайдено: {banana.Name}, Ціна: {banana.Price}, Запас: {banana.Stock}");
}

// 9. ОТРИМАТИ ДЕКІЛЬКА ЗАПИСІВ ЗА УМОВОЮ
Console.WriteLine("\n9. Отримати декілька записів (Запас > 100)...");
var highStockProducts = await db.Products
    .Where(p => p.Stock > 100)
    .ToListAsync();

foreach (var p in highStockProducts)
{
    Console.WriteLine($"Знайдено: {p.Name}, Ціна: {p.Price}, Запас: {p.Stock}");
}

// 5. ВИДАЛИТИ 1 ЗАПИС
Console.WriteLine("\n5. Видалення 1 запису (Orange)...");
var productToDelete = await db.Products.FirstOrDefaultAsync(p => p.Name == "Orange");
if (productToDelete != null)
{
    db.Products.Remove(productToDelete);
    await db.SaveChangesAsync();
}

Console.WriteLine("--- Стан після видалення 'Orange' ---");
await PrintAllProducts(db);

// 6. ВИДАЛИТИ ДЕКІЛЬКА ЗАПИСІВ
Console.WriteLine("\n6. Видалення декількох записів (всіх, що залишились)...");
await db.Products.ExecuteDeleteAsync();

var finalCount = await db.Products.CountAsync();
Console.WriteLine($"Кінцева кількість записів: {finalCount}"); // Очікуємо 0

// Допоміжна функція для друку
static async Task PrintAllProducts(AppDbContext context)
{
    var all = await context.Products.ToListAsync();
    if (!all.Any())
    {
        Console.WriteLine("(Таблиця порожня)");
        return;
    }

    foreach (var p in all)
    {
        Console.WriteLine($"  ID: {p.Id}, Назва: {p.Name}, Ціна: {p.Price}, Запас: {p.Stock}");
    }
}