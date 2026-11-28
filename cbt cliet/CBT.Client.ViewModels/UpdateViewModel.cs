using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using CBT.Shared.Update;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CBT.Client.ViewModels;

public class UpdateViewModel : ViewModelBase
{
	private readonly string _serverUrl;

	private readonly string _app;

	private readonly Action? _beforeExit;

	[ObservableProperty]
	private bool _isUpdating;

	[ObservableProperty]
	private string? _text;

	[ObservableProperty]
	private double _progress;

	private static readonly string Installed = "Versi " + AppUpdater.CurrentVersion.ToString(3);

	[ObservableProperty]
	private string _versionText = Installed;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsUpdating
	{
		get
		{
			return _isUpdating;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isUpdating, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsUpdating);
				_isUpdating = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsUpdating);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Text
	{
		get
		{
			return _text;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_text, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Text);
				_text = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Text);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double Progress
	{
		get
		{
			return _progress;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_progress, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Progress);
				_progress = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Progress);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string VersionText
	{
		get
		{
			return _versionText;
		}
		[MemberNotNull("_versionText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_versionText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VersionText);
				_versionText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VersionText);
			}
		}
	}

	public UpdateViewModel(string serverUrl, string app, Action? beforeExit = null)
	{
		_serverUrl = serverUrl;
		_app = app;
		_beforeExit = beforeExit;
	}

	public async Task RunAsync()
	{
		AppUpdater updater = new AppUpdater(_serverUrl, _app);
		VersionText = Installed + " · memeriksa pembaruan…";
		UpdateInfoDto info = await updater.CheckAsync();
		UpdateViewModel updateViewModel = this;
		string versionText;
		if (info != null)
		{
			versionText = Installed + " · versi " + info.Version + " tersedia";
		}
		else
		{
			versionText = ((updater.CheckProblem != null) ? (Installed + " · pembaruan tidak bisa dicek") : $"{Installed} · sudah versi terbaru (dicek {DateTime.Now:HH:mm})");
		}
		updateViewModel.VersionText = versionText;
		if (info == null)
		{
			string checkProblem = updater.CheckProblem;
			if (checkProblem != null)
			{
				Text = $"Tidak bisa memeriksa pembaruan: {checkProblem} Versi terpasang {AppUpdater.CurrentVersion.ToString(3)} " + "mungkin bukan yang terbaru. Aplikasi tetap bisa dipakai; tutup dan buka lagi setelah server terhubung.";
			}
			return;
		}
		if (!AppUpdater.CanWriteInstallDir())
		{
			Text = "Versi baru " + info.Version + " tersedia, tetapi folder aplikasi tidak bisa diperbarui otomatis (butuh hak administrator). Hubungi tim IT.";
			return;
		}
		IsUpdating = true;
		Text = $"Mengunduh pembaruan versi {info.Version} ({(double)info.Size / 1024.0 / 1024.0:0.0} MB)…";
		try
		{
			Progress<double> progress = new Progress<double>((double p) =>
			{
				Progress = p * 100.0;
			});
			string staging = await updater.DownloadAndVerifyAsync(info, progress);
			Text = "Memasang pembaruan… aplikasi akan terbuka kembali dalam beberapa detik.";
			await Task.Delay(800);
			AppUpdater.LaunchInstaller(staging);
			_beforeExit?.Invoke();
			Dispatcher.UIThread.Post(() =>
			{
				(Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
			});
		}
		catch (Exception ex)
		{
			IsUpdating = false;
			Text = $"Pembaruan ke versi {info.Version} gagal: {ex.Message} Aplikasi tetap bisa dipakai; coba buka ulang nanti.";
		}
	}
}
