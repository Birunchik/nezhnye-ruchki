using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Salon.Models;

namespace Salon.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Text"] = "Лабораторная работа №2";
        ViewData["Lst"] = new SelectList(Massage.All.Select(m => new ListDemo(m.Id, m.Name)),
            "ListItemValue", "ListItemText");
        return View();
    }

    [HttpPost("/lab1.html"), HttpPost("/demo")]
    public IActionResult Demo() => Content("Форма получена. Данные не сохранены. Проверьте Network → Payload.");
}
