using System.Collections.Generic;

namespace CBT.Shared.Dto.Client;

public sealed class HeartbeatResponseDto
{
	public string ConfigVersion { get; init; } = string.Empty;

	public string ExamUrl { get; init; } = string.Empty;

	public List<string> AllowedHosts { get; init; } = new List<string>();

	public bool IsLocked { get; init; }
}
