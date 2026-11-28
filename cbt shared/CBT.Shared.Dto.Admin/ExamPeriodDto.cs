namespace CBT.Shared.Dto.Admin;

public sealed class ExamPeriodDto
{
	public string Id { get; init; } = string.Empty;

	public string Name { get; init; } = string.Empty;

	public string StartDate { get; init; } = string.Empty;

	public string EndDate { get; init; } = string.Empty;

	public bool IsPlacementLocked { get; init; }

	public int RoomCount { get; init; }

	public int PlacedCount { get; init; }

	public int SessionCount { get; init; }
}
