using Microsoft.AspNetCore.Mvc;
using FeedBackAPI.Models;

namespace FeedBackAPI.Controllers;

public class FeedBackController : Controller
{
    // GET
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(FeedBackModel model)
    {
        ViewData["Result"] = $"Спасибо, {model.UserName}! Ваше сообщение: {model.Message}";
        return View();
    }
}