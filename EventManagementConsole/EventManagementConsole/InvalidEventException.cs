namespace EventManagementConsole;

/// <summary>
/// Tədbirin adı, iştirakçı sayı və ya tarixi düzgün olmadıqda atılan xüsusi exception.
/// </summary>
public class InvalidEventException : Exception
{
    public InvalidEventException(string message) : base(message)
    {
    }
}
