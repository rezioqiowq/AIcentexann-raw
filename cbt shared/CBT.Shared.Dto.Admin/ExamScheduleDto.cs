using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ExamScheduleDto
{
	public string Id { get; init; } = string.Empty;

	public string PeriodId { get; init; } = string.Empty;

	public string PeriodName { get; init; } = string.Empty;

	public string Name { get; init; } = string.Empty;

	public string Date { get; init; } = string.Empty;

	public string StartTime { get; init; } = string.Empty;

	public string EndTime { get; init; } = string.Empty;

	public List<string> Tingkat { get; init; } = new List<string>();

	public string Phase { get; init; } = string.Empty;

	public List<SessionRoomDto> Rooms { get; init; } = new List<SessionRoomDto>();
}
