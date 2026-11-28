using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class SyncParticipantsResult
{
	public bool Applied { get; init; }

	public int Added { get; init; }

	public int KelasChanged { get; init; }

	public int KelasSame { get; init; }

	public int Removed { get; init; }

	public Dictionary<string, int> RemovedByKelas { get; init; } = new Dictionary<string, int>();

	public int Skipped { get; init; }

	public List<string> Errors { get; init; } = new List<string>();

	public string? Blocker { get; init; }
}
