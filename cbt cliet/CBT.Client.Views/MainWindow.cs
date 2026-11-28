using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml.Converters;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Platform;
using Avalonia.Threading;
using CBT.Client.Services;
using CBT.Client.ViewModels;
using CompiledAvaloniaXaml;

namespace CBT.Client.Views;

public class MainWindow : Window
{
	private bool _allowClose;

	private bool _closingInProgress;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public MainWindow()
	{
		InitializeComponent();
		Closing += OnClosing;
		Deactivated += OnDeactivated;
		Opened += (object? _, EventArgs _) =>
		{
			if (DataContext is MainViewModel mainViewModel)
			{
				ApplyLock(mainViewModel.IsLocked);
			}
		};
	}

	protected override void OnDataContextChanged(EventArgs e)
	{
		base.OnDataContextChanged(e);
		if (!(DataContext is MainViewModel mainViewModel))
		{
			return;
		}
		mainViewModel.PropertyChanged += OnViewModelPropertyChanged;
		ApplyLock(mainViewModel.IsLocked);
		mainViewModel.ExitRequested += () =>
		{
			Avalonia.Threading.Dispatcher.UIThread.Post(() =>
			{
				_allowClose = true;
				Close();
			});
		};
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsLocked" && sender is MainViewModel mainViewModel)
		{
			ApplyLock(mainViewModel.IsLocked);
		}
	}

	private void ApplyLock(bool locked)
	{
		if (OperatingSystem.IsMacOS())
		{
			ApplyLockMac(locked);
			return;
		}
		Topmost = locked;
		CanResize = !locked;
		WindowDecorations = ((!locked) ? WindowDecorations.Full : WindowDecorations.None);
		WindowState = (locked ? WindowState.FullScreen : WindowState.Normal);
		if (locked)
		{
			Activate();
		}
	}

	private void ApplyLockMac(bool locked)
	{
		Topmost = locked;
		WindowDecorations = ((!locked) ? WindowDecorations.Full : WindowDecorations.None);
		if (!locked)
		{
			MacKiosk.Leave();
			CanResize = true;
			WindowState = WindowState.Normal;
			Width = 1024.0;
			Height = 768.0;
		}
		else
		{
			if (!IsVisible)
			{
				return;
			}
			MacKiosk.Enter();
			FillScreenMac();
			DispatcherTimer.RunOnce(FillScreenMac, TimeSpan.FromMilliseconds(350L));
			DispatcherTimer.RunOnce(() =>
			{
				FillScreenMac();
				if (DataContext is MainViewModel { IsLocked: not false })
				{
					CanResize = false;
				}
				LogMacGeometry();
			}, TimeSpan.FromMilliseconds(1200L));
			Activate();
		}
	}

	private void FillScreenMac()
	{
		if (!(DataContext is MainViewModel { IsLocked: not false }))
		{
			return;
		}
		try
		{
			CanResize = true;
			Screen screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
			if (screen != null)
			{
				Position = screen.Bounds.Position;
				Width = screen.Bounds.Width;
				Height = screen.Bounds.Height;
			}
			WindowState = WindowState.Normal;
			WindowState = WindowState.Maximized;
		}
		catch (Exception ex)
		{
			CrashLog.Info("Mengisi layar macOS gagal: " + ex.Message);
		}
	}

	private void LogMacGeometry()
	{
		try
		{
			Screen screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
			CrashLog.Info($"Layar macOS: Bounds={screen?.Bounds}, WorkingArea={screen?.WorkingArea}, Scaling={screen?.Scaling}, jumlah layar={Screens.ScreenCount}; jendela: Position={Position}, ClientSize={ClientSize}, State={WindowState}, kios={MacKiosk.IsActive}");
		}
		catch
		{
		}
	}

	private async void OnClosing(object? sender, WindowClosingEventArgs e)
	{
		if (_allowClose || !(DataContext is MainViewModel mainViewModel))
		{
			return;
		}
		if (mainViewModel.IsLocked)
		{
			e.Cancel = true;
			return;
		}
		e.Cancel = true;
		if (!_closingInProgress)
		{
			_closingInProgress = true;
			await mainViewModel.OnWindowClosingAsync();
			_allowClose = true;
			Close();
		}
	}

	private void OnDeactivated(object? sender, EventArgs e)
	{
		object dataContext = DataContext;
		MainViewModel vm = dataContext as MainViewModel;
		if (vm == null || !vm.IsLocked)
		{
			return;
		}
		WebViewViewModel? examPage = vm.ExamPage;
		if (examPage != null && examPage.IsExitDialogOpen)
		{
			return;
		}
		WebViewViewModel? examPage2 = vm.ExamPage;
		if (examPage2 != null && examPage2.Wifi.IsOpen)
		{
			return;
		}
		LoginViewModel obj = vm.CurrentPage as LoginViewModel;
		if (obj != null && obj.Wifi.IsOpen)
		{
			return;
		}
		vm.OnFocusLost();
		DispatcherTimer.RunOnce(() =>
		{
			if (vm.IsLocked)
			{
				Activate();
			}
		}, TimeSpan.FromMilliseconds(300L));
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "12.0.0.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, MainWindow P_1)
	{
		XamlIlContext.Context<MainWindow> context = new XamlIlContext.Context<MainWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FMainWindow_002Eaxaml.Singleton }, "avares://CBT.Client/Views/MainWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.Title = "Ujian - SMA Alfa Centauri";
		P_1.Icon = (WindowIcon)new IconTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/app.ico");
		P_1.Width = 1024.0;
		P_1.Height = 768.0;
		P_1.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		P_1.Content = grid;
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		Controls children = grid4.Children;
		ContentControl contentControl2;
		ContentControl contentControl = (contentControl2 = new ContentControl());
		((ISupportInitialize)contentControl).BeginInit();
		children.Add(contentControl);
		ContentControl contentControl4;
		ContentControl contentControl3 = (contentControl4 = contentControl2);
		context.PushParent(contentControl4);
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EMainViewModel_002CCBT_002EClient_002ECurrentPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ContentControl.ContentProperty;
		CompiledBinding compiledBinding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(contentControl4, compiledBinding);
		context.PopParent();
		((ISupportInitialize)contentControl3).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(MainWindow P_0)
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
