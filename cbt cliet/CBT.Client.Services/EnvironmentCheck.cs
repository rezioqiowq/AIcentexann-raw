using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace CBT.Client.Services;

public static class EnvironmentCheck
{
	private const int SM_CMONITORS = 80;

	private const int SM_REMOTESESSION = 4096;

	public static List<string> FindProblems(ClientConfig config)
	{
		List<string> list = new List<string>();
		if (OperatingSystem.IsWindows())
		{
			if (GetSystemMetrics(4096) != 0)
			{
				list.Add("Aplikasi dijalankan lewat Remote Desktop.");
			}
			if (GetSystemMetrics(80) > 1)
			{
				list.Add("Terdeteksi lebih dari satu monitor. Lepaskan monitor tambahan.");
			}
			string text = VirtualMachineName();
			if (text != null)
			{
				list.Add("Aplikasi dijalankan di dalam mesin virtual (" + text + "). Jalankan langsung di laptop.");
			}
		}
		else
		{
			if (!OperatingSystem.IsMacOS())
			{
				return list;
			}
			if (MacKiosk.ScreenCount() > 1)
			{
				list.Add("Terdeteksi lebih dari satu layar. Lepaskan monitor tambahan / matikan AirPlay & Sidecar.");
			}
		}
		foreach (string blockedProcess in config.BlockedProcesses)
		{
			Process[] processesByName = Process.GetProcessesByName(blockedProcess);
			if (processesByName.Length != 0)
			{
				list.Add("Tutup aplikasi \"" + blockedProcess + "\" terlebih dahulu.");
			}
			Process[] array = processesByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
		return list;
	}

	public static List<string> FindRuntimeProblems()
	{
		List<string> list = new List<string>();
		try
		{
			if (OperatingSystem.IsWindows())
			{
				if (GetSystemMetrics(80) > 1)
				{
					list.Add("Monitor kedua terpasang");
				}
				if (GetSystemMetrics(4096) != 0)
				{
					list.Add("Remote Desktop aktif");
				}
				using Process process = Process.GetCurrentProcess();
				uint num = WTSGetActiveConsoleSessionId();
				if (num != uint.MaxValue && num != (uint)process.SessionId)
				{
					list.Add("Pindah ke akun Windows lain");
				}
			}
			else if (OperatingSystem.IsMacOS() && MacKiosk.ScreenCount() > 1)
			{
				list.Add("Layar kedua terpasang");
			}
		}
		catch (Exception ex)
		{
			CrashLog.Info("Pemeriksaan perangkat gagal: " + ex.Message);
		}
		return list;
	}

	private static string? VirtualMachineName()
	{
		if (!OperatingSystem.IsWindows())
		{
			return null;
		}
		try
		{
			RegistryKey bios = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
			try
			{
				if (bios == null)
				{
					return null;
				}
				string text = string.Join(" ", new string[4] { "SystemManufacturer", "SystemProductName", "BIOSVendor", "BaseBoardManufacturer" }.Select((string n) => (bios.GetValue(n) as string) ?? string.Empty));
				string[] array = new string[9] { "VMware", "VirtualBox", "innotek", "QEMU", "KVM", "Xen", "Parallels", "Bochs", "Virtual Machine" };
				foreach (string text2 in array)
				{
					if (text.Contains(text2, StringComparison.OrdinalIgnoreCase))
					{
						return text2;
					}
				}
			}
			finally
			{
				if (bios != null)
				{
					((IDisposable)bios).Dispose();
				}
			}
		}
		catch
		{
		}
		return null;
	}

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int nIndex);

	[DllImport("kernel32.dll")]
	private static extern uint WTSGetActiveConsoleSessionId();
}
