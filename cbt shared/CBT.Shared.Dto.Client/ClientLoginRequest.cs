namespace CBT.Shared.Dto.Client;

public sealed class ClientLoginRequest
{
	public string Nis { get; init; } = string.Empty;

	public string Password { get; init; } = string.Empty;

	public bool LockdownActive { get; init; }
}
