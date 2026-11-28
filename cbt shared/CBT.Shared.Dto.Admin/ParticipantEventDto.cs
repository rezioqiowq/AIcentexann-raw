using System;

namespace CBT.Shared.Dto.Admin;

public sealed class ParticipantEventDto
{
	public DateTime Timestamp { get; init; }

	public string Type { get; init; } = string.Empty;

	public string Details { get; init; } = string.Empty;

	public string IpAddress { get; init; } = string.Empty;
}
