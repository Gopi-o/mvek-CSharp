using Microsoft.AspNetCore.Mvc;
using FeedBackAPI.Models;

namespace FeedBackAPI.Controllers;

public class RegisterController : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterModel model)
    {
        if (!ModelState.IsValid)
        {
            // Ошибки будут автоматически показаны в View
            return View(model);
        }

        TempData["Success"] = $"Регистрация прошла успешно для {model.Login}";
        return RedirectToAction("Register");
    }
}