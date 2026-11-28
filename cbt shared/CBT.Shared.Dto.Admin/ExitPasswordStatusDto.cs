using System;

namespace CBT.Shared.Dto.Admin;

public sealed class ExitPasswordStatusDto
{
	public bool IsSet { get; init; }

	public DateTime? UpdatedAt { get; init; }

	public bool HasOfflineBackup { get; init; }
}
