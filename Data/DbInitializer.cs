using Microsoft.EntityFrameworkCore;
using тапсырма_6.Models;

namespace тапсырма_6.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Students.AnyAsync())
        {
            return;
        }

        var students = new[]
        {
            ("Айдана", "Серік", "Ақпараттық жүйелер", "aidana.serik01@example.test", "+7 700 000 00 01"),
            ("Әлихан", "Нұрлан", "Бағдарламалық инженерия", "alikhan.nurlan02@example.test", "+7 700 000 00 02"),
            ("Мадина", "Омарова", "Киберқауіпсіздік", "madina.omarova03@example.test", "+7 700 000 00 03"),
            ("Данияр", "Қасымов", "Деректер ғылымы", "daniyar.kassymov04@example.test", "+7 700 000 00 04"),
            ("Аружан", "Бекова", "Ақпараттық жүйелер", "aruzhan.bekova05@example.test", "+7 700 000 00 05"),
            ("Ерсұлтан", "Төлеген", "Бағдарламалық инженерия", "ersultan.tulegen06@example.test", "+7 700 000 00 06"),
            ("Айгерім", "Жұмабек", "Математикалық модельдеу", "aigerim.zhumabek07@example.test", "+7 700 000 00 07"),
            ("Нұрасыл", "Әбілов", "Киберқауіпсіздік", "nurasyl.abilov08@example.test", "+7 700 000 00 08"),
            ("Іңкәр", "Мұрат", "Деректер ғылымы", "inkar.murat09@example.test", "+7 700 000 00 09"),
            ("Бекзат", "Амангелді", "Ақпараттық жүйелер", "bekzat.amangeldi10@example.test", "+7 700 000 00 10"),
            ("Жансая", "Рахимова", "Бағдарламалық инженерия", "zhansaya.rakhimova11@example.test", "+7 700 000 00 11"),
            ("Әмір", "Сағындық", "Математикалық модельдеу", "amir.sagyndyk12@example.test", "+7 700 000 00 12"),
            ("Диана", "Ермекова", "Деректер ғылымы", "diana.ermekova13@example.test", "+7 700 000 00 13"),
            ("Мирас", "Қайрат", "Киберқауіпсіздік", "miras.kairat14@example.test", "+7 700 000 00 14"),
            ("Салтанат", "Әлиева", "Ақпараттық жүйелер", "saltanat.aliyeva15@example.test", "+7 700 000 00 15")
        };

        db.Students.AddRange(students.Select(student => new Student
        {
            FirstName = student.Item1,
            LastName = student.Item2,
            Specialty = student.Item3,
            Email = student.Item4,
            PhoneNumber = student.Item5
        }));
        await db.SaveChangesAsync();
    }
}
