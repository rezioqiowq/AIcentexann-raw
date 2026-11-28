namespace CBT.Shared.Dto.Admin;

public sealed class ParticipantDto
{
	public string Id { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public bool IsLocked { get; init; }
}
