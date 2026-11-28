using System;
using System.Runtime.InteropServices;
using Avalonia.Threading;

namespace CBT.Client.Services;

public static class MacKiosk
{
	private const ulong HideDock = 2uL;

	private const ulong HideMenuBar = 8uL;

	private const ulong DisableAppleMenu = 16uL;

	private const ulong DisableProcessSwitching = 32uL;

	private const ulong DisableForceQuit = 64uL;

	private const ulong DisableSessionTermination = 128uL;

	private const ulong DisableHideApplication = 256uL;

	private const ulong KioskOptions = 506uL;

	private const ulong WindowSharingNone = 0uL;

	private const string ObjC = "/usr/lib/libobjc.A.dylib";

	public static bool IsActive { get; private set; }

	public static void Enter()
	{
		OnUiThread(() =>
		{
			SetPresentationOptions(506uL);
			ProtectWindows();
			if (!IsActive)
			{
				CrashLog.Info("Mode kios macOS aktif");
			}
			IsActive = true;
		});
	}

	public static void Leave()
	{
		OnUiThread(() =>
		{
			if (IsActive)
			{
				SetPresentationOptions(0uL);
				IsActive = false;
				CrashLog.Info("Mode kios macOS dimatikan");
			}
		});
	}

	public static int ScreenCount()
	{
		if (!OperatingSystem.IsMacOS())
		{
			return 1;
		}
		try
		{
			nint num = SendPtr(objc_getClass("NSScreen"), sel_registerName("screens"));
			return (int)((num == IntPtr.Zero) ? 1 : SendCount(num, sel_registerName("count")));
		}
		catch (Exception ex)
		{
			CrashLog.Info("Jumlah layar macOS tidak terbaca: " + ex.Message);
			return 1;
		}
	}

	private static void OnUiThread(Action action)
	{
		if (OperatingSystem.IsMacOS())
		{
			if (Dispatcher.UIThread.CheckAccess())
			{
				Run();
			}
			else
			{
				Dispatcher.UIThread.Post(Run);
			}
		}
		void Run()
		{
			try
			{
				action();
			}
			catch (Exception ex)
			{
				CrashLog.Info("Mode kios macOS gagal: " + ex.Message);
			}
		}
	}

	private static void SetPresentationOptions(ulong options)
	{
		nint num = SendPtr(objc_getClass("NSApplication"), sel_registerName("sharedApplication"));
		if (num != IntPtr.Zero)
		{
			SendVoid(num, sel_registerName("setPresentationOptions:"), options);
		}
	}

	private static void ProtectWindows()
	{
		nint num = SendPtr(objc_getClass("NSApplication"), sel_registerName("sharedApplication"));
		if (num == IntPtr.Zero)
		{
			return;
		}
		nint num2 = SendPtr(num, sel_registerName("windows"));
		if (num2 == IntPtr.Zero)
		{
			return;
		}
		ulong num3 = SendCount(num2, sel_registerName("count"));
		for (ulong num4 = 0uL; num4 < num3; num4++)
		{
			nint num5 = SendPtrAt(num2, sel_registerName("objectAtIndex:"), num4);
			if (num5 != IntPtr.Zero)
			{
				SendVoid(num5, sel_registerName("setSharingType:"), 0uL);
			}
		}
	}

	[DllImport("/usr/lib/libobjc.A.dylib")]
	private static extern nint objc_getClass(string name);

	[DllImport("/usr/lib/libobjc.A.dylib")]
	private static extern nint sel_registerName(string name);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern nint SendPtr(nint receiver, nint selector);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern nint SendPtrAt(nint receiver, nint selector, ulong index);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern ulong SendCount(nint receiver, nint selector);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void SendVoid(nint receiver, nint selector, ulong value);
}
