using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ImportResultDto
{
	public int SuccessCount { get; init; }

	public int FailCount { get; init; }

	public List<string> Errors { get; init; } = new List<string>();
}
