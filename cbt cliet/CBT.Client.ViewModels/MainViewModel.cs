using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CBT.Client.Services;
using CBT.Shared.Config;
using CBT.Shared.Dto.Client;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CBT.Client.ViewModels;

public class MainViewModel : ViewModelBase
{
	private readonly ApiClient _apiClient;

	[ObservableProperty]
	private ViewModelBase? _currentPage;

	[ObservableProperty]
	private bool _isLocked;

	private bool _startupReportInFlight;

	public ClientConfig Config { get; }

	public UpdateViewModel Update { get; }

	public WebViewViewModel? ExamPage => CurrentPage as WebViewViewModel;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ViewModelBase? CurrentPage
	{
		get
		{
			return _currentPage;
		}
		set
		{
			if (!EqualityComparer<ViewModelBase>.Default.Equals(_currentPage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentPage);
				_currentPage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentPage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLocked
	{
		get
		{
			return _isLocked;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLocked, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLocked);
				_isLocked = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLocked);
			}
		}
	}

	public event Action? ExitRequested;

	public MainViewModel()
	{
		Config = JsonConfigFile.Load<ClientConfig>("appsettings.json");
		_apiClient = new ApiClient(Config);
		Update = new UpdateViewModel(Config.ServerUrl, "client", AllowExitForUpdate);
		LoginViewModel login = (LoginViewModel)(CurrentPage = new LoginViewModel(_apiClient, Config, OnLoginSuccess, Update, RequestExit));
		if (Config.LockdownEnabled)
		{
			LockdownService.Start();
			IsLocked = true;
			ReportPreviousForcedExitAsync(login);
		}
		Update.RunAsync();
	}

	private void OnLoginSuccess(LoginResponseDto user)
	{
		CurrentPage = new WebViewViewModel(_apiClient, Config, user, RequestExit);
		if (Config.LockdownEnabled)
		{
			LockdownService.Start();
			IsLocked = true;
			ForcedExitMarker.Data data = ForcedExitMarker.Read();
			if (!_startupReportInFlight && data != null && data.Nis == user.Nis)
			{
				_apiClient.ReportForcedExitAsync(null, endSession: false, data.StartedAt, CrashLog.TakeCrashSince(data.StartedAt));
			}
			ForcedExitMarker.Write(user.Nis, user.SessionToken);
		}
	}

	private void RequestExit()
	{
		CrashLog.Info("Keluar dengan benar (password / diakhiri pengawas / tombol Tutup)");
		ForcedExitMarker.Clear();
		LockdownService.Stop();
		IsLocked = false;
		ExitRequested?.Invoke();
	}

	private void AllowExitForUpdate()
	{
		LockdownService.Stop();
		IsLocked = false;
	}

	private async Task ReportPreviousForcedExitAsync(LoginViewModel login)
	{
		ForcedExitMarker.Data previous = ForcedExitMarker.Read();
		if (previous == null)
		{
			return;
		}
		_startupReportInFlight = true;
		string crash = CrashLog.TakeCrashSince(previous.StartedAt);
		ForcedExitResultDto forcedExitResultDto;
		try
		{
			forcedExitResultDto = await _apiClient.ReportForcedExitAsync(previous.SessionToken, endSession: true, previous.StartedAt, crash);
		}
		finally
		{
			_startupReportInFlight = false;
		}
		if (forcedExitResultDto != null)
		{
			if (ForcedExitMarker.Read()?.SessionToken == previous.SessionToken)
			{
				ForcedExitMarker.Clear();
			}
			LoginViewModel loginViewModel = login;
			string? cleanupText;
			if (crash != null)
			{
				cleanupText = "Aplikasi ujian sebelumnya berhenti karena error (bukan pelanggaran). Kejadian dilaporkan ke tim IT.";
			}
			else
			{
				cleanupText = (forcedExitResultDto.IsLocked ? $"Aplikasi ujian NIS {previous.Nis} TERKUNCI karena ditutup paksa {forcedExitResultDto.Count} kali. Hubungi tim IT." : ($"Peringatan: aplikasi ujian sebelumnya ditutup paksa ({forcedExitResultDto.Count}/{5}). " + "Kejadian ini dilaporkan ke pengawas. Setelah 5 kali, aplikasi akan terkunci."));
			}
			loginViewModel.CleanupText = cleanupText;
		}
	}

	public async Task OnWindowClosingAsync()
	{
		ForcedExitMarker.Clear();
		WebViewViewModel examPage = ExamPage;
		if (examPage != null)
		{
			await examPage.StopAndLogoutAsync();
		}
		LockdownService.Stop();
	}

	public void OnFocusLost()
	{
		ExamPage?.ReportFocusLost();
	}
}
