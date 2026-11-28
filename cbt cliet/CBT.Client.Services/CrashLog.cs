using System;
using System.Globalization;
using System.IO;

namespace CBT.Client.Services;

public static class CrashLog
{
	private static readonly object Gate = new object();

	private static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlfaCentauri", "ExamClient");

	private static string LogPath => Path.Combine(Dir, "client.log");

	private static string CrashPath => Path.Combine(Dir, "last-crash.txt");

	public static void Info(string message)
	{
		Write("INFO ", message);
	}

	public static void Error(string source, Exception ex)
	{
		Write("ERROR", $"{source}: {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex}");
	}

	public static void Fatal(string source, Exception ex)
	{
		Error(source, ex);
		try
		{
			Directory.CreateDirectory(Dir);
			File.WriteAllText(CrashPath, $"{DateTime.Now.ToString("o", CultureInfo.InvariantCulture)}|{ex.GetType().Name}: {ex.Message}");
		}
		catch
		{
		}
	}

	public static string? TakeCrashSince(DateTime since)
	{
		try
		{
			if (!File.Exists(CrashPath))
			{
				return null;
			}
			string[] array = File.ReadAllText(CrashPath).Split('|', 2);
			File.Delete(CrashPath);
			if (array.Length == 2 && DateTime.TryParse(array[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) && result >= since)
			{
				return (array[1].Length > 250) ? array[1].Substring(0, 250) : array[1];
			}
		}
		catch
		{
		}
		return null;
	}

	private static void Write(string level, string message)
	{
		try
		{
			lock (Gate)
			{
				Directory.CreateDirectory(Dir);
				FileInfo fileInfo = new FileInfo(LogPath);
				if (fileInfo.Exists && fileInfo.Length > 1000000)
				{
					File.Move(LogPath, LogPath + ".old", overwrite: true);
				}
				File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {level} {message}{Environment.NewLine}");
			}
		}
		catch
		{
		}
	}
}
