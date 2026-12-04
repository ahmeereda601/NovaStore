using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.Presentation.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _users;
    private readonly IStoreService _store;

    public AccountController(IUserService users, IStoreService store)
    {
        _users = users;
        _store = store;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return await AuthenticatedDestination();

        return View(new RegisterInput());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        var (user, result) = await _users.Register(input);
        if (!result.Succeeded || user is null)
        {
            AddIdentityErrors(result.Errors, nameof(input.UserName));
            return View(input);
        }

        TempData["Toast"] = "Welcome to NOVA! Your account has been created.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null, string accountType = "User")
    {
        if (User.Identity?.IsAuthenticated == true)
            return await AuthenticatedDestination();

        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginInput
        {
            AccountType = accountType is "Admin" or "User" ? accountType : "User"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
            return View(input);

        var (user, result) = await _users.Login(input);
        if (!result.Succeeded || user is null)
        {
            ModelState.AddModelError(string.Empty,
                "The username, password, or selected account type is incorrect.");
            return View(input);
        }

        TempData["Toast"] = "You are now signed in.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return await _users.IsInRole(user, "Admin")
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = "User"), HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await CurrentUser();
        if (user is null)
            return Challenge();

        return View(new ProfileInput
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Phone = user.PhoneNumber ?? string.Empty,
            Address = user.Address,
            City = user.City
        });
    }

    [Authorize(Roles = "User"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        var user = await CurrentUser();
        if (user is null)
            return Challenge();

        var result = await _users.UpdateProfile(user, input);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result.Errors, nameof(input.Email));
            return View(input);
        }

        TempData["Toast"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = "User"), HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var user = await CurrentUser();
        if (user is null)
            return Challenge();

        var email = user.Email ?? string.Empty;
        var orders = _store.Orders()
            .Where(order => order.CustomerId == user.Id ||
                (string.IsNullOrEmpty(order.CustomerId) && string.Equals(
                    order.Customer.Email,
                    email,
                    StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return View(orders);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _users.SignOut();
        TempData["Toast"] = "You have been signed out.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task<ApplicationUser?> CurrentUser() =>
        CurrentUserId is { Length: > 0 } userId
            ? await _users.FindById(userId)
            : null;

    private async Task<IActionResult> AuthenticatedDestination()
    {
        var user = await CurrentUser();
        if (user is not null && await _users.IsInRole(user, "Admin"))
            return RedirectToAction("Index", "Admin");

        return RedirectToAction(nameof(Profile));
    }

    private void AddIdentityErrors(IEnumerable<Microsoft.AspNetCore.Identity.IdentityError> errors,
        string fallbackKey)
    {
        foreach (var error in errors)
        {
            var key = error.Code.Contains("Email", StringComparison.OrdinalIgnoreCase)
                ? nameof(RegisterInput.Email)
                : error.Code.Contains("UserName", StringComparison.OrdinalIgnoreCase)
                    ? nameof(RegisterInput.UserName)
                    : error.Code.Contains("Password", StringComparison.OrdinalIgnoreCase)
                        ? nameof(RegisterInput.Password)
                        : fallbackKey;
            ModelState.AddModelError(key, error.Description);
        }
    }
}
