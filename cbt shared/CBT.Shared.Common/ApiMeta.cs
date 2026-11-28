using System;

namespace CBT.Shared.Common;

public sealed class ApiMeta
{
	public string RequestId { get; init; } = string.Empty;

	public DateTime Timestamp { get; init; }
}
