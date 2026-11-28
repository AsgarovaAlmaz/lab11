namespace EventManagementConsole;

/// <summary>Universitet tədbirini təmsil edən model.</summary>
public class Event
{
    public int Id { get; set; }                 // Tədbirin identifikasiya nömrəsi
    public string Name { get; set; } = "";      // Tədbirin adı
    public DateTime EventDate { get; set; }     // Tədbirin tarixi
    public int MaxParticipants { get; set; }    // Maksimum iştirakçı sayı

    public override string ToString() =>
        $"ID: {Id} | Ad: {Name} | Tarix: {EventDate:dd.MM.yyyy} | Max iştirakçı: {MaxParticipants}";
}
