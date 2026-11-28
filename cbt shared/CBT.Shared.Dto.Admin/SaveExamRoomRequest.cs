using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class SaveExamRoomRequest
{
	public string? Id { get; init; }

	public string Name { get; init; } = string.Empty;

	public int Capacity { get; init; } = 20;

	public List<string> Tingkat { get; init; } = new List<string>();
}
