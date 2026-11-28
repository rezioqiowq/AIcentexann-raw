namespace CBT.Shared.Update;

public sealed class UpdateInfoDto
{
	public string App { get; init; } = string.Empty;

	public string Version { get; init; } = string.Empty;

	public long Size { get; init; }

	public string Sha256 { get; init; } = string.Empty;

	public string Signature { get; init; } = string.Empty;

	public string DownloadPath { get; init; } = string.Empty;
}
