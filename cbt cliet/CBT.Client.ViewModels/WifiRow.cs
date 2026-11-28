using CBT.Client.Services;

namespace CBT.Client.ViewModels;

public sealed class WifiRow
{
	public WifiNetwork Network { get; }

	public string Ssid => Network.Ssid;

	public string SignalText { get; }

	public string Detail { get; }

	public bool IsConnected => Network.IsConnected;

	public string LockText
	{
		get
		{
			if (Network.Security != WifiSecurity.Open)
			{
				return "\ud83d\udd12";
			}
			return "";
		}
	}

	public WifiRow(WifiNetwork n)
	{
		Network = n;
		int signalPercent = n.SignalPercent;
		SignalText = ((signalPercent >= 50) ? ((signalPercent < 75) ? "▂▄▆ " : "▂▄▆█") : ((signalPercent < 25) ? "▂   " : "▂▄  ")) + $" {n.SignalPercent}%";
		Detail = ((!n.IsConnected) ? ((n.ProfileName == null) ? (n.Security switch
		{
			WifiSecurity.Open => "Terbuka (tanpa password)", 
			WifiSecurity.Personal => "Pakai password", 
			WifiSecurity.Enterprise => "Login enterprise — hubungi IT", 
			_ => "Tidak didukung", 
		}) : "Tersimpan") : "Terhubung");
	}
}
