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

// Тимчасова адреса для перевірки (Крок 4), потім видалимо
app.MapGet("/ai/test", async (AiService ai) =>
    await ai.AskAsync("You are a helpful assistant.",
        "Say hello in one short sentence."));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();