namespace CBT.Shared.Dto.Admin;

public sealed class CreateTicketRequest
{
	public string ScheduleId { get; init; } = string.Empty;

	public string RoomId { get; init; } = string.Empty;

	public string? ParticipantId { get; init; }

	public string Problem { get; init; } = string.Empty;
}
