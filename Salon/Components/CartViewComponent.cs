using Microsoft.AspNetCore.Mvc;
using Salon.Data;
using Salon.Models;

namespace Salon.Components;

public class CartViewComponent(ApplicationDbContext db) : ViewComponent
{
    public IViewComponentResult Invoke() => View(db.Appointments
        .Where(a => a.Owner == User.Identity!.Name && a.Slot == null)
        .Select(a => Massage.Get(a.Service)).ToList());
}
