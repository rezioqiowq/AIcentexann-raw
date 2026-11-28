using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class ImportStaffResultDto
{
	public List<CreatedAccountDto> Created { get; init; } = new List<CreatedAccountDto>();

	public List<string> Errors { get; init; } = new List<string>();
}
