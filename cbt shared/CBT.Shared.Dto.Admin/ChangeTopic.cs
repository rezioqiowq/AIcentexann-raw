namespace CBT.Shared.Dto.Admin;

public static class ChangeTopic
{
	public const string Monitoring = "monitoring";

	public const string Tickets = "tickets";

	public const string Violations = "violations";

	public const string Exams = "exams";

	public const string Students = "students";

	public const string Settings = "settings";

	public static readonly string[] All = new string[6] { "monitoring", "tickets", "violations", "exams", "students", "settings" };
}
