using System.Collections.Generic;

namespace CBT.Client.Services;

public sealed class ClientConfig
{
	public string ServerUrl { get; set; } = "http://localhost:5242";

	public bool LockdownEnabled { get; set; }

	public bool CloseOtherApps { get; set; } = true;

	public int HeartbeatSeconds { get; set; } = 5;

	public List<string> BlockedProcesses { get; set; } = new List<string> { "AnyDesk", "TeamViewer", "rustdesk", "obs64", "obs32" };
}
