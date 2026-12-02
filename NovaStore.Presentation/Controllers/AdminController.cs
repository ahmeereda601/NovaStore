using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace NovaStore.Presentation.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(IStoreService store, IConfiguration config) : Controller
{
    [AllowAnonymous]
    [HttpGet] public IActionResult Login() => User.Identity?.IsAuthenticated == true ? RedirectToAction(nameof(Index)) : View();

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string password)
    {
        var expectedPassword = config["AdminPassword"];
        var providedBytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
        var expectedBytes = Encoding.UTF8.GetBytes(expectedPassword ?? string.Empty);

        if (expectedBytes.Length > 0 && CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes))
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "NovaStore Admin"),
                new Claim(ClaimTypes.Role, "Admin")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Error = string.IsNullOrWhiteSpace(expectedPassword)
            ? "Admin sign-in is not configured on this server."
            : "Incorrect password";
        return View();
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
    public IActionResult Index()
    {
        ViewBag.Orders = store.Orders(); return View(store.Products());
    }
    public IActionResult Details(int id)
    {
        var product = store.Find(id); return product is null ? NotFound() : View(product);
    }
    public IActionResult Edit(int id = 0)
    {
        ViewBag.Categories = store.Categories(); return View(id == 0 ? new Product() : store.Find(id) ?? new Product());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Product product)
    {
        if (!ModelState.IsValid || !store.Categories().Any(category => category.Name.Equals(product.Category, StringComparison.OrdinalIgnoreCase)))
        {
            if (ModelState.IsValid) ModelState.AddModelError(nameof(product.Category), "Choose an existing category.");
            ViewBag.Categories = store.Categories();
            return View(product);
        }
        store.Upsert(product); return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        store.Delete(id); return RedirectToAction(nameof(Index));
    }
    public IActionResult Categories()
    {
        ViewBag.Products = store.Products(); return View(store.Categories());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddCategory(Category category)
    {
        if (!ModelState.IsValid || !store.AddCategory(category)) TempData["CategoryError"] = "Enter a valid category name that is not already in use.";
        return RedirectToAction(nameof(Categories));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult EditCategory(Category category)
    {
        if (!ModelState.IsValid || !store.UpdateCategory(category)) TempData["CategoryError"] = "Category could not be updated. Check its name and try again.";
        return RedirectToAction(nameof(Categories));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteCategory(int id)
    {
        if (!store.DeleteCategory(id)) TempData["CategoryError"] = "Move or delete this category's products before deleting the category.";
        return RedirectToAction(nameof(Categories));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Status(string id, string status)
    {
        if (new[] { "New", "Processing", "Shipped", "Delivered", "Cancelled" }.Contains(status)) store.UpdateStatus(id, status);
        return RedirectToAction(nameof(Index));
    }
}
