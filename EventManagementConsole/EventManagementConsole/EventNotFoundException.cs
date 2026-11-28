namespace EventManagementConsole;

/// <summary>Verilmiş ID ilə tədbir tapılmadıqda atılır.</summary>
public class EventNotFoundException : Exception
{
    public EventNotFoundException(int id) : base($"Event not found (Id = {id})")
    {
    }
}
