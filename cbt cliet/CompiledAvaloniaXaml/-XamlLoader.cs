using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using CBT.Client;
using CBT.Client.Views;

namespace CompiledAvaloniaXaml;

[EditorBrowsable(EditorBrowsableState.Never)]
[CompilerGenerated]
public class _0021XamlLoader
{
	public static object TryLoad(IServiceProvider P_0, string P_1)
	{
		if (string.Equals(P_1, "avares://CBT.Client/App.axaml", StringComparison.OrdinalIgnoreCase))
		{
			return new App();
		}
		if (string.Equals(P_1, "avares://CBT.Client/Theme.axaml", StringComparison.OrdinalIgnoreCase))
		{
			return _0021AvaloniaResources.Build_003A_002FTheme_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(P_0));
		}
		if (string.Equals(P_1, "avares://CBT.Client/Views/LoginView.axaml", StringComparison.OrdinalIgnoreCase))
		{
			return new LoginView();
		}
		if (string.Equals(P_1, "avares://CBT.Client/Views/MainWindow.axaml", StringComparison.OrdinalIgnoreCase))
		{
			return new MainWindow();
		}
		if (string.Equals(P_1, "avares://CBT.Client/Views/WebViewView.axaml", StringComparison.OrdinalIgnoreCase))
		{
			return new WebViewView();
		}
		if (string.Equals(P_1, "avares://CBT.Client/Views/WifiPanel.axaml", StringComparison.OrdinalIgnoreCase))
		{
			return new WifiPanel();
		}
		return null;
	}

	public static object TryLoad(string P_0)
	{
		return TryLoad(null, P_0);
	}
}
