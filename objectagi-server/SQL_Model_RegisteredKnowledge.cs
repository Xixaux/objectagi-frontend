namespace ObjectAGI;

public class RegisteredKnowledge
{
    public int Id { get; set; }

    public string Category { get; set; } = string.Empty;

    public string? Author { get; set; }

    public string? Status { get; set; }

    public string? PackageName { get; set; }

    public string? Version { get; set; }

    public string? FileSize { get; set; }

    public DateTime? AcquireDate { get; set; }
}