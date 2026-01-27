using Microsoft.AspNetCore.Mvc;
using LoginSystem.Models;

public class AccountController : Controller
{
    private readonly AuthService _authService;

    public AccountController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var token = await _authService.LoginAsync(model.Email, model.Password);
        if (token == null)
        {
            ViewBag.Error = "Invalid credentials";
            return View(model);
        }

        // Store JWT in session
        HttpContext.Session.SetString("JWT", token);

        // Store user email in session (for HomeController to check)
        HttpContext.Session.SetString("User", model.Email);

        return RedirectToAction("Index", "Home");  // ✅ CHANGED
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("JWT");
        return RedirectToAction("Login");
    }
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authService.RegisterAsync(model.Name, model.Email, model.Password);
            TempData["Success"] = "Registration successful! You can login now.";
            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(model);
        }
    }


}

