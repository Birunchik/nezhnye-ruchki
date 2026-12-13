using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salon.Data;
using Salon.Models;

namespace Salon.Controllers;

public class ProductController(ApplicationDbContext db) : Controller
{
    public IActionResult Index(int? masterId)
    {
        ViewBag.Master = Master.All.FirstOrDefault(m => m.Id == masterId);
        return View(Massage.All);
    }

    [Authorize]
    public IActionResult UserProducts() => View(db.Appointments
        .Where(a => a.Owner == User.Identity!.Name && a.Slot != null).OrderBy(a => a.Slot).ToList());
}
