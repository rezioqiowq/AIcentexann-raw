using System;

namespace CBT.Shared.Dto.Admin;

public sealed class MonitoringLogDto
{
	public string Id { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string? Ruang { get; set; }

	public int? SeatNo { get; set; }

	public DateTime? LoginTime { get; init; }

	public DateTime? LastSeen { get; init; }

	public DateTime? LogoutTime { get; init; }

	public int DurationSeconds { get; init; }

	public string Status { get; init; } = "Keluar";

	public bool IsActive { get; init; }

	public int ViolationCount { get; init; }

	public bool IsLocked { get; init; }

	public string? LockReason { get; init; }

	public int ForcedExitCount { get; init; }

	public int HotkeyExitCount { get; init; }

	public string? LastViolation { get; init; }
}
