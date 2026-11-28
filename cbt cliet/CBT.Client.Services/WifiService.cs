using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;

namespace CBT.Client.Services;

public sealed class WifiService
{
	public sealed class WifiException : Exception
	{
		public WifiException(string message)
			: base(message)
		{
		}
	}

	private sealed class Session : IDisposable
	{
		public nint Handle { get; }

		public Session(nint handle)
		{
			Handle = handle;
		}

		public Guid FirstInterface()
		{
			Check(WlanEnumInterfaces(Handle, IntPtr.Zero, out var ppInterfaceList), "membaca adaptor WiFi");
			try
			{
				if (Marshal.ReadInt32(ppInterfaceList) == 0)
				{
					throw new WifiException("Adaptor WiFi tidak ditemukan atau sedang dimatikan (cek tombol WiFi / mode pesawat).");
				}
				return Marshal.PtrToStructure<WLAN_INTERFACE_INFO>(ppInterfaceList + 8).InterfaceGuid;
			}
			finally
			{
				WlanFreeMemory(ppInterfaceList);
			}
		}

		public void Dispose()
		{
			WlanCloseHandle(Handle, IntPtr.Zero);
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WLAN_INTERFACE_INFO
	{
		public Guid InterfaceGuid;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strInterfaceDescription;

		public int isState;
	}

	private struct DOT11_SSID
	{
		public uint uSSIDLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] ucSSID;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WLAN_AVAILABLE_NETWORK
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strProfileName;

		public DOT11_SSID dot11Ssid;

		public int dot11BssType;

		public uint uNumberOfBssids;

		[MarshalAs(UnmanagedType.Bool)]
		public bool bNetworkConnectable;

		public uint wlanNotConnectableReason;

		public uint uNumberOfPhyTypes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public int[] dot11PhyTypes;

		[MarshalAs(UnmanagedType.Bool)]
		public bool bMorePhyTypes;

		public uint wlanSignalQuality;

		[MarshalAs(UnmanagedType.Bool)]
		public bool bSecurityEnabled;

		public int dot11DefaultAuthAlgorithm;

		public int dot11DefaultCipherAlgorithm;

		public uint dwFlags;

		public uint dwReserved;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WLAN_CONNECTION_PARAMETERS
	{
		public int wlanConnectionMode;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string strProfile;

		public nint pDot11Ssid;

		public nint pDesiredBssidList;

		public int dot11BssType;

		public uint dwFlags;
	}

	private const uint ClientVersion = 2u;

	private const uint ErrorSuccess = 0u;

	private const uint ErrorAccessDenied = 5u;

	private const uint ErrorServiceNotActive = 1062u;

	private const uint ErrorNotFound = 1168u;

	public IReadOnlyList<WifiNetwork> Scan(bool triggerScan = true)
	{
		using Session session = Open();
		Guid pInterfaceGuid = session.FirstInterface();
		if (triggerScan)
		{
			WlanScan(session.Handle, ref pInterfaceGuid, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			Thread.Sleep(3000);
		}
		uint num = WlanGetAvailableNetworkList(session.Handle, ref pInterfaceGuid, 0u, IntPtr.Zero, out var ppAvailableNetworkList);
		if (num == 5)
		{
			throw new WifiException("Windows menolak membaca daftar WiFi. Minta tim IT mengaktifkan: Settings → Privacy & security → Location → \"Location services\" dan \"Let desktop apps access your location\".");
		}
		Check(num, "membaca daftar WiFi");
		try
		{
			int num2 = Marshal.ReadInt32(ppAvailableNetworkList);
			int num3 = Marshal.SizeOf<WLAN_AVAILABLE_NETWORK>();
			List<WifiNetwork> list = new List<WifiNetwork>();
			for (int i = 0; i < num2; i++)
			{
				WLAN_AVAILABLE_NETWORK wLAN_AVAILABLE_NETWORK = Marshal.PtrToStructure<WLAN_AVAILABLE_NETWORK>(ppAvailableNetworkList + 8 + i * num3);
				string text = SsidToString(wLAN_AVAILABLE_NETWORK.dot11Ssid);
				if (!string.IsNullOrWhiteSpace(text))
				{
					bool flag = (wLAN_AVAILABLE_NETWORK.dwFlags & 2) != 0;
					list.Add(new WifiNetwork(text, (int)wLAN_AVAILABLE_NETWORK.wlanSignalQuality, Classify(wLAN_AVAILABLE_NETWORK.bSecurityEnabled, wLAN_AVAILABLE_NETWORK.dot11DefaultAuthAlgorithm), (wLAN_AVAILABLE_NETWORK.dwFlags & 1) != 0, (flag && !string.IsNullOrEmpty(wLAN_AVAILABLE_NETWORK.strProfileName)) ? wLAN_AVAILABLE_NETWORK.strProfileName : null, AuthName(wLAN_AVAILABLE_NETWORK.dot11DefaultAuthAlgorithm), wLAN_AVAILABLE_NETWORK.dot11DefaultCipherAlgorithm == 2));
				}
			}
			return (from n in (from n in list
					group n by n.Ssid).Select((IGrouping<string, WifiNetwork> g) =>
				{
					IOrderedEnumerable<WifiNetwork> source = from n in g
						orderby n.IsConnected descending, n.ProfileName != null descending
						select n;
					Func<WifiNetwork, int> keySelector = (WifiNetwork n) => n.SignalPercent;
					return source.ThenByDescending(keySelector).First() with
					{
						SignalPercent = g.Max((WifiNetwork n) => n.SignalPercent)
					};
				})
				orderby n.IsConnected descending, n.SignalPercent descending
				select n).ToList();
		}
		finally
		{
			WlanFreeMemory(ppAvailableNetworkList);
		}
	}

	public bool Connect(WifiNetwork network, string? password)
	{
		bool flag;
		using (Session session = Open())
		{
			Guid pInterfaceGuid = session.FirstInterface();
			string text = network.ProfileName;
			if (text == null)
			{
				string text2;
				switch (network.Security)
				{
				case WifiSecurity.Open:
					text2 = ProfileXml(network.Ssid, "open", "none", null);
					break;
				case WifiSecurity.Personal:
				{
					if (string.IsNullOrEmpty(password))
					{
						throw new WifiException("Masukkan password WiFi.");
					}
					int length = password.Length;
					flag = ((length < 8 || length > 63) ? true : false);
					if (flag)
					{
						throw new WifiException("Password WiFi harus 8–63 karakter.");
					}
					text2 = ProfileXml(network.Ssid, network.AuthName, network.UseTkip ? "TKIP" : "AES", password);
					break;
				}
				default:
					throw new WifiException("Jaringan ini memakai login username (enterprise). Minta tim IT menyimpan jaringan ini di laptop terlebih dahulu.");
				}
				string strProfileXml = text2;
				uint num = WlanSetProfile(session.Handle, ref pInterfaceGuid, 0u, strProfileXml, null, bOverwrite: true, IntPtr.Zero, out var pdwReasonCode);
				if (num != 0)
				{
					throw new WifiException($"Profil WiFi ditolak Windows (kode {num}/{pdwReasonCode}). Periksa password.");
				}
				text = network.Ssid;
			}
			WLAN_CONNECTION_PARAMETERS pConnectionParameters = new WLAN_CONNECTION_PARAMETERS
			{
				wlanConnectionMode = 0,
				strProfile = text,
				pDot11Ssid = IntPtr.Zero,
				pDesiredBssidList = IntPtr.Zero,
				dot11BssType = 1,
				dwFlags = 0u
			};
			Check(WlanConnect(session.Handle, ref pInterfaceGuid, ref pConnectionParameters, IntPtr.Zero), "menyambung ke WiFi");
			int num2 = 0;
			while (true)
			{
				if (num2 < 20)
				{
					Thread.Sleep(1000);
					if (Scan(triggerScan: false).Any((WifiNetwork n) => n.Ssid == network.Ssid && n.IsConnected))
					{
						flag = true;
						break;
					}
					num2++;
					continue;
				}
				flag = false;
				break;
			}
		}
		return flag;
	}

	public void ForgetProfile(string profileName)
	{
		using Session session = Open();
		Guid pInterfaceGuid = session.FirstInterface();
		WlanDeleteProfile(session.Handle, ref pInterfaceGuid, profileName, IntPtr.Zero);
	}

	private static WifiSecurity Classify(bool securityEnabled, int auth)
	{
		switch (auth)
		{
		case 1:
			if (!securityEnabled)
			{
				return WifiSecurity.Open;
			}
			break;
		case 10:
			return WifiSecurity.Open;
		case 4:
		case 7:
		case 9:
			return WifiSecurity.Personal;
		case 3:
		case 6:
		case 8:
		case 11:
			return WifiSecurity.Enterprise;
		}
		return WifiSecurity.Unsupported;
	}

	private static string AuthName(int auth)
	{
		return auth switch
		{
			4 => "WPAPSK", 
			9 => "WPA3SAE", 
			_ => "WPA2PSK", 
		};
	}

	private static string ProfileXml(string ssid, string auth, string encryption, string? password)
	{
		string value = Convert.ToHexString(Encoding.UTF8.GetBytes(ssid));
		string value2 = ((password == null) ? string.Empty : ("<sharedKey><keyType>passPhrase</keyType><protected>false</protected><keyMaterial>" + X(password) + "</keyMaterial></sharedKey>"));
		return $"<?xml version=\"1.0\"?>\n<WLANProfile xmlns=\"http://www.microsoft.com/networking/WLAN/profile/v1\">\n  <name>{X(ssid)}</name>\n  <SSIDConfig><SSID><hex>{value}</hex><name>{X(ssid)}</name></SSID></SSIDConfig>\n  <connectionType>ESS</connectionType>\n  <connectionMode>auto</connectionMode>\n  <MSM><security>\n    <authEncryption><authentication>{auth}</authentication><encryption>{encryption}</encryption><useOneX>false</useOneX></authEncryption>\n    {value2}\n  </security></MSM>\n</WLANProfile>";
		static string X(string s)
		{
			return SecurityElement.Escape(s) ?? string.Empty;
		}
	}

	private static string SsidToString(DOT11_SSID ssid)
	{
		int num = (int)Math.Min(ssid.uSSIDLength, 32u);
		if (num != 0)
		{
			return Encoding.UTF8.GetString(ssid.ucSSID, 0, num);
		}
		return string.Empty;
	}

	private static void Check(uint rc, string action)
	{
		string message;
		switch (rc)
		{
		case 0u:
			return;
		case 1062u:
			message = "Layanan WiFi Windows (WLAN AutoConfig) tidak aktif.";
			break;
		case 1168u:
			message = "Adaptor WiFi tidak ditemukan atau sedang dimatikan.";
			break;
		case 5u:
			message = "Windows menolak akses WiFi.";
			break;
		default:
			message = $"Gagal {action} (kode {rc}).";
			break;
		}
		throw new WifiException(message);
	}

	private static Session Open()
	{
		if (!OperatingSystem.IsWindows())
		{
			throw new WifiException("Pengaturan WiFi di dalam aplikasi belum tersedia untuk macOS. Sambungkan WiFi lebih dulu sebelum membuka aplikasi ujian, atau minta bantuan pengawas.");
		}
		uint rc;
		nint phClientHandle;
		try
		{
			rc = WlanOpenHandle(2u, IntPtr.Zero, out var _, out phClientHandle);
		}
		catch (DllNotFoundException)
		{
			throw new WifiException("Laptop ini tidak mendukung WiFi (wlanapi.dll tidak ada).");
		}
		Check(rc, "membuka layanan WiFi");
		return new Session(phClientHandle);
	}

	[DllImport("wlanapi.dll")]
	private static extern uint WlanOpenHandle(uint dwClientVersion, nint pReserved, out uint pdwNegotiatedVersion, out nint phClientHandle);

	[DllImport("wlanapi.dll")]
	private static extern uint WlanCloseHandle(nint hClientHandle, nint pReserved);

	[DllImport("wlanapi.dll")]
	private static extern uint WlanEnumInterfaces(nint hClientHandle, nint pReserved, out nint ppInterfaceList);

	[DllImport("wlanapi.dll")]
	private static extern uint WlanScan(nint hClientHandle, ref Guid pInterfaceGuid, nint pDot11Ssid, nint pIeData, nint pReserved);

	[DllImport("wlanapi.dll")]
	private static extern uint WlanGetAvailableNetworkList(nint hClientHandle, ref Guid pInterfaceGuid, uint dwFlags, nint pReserved, out nint ppAvailableNetworkList);

	[DllImport("wlanapi.dll", CharSet = CharSet.Unicode)]
	private static extern uint WlanSetProfile(nint hClientHandle, ref Guid pInterfaceGuid, uint dwFlags, string strProfileXml, string? strAllUserProfileSecurity, [MarshalAs(UnmanagedType.Bool)] bool bOverwrite, nint pReserved, out uint pdwReasonCode);

	[DllImport("wlanapi.dll", CharSet = CharSet.Unicode)]
	private static extern uint WlanDeleteProfile(nint hClientHandle, ref Guid pInterfaceGuid, string strProfileName, nint pReserved);

	[DllImport("wlanapi.dll")]
	private static extern uint WlanConnect(nint hClientHandle, ref Guid pInterfaceGuid, ref WLAN_CONNECTION_PARAMETERS pConnectionParameters, nint pReserved);

	[DllImport("wlanapi.dll")]
	private static extern void WlanFreeMemory(nint pMemory);
}
