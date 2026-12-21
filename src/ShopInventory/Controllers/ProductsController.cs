using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopInventory.Data;
using ShopInventory.Models;
using ShopInventory.Services;

namespace ShopInventory.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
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
        public async Task<IActionResult> ParseInvoice(string invoiceText, [FromServices] AiService ai)
        {
            if (string.IsNullOrWhiteSpace(invoiceText))
            {
                ViewBag.Error = "Введіть текст накладної.";
                ViewBag.InvoiceText = invoiceText;
                return View("ImportInvoice");
            }

            var result = await ai.ParseInvoiceAsync(invoiceText);

            if (result == null)
            {
                ViewBag.Error = "АІ-функція тимчасово недоступна, спробуйте пізніше.";
                ViewBag.InvoiceText = invoiceText;
                return View("ImportInvoice");
            }

            return View("ImportInvoiceResult", result);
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
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}