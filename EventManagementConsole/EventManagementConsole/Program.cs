using System.Globalization;
using System.Text;

namespace EventManagementConsole;

internal class Program
{
    private static readonly EventManager Manager = new();
    private static readonly EventLogger Logger = new("events-log.txt");
    private static readonly string[] DateFormats = { "dd.MM.yyyy", "yyyy-MM-dd" };

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Universitet Tədbirləri ===");
            Console.WriteLine("1. Yeni tədbir əlavə et");
            Console.WriteLine("2. Bütün tədbirləri göstər");
            Console.WriteLine("3. ID-yə görə tədbir tap");
            Console.WriteLine("0. Çıxış");
            Console.Write("Seçim: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": Execute("Add Event", AddEvent); break;
                case "2": Execute("List Events", ListEvents); break;
                case "3": Execute("Find Event", FindEvent); break;
                case "0": running = false; break;
                default: Console.WriteLine("Yanlış seçim, yenidən cəhd edin."); break;
            }
        }
    }

    /// <summary>
    /// Bütün əməliyyatlar üçün ÜMUMİ xəta idarəetməsi (try-catch-finally).
    /// Hər əməliyyat bu metod vasitəsilə işləyir, ona görə proqram heç vaxt çökmür.
    /// </summary>
    private static void Execute(string operation, Action action)
    {
        string? error = null;

        try
        {
            action();
        }
        catch (InvalidEventException ex)
        {
            error = ex.Message;
            Console.WriteLine($"Xəta (yanlış məlumat): {ex.Message}");
        }
        catch (EventNotFoundException ex)
        {
            error = ex.Message;
            Console.WriteLine($"Tədbir tapılmadı: {ex.Message}");
        }
        catch (FormatException ex)
        {
            error = ex.Message;
            Console.WriteLine($"Xəta (yanlış format): {ex.Message}");
        }
        catch (OverflowException)
        {
            error = "Number is too large";
            Console.WriteLine("Xəta: daxil edilən ədəd çox böyükdür.");
        }
        catch (Exception ex)
        {
            // Gözlənilməz xəta: istifadəçiyə stack trace göstərilmir.
            error = $"Unexpected error: {ex.Message}";
            Console.WriteLine("Gözlənilməz xəta baş verdi.");
        }
        finally
        {
            // Uğurlu da olsa, xətalı da olsa nəticə loga yazılır.
            Logger.Log(operation, error);
        }
    }

    private static void AddEvent()
    {
        Console.Write("Tədbirin adı: ");
        string? name = Console.ReadLine();

        Console.Write("Tarix (dd.MM.yyyy): ");
        DateTime date = ParseDate(Console.ReadLine());

        Console.Write("Maksimum iştirakçı sayı: ");
        int max = ParseInt(Console.ReadLine(), "Participants count");

        Event created = Manager.AddEvent(name, date, max);
        Console.WriteLine($"Tədbir əlavə olundu: {created}");
    }

    private static void ListEvents()
    {
        var events = Manager.GetAll();
        if (events.Count == 0)
        {
            Console.WriteLine("Hələ tədbir yoxdur.");
            return;
        }

        foreach (Event e in events)
            Console.WriteLine(e);
    }

    private static void FindEvent()
    {
        Console.Write("Tədbirin ID-si: ");
        int id = ParseInt(Console.ReadLine(), "ID");

        Console.WriteLine(Manager.FindById(id));
    }

    // int.Parse rəqəm olmayan mətndə FormatException atır, Execute metodu onu tutur.
    private static int ParseInt(string? input, string fieldName)
    {
        try
        {
            return int.Parse(input ?? "", CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new FormatException($"{fieldName} must be a number");
        }
    }

    private static DateTime ParseDate(string? input)
    {
        if (!DateTime.TryParseExact(input?.Trim(), DateFormats, CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out DateTime date))
            throw new InvalidEventException("Event date is invalid (use dd.MM.yyyy)");

        return date;
    }
}
