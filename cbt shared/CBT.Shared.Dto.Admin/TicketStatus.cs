namespace CBT.Shared.Dto.Admin;

public static class TicketStatus
{
	public const string Pending = "PENDING";

	public const string Accepted = "ACCEPTED";

	public const string Solved = "SOLVED";

	public static string Label(string status)
	{
		return status switch
		{
			"PENDING" => "Pending", 
			"ACCEPTED" => "Accept", 
			"SOLVED" => "Solved", 
			_ => status, 
		};
	}
}
