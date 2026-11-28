using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace CBT.Client.Services;

public static class ClipboardGuard
{
	public static void Clear()
	{
		if (!OperatingSystem.IsWindows())
		{
			return;
		}
		try
		{
			for (int i = 0; i < 5; i++)
			{
				if (OpenClipboard(IntPtr.Zero))
				{
					EmptyClipboard();
					CloseClipboard();
					return;
				}
				Thread.Sleep(30);
			}
			CrashLog.Info("Clipboard tidak bisa dikosongkan (sedang dipakai aplikasi lain)");
		}
		catch (Exception ex)
		{
			CrashLog.Info("Clipboard tidak bisa dikosongkan: " + ex.Message);
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool OpenClipboard(nint hWndNewOwner);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EmptyClipboard();

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseClipboard();
}
