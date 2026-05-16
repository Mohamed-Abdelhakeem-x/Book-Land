using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Data;
using Project.Extensions;
using Project.Models;

namespace Project.Controllers;

[Authorize(Roles = "User")]
public class CartController : Controller
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            return Json(new { success = false, message = "Book not found." });
        }

        var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();

        var existingItem = cart.FirstOrDefault(c => c.BookId == bookId);
        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                BookId = book.Id,
                Title = book.Title,
                Price = book.Price,
                Quantity = 1
            });
        }

        HttpContext.Session.Set("Cart", cart);
        return Json(new { success = true, count = cart.Sum(c => c.Quantity) });
    }

    [HttpPost]
    public IActionResult RemoveFromCart(int bookId)
    {
        var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
        var itemToRemove = cart.FirstOrDefault(c => c.BookId == bookId);

        if (itemToRemove != null)
        {
            cart.Remove(itemToRemove);
            HttpContext.Session.Set("Cart", cart);
        }

        return RedirectToAction("Index");
    }
}
