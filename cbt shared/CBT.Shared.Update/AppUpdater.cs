using System;
using System.Diagnostics;
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CBT.Shared.Common;

namespace CBT.Shared.Update;

public sealed class AppUpdater
{
	private readonly HttpClient _http;

	private readonly string _app;

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	public static Version CurrentVersion
	{
		get
		{
			Version version = Assembly.GetEntryAssembly()?.GetName().Version;
			if ((object)version == null)
			{
				return new Version(0, 0, 0);
			}
			return new Version(version.Major, version.Minor, Math.Max(0, version.Build));
		}
	}

	public static string InstallDir => AppContext.BaseDirectory;

	public string? CheckProblem { get; private set; }

	public AppUpdater(string serverUrl, string app)
	{
		_http = new HttpClient
		{
			BaseAddress = new Uri(serverUrl),
			Timeout = TimeSpan.FromMinutes(10L)
		};
		_app = UpdateApps.ForThisPlatform(app);
	}

	public static string? MacBundlePath()
	{
		string text = InstallDir.TrimEnd('/');
		if (!text.EndsWith(".app/Contents/MacOS", StringComparison.Ordinal))
		{
			return null;
		}
		string text2 = text;
		int length = "/Contents/MacOS".Length;
		return text2.Substring(0, text2.Length - length);
	}

	public async Task<UpdateInfoDto?> CheckAsync(CancellationToken ct = default(CancellationToken))
	{
		CheckProblem = null;
		if (OperatingSystem.IsMacOS())
		{
			if (MacBundlePath() == null)
			{
				CheckProblem = "Aplikasi tidak dijalankan dari paket .app, jadi pembaruan otomatis tidak aktif.";
				return null;
			}
		}
		else if (!OperatingSystem.IsWindows())
		{
			CheckProblem = "Pembaruan otomatis hanya tersedia untuk Windows dan macOS.";
			return null;
		}
		string text = InstallDir.Replace('/', '\\');
		if (text.Contains("\\bin\\Debug\\", StringComparison.OrdinalIgnoreCase) || text.Contains("\\bin\\Release\\", StringComparison.OrdinalIgnoreCase))
		{
			CheckProblem = "Aplikasi dijalankan dari folder build pengembang, jadi pembaruan otomatis tidak aktif.";
			return null;
		}
		HttpStatusCode valueOrDefault = default;
		try
		{
			using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
			cts.CancelAfter(TimeSpan.FromSeconds(8L));
			ApiResponse<UpdateInfoDto> apiResponse = await _http.GetFromJsonAsync<ApiResponse<UpdateInfoDto>>("/api/v1/updates/" + _app + "/latest", JsonOptions, cts.Token);
			if (apiResponse == null || !apiResponse.Success)
			{
				CheckProblem = $"Server {_http.BaseAddress} menolak pengecekan pembaruan.";
				return null;
			}
			UpdateInfoDto data = apiResponse.Data;
			if (data == null)
			{
				return null;
			}
			if (!Version.TryParse(data.Version, out Version result))
			{
				CheckProblem = $"Server {_http.BaseAddress} mengirim nomor versi yang tidak terbaca.";
				return null;
			}
			return (result > CurrentVersion) ? data : null;
		}
		catch (OperationCanceledException)
		{
			CheckProblem = $"Server {_http.BaseAddress} tidak menjawab dalam 8 detik.";
			return null;
		}
		catch (HttpRequestException ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			HttpStatusCode? statusCode = ex2.StatusCode;
			Unsafe.SkipInit(out int num);
			if (statusCode.HasValue)
			{
				valueOrDefault = statusCode.GetValueOrDefault();
				num = 1;
			}
			else
			{
				num = 0;
			}
			return num != 0;
		}).Invoke())
		{
			CheckProblem = $"Server {_http.BaseAddress} menjawab HTTP {(int)valueOrDefault} (mungkin server versi lama atau alamat salah).";
			return null;
		}
		catch (HttpRequestException)
		{
			CheckProblem = $"Server {_http.BaseAddress} tidak terjangkau (server mati, jaringan putus, atau alamat salah).";
			return null;
		}
		catch (Exception ex4)
		{
			CheckProblem = $"Jawaban server {_http.BaseAddress} tidak terbaca ({ex4.GetType().Name}).";
			return null;
		}
	}

	public static bool CanWriteInstallDir()
	{
		try
		{
			object path;
			if (OperatingSystem.IsMacOS())
			{
				string text = MacBundlePath();
				if (text != null)
				{
					path = Path.GetDirectoryName(text) ?? InstallDir;
					goto IL_0026;
				}
			}
			path = InstallDir;
			goto IL_0026;
			IL_0026:
			string path2 = Path.Combine((string)path, $".write-test-{Guid.NewGuid():N}");
			File.WriteAllText(path2, "x");
			File.Delete(path2);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public async Task<string> DownloadAndVerifyAsync(UpdateInfoDto info, IProgress<double>? progress, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await _http.GetAsync(info.DownloadPath, HttpCompletionOption.ResponseHeadersRead, ct);
		response.EnsureSuccessStatusCode();
		long total = response.Content.Headers.ContentLength ?? info.Size;
		using MemoryStream buffer = new MemoryStream();
		await using (Stream stream = await response.Content.ReadAsStreamAsync(ct))
		{
			byte[] chunk = new byte[81920];
			int count;
			while ((count = await stream.ReadAsync(chunk, ct)) > 0)
			{
				buffer.Write(chunk, 0, count);
				if (total > 0)
				{
					progress?.Report(Math.Min(1.0, (double)buffer.Length / (double)total));
				}
			}
		}
		byte[] array = buffer.ToArray();
		if (!Verify(array, info.Sha256, info.Signature))
		{
			throw new InvalidDataException("Paket pembaruan tidak asli (tanda tangan tidak cocok). Pembaruan dibatalkan.");
		}
		string text = Path.Combine(Path.GetTempPath(), "AlfaCentauriUpdate", $"{_app}-{info.Version}-{Guid.NewGuid():N}");
		Directory.CreateDirectory(text);
		if (OperatingSystem.IsMacOS())
		{
			return ExtractMacBundle(array, text);
		}
		using (ZipArchive zipArchive = new ZipArchive(new MemoryStream(array), ZipArchiveMode.Read))
		{
			string value = Path.GetFullPath(text) + Path.DirectorySeparatorChar;
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string fullPath = Path.GetFullPath(Path.Combine(text, entry.FullName));
				if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("Paket pembaruan berisi jalur file tidak sah.");
				}
				if (entry.FullName.EndsWith('/'))
				{
					Directory.CreateDirectory(fullPath);
					continue;
				}
				Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
				entry.ExtractToFile(fullPath, overwrite: true);
			}
		}
		string fileName = Path.GetFileName(Environment.ProcessPath ?? string.Empty);
		if (string.IsNullOrEmpty(fileName) || !File.Exists(Path.Combine(text, fileName)))
		{
			throw new InvalidDataException("Paket pembaruan tidak berisi " + fileName + ". Pastikan paket untuk aplikasi yang benar.");
		}
		return text;
	}

	private static string ExtractMacBundle(byte[] bytes, string staging)
	{
		using (GZipStream source = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress))
		{
			TarFile.ExtractToDirectory(source, staging, overwriteFiles: true);
		}
		string text = Directory.GetDirectories(staging, "*.app").FirstOrDefault() ?? throw new InvalidDataException("Paket pembaruan tidak berisi aplikasi (.app).");
		string fileName = Path.GetFileName(Environment.ProcessPath ?? string.Empty);
		if (string.IsNullOrEmpty(fileName) || !File.Exists(Path.Combine(text, "Contents", "MacOS", fileName)))
		{
			throw new InvalidDataException("Paket pembaruan tidak berisi " + fileName + ". Pastikan paket untuk aplikasi yang benar.");
		}
		return text;
	}

	private static void LaunchMacInstaller(string newBundle)
	{
		string oldBundle = MacBundlePath() ?? throw new InvalidOperationException("Lokasi aplikasi tidak diketahui.");
		string text = Path.Combine(Path.GetTempPath(), "AlfaCentauriUpdate");
		Directory.CreateDirectory(text);
		string log = Path.Combine(text, "update.log");
		string text2 = Path.Combine(text, $"install-{Guid.NewGuid():N}.sh");
		File.WriteAllText(text2, BuildMacInstallScript(oldBundle, newBundle, log, Environment.ProcessId), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		Process.Start(new ProcessStartInfo
		{
			FileName = "/bin/sh",
			ArgumentList = { text2 },
			CreateNoWindow = true,
			UseShellExecute = false,
			WorkingDirectory = text
		});
	}

	public static string BuildMacInstallScript(string oldBundle, string newBundle, string log, int pid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("#!/bin/sh\n");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(20, 4, stringBuilder2);
		handler.AppendLiteral("OLD=");
		handler.AppendFormatted(Q(oldBundle));
		handler.AppendLiteral("\nNEW=");
		handler.AppendFormatted(Q(newBundle));
		handler.AppendLiteral("\nLOG=");
		handler.AppendFormatted(Q(log));
		handler.AppendLiteral("\nPID=");
		handler.AppendFormatted(pid);
		handler.AppendLiteral("\n");
		stringBuilder2.Append(ref handler);
		stringBuilder.Append("echo \"[$(date)] Mulai memperbarui $OLD\" >> \"$LOG\"\n");
		stringBuilder.Append("i=0\nwhile kill -0 $PID 2>/dev/null && [ $i -lt 240 ]; do sleep 0.5; i=$((i+1)); done\n");
		stringBuilder.Append("[ -f \"$OLD/Contents/MacOS/appsettings.json\" ] && cp -f \"$OLD/Contents/MacOS/appsettings.json\" \"$NEW/Contents/MacOS/appsettings.json\" 2>>\"$LOG\"\n");
		stringBuilder.Append("BACKUP=\"$OLD.lama\"\nrm -rf \"$BACKUP\"\n");
		stringBuilder.Append("if mv \"$OLD\" \"$BACKUP\" 2>>\"$LOG\" && mv \"$NEW\" \"$OLD\" 2>>\"$LOG\"; then\n");
		stringBuilder.Append("  rm -rf \"$BACKUP\"\n  xattr -cr \"$OLD\" 2>/dev/null\n  echo \"[$(date)] Pembaruan selesai\" >> \"$LOG\"\n");
		stringBuilder.Append("else\n  echo \"[$(date)] GAGAL mengganti aplikasi\" >> \"$LOG\"\n");
		stringBuilder.Append("  if [ -d \"$BACKUP\" ] && [ ! -d \"$OLD\" ]; then mv \"$BACKUP\" \"$OLD\"; fi\nfi\n");
		stringBuilder.Append("open \"$OLD\"\nrm -f \"$0\"\n");
		return stringBuilder.ToString();
		static string Q(string path)
		{
			return "'" + path.Replace("'", "'\\''") + "'";
		}
	}

	public static bool Verify(byte[] zip, string sha256Hex, string signatureBase64, string? publicKeyPem = null)
	{
		try
		{
			if (!string.Equals(Convert.ToHexString(SHA256.HashData(zip)), sha256Hex, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			using ECDsa eCDsa = ECDsa.Create();
			eCDsa.ImportFromPem(publicKeyPem ?? "-----BEGIN PUBLIC KEY-----\nMFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE6dnvazxkdcgFvLnJ3s86A+Bf2wcT\narxFiGmWoy0t+2lvIREZP7mBrjwZ6Lz2lNEF9BQMFrh+L4BviUwYtPOcwA==\n-----END PUBLIC KEY-----");
			return eCDsa.VerifyData(zip, Convert.FromBase64String(signatureBase64.Trim()), HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void LaunchInstaller(string stagingDir)
	{
		if (OperatingSystem.IsMacOS())
		{
			LaunchMacInstaller(stagingDir);
			return;
		}
		string text = Environment.ProcessPath ?? throw new InvalidOperationException("Lokasi aplikasi tidak diketahui.");
		string value = InstallDir.TrimEnd(Path.DirectorySeparatorChar);
		string value2 = Path.Combine(Path.GetTempPath(), "AlfaCentauriUpdate", "update.log");
		int processId = Environment.ProcessId;
		string text2 = Path.Combine(Path.GetTempPath(), "AlfaCentauriUpdate", $"install-{Guid.NewGuid():N}.cmd");
		string systemDirectory = Environment.SystemDirectory;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("@echo off");
		stringBuilder.AppendLine("setlocal");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
		handler.AppendLiteral("set \"PATH=");
		handler.AppendFormatted(systemDirectory);
		handler.AppendLiteral(";%PATH%\"");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(45, 2, stringBuilder2);
		handler.AppendLiteral("echo [%date% %time%] Mulai memperbarui ");
		handler.AppendFormatted(Path.GetFileName(text));
		handler.AppendLiteral(" >> \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine("set /a tries=0");
		stringBuilder.AppendLine(":wait");
		stringBuilder.AppendLine("set /a tries+=1");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 4, stringBuilder2);
		handler.AppendLiteral("\"");
		handler.AppendFormatted(systemDirectory);
		handler.AppendLiteral("\\tasklist.exe\" /FI \"PID eq ");
		handler.AppendFormatted(processId);
		handler.AppendLiteral("\" /NH 2>nul | \"");
		handler.AppendFormatted(systemDirectory);
		handler.AppendLiteral("\\find.exe\" \" ");
		handler.AppendFormatted(processId);
		handler.AppendLiteral(" \" >nul");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("if not errorlevel 1 if %tries% LSS 120 (");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
		handler.AppendLiteral("  \"");
		handler.AppendFormatted(systemDirectory);
		handler.AppendLiteral("\\ping.exe\" -n 2 127.0.0.1 >nul");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("  goto wait");
		stringBuilder.AppendLine(")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
		handler.AppendLiteral("echo [%date% %time%] Menyalin file versi baru >> \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 4, stringBuilder2);
		handler.AppendLiteral("\"");
		handler.AppendFormatted(systemDirectory);
		handler.AppendLiteral("\\robocopy.exe\" \"");
		handler.AppendFormatted(stagingDir);
		handler.AppendLiteral("\" \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" /E /XF appsettings.json /R:10 /W:1 /NP /NFL /NDL /NJH >> \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine("if errorlevel 8 (");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
		handler.AppendLiteral("  echo [%date% %time%] GAGAL menyalin file >> \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine(") else (");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
		handler.AppendLiteral("  echo [%date% %time%] Pembaruan selesai >> \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
		handler.AppendLiteral("  rmdir /S /Q \"");
		handler.AppendFormatted(stagingDir);
		handler.AppendLiteral("\"");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine(")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
		handler.AppendLiteral("start \"\" \"");
		handler.AppendFormatted(text);
		handler.AppendLiteral("\"");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder.AppendLine("(goto) 2>nul & del \"%~f0\"");
		File.WriteAllText(text2, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		Process.Start(new ProcessStartInfo
		{
			FileName = Path.Combine(systemDirectory, "cmd.exe"),
			Arguments = "/c \"" + text2 + "\"",
			CreateNoWindow = true,
			UseShellExecute = false,
			WorkingDirectory = Path.GetTempPath()
		});
	}
}
