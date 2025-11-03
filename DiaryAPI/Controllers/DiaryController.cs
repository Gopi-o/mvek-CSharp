using Microsoft.AspNetCore.Mvc;
using DiaryAPI.Models;

namespace DiaryAPI.Controllers;

public class DiaryController : Controller
{
    private static Dictionary<int, DiaryModel> content = new ();
    
    // начальные записи при создании контроллера
    public DiaryController()
    {
        
        if (content.Count == 0)
        {
            var content1 = new DiaryModel
            {
                Title = "Первая запись",
                Description = "Это мое первое описание",
                Content = "Это полный текст моей первой записи в дневнике. Здесь я могу писать свои мысли и идеи.",
                Author = "Я"
            };
            content[content1.Id] = content1;

            var content2 = new DiaryModel
            {
                Title = "Вторая запись", 
                Description = "Описание второй записи",
                Content = "Это текст второй записи. Здесь я продолжаю вести свой дневник и записывать важные события.",
                Author = "Я"
            };
            content[content2.Id] = content2;
        }
    }

    
    
    
    
    [HttpGet("Diaries")]
    public ActionResult ListRows()
    {
        var list = content.Values
            .OrderByDescending(e => e.CreateTime)
            .ToList();
        return View(list);
    }

    [HttpGet("{id:int}")]
    public ActionResult Detail(int id)
    {
        if (!content.TryGetValue(id, out var model))
        {
            TempData["Error"] = $"Записи с идентификатором '{id}' не существует!";
            return RedirectToAction("ListRows");
        }
        return View(model);
    }

    [HttpGet("Create")]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost("Create")]
    public ActionResult Create([FromForm] DiaryModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var diary = new DiaryModel
        {
            Title = model.Title,
            Author = model.Author,
            Content = model.Content,
            Description = model.Description,
        };
        
        content[diary.Id] = diary;
        TempData["Success"] = $"Запись '{diary.DisplayTitle}' сохранена.";
        return RedirectToAction("ListRows");
    }

    [HttpGet("Edit/{id}")]
    public ActionResult Edit(int id)
    {
        if (!content.TryGetValue(id, out var entry))
        {
            TempData["Error"] = $"Записи с идентификатором '{id}' не существует!";
            return RedirectToAction("ListRows");
        }

        return View(entry);
    }
    
    [HttpPost("Edit/{id}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [FromForm] DiaryModel request)
    {
        if (!content.TryGetValue(id, out var model))
        {
            TempData["Error"] = $"Записи с идентификатором '{id}' не существует!";
            return RedirectToAction("ListRows");
        }

        if (!ModelState.IsValid)
        {
            return View(request);
        }

        model.Title = request.Title;
        model.Content = request.Content;
        model.Description = request.Description; 
        model.Author = request.Author;

        TempData["Success"] = $"Запись отредактирована '{model.DisplayTitle}'!";
        return RedirectToAction("ListRows");
    }
    
    [HttpGet("Cancel")]
    public IActionResult Cancel()
    {
        return RedirectToAction("ListRows");
    }
}