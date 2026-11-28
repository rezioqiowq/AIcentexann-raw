using System;
using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ExamConfigDto
{
	public string ExamUrl { get; init; } = string.Empty;

	public List<string> AllowedHosts { get; init; } = new List<string>();

	public bool RequireSchedule { get; init; }

	public bool RequireLockdown { get; init; } = true;

	public DateTime? UpdatedAt { get; init; }
}
