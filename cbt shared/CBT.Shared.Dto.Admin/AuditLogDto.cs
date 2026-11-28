using System;

namespace CBT.Shared.Dto.Admin;

public sealed class AuditLogDto
{
	public string Id { get; init; } = string.Empty;

	public string? UserId { get; init; }

	public string? Username { get; init; }

	public string Action { get; init; } = string.Empty;

	public string Details { get; init; } = string.Empty;

	public string IpAddress { get; init; } = string.Empty;

	public DateTime Timestamp { get; init; }
}
