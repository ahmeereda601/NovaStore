
using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;

namespace NovaStore.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IStoreService _store;

    public HomeController(IStoreService store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        ViewBag.Featured = _store.Products()
            .Where(x => x.Featured)
            .ToList();

        ViewBag.New = _store.Products()
            .Take(8)
            .ToList();

        var accountIdValue = User.FindFirst("StoreAccountId")?.Value;

        var account = int.TryParse(accountIdValue, out int accountId)
            ? _store.FindAccount(accountId)
            : null;

        ViewBag.FavoriteProductIds = account?.FavoriteProductIds ?? new List<int>();

        return View();
    }

    public IActionResult Error() => View();
}
