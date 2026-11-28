using System;
using System.Runtime.InteropServices;

namespace CBT.Shared.Update;

public static class UpdateApps
{
	public const string Admin = "admin";

	public const string Client = "client";

	public static bool IsKnown(string app)
	{
		switch (app)
		{
		case "admin":
		case "client":
		case "admin-macos-arm64":
		case "admin-macos-x64":
		case "client-macos-arm64":
		case "client-macos-x64":
			return true;
		default:
			return false;
		}
	}

	public static string ForThisPlatform(string app)
	{
		if (!OperatingSystem.IsMacOS())
		{
			return app;
		}
		return app + "-macos-" + ((RuntimeInformation.ProcessArchitecture == Architecture.Arm64) ? "arm64" : "x64");
	}

	public static string PackageExtension(string app)
	{
		if (!app.Contains("-macos-"))
		{
			return ".zip";
		}
		return ".tar.gz";
	}
}
