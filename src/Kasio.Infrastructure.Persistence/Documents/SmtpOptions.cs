namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 587;
    public string? UserName { get; init; }
    public string? Password { get; init; }
    public string From { get; init; } = "no-reply@kasio.local";
    public bool EnableSsl { get; init; } = true;
}
