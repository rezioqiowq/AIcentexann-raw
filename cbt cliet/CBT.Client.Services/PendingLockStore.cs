using System;
using System.IO;

namespace CBT.Client.Services;

public static class PendingLockStore
{
	private static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlfaCentauri", "ExamClient", "pending-lock.txt");

	public static bool Has(string nis)
	{
		try
		{
			return File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() == nis;
		}
		catch
		{
			return false;
		}
	}

	public static void Save(string nis)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
			File.WriteAllText(FilePath, nis);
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
