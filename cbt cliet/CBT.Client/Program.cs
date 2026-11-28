using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Logging;
using CBT.Client.Services;
using CBT.Shared.Update;

namespace CBT.Client;

internal sealed class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		CrashLog.Info("Aplikasi dibuka (versi " + AppUpdater.CurrentVersion.ToString(3) + ")");
		LockdownService.RecoverAfterCrash();
		AppDomain.CurrentDomain.UnhandledException += (object _, UnhandledExceptionEventArgs e) =>
		{
			if (e.ExceptionObject is Exception ex2)
			{
				CrashLog.Fatal("Error tak tertangani", ex2);
			}
			LockdownService.Stop();
		};
		TaskScheduler.UnobservedTaskException += (object? _, UnobservedTaskExceptionEventArgs e) =>
		{
			CrashLog.Error("Tugas latar belakang", e.Exception);
			e.SetObserved();
		};
		try
		{
			BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
			CrashLog.Info("Aplikasi ditutup normal");
		}
		catch (Exception ex)
		{
			CrashLog.Fatal("Aplikasi berhenti", ex);
			throw;
		}
		finally
		{
			LockdownService.Stop();
		}
	}

	public static AppBuilder BuildAvaloniaApp()
	{
		return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont()
			.LogToTrace(LogEventLevel.Warning);
	}
}
