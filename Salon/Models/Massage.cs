namespace Salon.Models;

public record Massage(int Id, string Name, int Minutes, int Price, string Icon, string Description)
{
    public static readonly Massage[] All = [
        new(1, "Классический", 60, 2500, "lotus", "Спина, плечи и ноги. Ровный ритм и умеренный нажим."),
        new(2, "Релакс", 50, 2200, "moon", "Плавные движения, тёплое масло и музыка с кассеты."),
        new(3, "Спина и шея", 30, 1500, "bolt", "Разминаем плечи и шею после долгого дня за компьютером.")
    ];
    public static Massage Get(int id) => All.Single(m => m.Id == id);
}
public record ListDemo(int ListItemValue, string ListItemText);
