using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;
using ShopInventory.Data;
using ShopInventory.Models;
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
builder.Services.AddScoped<AgentTools>();
builder.Services.AddScoped<AgentService>();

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

app.MapPost("/ai/agent",
    async (AgentRequest request, AgentService agent) =>
    {
        try
        {
            string promptPath = Path.Combine(AppContext.BaseDirectory,
                "Prompts", "ai3-system.txt");

            if (!File.Exists(promptPath))
                return Results.Problem($"Prompt file not found: {promptPath}");

            string instructions = await File.ReadAllTextAsync(promptPath);

            var result = await agent.RunAsync(instructions, request.Text);
            return Results.Ok(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("=== AI AGENT ERROR ===");
            Console.WriteLine(ex.ToString());
            Console.WriteLine("======================");

            string message = ex.Message;
            if (ex.InnerException != null)
                message += " | " + ex.InnerException.Message;

            return Results.Problem($"AI error: {message}");
        }
    });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();