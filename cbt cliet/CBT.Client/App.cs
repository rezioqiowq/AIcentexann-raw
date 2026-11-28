using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using CBT.Client.Services;
using CBT.Client.ViewModels;
using CBT.Client.Views;
using CompiledAvaloniaXaml;

namespace CBT.Client;

public class App : Application
{
	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public override void Initialize()
	{
		_0021XamlIlPopulateTrampoline(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		Avalonia.Threading.Dispatcher.UIThread.UnhandledException += (object _, DispatcherUnhandledExceptionEventArgs e) =>
		{
			CrashLog.Error("Tampilan", e.Exception);
			e.Handled = true;
		};
		IApplicationLifetime applicationLifetime = ApplicationLifetime;
		IClassicDesktopStyleApplicationLifetime desktop = applicationLifetime as IClassicDesktopStyleApplicationLifetime;
		if (desktop != null)
		{
			desktop.MainWindow = new MainWindow
			{
				DataContext = new MainViewModel()
			};
			if (OperatingSystem.IsMacOS())
			{
				NativeMenu.SetMenu(this, new NativeMenu());
				desktop.ShutdownRequested += (object? _, ShutdownRequestedEventArgs e) =>
				{
					if (desktop.MainWindow?.DataContext is MainViewModel { IsLocked: not false })
					{
						e.Cancel = true;
					}
				};
			}
		}
		base.OnFrameworkInitializationCompleted();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, App P_1)
	{
		XamlIlContext.Context<App> context = new XamlIlContext.Context<App>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FApp_002Eaxaml.Singleton }, "avares://CBT.Client/App.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		App app2;
		App app = (app2 = P_1);
		context.PushParent(app2);
		app2.RequestedThemeVariant = ThemeVariant.Light;
		app2.DataTemplates.Add(new ViewLocator());
		Styles styles = app2.Styles;
		FluentTheme fluentTheme = new FluentTheme(context);
		IDictionary<ThemeVariant, ColorPaletteResources> palettes = fluentTheme.Palettes;
		ThemeVariant light = ThemeVariant.Light;
		ColorPaletteResources colorPaletteResources = new ColorPaletteResources();
		colorPaletteResources.Accent = Color.FromUInt32(4282537471u);
		colorPaletteResources.RegionColor = Color.FromUInt32(4294375419u);
		palettes.Add(light, colorPaletteResources);
		styles.Add(fluentTheme);
		app2.Styles.Add(_0021AvaloniaResources.Build_003A_002FTheme_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		context.PopParent();
		if (app is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(App P_0)
	{
		if (_0021XamlIlPopulateOverride != null)
		{
			_0021XamlIlPopulateOverride(P_0);
		}
		else
		{
			_0021XamlIlPopulate(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(null), P_0);
		}
	}
}
