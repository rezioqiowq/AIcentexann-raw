using System.Collections.Generic;

namespace CBT.Shared.Dto.Admin;

public sealed class SyncParticipantsRequest
{
	public List<CreateParticipantRequest> Rows { get; init; } = new List<CreateParticipantRequest>();

	public bool Apply { get; init; }
}
