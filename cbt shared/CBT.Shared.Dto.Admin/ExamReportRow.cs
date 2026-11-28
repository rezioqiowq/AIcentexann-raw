using System;
using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ExamReportRow
{
	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string Ruang { get; init; } = string.Empty;

	public int SeatNo { get; init; }

	public string Status { get; init; } = string.Empty;

	public DateTime? FirstLogin { get; init; }

	public DateTime? LastActivity { get; init; }

	public DateTime? Logout { get; init; }

	public int LoginCount { get; init; }

	public int DurationSeconds { get; init; }

	public string EndReason { get; init; } = string.Empty;

	public List<ParticipantEventDto> Events { get; init; } = new List<ParticipantEventDto>();
}
