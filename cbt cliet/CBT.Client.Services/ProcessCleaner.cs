using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace CBT.Client.Services;

public static class ProcessCleaner
{
	public sealed record AppInfo(int Pid, string Name, string Title);

	private struct PROCESS_BASIC_INFORMATION
	{
		public nint ExitStatus;

		public nint PebBaseAddress;

		public nint AffinityMask;

		public nint BasePriority;

		public nint UniqueProcessId;

		public nint InheritedFromUniqueProcessId;
	}

	private static readonly HashSet<string> Keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"explorer", "dwm", "csrss", "winlogon", "sihost", "fontdrvhost", "conhost", "taskhostw", "dllhost", "ShellExperienceHost",
		"StartMenuExperienceHost", "SearchHost", "SearchApp", "LockApp", "TextInputHost", "ctfmon", "RuntimeBroker", "smartscreen", "SecurityHealthSystray", "ShellHost",
		"osk", "Narrator", "Magnify", "TabTip", "msedgewebview2"
	};

	public static IReadOnlyList<AppInfo> FindUserApps(IEnumerable<string>? alsoBackground = null)
	{
		Process currentProcess = Process.GetCurrentProcess();
		HashSet<string> hashSet = new HashSet<string>(alsoBackground ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
		HashSet<int> hashSet2 = Ancestors(currentProcess.Id);
		List<AppInfo> list = new List<AppInfo>();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			try
			{
				bool flag = OperatingSystem.IsWindows() && process.SessionId != currentProcess.SessionId;
				if (!((process.Id == currentProcess.Id || hashSet2.Contains(process.Id)) | flag) && !Keep.Contains(process.ProcessName) && !string.Equals(process.ProcessName, currentProcess.ProcessName, StringComparison.OrdinalIgnoreCase))
				{
					bool flag2 = process.MainWindowHandle != IntPtr.Zero && !string.IsNullOrWhiteSpace(process.MainWindowTitle);
					if (flag2 || hashSet.Contains(process.ProcessName))
					{
						list.Add(new AppInfo(process.Id, process.ProcessName, flag2 ? process.MainWindowTitle : "(latar belakang)"));
					}
				}
			}
			catch
			{
			}
			finally
			{
				process.Dispose();
			}
		}
		return list;
	}

	public static async Task<IReadOnlyList<AppInfo>> CloseAllAsync(TimeSpan grace, IEnumerable<string>? alsoBackground = null)
	{
		IReadOnlyList<AppInfo> apps = FindUserApps(alsoBackground);
		if (apps.Count == 0)
		{
			return apps;
		}
		foreach (AppInfo item in apps)
		{
			Try(item.Pid, (Process p) =>
			{
				p.CloseMainWindow();
			});
		}
		DateTime until = DateTime.UtcNow + grace;
		while (DateTime.UtcNow < until && apps.Any((AppInfo a) => IsRunning(a.Pid)))
		{
			await Task.Delay(250);
		}
		return KillRemaining(apps);
	}

	public static IReadOnlyList<AppInfo> KillNow(IEnumerable<string>? alsoBackground = null)
	{
		IReadOnlyList<AppInfo> readOnlyList = FindUserApps(alsoBackground);
		HashSet<int> failed = (from a in KillRemaining(readOnlyList)
			select a.Pid).ToHashSet();
		return readOnlyList.Where((AppInfo a) => !failed.Contains(a.Pid)).ToList();
	}

	private static IReadOnlyList<AppInfo> KillRemaining(IReadOnlyList<AppInfo> apps)
	{
		List<AppInfo> list = new List<AppInfo>();
		foreach (AppInfo item in apps.Where((AppInfo a) => IsRunning(a.Pid)))
		{
			if (!Try(item.Pid, (Process p) =>
			{
				p.Kill(entireProcessTree: true);
				p.WaitForExit(3000);
			}) || IsRunning(item.Pid))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static HashSet<int> Ancestors(int pid)
	{
		HashSet<int> hashSet = new HashSet<int>();
		try
		{
			for (int i = 0; i < 10; i++)
			{
				int num = ParentOf(pid);
				if (num > 4 && hashSet.Add(num))
				{
					pid = num;
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private static int ParentOf(int pid)
	{
		nint num = OpenProcess(4096, inherit: false, pid);
		if (num == IntPtr.Zero)
		{
			return 0;
		}
		try
		{
			PROCESS_BASIC_INFORMATION info = default;
			int retLen;
			return (int)((NtQueryInformationProcess(num, 0, ref info, Marshal.SizeOf(info), out retLen) == 0) ? info.InheritedFromUniqueProcessId : 0);
		}
		finally
		{
			CloseHandle(num);
		}
	}

	[DllImport("ntdll.dll")]
	private static extern int NtQueryInformationProcess(nint h, int cls, ref PROCESS_BASIC_INFORMATION info, int len, out int retLen);

	[DllImport("kernel32.dll")]
	private static extern nint OpenProcess(int access, bool inherit, int pid);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint h);

	private static bool IsRunning(int pid)
	{
		try
		{
			using Process process = Process.GetProcessById(pid);
			return !process.HasExited;
		}
		catch
		{
			return false;
		}
	}

	private static bool Try(int pid, Action<Process> action)
	{
		try
		{
			using Process obj = Process.GetProcessById(pid);
			action(obj);
			return true;
		}
		catch (ArgumentException)
		{
			return true;
		}
		catch
		{
			return false;
		}
	}
}
