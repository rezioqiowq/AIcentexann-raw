using System;

namespace CBT.Shared.Dto.Admin;

public sealed class TicketDto
{
	public string Id { get; init; } = string.Empty;

	public int Number { get; init; }

	public string SessionName { get; init; } = string.Empty;

	public string RoomName { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string Problem { get; init; } = string.Empty;

	public string Status { get; init; } = "PENDING";

	public string CreatedByName { get; init; } = string.Empty;

	public DateTime CreatedAt { get; init; }

	public string? AcceptedByName { get; init; }

	public DateTime? AcceptedAt { get; init; }

	public string? SolvedByName { get; init; }

	public DateTime? SolvedAt { get; init; }
}
