using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ExamRoomDto
{
	public string Id { get; init; } = string.Empty;

	public string Name { get; init; } = string.Empty;

	public int Capacity { get; init; }

	public List<string> Tingkat { get; init; } = new List<string>();

	public Dictionary<string, int> PlacedByTingkat { get; init; } = new Dictionary<string, int>();
}
