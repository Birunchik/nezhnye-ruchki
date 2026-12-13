namespace Salon.Models;

public record Master(int Id, string Name, int Start, int End)
{
    public static readonly Master[] All = [
        new(1, "Юи", 10, 20),
        new(2, "СФ", 13, 20),
        new(3, "Сэм Альтман", 10, 16),
        new(4, "Итэр", 11, 19),
        new(5, "Дагон", 12, 20)
    ];
    public static Master Get(int id) => All.Single(m => m.Id == id);
}
