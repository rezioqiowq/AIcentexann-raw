namespace CBT.Shared.Dto.Admin;

public sealed class PlacementDto
{
	public string ParticipantId { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string Tingkat { get; init; } = string.Empty;

	public string? RoomId { get; init; }

	public string? RoomName { get; init; }

	public int? SeatNo { get; init; }
}
