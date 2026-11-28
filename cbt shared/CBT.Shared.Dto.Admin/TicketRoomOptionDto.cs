using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class TicketRoomOptionDto
{
	public string ScheduleId { get; init; } = string.Empty;

	public string SessionName { get; init; } = string.Empty;

	public string RoomId { get; init; } = string.Empty;

	public string RoomName { get; init; } = string.Empty;

	public List<TicketStudentDto> Students { get; init; } = new List<TicketStudentDto>();
}
