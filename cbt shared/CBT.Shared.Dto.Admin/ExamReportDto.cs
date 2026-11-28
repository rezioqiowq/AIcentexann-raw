using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ExamReportDto
{
	public ExamScheduleDto Schedule { get; init; } = new ExamScheduleDto();

	public string? RoomName { get; init; }

	public List<ExamReportRow> Rows { get; init; } = new List<ExamReportRow>();
}
