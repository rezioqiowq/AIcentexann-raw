namespace CBT.Shared.Dto.Admin;

public sealed class AdminLoginResponse
{
	public string SessionToken { get; init; } = string.Empty;

	public string Username { get; init; } = string.Empty;

	public string Role { get; init; } = string.Empty;

	public string FullName { get; init; } = string.Empty;
}
