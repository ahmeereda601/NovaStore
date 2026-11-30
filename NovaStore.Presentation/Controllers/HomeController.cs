
using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;

namespace NovaStore.Presentation.Controllers;

public class HomeController(IStoreService store) : Controller
{
    public IActionResult Index()
    {
        ViewBag.Featured = store.Products()
            .Where(x => x.Featured)
            .ToList();

        ViewBag.New = store.Products()
            .Take(8)
            .ToList();

        var accountIdValue = HttpContext.Session.GetString("AccountId");

        var account = int.TryParse(accountIdValue, out int accountId)
            ? store.FindAccount(accountId)
            : null;

        ViewBag.FavoriteProductIds = account?.FavoriteProductIds ?? new List<int>();

        return View();
    }

    public IActionResult Error() => View();
}
