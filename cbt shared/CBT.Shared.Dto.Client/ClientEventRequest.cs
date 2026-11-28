namespace CBT.Shared.Dto.Client;

public sealed class ClientEventRequest
{
	public string Type { get; init; } = string.Empty;

	public string Details { get; init; } = string.Empty;
}
