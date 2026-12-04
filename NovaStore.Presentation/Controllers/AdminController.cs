using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;

namespace NovaStore.Presentation.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IStoreService _store;
    private readonly IUserService _users;

    public AdminController(IStoreService store, IUserService users)
    {
        _store = store;
        _users = users;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null) =>
        RedirectToAction("Login", "Account", new { accountType = "Admin", returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _users.SignOut();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Index()
    {
        ViewBag.Orders = _store.Orders();
        return View(_store.Products());
    }

    public IActionResult Details(int id)
    {
        var product = _store.Find(id);
        return product is null ? NotFound() : View(product);
    }

    public IActionResult Edit(int id = 0)
    {
        ViewBag.Categories = _store.Categories();
        return View(id == 0 ? new Product() : _store.Find(id) ?? new Product());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Product product)
    {
        if (!ModelState.IsValid ||
            !_store.Categories().Any(category =>
                category.Name.Equals(product.Category, StringComparison.OrdinalIgnoreCase)))
        {
            if (ModelState.IsValid)
                ModelState.AddModelError(nameof(product.Category), "Choose an existing category.");
            ViewBag.Categories = _store.Categories();
            return View(product);
        }

        _store.Upsert(product);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _store.Delete(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Categories()
    {
        ViewBag.Products = _store.Products();
        return View(_store.Categories());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddCategory(Category category)
    {
        if (!ModelState.IsValid || !_store.AddCategory(category))
            TempData["CategoryError"] = "Enter a valid category name that is not already in use.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult EditCategory(Category category)
    {
        if (!ModelState.IsValid || !_store.UpdateCategory(category))
            TempData["CategoryError"] = "Category could not be updated. Check its name and try again.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteCategory(int id)
    {
        if (!_store.DeleteCategory(id))
            TempData["CategoryError"] = "Move or delete this category's products before deleting the category.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Status(string id, string status)
    {
        if (new[] { "New", "Processing", "Shipped", "Delivered", "Cancelled" }.Contains(status))
            _store.UpdateStatus(id, status);
        return RedirectToAction(nameof(Index));
    }
}
