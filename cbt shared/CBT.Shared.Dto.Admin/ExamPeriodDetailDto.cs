using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ExamPeriodDetailDto
{
	public ExamPeriodDto Period { get; init; } = new ExamPeriodDto();

	public List<ExamRoomDto> Rooms { get; init; } = new List<ExamRoomDto>();

	public Dictionary<string, int> StudentsByTingkat { get; init; } = new Dictionary<string, int>();

	public int UnplacedCount { get; init; }

	public List<ExamScheduleDto> Sessions { get; init; } = new List<ExamScheduleDto>();
}
