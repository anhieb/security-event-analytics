namespace SecurityEventAnalytics.Api.Models;

public enum Severity
{
    Info,
    Low,
    Medium,
    High,
    Critical
}

public class SecurityEvent : Entity
{
    /// <summary>Art des Events, z. B. "LoginFailed" oder "PortScan".</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>System, das das Event gemeldet hat.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>IP-Adresse, von der das Event ausging.</summary>
    public string? SourceIp { get; set; }

    public Severity Severity { get; set; } = Severity.Info;

    public string? Message { get; set; }

    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
