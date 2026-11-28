using System;

namespace CBT.Shared.Dto.Admin;

public sealed class ViolationLogDto
{
	public DateTime Timestamp { get; set; }

	public string ParticipantId { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string Type { get; init; } = string.Empty;

	public string Details { get; init; } = string.Empty;

	public string IpAddress { get; init; } = string.Empty;
}
