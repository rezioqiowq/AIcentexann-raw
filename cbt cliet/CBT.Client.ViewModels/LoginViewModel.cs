using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CBT.Client.Services;
using CBT.Shared.Common;
using CBT.Shared.Dto.Client;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace CBT.Client.ViewModels;

public class LoginViewModel : ViewModelBase
{
	private readonly ApiClient _apiClient;

	private readonly ClientConfig _config;

	private readonly Action<LoginResponseDto> _onLoginSuccess;

	[ObservableProperty]
	private string _nis = string.Empty;

	[ObservableProperty]
	private string _password = string.Empty;

	[ObservableProperty]
	private string? _errorMessage;

	[ObservableProperty]
	private bool _isBusy;

	private readonly Action? _closeApp;

	[ObservableProperty]
	private string? _cleanupText;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? closeAppCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? loginCommand;

	public string ModeText { get; }

	public WifiViewModel Wifi { get; } = new WifiViewModel();

	public UpdateViewModel Update { get; }

	public bool CanCloseApp
	{
		get
		{
			if (_closeApp != null)
			{
				return _config.LockdownEnabled;
			}
			return false;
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
	public string Password
	{
		get
		{
			return _password;
		}
		[MemberNotNull("_password")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_password, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Password);
				_password = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Password);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_errorMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ErrorMessage);
				_errorMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ErrorMessage);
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

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? CleanupText
	{
		get
		{
			return _cleanupText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cleanupText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CleanupText);
				_cleanupText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CleanupText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CloseAppCommand => closeAppCommand ?? (closeAppCommand = new RelayCommand(CloseApp));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoginCommand => loginCommand ?? (loginCommand = new AsyncRelayCommand(LoginAsync));

	public LoginViewModel(ApiClient apiClient, ClientConfig config, Action<LoginResponseDto> onLoginSuccess, UpdateViewModel update, Action? closeApp = null)
	{
		_closeApp = closeApp;
		Update = update;
		_apiClient = apiClient;
		_config = config;
		_onLoginSuccess = onLoginSuccess;
		ModeText = (config.LockdownEnabled ? string.Empty : "MODE UJI COBA — lockdown tidak aktif");
		if (config.LockdownEnabled && config.CloseOtherApps)
		{
			CloseOtherAppsAsync();
		}
	}

	private async Task CloseOtherAppsAsync()
	{
		IReadOnlyList<ProcessCleaner.AppInfo> apps = ProcessCleaner.FindUserApps(_config.BlockedProcesses);
		if (apps.Count == 0)
		{
			return;
		}
		IsBusy = true;
		CleanupText = $"Menutup {apps.Count} aplikasi lain: {string.Join(", ", apps.Select((ProcessCleaner.AppInfo a) => a.Name).Distinct())}…";
		try
		{
			IReadOnlyList<ProcessCleaner.AppInfo> readOnlyList = await ProcessCleaner.CloseAllAsync(TimeSpan.FromSeconds(10L), _config.BlockedProcesses);
			CleanupText = ((readOnlyList.Count == 0) ? $"{apps.Count} aplikasi lain sudah ditutup." : ("Aplikasi berikut tidak bisa ditutup otomatis, tutup manual atau hubungi pengawas: " + string.Join(", ", readOnlyList.Select((ProcessCleaner.AppInfo a) => a.Name).Distinct())));
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private void CloseApp()
	{
		_closeApp?.Invoke();
	}

	[RelayCommand]
	private async Task LoginAsync()
	{
		ErrorMessage = null;
		if (Update.IsUpdating)
		{
			ErrorMessage = "Tunggu sebentar, aplikasi sedang diperbarui.";
			return;
		}
		if (string.IsNullOrWhiteSpace(Nis) || string.IsNullOrWhiteSpace(Password))
		{
			ErrorMessage = "NIS dan Password wajib diisi.";
			return;
		}
		if (_config.LockdownEnabled)
		{
			if (_config.CloseOtherApps)
			{
				await Task.Run(() => ProcessCleaner.KillNow(_config.BlockedProcesses));
			}
			List<string> list = EnvironmentCheck.FindProblems(_config);
			if (list.Count > 0)
			{
				ErrorMessage = "Ujian belum bisa dimulai:\n• " + string.Join("\n• ", list);
				return;
			}
		}
		IsBusy = true;
		try
		{
			bool lockdownActive = _config.LockdownEnabled && _config.CloseOtherApps && LockdownService.IsActive;
			ApiResponse<LoginResponseDto> apiResponse = await _apiClient.LoginAsync(Nis.Trim(), Password, lockdownActive);
			if (apiResponse.Success && apiResponse.Data != null)
			{
				_onLoginSuccess(apiResponse.Data);
			}
			else
			{
				ErrorMessage = apiResponse.Error?.Message ?? "NIS atau password salah.";
			}
		}
		finally
		{
			IsBusy = false;
		}
	}
}
