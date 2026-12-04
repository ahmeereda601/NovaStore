using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.Presentation.Controllers;

public class CheckoutController : Controller
{
    private readonly IStoreService _store;
    private readonly PaymentService _paymentService;

    public CheckoutController(IStoreService store, PaymentService paymentService)
    {
        _store = store;
        _paymentService = paymentService;
    }

    public IActionResult Index()
    {
        var lines = HttpContext.Session.Details(_store);

        if (lines.Count == 0)
            return RedirectToAction("Index", "Cart");

        ViewBag.Lines = lines;

        return View(new CheckoutInput());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(CheckoutInput input)
    {
        var lines = HttpContext.Session.Details(_store);

        if (lines.Count == 0)
            return RedirectToAction("Index", "Cart");

        if (!_paymentService.IsValidPaymentMethod(input.PaymentMethod))
        {
            ModelState.AddModelError(
                nameof(input.PaymentMethod),
                "Please select a valid payment method."
            );
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Lines = lines;
            return View(input);
        }

        if (lines.Any(x => x.Quantity <= 0 || x.Quantity > x.Product.Stock))
        {
            ModelState.AddModelError(
                "",
                "Some items are out of stock. Please update your cart."
            );

            ViewBag.Lines = lines;
            return View(input);
        }

        var sub = lines.Sum(x => x.Total);
        var shipping = sub >= 200 ? 0 : 15;

        var order = new Order
        {
            Id = "NV-" +
                 DateTime.UtcNow.ToString("yyyyMMdd") +
                 "-" +
                 Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
            Customer = input,
            CustomerId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Subtotal = sub,
            Shipping = shipping,

            Items = lines.Select(x => new OrderItem
            {
                Name = x.Product.Name,
                Price = x.Product.Price,
                Quantity = x.Quantity,
                Image = x.Product.Image
            }).ToList()
        };
        _store.AddOrder(order);

        foreach (var line in lines)
        {
            var item = _store.Find(line.Product.Id);

            if (item != null)
            {
                item.Stock -= line.Quantity;
                _store.Upsert(item);
            }
        }

        HttpContext.Session.SetCart(new());

        return RedirectToAction("Success", new { id = order.Id });
    }

    public IActionResult Success(string id)
    {
        var order = _store.Orders()
            .FirstOrDefault(x => x.Id == id);

        if (order == null)
            return NotFound();

        return View(order);
    }
}
