using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Salon.Data;
using Salon.Models;

namespace Salon.Controllers;

[Authorize, AutoValidateAntiforgeryToken]
public class CartController(ApplicationDbContext db) : Controller
{
    IQueryable<Appointment> Basket => db.Appointments.Where(a => a.Owner == User.Identity!.Name && a.Slot == null);

    public IActionResult Index()
    {
        var busy = db.Appointments.Where(a => a.Slot != null).Select(a => a.Slot).ToList();
        ViewBag.Slots = Slots().Where(s => !busy.Contains(s)).ToList();
        return View(Basket.ToList());
    }

    static IEnumerable<DateTime> Slots() =>
        from day in Enumerable.Range(1, 7)
        from hour in Enumerable.Range(10, 10)
        select DateTime.Today.AddDays(day).AddHours(hour);

    [HttpPost]
    public IActionResult Add(int service)
    {
        if (!Massage.All.Any(m => m.Id == service)) return BadRequest();
        db.Add(new Appointment { Owner = User.Identity!.Name!, Service = service });
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        Basket.Where(a => a.Id == id).ExecuteDelete();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Book(int id, DateTime slot)
    {
        var item = Basket.SingleOrDefault(a => a.Id == id);
        if (item == null || !Slots().Contains(slot)) return BadRequest();
        item.Slot = slot;
        try { db.SaveChanges(); }
        catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            TempData["Notice"] = "Это время уже занято. Выберите другое.";
            return RedirectToAction("Index");
        }
        return RedirectToAction("UserProducts", "Product");
    }
}
