using System;
using System.IO;

namespace CBT.Client.Services;

public static class OfflineExitLog
{
	public static string FilePath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlfaCentauri", "ExamClient", "offline-exit.log");

	public static void Write(string nis, string nama)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
			File.AppendAllText(FilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{nis}\t{nama}\tKELUAR OFFLINE (server tidak terjangkau){Environment.NewLine}");
		}
		catch
		{
		}
	}
}
