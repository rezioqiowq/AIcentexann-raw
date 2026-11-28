using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CBT.Client.Services;
using CBT.Shared.Common;
using CBT.Shared.Config;
using CBT.Shared.Dto.Client;
using CBT.Shared.Security;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace CBT.Client.ViewModels;

public class WebViewViewModel : ViewModelBase
{
	private readonly ApiClient _apiClient;

	private readonly ClientConfig _config;

	private readonly Action _onExit;

	private readonly DispatcherTimer _heartbeatTimer;

	private readonly DispatcherTimer _clockTimer;

	private readonly DateTime _loginTime = DateTime.Now;

	private DateTime _lastFocusReport = DateTime.MinValue;

	private DateTime _noticeUntil = DateTime.MinValue;

	private bool _stopped;

	private IReadOnlyList<string> _allowedHosts;

	private string _configVersion;

	private readonly string? _offlineExitVerifier;

	private int _offlineFailures;

	private int _exitFailures;

	private bool _pendingLockReport;

	private int _hotkeyAttempts;

	private readonly Dictionary<string, DateTime> _lastHotkey = new Dictionary<string, DateTime>();

	[ObservableProperty]
	private bool _isAppLocked;

	[ObservableProperty]
	private string _nis;

	[ObservableProperty]
	private string _namaSiswa;

	[ObservableProperty]
	private string _kelas;

	[ObservableProperty]
	private string _loginTimeText;

	[ObservableProperty]
	private string _durationText = "00:00:00";

	[ObservableProperty]
	private string _connectionText = "Terhubung ke server";

	[ObservableProperty]
	private bool _isConnected = true;

	[ObservableProperty]
	private string? _notice;

	[ObservableProperty]
	private string? _sessionEndedMessage;

	[ObservableProperty]
	private bool _isExitDialogOpen;

	[ObservableProperty]
	private string _exitPassword = string.Empty;

	[ObservableProperty]
	private string? _exitErrorMessage;

	[ObservableProperty]
	private bool _isBusy;

	private string _lastEnvironmentProblems = string.Empty;

	private DateTime _lastEnvironmentReport = DateTime.MinValue;

	private const string PageGuard = "(function () {\r\n  function guard(win) {\r\n    try {\r\n      if (!win || win.__alcentGuard) return;\r\n      win.__alcentGuard = true;\r\n      var doc = win.document;\r\n      var stop = function (e) { e.preventDefault(); e.stopPropagation(); return false; };\r\n      doc.addEventListener('contextmenu', stop, true);\r\n      doc.addEventListener('dragstart', stop, true);\r\n      doc.addEventListener('keydown', function (e) {\r\n        var k = (e.key || '').toLowerCase();\r\n        if ((e.ctrlKey || e.metaKey) && (k === 'p' || k === 's' || k === 'u')) return stop(e);\r\n        if (e.key === 'F12' || e.key === 'ContextMenu') return stop(e);\r\n      }, true);\r\n      win.print = function () {};\r\n      var style = doc.createElement('style');\r\n      style.textContent = '@media print { html, body { display: none !important; } }';\r\n      (doc.head || doc.documentElement).appendChild(style);\r\n      var frames = doc.querySelectorAll('iframe');\r\n      for (var i = 0; i < frames.length; i++) { try { guard(frames[i].contentWindow); } catch (_) {} }\r\n    } catch (_) {}\r\n  }\r\n  guard(window);\r\n  try {\r\n    new MutationObserver(function () {\r\n      var frames = document.querySelectorAll('iframe');\r\n      for (var i = 0; i < frames.length; i++) { try { guard(frames[i].contentWindow); } catch (_) {} }\r\n    }).observe(document.documentElement, { childList: true, subtree: true });\r\n  } catch (_) {}\r\n})();";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? openExamHomeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? openExitDialogCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? closeExitDialogCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? confirmExitCommand;

	public Uri StartUri { get; private set; }

	public string ModeText { get; }

	public WifiViewModel Wifi { get; } = new WifiViewModel();

	public string? PageGuardScript
	{
		get
		{
			if (!_config.LockdownEnabled)
			{
				return null;
			}
			return "(function () {\r\n  function guard(win) {\r\n    try {\r\n      if (!win || win.__alcentGuard) return;\r\n      win.__alcentGuard = true;\r\n      var doc = win.document;\r\n      var stop = function (e) { e.preventDefault(); e.stopPropagation(); return false; };\r\n      doc.addEventListener('contextmenu', stop, true);\r\n      doc.addEventListener('dragstart', stop, true);\r\n      doc.addEventListener('keydown', function (e) {\r\n        var k = (e.key || '').toLowerCase();\r\n        if ((e.ctrlKey || e.metaKey) && (k === 'p' || k === 's' || k === 'u')) return stop(e);\r\n        if (e.key === 'F12' || e.key === 'ContextMenu') return stop(e);\r\n      }, true);\r\n      win.print = function () {};\r\n      var style = doc.createElement('style');\r\n      style.textContent = '@media print { html, body { display: none !important; } }';\r\n      (doc.head || doc.documentElement).appendChild(style);\r\n      var frames = doc.querySelectorAll('iframe');\r\n      for (var i = 0; i < frames.length; i++) { try { guard(frames[i].contentWindow); } catch (_) {} }\r\n    } catch (_) {}\r\n  }\r\n  guard(window);\r\n  try {\r\n    new MutationObserver(function () {\r\n      var frames = document.querySelectorAll('iframe');\r\n      for (var i = 0; i < frames.length; i++) { try { guard(frames[i].contentWindow); } catch (_) {} }\r\n    }).observe(document.documentElement, { childList: true, subtree: true });\r\n  } catch (_) {}\r\n})();";
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAppLocked
	{
		get
		{
			return _isAppLocked;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAppLocked, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAppLocked);
				_isAppLocked = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAppLocked);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string Nis
	{
		get
		{
			return _nis;
		}
		[MemberNotNull("_nis")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_nis, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Nis);
				_nis = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Nis);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string NamaSiswa
	{
		get
		{
			return _namaSiswa;
		}
		[MemberNotNull("_namaSiswa")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_namaSiswa, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NamaSiswa);
				_namaSiswa = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NamaSiswa);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string Kelas
	{
		get
		{
			return _kelas;
		}
		[MemberNotNull("_kelas")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_kelas, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Kelas);
				_kelas = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Kelas);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string LoginTimeText
	{
		get
		{
			return _loginTimeText;
		}
		[MemberNotNull("_loginTimeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_loginTimeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LoginTimeText);
				_loginTimeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LoginTimeText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string DurationText
	{
		get
		{
			return _durationText;
		}
		[MemberNotNull("_durationText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_durationText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DurationText);
				_durationText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DurationText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string ConnectionText
	{
		get
		{
			return _connectionText;
		}
		[MemberNotNull("_connectionText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_connectionText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConnectionText);
				_connectionText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConnectionText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsConnected
	{
		get
		{
			return _isConnected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isConnected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsConnected);
				_isConnected = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsConnected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Notice
	{
		get
		{
			return _notice;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_notice, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Notice);
				_notice = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Notice);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? SessionEndedMessage
	{
		get
		{
			return _sessionEndedMessage;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sessionEndedMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SessionEndedMessage);
				_sessionEndedMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SessionEndedMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsExitDialogOpen
	{
		get
		{
			return _isExitDialogOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isExitDialogOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsExitDialogOpen);
				_isExitDialogOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsExitDialogOpen);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string ExitPassword
	{
		get
		{
			return _exitPassword;
		}
		[MemberNotNull("_exitPassword")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_exitPassword, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExitPassword);
				_exitPassword = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExitPassword);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ExitErrorMessage
	{
		get
		{
			return _exitErrorMessage;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_exitErrorMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExitErrorMessage);
				_exitErrorMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExitErrorMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBusy, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBusy);
				_isBusy = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBusy);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenExamHomeCommand => openExamHomeCommand ?? (openExamHomeCommand = new RelayCommand(OpenExamHome));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenExitDialogCommand => openExitDialogCommand ?? (openExitDialogCommand = new RelayCommand(OpenExitDialog));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CloseExitDialogCommand => closeExitDialogCommand ?? (closeExitDialogCommand = new RelayCommand(CloseExitDialog));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ConfirmExitCommand => confirmExitCommand ?? (confirmExitCommand = new AsyncRelayCommand(ConfirmExitAsync));

	public event Action<Uri>? NavigateRequested;

	public WebViewViewModel(ApiClient apiClient, ClientConfig config, LoginResponseDto user, Action onExit)
	{
		_apiClient = apiClient;
		_config = config;
		_onExit = onExit;
		_nis = user.Nis;
		_namaSiswa = user.NamaSiswa;
		_kelas = user.Kelas;
		_loginTimeText = _loginTime.ToString("HH:mm:ss");
		StartUri = new Uri(user.ExamUrl);
		_allowedHosts = user.AllowedHosts;
		_configVersion = user.ConfigVersion;
		_offlineExitVerifier = user.OfflineExitVerifier;
		if (PendingLockStore.Has(user.Nis))
		{
			_pendingLockReport = true;
			_isAppLocked = true;
		}
		ModeText = (config.LockdownEnabled ? "UJIAN AKTIF" : "UJI COBA (lockdown mati)");
		_heartbeatTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(Math.Max(2, config.HeartbeatSeconds))
		};
		_heartbeatTimer.Tick += async (object? _, EventArgs _) =>
		{
			await HeartbeatAsync();
		};
		_heartbeatTimer.Start();
		_clockTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(1L)
		};
		_clockTimer.Tick += (object? _, EventArgs _) =>
		{
			DurationText = (DateTime.Now - _loginTime).ToString("hh\\:mm\\:ss");
			if (Notice != null && DateTime.Now > _noticeUntil)
			{
				Notice = null;
			}
		};
		_clockTimer.Start();
		if (config.LockdownEnabled)
		{
			LockdownService.ExitHotkeyBlocked += OnExitHotkeyBlocked;
			LockdownService.PrintBlocked += OnPrintBlocked;
			ClipboardGuard.Clear();
		}
	}

	private async Task CheckEnvironmentAsync()
	{
		string text = string.Join("; ", await Task.Run((Func<List<string>>)EnvironmentCheck.FindRuntimeProblems));
		if (text.Length == 0)
		{
			_lastEnvironmentProblems = string.Empty;
			return;
		}
		ShowNotice("PELANGGARAN: " + text + ". Kejadian ini dilaporkan ke pengawas. Bereskan sekarang.", 10);
		if (!(text == _lastEnvironmentProblems) || !(DateTime.UtcNow - _lastEnvironmentReport < TimeSpan.FromSeconds(60L)))
		{
			_lastEnvironmentProblems = text;
			_lastEnvironmentReport = DateTime.UtcNow;
			await _apiClient.ReportEventAsync("ENVIRONMENT", text);
		}
	}

	private void OnExitHotkeyBlocked(string combo)
	{
		Dispatcher.UIThread.Post(() =>
		{
			HandleExitHotkeyAsync(combo);
		});
	}

	private void OnPrintBlocked(string what)
	{
		Dispatcher.UIThread.Post(() =>
		{
			HandlePrintBlocked(what);
		});
	}

	private bool Debounce(string key)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (_lastHotkey.TryGetValue(key, out var value) && utcNow - value < TimeSpan.FromSeconds(2L))
		{
			return false;
		}
		_lastHotkey[key] = utcNow;
		return true;
	}

	private async Task HandleExitHotkeyAsync(string combo)
	{
		if (!_stopped && !IsAppLocked && Debounce(combo))
		{
			_hotkeyAttempts++;
			int max = 10;
			ShowNotice($"Tombol {combo} diblokir selama ujian. Percobaan keluar dicatat ({_hotkeyAttempts}/{max}); setelah {max} kali aplikasi akan terkunci.", 8);
			if (!(await _apiClient.ReportEventAsync("EXIT_HOTKEY", combo)) && _hotkeyAttempts >= max)
			{
				_pendingLockReport = true;
				PendingLockStore.Save(Nis);
				LockApp();
			}
		}
	}

	private void HandlePrintBlocked(string what)
	{
		if (!_stopped && Debounce("print:" + what))
		{
			ShowNotice(what + " tidak diizinkan selama ujian. Kejadian ini dicatat.", 6);
			_apiClient.ReportEventAsync("PRINT_BLOCKED", what);
		}
	}

	private async Task HeartbeatAsync()
	{
		if (_stopped)
		{
			return;
		}
		if (_config.LockdownEnabled && _config.CloseOtherApps)
		{
			await CloseNewAppsAsync();
		}
		if (_config.LockdownEnabled)
		{
			await CheckEnvironmentAsync();
		}
		var (heartbeatResult, heartbeatResponseDto) = await _apiClient.SendHeartbeatAsync();
		switch (heartbeatResult)
		{
		case HeartbeatResult.Ok:
			IsConnected = true;
			ConnectionText = "Terhubung ke server";
			if (heartbeatResponseDto != null)
			{
				ApplyConfig(heartbeatResponseDto);
				await SyncLockAsync(heartbeatResponseDto.IsLocked);
			}
			break;
		case HeartbeatResult.ConnectionError:
			IsConnected = false;
			ConnectionText = "Koneksi ke server terputus — lapor pengawas";
			break;
		case HeartbeatResult.SessionEnded:
			await EndBySupervisorAsync();
			break;
		}
	}

	private async Task EndBySupervisorAsync()
	{
		StopTimers();
		IsExitDialogOpen = false;
		SessionEndedMessage = "Sesi ujian Anda diakhiri oleh pengawas. Aplikasi akan ditutup.";
		await Task.Delay(TimeSpan.FromSeconds(5L));
		_onExit();
	}

	private void ApplyConfig(HeartbeatResponseDto config)
	{
		if (!string.IsNullOrEmpty(config.ConfigVersion) && !(config.ConfigVersion == _configVersion) && Uri.TryCreate(config.ExamUrl, UriKind.Absolute, out Uri result) && !(result.Scheme != Uri.UriSchemeHttps))
		{
			_configVersion = config.ConfigVersion;
			_allowedHosts = config.AllowedHosts;
			if (result != StartUri)
			{
				StartUri = result;
				ShowNotice("Link ujian diperbarui oleh tim IT. Tekan tombol \"Halaman Ujian\" untuk membukanya.", 30);
			}
		}
	}

	[RelayCommand]
	private void OpenExamHome()
	{
		NavigateRequested?.Invoke(StartUri);
	}

	private async Task CloseNewAppsAsync()
	{
		foreach (string item in (await Task.Run(() => ProcessCleaner.KillNow(_config.BlockedProcesses))).Select((ProcessCleaner.AppInfo a) => a.Name).Distinct())
		{
			ShowNotice("Aplikasi \"" + item + "\" ditutup: tidak boleh membuka aplikasi lain selama ujian.", 8);
			_apiClient.ReportEventAsync("APP_CLOSED", item);
		}
	}

	private void LockApp()
	{
		IsExitDialogOpen = false;
		ExitPassword = string.Empty;
		IsAppLocked = true;
	}

	private async Task SyncLockAsync(bool lockedOnServer)
	{
		if (_pendingLockReport)
		{
			if (await _apiClient.ReportEventAsync("EXIT_LOCKED", $"{5}x salah password keluar saat server tidak terjangkau"))
			{
				_pendingLockReport = false;
				PendingLockStore.Clear();
			}
		}
		else if (lockedOnServer && !IsAppLocked)
		{
			LockApp();
		}
		else if (!lockedOnServer && IsAppLocked)
		{
			IsAppLocked = false;
			_exitFailures = 0;
			_offlineFailures = 0;
			ShowNotice("Kunci aplikasi sudah dibuka oleh tim IT. Silakan lanjutkan ujian.", 15);
		}
	}

	public bool OnNavigating(Uri uri)
	{
		if (HostAllowList.IsAllowed(uri, _allowedHosts, StartUri))
		{
			return true;
		}
		if (!_config.LockdownEnabled)
		{
			ShowNotice("[Uji coba] Situs " + uri.Host + " di luar daftar izin — akan DIBLOKIR saat lockdown aktif. Jika diperlukan (mis. halaman login SSO), tambahkan di Admin → Super Admin → Pengaturan Ujian.", 10);
			return true;
		}
		ShowNotice("Situs " + uri.Host + " tidak diizinkan selama ujian.", 5);
		_apiClient.ReportEventAsync("BLOCKED_URL", uri.Host);
		return false;
	}

	public void ReportFocusLost()
	{
		if (_config.LockdownEnabled && !_stopped && !IsExitDialogOpen && !Wifi.IsOpen && !(DateTime.Now - _lastFocusReport < TimeSpan.FromSeconds(3L)))
		{
			_lastFocusReport = DateTime.Now;
			_apiClient.ReportEventAsync("FOCUS_LOST", DateTime.Now.ToString("HH:mm:ss"));
		}
	}

	private void ShowNotice(string text, int seconds)
	{
		Notice = text;
		_noticeUntil = DateTime.Now.AddSeconds(seconds);
	}

	[RelayCommand]
	private void OpenExitDialog()
	{
		if (!IsAppLocked)
		{
			ExitPassword = string.Empty;
			ExitErrorMessage = null;
			IsExitDialogOpen = true;
		}
	}

	[RelayCommand]
	private void CloseExitDialog()
	{
		IsExitDialogOpen = false;
	}

	[RelayCommand]
	private async Task ConfirmExitAsync()
	{
		ExitErrorMessage = null;
		if (string.IsNullOrWhiteSpace(ExitPassword))
		{
			ExitErrorMessage = "Password wajib diisi.";
			return;
		}
		IsBusy = true;
		try
		{
			ApiResponse<bool> apiResponse = await _apiClient.VerifyExitPasswordAsync(ExitPassword);
			if (apiResponse.Success)
			{
				IsExitDialogOpen = false;
				await StopAndLogoutAsync();
				_onExit();
				return;
			}
			if (apiResponse.Error?.Code == "APP_LOCKED")
			{
				LockApp();
				return;
			}
			if (apiResponse.Error?.Code == "AUTH_SESSION_INVALID")
			{
				await EndBySupervisorAsync();
				return;
			}
			string text = apiResponse.Error?.Code;
			if ((text == "CONNECTION_ERROR" || text == "SERVICE_UNAVAILABLE") ? true : false)
			{
				await TryOfflineExitAsync();
				return;
			}
			if (apiResponse.Error?.Code == "AUTH_INVALID_CREDENTIALS")
			{
				_exitFailures++;
			}
			ExitErrorMessage = apiResponse.Error?.Message ?? "Password salah.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task TryOfflineExitAsync()
	{
		if (string.IsNullOrEmpty(_offlineExitVerifier))
		{
			ExitErrorMessage = "Server tidak terjangkau dan cadangan offline belum tersedia. Hubungi tim IT.";
			return;
		}
		if (_offlineFailures > 0)
		{
			await Task.Delay(TimeSpan.FromSeconds(Math.Min(30, 2 * _offlineFailures)));
		}
		string password = ExitPassword;
		string verifier = _offlineExitVerifier;
		if (!(await Task.Run(() => OfflineExitVerifier.Verify(password, verifier))))
		{
			_offlineFailures++;
			_exitFailures++;
			int num = 5 - _exitFailures;
			if (num <= 0)
			{
				_pendingLockReport = true;
				PendingLockStore.Save(Nis);
				LockApp();
			}
			else
			{
				ExitErrorMessage = $"Password keluar salah. Sisa percobaan: {num}. (Server tidak terjangkau — diperiksa secara offline.)";
			}
		}
		else
		{
			OfflineExitLog.Write(Nis, NamaSiswa);
			IsExitDialogOpen = false;
			await StopAndLogoutAsync();
			_onExit();
		}
	}

	public async Task StopAndLogoutAsync()
	{
		if (!_stopped)
		{
			StopTimers();
			await _apiClient.LogoutAsync();
		}
	}

	private void StopTimers()
	{
		LockdownService.ExitHotkeyBlocked -= OnExitHotkeyBlocked;
		LockdownService.PrintBlocked -= OnPrintBlocked;
		if (_config.LockdownEnabled && !_stopped)
		{
			ClipboardGuard.Clear();
		}
		_stopped = true;
		_heartbeatTimer.Stop();
		_clockTimer.Stop();
	}
}
