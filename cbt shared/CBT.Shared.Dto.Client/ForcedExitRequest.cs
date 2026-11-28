namespace CBT.Shared.Dto.Client;

public sealed class ForcedExitRequest
{
	public bool EndSession { get; init; }

	public string StartedAt { get; init; } = string.Empty;

	public string? CrashMessage { get; init; }
}
