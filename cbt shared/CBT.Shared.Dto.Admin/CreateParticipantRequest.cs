namespace CBT.Shared.Dto.Admin;

public sealed class CreateParticipantRequest
{
	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string Password { get; init; } = string.Empty;
}
