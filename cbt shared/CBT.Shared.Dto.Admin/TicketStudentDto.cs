namespace CBT.Shared.Dto.Admin;

public sealed class TicketStudentDto
{
	public string ParticipantId { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public int? SeatNo { get; init; }
}
