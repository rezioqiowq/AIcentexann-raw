using System;
using System.IO;
using System.Text.Json;

namespace CBT.Client.Services;

public static class ForcedExitMarker
{
	public sealed record Data(string Nis, string SessionToken, DateTime StartedAt);

	private static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlfaCentauri", "ExamClient", "exam-running.json");

	public static Data? Read()
	{
		try
		{
			return File.Exists(FilePath) ? JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath)) : null;
		}
		catch
		{
			return null;
		}
	}

	public static void Write(string nis, string sessionToken)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
			File.WriteAllText(FilePath, JsonSerializer.Serialize(new Data(nis, sessionToken, DateTime.Now)));
		}
		catch
		{
		}
	}

	public static void Clear()
	{
		try
		{
			File.Delete(FilePath);
		}
		catch
		{
		}
	}
}
