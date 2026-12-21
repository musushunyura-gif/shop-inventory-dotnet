using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using ShopInventory.Data;
using ShopInventory.Models;
using ShopInventory.Services;

namespace ShopInventory.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmbeddingService _embeddings;
        private readonly VectorStore _vectorStore;
        private readonly AiService _aiService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            AppDbContext context,
            EmbeddingService embeddings,
            VectorStore vectorStore,
            AiService aiService,
            ILogger<ProductsController> logger)
        {
            _context = context;
            _embeddings = embeddings;
            _vectorStore = vectorStore;
            _aiService = aiService;
            _logger = logger;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(ProductSorter.SortByQuantity(products));
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Quantity,Price")] Product product)
        {
            if (!ProductValidator.IsValid(product))
            {
                ModelState.AddModelError("", "Кількість і ціна не можуть бути від'ємними.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();

                string content = BuildFragmentContent(product);
                float[] vector = await _embeddings.CreateAsync(content);
                await _vectorStore.SaveAsync(product.Id, content, vector);

                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Quantity,Price")] Product product)
        {
            if (id != product.Id) return NotFound();

            if (!ProductValidator.IsValid(product))
            {
                ModelState.AddModelError("", "Кількість і ціна не можуть бути від'ємними.");
                return View(product);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();

                    string content = BuildFragmentContent(product);
                    float[] vector = await _embeddings.CreateAsync(content);
                    await _vectorStore.SaveAsync(product.Id, content, vector);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            await _vectorStore.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/ImportInvoice (AI-1)
        public IActionResult ImportInvoice()
        {
            return View();
        }

        // POST: Products/ParseInvoice (AI-1)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ai")]
        public async Task<IActionResult> ParseInvoice(string invoiceText)
        {
            if (string.IsNullOrWhiteSpace(invoiceText))
            {
                ViewBag.Error = "Введіть текст накладної.";
                ViewBag.InvoiceText = invoiceText;
                return View("ImportInvoice");
            }

            if (invoiceText.Length > 4000)
            {
                ViewBag.Error = "Текст накладної задовгий (максимум 4000 символів).";
                ViewBag.InvoiceText = invoiceText;
                return View("ImportInvoice");
            }

            try
            {
                var result = await _aiService.ParseInvoiceAsync(invoiceText);

                if (result == null)
                {
                    ViewBag.Error = "АІ-функція тимчасово недоступна, решта застосунку працює.";
                    ViewBag.InvoiceText = invoiceText;
                    return View("ImportInvoice");
                }

                return View("ImportInvoiceResult", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI-1 failed");
                ViewBag.Error = "АІ-функція тимчасово недоступна, решта застосунку працює.";
                ViewBag.InvoiceText = invoiceText;
                return View("ImportInvoice");
            }
        }

        // POST: Products/SaveImported
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveImported(List<Product> products)
        {
            var validProducts = products
                .Where(p => ProductValidator.IsValid(p) && !string.IsNullOrWhiteSpace(p.Name))
                .ToList();

            if (validProducts.Count > 0)
            {
                _context.Products.AddRange(validProducts);
                await _context.SaveChangesAsync();

                foreach (var product in validProducts)
                {
                    string content = BuildFragmentContent(product);
                    float[] vector = await _embeddings.CreateAsync(content);
                    await _vectorStore.SaveAsync(product.Id, content, vector);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/AskAi (AI-2)
        public IActionResult AskAi()
        {
            return View();
        }

        // POST: Products/AskAi (AI-2)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ai")]
        public async Task<IActionResult> AskAi(string question)
        {
            ViewBag.Question = question;

            if (string.IsNullOrWhiteSpace(question))
            {
                ViewBag.Error = "Введіть запитання.";
                return View();
            }

            if (question.Length > 1000)
            {
                ViewBag.Error = "Запитання задовге (максимум 1000 символів).";
                return View();
            }

            try
            {
                string systemPrompt = await System.IO.File.ReadAllTextAsync(
                    Path.Combine(AppContext.BaseDirectory, "Prompts", "ai2-system.txt"));

                float[] q = await _embeddings.CreateAsync(question);
                List<(int Id, string Content)> found = await _vectorStore.SearchAsync(q);

                string context = string.Join("\n",
                    found.Select((item, i) => $"[{i + 1}] {item.Content}"));
                string message = PromptData.Wrap("context", context) + "\n" +
                                 PromptData.Wrap("question", question);

                string answer = await _aiService.AskAsync(systemPrompt, message, "ai-2");

                ViewBag.Found = found.Select(f => f.Content).ToList();
                ViewBag.Answer = answer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI-2 failed");
                ViewBag.Error = "АІ-функція тимчасово недоступна, решта застосунку працює.";
            }

            return View();
        }

        // GET: Products/Agent (AI-3)
        public async Task<IActionResult> Agent()
        {
            ViewBag.Products = await _context.Products.ToListAsync();
            return View();
        }

        private static string BuildFragmentContent(Product product)
        {
            return $"Title: {product.Name}. Text: Кількість: {product.Quantity}, Ціна: {product.Price}";
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}