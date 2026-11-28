using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class SaveExamScheduleRequest
{
	public string Name { get; init; } = string.Empty;

	public string Date { get; init; } = string.Empty;

	public string StartTime { get; init; } = string.Empty;

	public string EndTime { get; init; } = string.Empty;

	public List<string> Tingkat { get; init; } = new List<string>();
}
