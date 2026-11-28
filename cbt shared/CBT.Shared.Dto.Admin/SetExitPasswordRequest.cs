namespace CBT.Shared.Dto.Admin;

public sealed class SetExitPasswordRequest
{
	public string NewPassword { get; init; } = string.Empty;
}
