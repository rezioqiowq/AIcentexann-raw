namespace CBT.Shared.Constants;

public static class ParticipantEventTypes
{
	public const string FocusLost = "FOCUS_LOST";

	public const string BlockedUrl = "BLOCKED_URL";

	public const string AppClosed = "APP_CLOSED";

	public const string ExitLocked = "EXIT_LOCKED";

	public const string ForcedExit = "FORCED_EXIT";

	public const string ExitHotkey = "EXIT_HOTKEY";

	public const string PrintBlocked = "PRINT_BLOCKED";

	public const string WrongExitPassword = "EXIT_PASSWORD_WRONG";

	public const string Environment = "ENVIRONMENT";

	public const string AppCrash = "APP_CRASH";

	public const int MaxExitAttempts = 5;

	public const int MaxForcedExits = 5;

	public const int MaxExitHotkeys = 10;

	public static readonly string[] All = new string[10] { "FOCUS_LOST", "BLOCKED_URL", "APP_CLOSED", "ENVIRONMENT", "EXIT_HOTKEY", "PRINT_BLOCKED", "EXIT_PASSWORD_WRONG", "EXIT_LOCKED", "FORCED_EXIT", "APP_CRASH" };

	public static bool IsKnown(string type)
	{
		switch (type)
		{
		case "APP_CLOSED":
		case "FOCUS_LOST":
		case "EXIT_LOCKED":
		case "ENVIRONMENT":
		case "BLOCKED_URL":
		case "EXIT_HOTKEY":
		case "PRINT_BLOCKED":
			return true;
		default:
			return false;
		}
	}

	public static string Label(string type)
	{
		return type switch
		{
			"FOCUS_LOST" => "Keluar dari jendela ujian", 
			"BLOCKED_URL" => "Membuka situs terlarang", 
			"APP_CLOSED" => "Membuka aplikasi lain", 
			"ENVIRONMENT" => "Perangkat tidak aman (monitor kedua / pindah akun)", 
			"EXIT_HOTKEY" => "Tombol pintas keluar (Alt+Tab, Alt+F4, Win, …)", 
			"PRINT_BLOCKED" => "Mencoba print / screenshot", 
			"EXIT_PASSWORD_WRONG" => "Salah password keluar", 
			"EXIT_LOCKED" => "Terkunci: salah password keluar", 
			"FORCED_EXIT" => "Keluar paksa", 
			"APP_CRASH" => "Aplikasi error (bukan pelanggaran)", 
			_ => type, 
		};
	}
}
