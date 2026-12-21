using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;
using ShopInventory.Data;
using ShopInventory.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IChatClient>(_ =>
{
    var http = new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["Ollama:Endpoint"]!),
        Timeout = TimeSpan.FromMinutes(3)
    };
    return new OllamaApiClient(http, builder.Configuration["Ollama:ChatModel"]!);
});

builder.Services.AddSingleton<AiService>();
builder.Services.AddSingleton<EmbeddingService>();
builder.Services.AddSingleton<VectorStore>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Тимчасова перевірка довжини вектора (Крок 4)
app.MapGet("/ai/embed-test", async (EmbeddingService emb) =>
    (await emb.CreateAsync("тест")).Length);

// Переіндексація всіх записів (Крок 5)
app.MapGet("/ai/reindex", async (AppDbContext db, EmbeddingService emb, VectorStore store) =>
{
    var products = await db.Products.ToListAsync();
    foreach (var product in products)
    {
        string content = $"Title: {product.Name}. Text: Кількість: {product.Quantity}, Ціна: {product.Price}";
        float[] vector = await emb.CreateAsync(content);
        await store.SaveAsync(product.Id, content, vector);
    }
    return Results.Ok($"Проіндексовано записів: {products.Count}");
});

// Тимчасова перевірка пошуку (Крок 6)
app.MapGet("/ai/search-test", async (string q, EmbeddingService emb, VectorStore store) =>
{
    float[] vector = await emb.CreateAsync(q);
    var found = await store.SearchAsync(vector);
    return Results.Ok(found);
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();