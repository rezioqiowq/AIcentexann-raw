using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CBT.Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace CBT.Client.ViewModels;

public class WifiViewModel : ViewModelBase
{
	private readonly WifiService _wifi = new WifiService();

	[ObservableProperty]
	private bool _isOpen;

	[ObservableProperty]
	private bool _isBusy;

	[ObservableProperty]
	private string? _statusText;

	[ObservableProperty]
	private string _password = string.Empty;

	[ObservableProperty]
	private string _currentText = "Memeriksa WiFi…";

	[ObservableProperty]
	[NotifyPropertyChangedFor("NeedsPassword", new string[] { "CanConnect", "SelectedTitle" })]
	private WifiRow? _selected;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? openCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? closeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? refreshCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? connectCommand;

	public ObservableCollection<WifiRow> Networks { get; } = new ObservableCollection<WifiRow>();

	public bool NeedsPassword
	{
		get
		{
			WifiNetwork wifiNetwork = Selected?.Network;
			if ((object)wifiNetwork != null && wifiNetwork.ProfileName == null && wifiNetwork.Security == WifiSecurity.Personal)
			{
				return !wifiNetwork.IsConnected;
			}
			return false;
		}
	}

	public bool CanConnect
	{
		get
		{
			WifiRow selected = Selected;
			bool flag = selected != null && !selected.IsConnected;
			if (flag)
			{
				bool flag2 = selected.Network.ProfileName != null;
				if (!flag2)
				{
					WifiSecurity security = selected.Network.Security;
					bool flag3 = (uint)security <= 1u;
					flag2 = flag3;
				}
				flag = flag2;
			}
			return flag;
		}
	}

	public string SelectedTitle
	{
		get
		{
			if (Selected != null)
			{
				return "Jaringan: " + Selected.Ssid;
			}
			return "Pilih jaringan di atas";
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOpen
	{
		get
		{
			return _isOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOpen);
				_isOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOpen);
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
	public string? StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusText);
				_statusText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusText);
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
	public string CurrentText
	{
		get
		{
			return _currentText;
		}
		[MemberNotNull("_currentText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentText);
				_currentText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public WifiRow? Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			if (!EqualityComparer<WifiRow>.Default.Equals(_selected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Selected);
				_selected = value;
				OnSelectedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Selected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NeedsPassword);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanConnect);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand OpenCommand => openCommand ?? (openCommand = new AsyncRelayCommand(OpenAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CloseCommand => closeCommand ?? (closeCommand = new RelayCommand(Close));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshCommand => refreshCommand ?? (refreshCommand = new AsyncRelayCommand(RefreshAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ConnectCommand => connectCommand ?? (connectCommand = new AsyncRelayCommand(ConnectAsync));

	[RelayCommand]
	private async Task OpenAsync()
	{
		IsOpen = true;
		await RefreshAsync();
	}

	[RelayCommand]
	private void Close()
	{
		IsOpen = false;
		Password = string.Empty;
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		StatusText = "Mencari jaringan WiFi…";
		try
		{
			string previous = Selected?.Ssid;
			IReadOnlyList<WifiNetwork> readOnlyList = await Task.Run(() => _wifi.Scan());
			Networks.Clear();
			foreach (WifiNetwork item in readOnlyList)
			{
				Networks.Add(new WifiRow(item));
			}
			Selected = Networks.FirstOrDefault((WifiRow n) => n.Ssid == previous);
			WifiNetwork wifiNetwork = readOnlyList.FirstOrDefault((WifiNetwork n) => n.IsConnected);
			CurrentText = ((wifiNetwork != null) ? ("Terhubung ke: " + wifiNetwork.Ssid) : "Tidak terhubung ke WiFi");
			StatusText = ((readOnlyList.Count == 0) ? "Tidak ada jaringan WiFi yang terlihat." : null);
		}
		catch (WifiService.WifiException ex)
		{
			StatusText = ex.Message;
			CurrentText = "WiFi tidak dapat dibaca";
		}
		catch (Exception ex2)
		{
			StatusText = "Gagal membaca WiFi: " + ex2.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private async Task ConnectAsync()
	{
		WifiRow target = Selected;
		if (target == null || IsBusy)
		{
			return;
		}
		IsBusy = true;
		StatusText = "Menyambung ke " + target.Ssid + "…";
		bool createdProfile = target.Network.ProfileName == null;
		try
		{
			string password = Password;
			bool flag = await Task.Run(() => _wifi.Connect(target.Network, password));
			if ((!flag & createdProfile) && target.Network.Security == WifiSecurity.Personal)
			{
				await Task.Run(() =>
				{
					_wifi.ForgetProfile(target.Ssid);
				});
				StatusText = "Gagal tersambung ke " + target.Ssid + ". Periksa password lalu coba lagi.";
			}
			else
			{
				StatusText = (flag ? ("Tersambung ke " + target.Ssid + ".") : ("Belum tersambung ke " + target.Ssid + ". Coba lagi atau pilih jaringan lain."));
			}
			Password = string.Empty;
		}
		catch (WifiService.WifiException ex)
		{
			StatusText = ex.Message;
		}
		catch (Exception ex2)
		{
			StatusText = "Gagal menyambung: " + ex2.Message;
		}
		finally
		{
			IsBusy = false;
		}
		string message = StatusText;
		await RefreshAfterConnectAsync();
		StatusText = message;
	}

	private async Task RefreshAfterConnectAsync()
	{
		try
		{
			IReadOnlyList<WifiNetwork> readOnlyList = await Task.Run(() => _wifi.Scan(triggerScan: false));
			Networks.Clear();
			foreach (WifiNetwork item in readOnlyList)
			{
				Networks.Add(new WifiRow(item));
			}
			WifiNetwork wifiNetwork = readOnlyList.FirstOrDefault((WifiNetwork n) => n.IsConnected);
			CurrentText = ((wifiNetwork != null) ? ("Terhubung ke: " + wifiNetwork.Ssid) : "Tidak terhubung ke WiFi");
		}
		catch
		{
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnSelectedChanged(WifiRow? value)
	{
		Password = string.Empty;
		StatusText = ((value != null && value.Network.Security == WifiSecurity.Enterprise && value.Network.ProfileName == null) ? "Jaringan enterprise (login username) hanya bisa dipakai jika sudah disimpan tim IT di laptop ini." : null);
	}
}
