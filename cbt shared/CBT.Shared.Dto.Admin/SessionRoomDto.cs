namespace CBT.Shared.Dto.Admin;

public sealed class SessionRoomDto
{
	public string RoomId { get; init; } = string.Empty;

	public string RoomName { get; init; } = string.Empty;

	public string Tingkat { get; init; } = string.Empty;

	public int StudentCount { get; init; }

	public string? ProctorId { get; init; }

	public string? ProctorName { get; init; }
}
