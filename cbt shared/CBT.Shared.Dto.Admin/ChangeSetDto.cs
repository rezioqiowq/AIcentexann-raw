using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ChangeSetDto
{
	public long Version { get; init; }

	public List<string> Topics { get; init; } = new List<string>();

	public List<string> OwnTopics { get; init; } = new List<string>();

	public bool Reset { get; init; }
}
