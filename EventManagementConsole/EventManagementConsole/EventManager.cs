namespace EventManagementConsole;

/// <summary>Tədbirlərin saxlanması və yoxlanması (əlavə et, siyahı, ID ilə tap).</summary>
public class EventManager
{
    private readonly List<Event> _events = new();
    private int _nextId = 1;

    public Event AddEvent(string? name, DateTime date, int maxParticipants)
    {
        ValidateEvent(name, date, maxParticipants);

        var newEvent = new Event
        {
            Id = _nextId++,
            Name = name!.Trim(),
            EventDate = date,
            MaxParticipants = maxParticipants
        };
        _events.Add(newEvent);
        return newEvent;
    }

    public IReadOnlyList<Event> GetAll() => _events;

    public Event FindById(int id)
    {
        var found = _events.FirstOrDefault(e => e.Id == id);
        return found ?? throw new EventNotFoundException(id);
    }

    /// <summary>Tədbir məlumatlarını yoxlayır. Səhv olarsa InvalidEventException atır.</summary>
    private static void ValidateEvent(string? name, DateTime date, int maxParticipants)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidEventException("Event name cannot be empty");

        if (maxParticipants <= 0)
            throw new InvalidEventException("MaxParticipants must be greater than 0");

        if (date.Date < DateTime.Today)
            throw new InvalidEventException("Event date cannot be in the past");
    }
}
