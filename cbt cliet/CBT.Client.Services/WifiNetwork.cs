namespace CBT.Client.Services;

public sealed record WifiNetwork(string Ssid, int SignalPercent, WifiSecurity Security, bool IsConnected, string? ProfileName, string AuthName, bool UseTkip);
