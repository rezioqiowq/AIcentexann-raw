namespace CBT.Shared.Dto.Admin;

public sealed class CreateAdminRequest
{
	public string Username { get; init; } = string.Empty;

	public string Password { get; init; } = string.Empty;

	public string FullName { get; init; } = string.Empty;

	public string Role { get; init; } = "Admin";

	public string Subject { get; init; } = string.Empty;
}
