using System;

namespace CBT.Shared.Dto.Admin;

public sealed class AdminUserDto
{
	public string Id { get; init; } = string.Empty;

	public string Username { get; init; } = string.Empty;

	public string FullName { get; init; } = string.Empty;

	public string Role { get; init; } = string.Empty;

	public string Subject { get; init; } = string.Empty;

	public DateTime CreatedAt { get; init; }
}
