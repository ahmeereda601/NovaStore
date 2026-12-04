
using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;
using System.Security.Claims;

namespace NovaStore.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IStoreService _store;
    private readonly IUserService _users;

    public HomeController(IStoreService store, IUserService users)
    {
        _store = store;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Featured = _store.Products()
            .Where(x => x.Featured)
            .ToList();

        ViewBag.New = _store.Products()
            .Take(8)
            .ToList();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = string.IsNullOrEmpty(userId) ? null : await _users.FindById(userId);
        ViewBag.FavoriteProductIds = user?.FavoriteProductIds ?? new List<int>();

        return View();
    }

    public IActionResult Error() => View();
}
