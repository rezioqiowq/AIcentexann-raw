namespace CBT.Shared.Dto.Admin;

public sealed class ProctorAssignment
{
	public string RoomId { get; init; } = string.Empty;

	public string? UserId { get; init; }
}
