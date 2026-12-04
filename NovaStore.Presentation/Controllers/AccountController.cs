using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;

namespace NovaStore.Presentation.Controllers;

public class AccountController(IUserService users, IStoreService store) : Controller
{
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return await AuthenticatedDestinationAsync();

        return View(new RegisterInput());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        var (user, result) = await users.RegisterAsync(input);
        if (!result.Succeeded || user is null)
        {
            AddIdentityErrors(result.Errors, nameof(input.UserName));
            return View(input);
        }

        SetCustomerSession(user);
        TempData["Toast"] = "Welcome to NOVA! Your account has been created.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null, string accountType = "User")
    {
        if (User.Identity?.IsAuthenticated == true)
            return await AuthenticatedDestinationAsync();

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

        var (user, result) = await users.LoginAsync(input);
        if (!result.Succeeded || user is null)
        {
            ModelState.AddModelError(string.Empty,
                "The username, password, or selected account type is incorrect.");
            return View(input);
        }

        SetCustomerSession(user);
        TempData["Toast"] = "You are now signed in.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return await users.IsInRoleAsync(user, "Admin")
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = "User"), HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await CurrentUserAsync();
        if (user is null)
            return Challenge();

        return View(new ProfileInput
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Phone = user.PhoneNumber ?? string.Empty
        });
    }

    [Authorize(Roles = "User"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        var user = await CurrentUserAsync();
        if (user is null)
            return Challenge();

        var result = await users.UpdateProfileAsync(user, input);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result.Errors, nameof(input.Email));
            return View(input);
        }

        SetCustomerSession(user);
        TempData["Toast"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = "User"), HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var user = await CurrentUserAsync();
        if (user is null)
            return Challenge();

        var email = user.Email ?? string.Empty;
        var orders = store.Orders()
            .Where(order => string.Equals(
                order.Customer.Email,
                email,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
        return View(orders);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await users.SignOutAsync();
        HttpContext.Session.Remove("CustomerEmail");
        HttpContext.Session.Remove("CustomerName");
        HttpContext.Session.Remove("AccountId");
        HttpContext.Session.Remove("RememberMe");
        TempData["Toast"] = "You have been signed out.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task<ApplicationUser?> CurrentUserAsync() =>
        CurrentUserId is { Length: > 0 } userId
            ? await users.FindByIdAsync(userId)
            : null;

    private async Task<IActionResult> AuthenticatedDestinationAsync()
    {
        var user = await CurrentUserAsync();
        if (user is not null && await users.IsInRoleAsync(user, "Admin"))
            return RedirectToAction("Index", "Admin");

        return RedirectToAction(nameof(Profile));
    }

    private void SetCustomerSession(ApplicationUser user)
    {
        if (user.StoreAccountId is not int accountId)
            return;

        HttpContext.Session.SetString("AccountId", accountId.ToString());
        HttpContext.Session.SetString("CustomerEmail", user.Email ?? string.Empty);
        HttpContext.Session.SetString("CustomerName", user.FullName);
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
