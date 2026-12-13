using Microsoft.AspNetCore.Mvc;

namespace Salon.Components;

public record MenuItem(string Text, string Controller = "", string Action = "Index",
    string Area = "", string Page = "", string Active = "")
{
    public bool IsPage => Page != "";
}

public class MenuViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        MenuItem[] items = [new("Главная", "Home"), new("Каталог", "Product"),
            new("Администрирование", Area: "Admin", Page: "/Index")];
        var route = ViewContext.RouteData.Values;
        return View(items.Select(i => i with {
            Active = Equals(route[i.IsPage ? "area" : "controller"], i.IsPage ? i.Area : i.Controller) ? "active" : ""
        }));
    }
}
