using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace CBT.Client.Services;

public static class LockdownService
{
	private delegate nint HookProc(int nCode, nint wParam, nint lParam);

	private struct MSG
	{
		public nint hwnd;

		public uint message;

		public nint wParam;

		public nint lParam;

		public uint time;

		public int ptX;

		public int ptY;
	}

	private const string PolicyKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System";

	private const string MarkerKey = "Software\\AlfaCentauri\\ExamClient";

	private const string MarkerValue = "TaskMgrDisabledByApp";

	private const int WH_KEYBOARD_LL = 13;

	private const int WH_MOUSE_LL = 14;

	private const int WM_KEYDOWN = 256;

	private const int WM_SYSKEYDOWN = 260;

	private const int WM_RBUTTONDOWN = 516;

	private const int WM_RBUTTONUP = 517;

	private const int WM_RBUTTONDBLCLK = 518;

	private const int WM_MBUTTONDOWN = 519;

	private const int WM_MBUTTONUP = 520;

	private const int WM_XBUTTONDOWN = 523;

	private const int WM_XBUTTONUP = 524;

	private const int WM_QUIT = 18;

	private const int LLKHF_ALTDOWN = 32;

	private const int VK_TAB = 9;

	private const int VK_ESCAPE = 27;

	private const int VK_SNAPSHOT = 44;

	private const int VK_F4 = 115;

	private const int VK_F10 = 121;

	private const int VK_F12 = 123;

	private const int VK_LWIN = 91;

	private const int VK_RWIN = 92;

	private const int VK_APPS = 93;

	private const int VK_CONTROL = 17;

	private const int VK_SHIFT = 16;

	private static readonly HookProc KeyboardProc = KeyboardHookCallback;

	private static readonly HookProc MouseProc = MouseHookCallback;

	private static nint _keyboardHook = IntPtr.Zero;

	private static nint _mouseHook = IntPtr.Zero;

	private static Thread? _hookThread;

	private static uint _hookThreadId;

	private static Timer? _taskManagerWatch;

	public static bool IsActive { get; private set; }

	public static event Action<string>? ExitHotkeyBlocked;

	public static event Action<string>? PrintBlocked;

	public static void Start()
	{
		if (IsActive)
		{
			return;
		}
		if (OperatingSystem.IsMacOS())
		{
			IsActive = true;
		}
		else
		{
			if (!OperatingSystem.IsWindows())
			{
				return;
			}
			IsActive = true;
			ManualResetEventSlim ready = new ManualResetEventSlim();
			try
			{
				_hookThread = new Thread(() =>
				{
					HookThread(ready);
				})
				{
					IsBackground = true,
					Name = "LockdownHooks"
				};
				_hookThread.SetApartmentState(ApartmentState.STA);
				_hookThread.Priority = ThreadPriority.AboveNormal;
				_hookThread.Start();
				ready.Wait(TimeSpan.FromSeconds(3L));
				DisableTaskManager();
				_taskManagerWatch = new Timer((object? _) =>
				{
					CloseTaskManager();
				}, null, 0, 1000);
			}
			finally
			{
				if (ready != null)
				{
					((IDisposable)ready).Dispose();
				}
			}
		}
	}

	public static void Stop()
	{
		if (OperatingSystem.IsMacOS())
		{
			MacKiosk.Leave();
			IsActive = false;
		}
		else if (OperatingSystem.IsWindows())
		{
			_taskManagerWatch?.Dispose();
			_taskManagerWatch = null;
			if (_hookThreadId != 0)
			{
				PostThreadMessage(_hookThreadId, 18u, IntPtr.Zero, IntPtr.Zero);
			}
			_hookThread?.Join(TimeSpan.FromSeconds(2L));
			_hookThread = null;
			_hookThreadId = 0u;
			RestoreTaskManager();
			IsActive = false;
		}
	}

	private static void HookThread(ManualResetEventSlim ready)
	{
		_hookThreadId = GetCurrentThreadId();
		nint moduleHandle = GetModuleHandle(null);
		_keyboardHook = SetWindowsHookEx(13, KeyboardProc, moduleHandle, 0u);
		_mouseHook = SetWindowsHookEx(14, MouseProc, moduleHandle, 0u);
		CrashLog.Info($"Hook lockdown dipasang (keyboard: {_keyboardHook != IntPtr.Zero}, mouse: {_mouseHook != IntPtr.Zero})");
		ready.Set();
		MSG lpMsg;
		while (GetMessage(out lpMsg, IntPtr.Zero, 0u, 0u) > 0)
		{
			TranslateMessage(ref lpMsg);
			DispatchMessage(ref lpMsg);
		}
		if (_keyboardHook != IntPtr.Zero)
		{
			UnhookWindowsHookEx(_keyboardHook);
			_keyboardHook = IntPtr.Zero;
		}
		if (_mouseHook != IntPtr.Zero)
		{
			UnhookWindowsHookEx(_mouseHook);
			_mouseHook = IntPtr.Zero;
		}
	}

	public static void RecoverAfterCrash()
	{
		if (OperatingSystem.IsWindows())
		{
			RestoreTaskManager();
		}
	}

	private static void CloseTaskManager()
	{
		try
		{
			int sessionId = Process.GetCurrentProcess().SessionId;
			string[] array = new string[6] { "Taskmgr", "resmon", "procexp", "procexp64", "ProcessHacker", "SystemInformer" };
			for (int i = 0; i < array.Length; i++)
			{
				Process[] processesByName = Process.GetProcessesByName(array[i]);
				foreach (Process process in processesByName)
				{
					try
					{
						if (process.SessionId == sessionId)
						{
							process.Kill();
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
			}
		}
		catch (Exception ex)
		{
			CrashLog.Info("Pengawas Task Manager: " + ex.Message);
		}
	}

	private static void DisableTaskManager()
	{
		if (!OperatingSystem.IsWindows())
		{
			return;
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System");
			object value = registryKey.GetValue("DisableTaskMgr");
			if (value is int && (int)value != 0)
			{
				return;
			}
			registryKey.SetValue("DisableTaskMgr", 1, RegistryValueKind.DWord);
			using RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("Software\\AlfaCentauri\\ExamClient");
			registryKey2.SetValue("TaskMgrDisabledByApp", 1, RegistryValueKind.DWord);
		}
		catch
		{
		}
	}

	private static void RestoreTaskManager()
	{
		if (!OperatingSystem.IsWindows())
		{
			return;
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\AlfaCentauri\\ExamClient", writable: true);
			if (registryKey != null && registryKey.GetValue("TaskMgrDisabledByApp") != null)
			{
				using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", writable: true))
				{
					registryKey2?.DeleteValue("DisableTaskMgr", throwOnMissingValue: false);
				}
				registryKey.DeleteValue("TaskMgrDisabledByApp", throwOnMissingValue: false);
			}
		}
		catch
		{
		}
	}

	internal static (bool Block, string? ExitHotkey, string? Print) Classify(int vk, bool alt, bool ctrl, bool shift)
	{
		if ((uint)(vk - 91) <= 1u)
		{
			return (Block: true, ExitHotkey: "Tombol Windows", Print: null);
		}
		if (alt && vk == 9)
		{
			return (Block: true, ExitHotkey: "Alt+Tab", Print: null);
		}
		if (alt && vk == 115)
		{
			return (Block: true, ExitHotkey: "Alt+F4", Print: null);
		}
		if (alt && vk == 27)
		{
			return (Block: true, ExitHotkey: "Alt+Esc", Print: null);
		}
		if ((ctrl & shift) && vk == 27)
		{
			return (Block: true, ExitHotkey: "Ctrl+Shift+Esc", Print: null);
		}
		if (ctrl && vk == 27)
		{
			return (Block: true, ExitHotkey: "Ctrl+Esc", Print: null);
		}
		if (vk == 44)
		{
			return (Block: true, ExitHotkey: null, Print: "PrintScreen");
		}
		if (ctrl && vk == 80)
		{
			return (Block: true, ExitHotkey: null, Print: "Ctrl+P (print)");
		}
		if (ctrl && vk == 83)
		{
			return (Block: true, ExitHotkey: null, Print: "Ctrl+S (simpan halaman)");
		}
		bool flag = ctrl & shift;
		if (flag)
		{
			bool flag2 = ((vk == 67 || (uint)(vk - 73) <= 1u) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return (Block: true, ExitHotkey: null, Print: "Alat pengembang");
		}
		if (vk == 123)
		{
			return (Block: true, ExitHotkey: null, Print: "F12 (alat pengembang)");
		}
		if (ctrl && vk == 85)
		{
			return (Block: true, ExitHotkey: null, Print: "Ctrl+U (sumber halaman)");
		}
		if (vk == 93 || (shift && vk == 121))
		{
			return (Block: true, ExitHotkey: null, Print: null);
		}
		return (Block: false, ExitHotkey: null, Print: null);
	}

	private static nint KeyboardHookCallback(int nCode, nint wParam, nint lParam)
	{
		try
		{
			if (nCode >= 0 && (wParam == 256 || wParam == 260))
			{
				int vk = Marshal.ReadInt32(lParam);
				bool alt = (Marshal.ReadInt32(lParam, 8) & 0x20) != 0;
				bool ctrl = (GetAsyncKeyState(17) & 0x8000) != 0;
				bool shift = (GetAsyncKeyState(16) & 0x8000) != 0;
				var (flag, text, text2) = Classify(vk, alt, ctrl, shift);
				if (flag)
				{
					if (text != null)
					{
						ExitHotkeyBlocked?.Invoke(text);
					}
					if (text2 != null)
					{
						PrintBlocked?.Invoke(text2);
					}
					return 1;
				}
			}
		}
		catch
		{
		}
		return CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
	}

	private static nint MouseHookCallback(int nCode, nint wParam, nint lParam)
	{
		bool flag = nCode >= 0;
		if (flag)
		{
			int num = (int)wParam;
			bool flag2 = (((uint)(num - 516) <= 4u || (uint)(num - 523) <= 1u) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return 1;
		}
		return CallNextHookEx(_mouseHook, nCode, wParam, lParam);
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint SetWindowsHookEx(int idHook, HookProc lpfn, nint hMod, uint dwThreadId);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool UnhookWindowsHookEx(nint hhk);

	[DllImport("user32.dll")]
	private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? lpModuleName);

	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern int GetMessage(out MSG lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref MSG lpMsg);

	[DllImport("user32.dll")]
	private static extern nint DispatchMessage(ref MSG lpMsg);

	[DllImport("user32.dll")]
	private static extern bool PostThreadMessage(uint idThread, uint msg, nint wParam, nint lParam);
}
