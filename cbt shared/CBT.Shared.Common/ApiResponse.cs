namespace CBT.Shared.Common;

public sealed class ApiResponse<T>
{
	public bool Success { get; init; }

	public T? Data { get; init; }

	public ApiError? Error { get; init; }

	public ApiMeta Meta { get; init; } = new ApiMeta();
}
