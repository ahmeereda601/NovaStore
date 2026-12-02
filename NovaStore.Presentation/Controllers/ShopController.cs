
using Microsoft.AspNetCore.Mvc;
using NovaStore.DataAccess.Models;
using NovaStore.BusinessLogic.Services;

namespace NovaStore.Presentation.Controllers;

public class ShopController(IStoreService store) : Controller
{
    public IActionResult Index(string? category, string? q, string sort = "featured")
    {
        var all = store.Products().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
            all = all.Where(x => x.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(q))
            all = all.Where(x =>
                x.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.Description.Contains(q, StringComparison.OrdinalIgnoreCase));

        if (sort == "under")
            all = all.Where(x => x.Price < 200);
        else if (sort == "over")
            all = all.Where(x => x.Price > 200);

        all = sort switch
        {
            "price-low" => all.OrderBy(x => x.Price),
            "price-high" => all.OrderByDescending(x => x.Price),
            "name" => all.OrderBy(x => x.Name),
            _ => all.OrderByDescending(x => x.Featured).ThenBy(x => x.Id)
        };

        ViewBag.Category = category;
        ViewBag.Query = q;
        ViewBag.Sort = sort;
        ViewBag.Categories = store.Categories().Select(x => x.Name).Order().ToList();

        var accountIdValue = HttpContext.Session.GetString("AccountId");

        var account = int.TryParse(accountIdValue, out int accountId)
            ? store.FindAccount(accountId)
            : null;

        ViewBag.FavoriteProductIds = account?.FavoriteProductIds ?? new List<int>();

        return View(all.ToList());
    }

    public IActionResult Details(int id)
    {
        var p = store.Find(id);

        if (p == null)
            return NotFound();

        ViewBag.Related = store.Products()
            .Where(x => x.Category == p.Category && x.Id != id)
            .Take(4)
            .ToList();

        var accountIdValue = HttpContext.Session.GetString("AccountId");

        var account = int.TryParse(accountIdValue, out int accountId)
            ? store.FindAccount(accountId)
            : null;

        ViewBag.FavoriteProductIds = account?.FavoriteProductIds ?? new List<int>();

        return View(BuildDetailsModel(p, account));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddReview(int id, ReviewInput input)
    {
        var account = CurrentCustomer();
        if (account is null)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Details), new { id }) });
        var product = store.Find(id);
        if (product is null) return NotFound();

        if (!ModelState.IsValid)
            return View("Details", BuildDetailsModel(product, account, input));
        if (!store.AddReview(id, account.Id, account.FullName, input))
        {
            TempData["ReviewError"] = "You have already reviewed this product, or the review could not be saved.";
        }
        else TempData["Toast"] = "Your review has been saved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Helpful(int reviewId, int productId)
    {
        var account = CurrentCustomer();
        if (account is null)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Details), new { id = productId }) });
        if (store.AddHelpfulVote(reviewId, account.Id)) TempData["Toast"] = "Thanks for your feedback.";
        else TempData["ReviewError"] = "You have already voted, or this vote is not available.";
        return RedirectToAction(nameof(Details), new { id = productId });
    }

    private CustomerAccount? CurrentCustomer()
    {
        return int.TryParse(HttpContext.Session.GetString("AccountId"), out var accountId)
            ? store.FindAccount(accountId) : null;
    }

    private ProductDetailsViewModel BuildDetailsModel(Product product, CustomerAccount? account, ReviewInput? input = null)
    {
        var reviews = store.Reviews(product.Id);
        ViewBag.Related = store.Products()
            .Where(x => x.Category == product.Category && x.Id != product.Id)
            .Take(4)
            .ToList();
        ViewBag.FavoriteProductIds = account?.FavoriteProductIds ?? new List<int>();
        return new ProductDetailsViewModel
        {
            Product = product,
            Reviews = reviews,
            Rating = store.GetRatingSummary(product.Id),
            ReviewInput = input ?? new ReviewInput(),
            IsAuthenticated = account is not null,
            CurrentCustomerId = account?.Id,
            HasReviewed = account is not null && reviews.Any(x => x.CustomerId == account.Id)
        };
    }

    [HttpGet]
    public IActionResult Favorites()
    {
        var accountIdValue = HttpContext.Session.GetString("AccountId");

        if (!int.TryParse(accountIdValue, out int accountId))
        {
            return RedirectToAction("Login", "Account", new
            {
                returnUrl = "/Shop/Favorites"
            });
        }

        var account = store.FindAccount(accountId);

        if (account == null)
            return RedirectToAction("Login", "Account");

        var products = store.Products()
            .Where(p => account.FavoriteProductIds.Contains(p.Id))
            .ToList();

        ViewBag.FavoriteProductIds = account.FavoriteProductIds;

        return View(products);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddFavorite(int id, string? returnUrl = null)
    {
        var accountIdValue = HttpContext.Session.GetString("AccountId");

        if (!int.TryParse(accountIdValue, out int accountId))
        {
            var destination = returnUrl ?? Url.Action(nameof(Details), new { id });

            return RedirectToAction("Login", "Account", new
            {
                returnUrl = destination
            });
        }

        if (store.AddFavorite(accountId, id))
            TempData["Toast"] = "Added to your favorites.";
        else
            TempData["Toast"] = "Could not add this product to favorites.";

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFavorite(int id, string? returnUrl = null)
    {
        var accountIdValue = HttpContext.Session.GetString("AccountId");

        if (!int.TryParse(accountIdValue, out int accountId))
            return RedirectToAction("Login", "Account");

        if (store.RemoveFavorite(accountId, id))
            TempData["Toast"] = "Removed from your favorites.";
        else
            TempData["Toast"] = "Could not remove this product.";

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Favorites));
    }
}
