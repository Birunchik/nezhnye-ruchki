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
        var busy = db.Appointments.Where(a => a.Slot >= DateTime.Today)
            .Select(a => new { a.MasterId, a.Slot }).ToList();
        ViewBag.Slots = Master.All.ToDictionary(m => m.Id, m =>
            Slots(m).Except(busy.Where(a => a.MasterId == m.Id).Select(a => a.Slot!.Value)).ToArray());
        return View(Basket.ToList());
    }

    static IEnumerable<DateTime> Slots(Master master) =>
        from day in Enumerable.Range(1, 7)
        from hour in Enumerable.Range(master.Start, master.End - master.Start)
        select DateTime.SpecifyKind(DateTime.Today.AddDays(day).AddHours(hour), DateTimeKind.Unspecified);

    [HttpPost]
    public IActionResult Add(int service, int? masterId)
    {
        if (!Massage.All.Any(m => m.Id == service)) return BadRequest();
        if (masterId.HasValue && !Master.All.Any(m => m.Id == masterId)) return BadRequest();
        var item = new Appointment { Owner = User.Identity!.Name!, Service = service };
        db.Add(item);
        db.SaveChanges();
        return RedirectToAction("Index", new { itemId = item.Id, masterId });
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        Basket.Where(a => a.Id == id).ExecuteDelete();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Book(int id, int masterId, DateTime slot)
    {
        var item = Basket.SingleOrDefault(a => a.Id == id);
        var master = Master.All.SingleOrDefault(m => m.Id == masterId);
        if (item == null || master == null || !Slots(master).Contains(slot)) return BadRequest();
        item.MasterId = master.Id;
        item.Slot = slot;
        try { db.SaveChanges(); }
        catch (DbUpdateConcurrencyException) { return RedirectToAction("Index"); }
        catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            TempData["Notice"] = "Это время уже занято. Выберите другое.";
            return RedirectToAction("Index");
        }
        return RedirectToAction("UserProducts", "Product");
    }
}

