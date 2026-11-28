namespace CBT.Shared.Dto.Admin;

public sealed class SaveExamPeriodRequest
{
	public string Name { get; init; } = string.Empty;

	public string StartDate { get; init; } = string.Empty;

	public string EndDate { get; init; } = string.Empty;
}
