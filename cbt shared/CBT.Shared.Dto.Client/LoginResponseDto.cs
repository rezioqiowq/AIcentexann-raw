using System.Collections.Generic;

namespace CBT.Shared.Dto.Client;

public sealed class LoginResponseDto
{
	public string SessionToken { get; init; } = string.Empty;

	public string Nis { get; init; } = string.Empty;

	public string NamaSiswa { get; init; } = string.Empty;

	public string Kelas { get; init; } = string.Empty;

	public string? RoomName { get; init; }

	public int? SeatNo { get; init; }

	public string ExamUrl { get; init; } = string.Empty;

	public List<string> AllowedHosts { get; init; } = new List<string>();

	public string ConfigVersion { get; init; } = string.Empty;

	public string? OfflineExitVerifier { get; init; }
}
