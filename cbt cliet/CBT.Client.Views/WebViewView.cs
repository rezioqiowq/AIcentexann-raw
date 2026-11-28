using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform;
using CBT.Client.Services;
using CBT.Client.ViewModels;
using CompiledAvaloniaXaml;

namespace CBT.Client.Views;

public class WebViewView : UserControl
{
	private bool _started;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "12.0.0.0")]
	internal NativeWebView Browser;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public WebViewView()
	{
		InitializeComponent();
		Browser.EnvironmentRequested += (object? _, WebViewEnvironmentRequestedEventArgs e) =>
		{
			e.EnableDevTools = false;
			if (e is WindowsWebView2EnvironmentRequestedEventArgs e2)
			{
				e2.IsInPrivateModeEnabled = true;
				e2.UserDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlfaCentauri", "ExamClient", "WebView2");
			}
			else if (e is AppleWKWebViewEnvironmentRequestedEventArgs e3)
			{
				e3.NonPersistentDataStore = true;
			}
		};
		Browser.NavigationStarted += (object? _, WebViewNavigationStartingEventArgs e) =>
		{
			if (e.Request != null && DataContext is WebViewViewModel webViewViewModel && !webViewViewModel.OnNavigating(e.Request))
			{
				e.Cancel = true;
			}
		};
		Browser.NavigationCompleted += async (object? _, WebViewNavigationCompletedEventArgs _) =>
		{
			if (DataContext is WebViewViewModel webViewViewModel)
			{
				string pageGuardScript = webViewViewModel.PageGuardScript;
				if (pageGuardScript != null)
				{
					try
					{
						await Browser.InvokeScript(pageGuardScript);
					}
					catch (Exception ex)
					{
						CrashLog.Info("Skrip pengaman halaman gagal: " + ex.Message);
					}
				}
			}
		};
		Browser.NewWindowRequested += (object? _, WebViewNewWindowRequestedEventArgs e) =>
		{
			e.Handled = true;
			if (e.Request != null && DataContext is WebViewViewModel webViewViewModel && webViewViewModel.OnNavigating(e.Request))
			{
				Browser.Navigate(e.Request);
			}
		};
	}

	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnAttachedToVisualTree(e);
		if (!_started && DataContext is WebViewViewModel webViewViewModel)
		{
			_started = true;
			webViewViewModel.NavigateRequested += (Uri uri) =>
			{
				Browser.Navigate(uri);
			};
			Browser.Source = webViewViewModel.StartUri;
		}
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "12.0.0.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
		INameScope nameScope = this.FindNameScope();
		Browser = ((nameScope != null) ? nameScope.Find<NativeWebView>("Browser") : null);
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, WebViewView P_1)
	{
		XamlIlContext.Context<WebViewView> context = new XamlIlContext.Context<WebViewView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FWebViewView_002Eaxaml.Singleton }, "avares://CBT.Client/Views/WebViewView.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		P_1.Content = grid;
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		Grid grid5 = grid4;
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 3;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid5.RowDefinitions = rowDefinitions;
		Controls children = grid5.Children;
		Border border2;
		Border border = (border2 = new Border());
		((ISupportInitialize)border).BeginInit();
		children.Add(border);
		Border border4;
		Border border3 = (border4 = border2);
		context.PushParent(border4);
		Border border5 = border4;
		Grid.SetRow(border5, 0);
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = Border.BackgroundProperty;
		object? obj = staticResourceExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(border5, obj);
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = Border.BorderBrushProperty;
		object? obj2 = staticResourceExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_5(border5, obj2);
		border5.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
		border5.Padding = new Thickness(16.0, 10.0, 16.0, 10.0);
		Grid grid7;
		Grid grid6 = (grid7 = new Grid());
		((ISupportInitialize)grid6).BeginInit();
		border5.Child = grid6;
		Grid grid8 = (grid4 = grid7);
		context.PushParent(grid4);
		Grid grid9 = grid4;
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 6;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid9.ColumnDefinitions = columnDefinitions;
		Controls children2 = grid9.Children;
		StackPanel stackPanel2;
		StackPanel stackPanel = (stackPanel2 = new StackPanel());
		((ISupportInitialize)stackPanel).BeginInit();
		children2.Add(stackPanel);
		StackPanel stackPanel4;
		StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
		context.PushParent(stackPanel4);
		StackPanel stackPanel5 = stackPanel4;
		Grid.SetColumn(stackPanel5, 0);
		stackPanel5.Spacing = 3.0;
		Controls children3 = stackPanel5.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children3.Add(textBlock);
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = textBlock2);
		context.PushParent(textBlock4);
		TextBlock textBlock5 = textBlock4;
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ENamaSiswa_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock5.Bind(textProperty, binding);
		textBlock5.FontWeight = FontWeight.DemiBold;
		textBlock5.FontSize = 16.0;
		context.PopParent();
		((ISupportInitialize)textBlock3).EndInit();
		Controls children4 = stackPanel5.Children;
		StackPanel stackPanel7;
		StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
		((ISupportInitialize)stackPanel6).BeginInit();
		children4.Add(stackPanel6);
		StackPanel stackPanel8 = (stackPanel4 = stackPanel7);
		context.PushParent(stackPanel4);
		StackPanel stackPanel9 = stackPanel4;
		stackPanel9.Orientation = Orientation.Horizontal;
		stackPanel9.Spacing = 15.0;
		Controls children5 = stackPanel9.Children;
		TextBlock textBlock7;
		TextBlock textBlock6 = (textBlock7 = new TextBlock());
		((ISupportInitialize)textBlock6).BeginInit();
		children5.Add(textBlock6);
		TextBlock textBlock8 = (textBlock4 = textBlock7);
		context.PushParent(textBlock4);
		TextBlock textBlock9 = textBlock4;
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ENis_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "NIS: {0}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock9.Bind(textProperty2, binding2);
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension("SlateBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj3 = staticResourceExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock9, obj3);
		textBlock9.FontSize = 12.0;
		context.PopParent();
		((ISupportInitialize)textBlock8).EndInit();
		Controls children6 = stackPanel9.Children;
		TextBlock textBlock11;
		TextBlock textBlock10 = (textBlock11 = new TextBlock());
		((ISupportInitialize)textBlock10).BeginInit();
		children6.Add(textBlock10);
		TextBlock textBlock12 = (textBlock4 = textBlock11);
		context.PushParent(textBlock4);
		TextBlock textBlock13 = textBlock4;
		StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EKelas_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "Kelas: {0}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock13.Bind(textProperty3, binding3);
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension("SlateBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj4 = staticResourceExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock13, obj4);
		textBlock13.FontSize = 12.0;
		context.PopParent();
		((ISupportInitialize)textBlock12).EndInit();
		Controls children7 = stackPanel9.Children;
		TextBlock textBlock15;
		TextBlock textBlock14 = (textBlock15 = new TextBlock());
		((ISupportInitialize)textBlock14).BeginInit();
		children7.Add(textBlock14);
		TextBlock textBlock16 = (textBlock4 = textBlock15);
		context.PushParent(textBlock4);
		TextBlock textBlock17 = textBlock4;
		StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ELoginTimeText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "Login: {0}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock17.Bind(textProperty4, binding4);
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension("SlateBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj5 = staticResourceExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock17, obj5);
		textBlock17.FontSize = 12.0;
		context.PopParent();
		((ISupportInitialize)textBlock16).EndInit();
		Controls children8 = stackPanel9.Children;
		TextBlock textBlock19;
		TextBlock textBlock18 = (textBlock19 = new TextBlock());
		((ISupportInitialize)textBlock18).BeginInit();
		children8.Add(textBlock18);
		TextBlock textBlock20 = (textBlock4 = textBlock19);
		context.PushParent(textBlock4);
		TextBlock textBlock21 = textBlock4;
		StyledProperty<string?> textProperty5 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EDurationText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "Durasi: {0}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding5 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock21.Bind(textProperty5, binding5);
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj6 = staticResourceExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock21, obj6);
		textBlock21.FontSize = 12.0;
		textBlock21.FontWeight = FontWeight.DemiBold;
		context.PopParent();
		((ISupportInitialize)textBlock20).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel3).EndInit();
		Controls children9 = grid9.Children;
		StackPanel stackPanel11;
		StackPanel stackPanel10 = (stackPanel11 = new StackPanel());
		((ISupportInitialize)stackPanel10).BeginInit();
		children9.Add(stackPanel10);
		StackPanel stackPanel12 = (stackPanel4 = stackPanel11);
		context.PushParent(stackPanel4);
		StackPanel stackPanel13 = stackPanel4;
		Grid.SetColumn(stackPanel13, 2);
		stackPanel13.VerticalAlignment = VerticalAlignment.Center;
		stackPanel13.Margin = new Thickness(0.0, 0.0, 20.0, 0.0);
		stackPanel13.Spacing = 2.0;
		stackPanel13.HorizontalAlignment = HorizontalAlignment.Right;
		Controls children10 = stackPanel13.Children;
		TextBlock textBlock23;
		TextBlock textBlock22 = (textBlock23 = new TextBlock());
		((ISupportInitialize)textBlock22).BeginInit();
		children10.Add(textBlock22);
		TextBlock textBlock24 = (textBlock4 = textBlock23);
		context.PushParent(textBlock4);
		TextBlock textBlock25 = textBlock4;
		StyledProperty<string?> textProperty6 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EModeText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding6 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock25.Bind(textProperty6, binding6);
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj7 = staticResourceExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock25, obj7);
		textBlock25.FontWeight = FontWeight.DemiBold;
		textBlock25.FontSize = 12.0;
		textBlock25.HorizontalAlignment = HorizontalAlignment.Right;
		context.PopParent();
		((ISupportInitialize)textBlock24).EndInit();
		Controls children11 = stackPanel13.Children;
		TextBlock textBlock27;
		TextBlock textBlock26 = (textBlock27 = new TextBlock());
		((ISupportInitialize)textBlock26).BeginInit();
		children11.Add(textBlock26);
		TextBlock textBlock28 = (textBlock4 = textBlock27);
		context.PushParent(textBlock4);
		TextBlock textBlock29 = textBlock4;
		StyledProperty<string?> textProperty7 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EConnectionText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding7 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock29.Bind(textProperty7, binding7);
		textBlock29.FontSize = 11.0;
		textBlock29.HorizontalAlignment = HorizontalAlignment.Right;
		StyledProperty<IBrush?> foregroundProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EIsConnected_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = ConnectionBrush.Instance
		};
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		CompiledBinding binding8 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock29.Bind(foregroundProperty, binding8);
		context.PopParent();
		((ISupportInitialize)textBlock28).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel12).EndInit();
		Controls children12 = grid9.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children12.Add(button);
		Button button4;
		Button button3 = (button4 = button2);
		context.PushParent(button4);
		Button button5 = button4;
		Grid.SetColumn(button5, 3);
		button5.Content = "\ud83d\udcf6 WiFi";
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension9 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EWifi_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWifiViewModel_002CCBT_002EClient_002EOpenCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBinding binding9 = compiledBindingExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button5.Bind(commandProperty, binding9);
		button5.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		button5.Classes.Add("secondary");
		button5.Padding = new Thickness(12.0, 8.0, 12.0, 8.0);
		ToolTip.SetTip(button5, "Ganti jaringan WiFi tanpa keluar dari ujian");
		context.PopParent();
		((ISupportInitialize)button3).EndInit();
		Controls children13 = grid9.Children;
		Button button7;
		Button button6 = (button7 = new Button());
		((ISupportInitialize)button6).BeginInit();
		children13.Add(button6);
		Button button8 = (button4 = button7);
		context.PushParent(button4);
		Button button9 = button4;
		Grid.SetColumn(button9, 4);
		button9.Content = "Halaman Ujian";
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension10 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EOpenExamHomeCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBinding binding10 = compiledBindingExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button9.Bind(commandProperty2, binding10);
		button9.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		button9.Classes.Add("secondary");
		button9.Padding = new Thickness(12.0, 8.0, 12.0, 8.0);
		ToolTip.SetTip(button9, "Kembali ke halaman awal ujian");
		context.PopParent();
		((ISupportInitialize)button8).EndInit();
		Controls children14 = grid9.Children;
		Button button11;
		Button button10 = (button11 = new Button());
		((ISupportInitialize)button10).BeginInit();
		children14.Add(button10);
		Button button12 = (button4 = button11);
		context.PushParent(button4);
		Button button13 = button4;
		Grid.SetColumn(button13, 5);
		button13.Content = "Keluar Ujian";
		StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EOpenExitDialogCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBinding binding11 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button13.Bind(commandProperty3, binding11);
		StyledProperty<bool> isEnabledProperty = InputElement.IsEnabledProperty;
		CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Not().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EIsAppLocked_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = InputElement.IsEnabledProperty;
		CompiledBinding binding12 = compiledBindingExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button13.Bind(isEnabledProperty, binding12);
		button13.Classes.Add("danger");
		button13.Padding = new Thickness(15.0, 8.0, 15.0, 8.0);
		context.PopParent();
		((ISupportInitialize)button12).EndInit();
		context.PopParent();
		((ISupportInitialize)grid8).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		Controls children15 = grid5.Children;
		StackPanel stackPanel15;
		StackPanel stackPanel14 = (stackPanel15 = new StackPanel());
		((ISupportInitialize)stackPanel14).BeginInit();
		children15.Add(stackPanel14);
		StackPanel stackPanel16 = (stackPanel4 = stackPanel15);
		context.PushParent(stackPanel4);
		StackPanel stackPanel17 = stackPanel4;
		Grid.SetRow(stackPanel17, 1);
		Controls children16 = stackPanel17.Children;
		Border border7;
		Border border6 = (border7 = new Border());
		((ISupportInitialize)border6).BeginInit();
		children16.Add(border6);
		Border border8 = (border4 = border7);
		context.PushParent(border4);
		Border border9 = border4;
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = Border.BackgroundProperty;
		object? obj8 = staticResourceExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(border9, obj8);
		border9.Padding = new Thickness(16.0, 6.0, 16.0, 6.0);
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension13 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ENotice_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = ObjectConverters.IsNotNull
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBinding binding13 = compiledBindingExtension13.ProvideValue(context);
		context.ProvideTargetProperty = null;
		border9.Bind(isVisibleProperty, binding13);
		TextBlock textBlock31;
		TextBlock textBlock30 = (textBlock31 = new TextBlock());
		((ISupportInitialize)textBlock30).BeginInit();
		border9.Child = textBlock30;
		TextBlock textBlock32 = (textBlock4 = textBlock31);
		context.PushParent(textBlock4);
		TextBlock textBlock33 = textBlock4;
		StyledProperty<string?> textProperty8 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ENotice_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding14 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock33.Bind(textProperty8, binding14);
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension("DeepBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj9 = staticResourceExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock33, obj9);
		textBlock33.TextWrapping = TextWrapping.Wrap;
		context.PopParent();
		((ISupportInitialize)textBlock32).EndInit();
		context.PopParent();
		((ISupportInitialize)border8).EndInit();
		Controls children17 = stackPanel17.Children;
		Border border11;
		Border border10 = (border11 = new Border());
		((ISupportInitialize)border10).BeginInit();
		children17.Add(border10);
		Border border12 = (border4 = border11);
		context.PushParent(border4);
		Border border13 = border4;
		border13.Background = new ImmutableSolidColorBrush(4291176488u);
		border13.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ESessionEndedMessage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = ObjectConverters.IsNotNull
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBinding binding15 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		border13.Bind(isVisibleProperty2, binding15);
		TextBlock textBlock35;
		TextBlock textBlock34 = (textBlock35 = new TextBlock());
		((ISupportInitialize)textBlock34).BeginInit();
		border13.Child = textBlock34;
		TextBlock textBlock36 = (textBlock4 = textBlock35);
		context.PushParent(textBlock4);
		TextBlock textBlock37 = textBlock4;
		StyledProperty<string?> textProperty9 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ESessionEndedMessage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding16 = compiledBindingExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock37.Bind(textProperty9, binding16);
		textBlock37.Foreground = new ImmutableSolidColorBrush(uint.MaxValue);
		textBlock37.FontWeight = FontWeight.DemiBold;
		textBlock37.FontSize = 16.0;
		textBlock37.HorizontalAlignment = HorizontalAlignment.Center;
		context.PopParent();
		((ISupportInitialize)textBlock36).EndInit();
		context.PopParent();
		((ISupportInitialize)border12).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel16).EndInit();
		Controls children18 = grid5.Children;
		NativeWebView nativeWebView2;
		NativeWebView nativeWebView = (nativeWebView2 = new NativeWebView());
		((ISupportInitialize)nativeWebView).BeginInit();
		children18.Add(nativeWebView);
		NativeWebView nativeWebView4;
		NativeWebView nativeWebView3 = (nativeWebView4 = nativeWebView2);
		context.PushParent(nativeWebView4);
		nativeWebView4.Name = "Browser";
		object element = nativeWebView4;
		context.AvaloniaNameScope.Register("Browser", element);
		Grid.SetRow(nativeWebView4, 2);
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Not().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EIsAppLocked_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBinding binding17 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		nativeWebView4.Bind(isVisibleProperty3, binding17);
		context.PopParent();
		((ISupportInitialize)nativeWebView3).EndInit();
		Controls children19 = grid5.Children;
		Border border15;
		Border border14 = (border15 = new Border());
		((ISupportInitialize)border14).BeginInit();
		children19.Add(border14);
		Border border16 = (border4 = border15);
		context.PushParent(border4);
		Border border17 = border4;
		Grid.SetRow(border17, 2);
		border17.Background = new ImmutableSolidColorBrush(4290190364u);
		StyledProperty<bool> isVisibleProperty4 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension18 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EIsAppLocked_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBinding binding18 = compiledBindingExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		border17.Bind(isVisibleProperty4, binding18);
		StackPanel stackPanel19;
		StackPanel stackPanel18 = (stackPanel19 = new StackPanel());
		((ISupportInitialize)stackPanel18).BeginInit();
		border17.Child = stackPanel18;
		stackPanel19.VerticalAlignment = VerticalAlignment.Center;
		stackPanel19.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel19.Spacing = 16.0;
		stackPanel19.MaxWidth = 640.0;
		Controls children20 = stackPanel19.Children;
		TextBlock textBlock39;
		TextBlock textBlock38 = (textBlock39 = new TextBlock());
		((ISupportInitialize)textBlock38).BeginInit();
		children20.Add(textBlock38);
		textBlock39.Text = "\ud83d\udd12";
		textBlock39.FontSize = 72.0;
		textBlock39.HorizontalAlignment = HorizontalAlignment.Center;
		((ISupportInitialize)textBlock39).EndInit();
		Controls children21 = stackPanel19.Children;
		TextBlock textBlock41;
		TextBlock textBlock40 = (textBlock41 = new TextBlock());
		((ISupportInitialize)textBlock40).BeginInit();
		children21.Add(textBlock40);
		textBlock41.Text = "APLIKASI TERKUNCI";
		textBlock41.FontSize = 32.0;
		textBlock41.FontWeight = FontWeight.DemiBold;
		textBlock41.Foreground = new ImmutableSolidColorBrush(uint.MaxValue);
		textBlock41.HorizontalAlignment = HorizontalAlignment.Center;
		((ISupportInitialize)textBlock41).EndInit();
		Controls children22 = stackPanel19.Children;
		TextBlock textBlock43;
		TextBlock textBlock42 = (textBlock43 = new TextBlock());
		((ISupportInitialize)textBlock42).BeginInit();
		children22.Add(textBlock42);
		textBlock43.Foreground = new ImmutableSolidColorBrush(uint.MaxValue);
		textBlock43.FontSize = 18.0;
		textBlock43.TextWrapping = TextWrapping.Wrap;
		textBlock43.TextAlignment = TextAlignment.Center;
		textBlock43.Text = "Password keluar salah dimasukkan 5 kali. Ujian dihentikan sementara dan kejadian ini sudah dilaporkan.";
		((ISupportInitialize)textBlock43).EndInit();
		Controls children23 = stackPanel19.Children;
		TextBlock textBlock45;
		TextBlock textBlock44 = (textBlock45 = new TextBlock());
		((ISupportInitialize)textBlock44).BeginInit();
		children23.Add(textBlock44);
		textBlock45.Foreground = new ImmutableSolidColorBrush(4294954450u);
		textBlock45.FontSize = 16.0;
		textBlock45.TextWrapping = TextWrapping.Wrap;
		textBlock45.TextAlignment = TextAlignment.Center;
		textBlock45.FontWeight = FontWeight.DemiBold;
		textBlock45.Text = "Hubungi tim IT untuk membuka kunci. Layar ini akan terbuka otomatis setelah tim IT membukanya.";
		((ISupportInitialize)textBlock45).EndInit();
		((ISupportInitialize)stackPanel19).EndInit();
		context.PopParent();
		((ISupportInitialize)border16).EndInit();
		Controls children24 = grid5.Children;
		Popup popup2;
		Popup popup = (popup2 = new Popup());
		((ISupportInitialize)popup).BeginInit();
		children24.Add(popup);
		Popup popup4;
		Popup popup3 = (popup4 = popup2);
		context.PushParent(popup4);
		Popup popup5 = popup4;
		StyledProperty<bool> isOpenProperty = Popup.IsOpenProperty;
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EWifi_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWifiViewModel_002CCBT_002EClient_002EIsOpen_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Popup.IsOpenProperty;
		CompiledBinding binding19 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		popup5.Bind(isOpenProperty, binding19);
		StyledProperty<Control?> placementTargetProperty = Popup.PlacementTargetProperty;
		CompiledBindingExtension compiledBindingExtension20 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Ancestor(typeof(UserControl), 0).Build());
		context.ProvideTargetProperty = Popup.PlacementTargetProperty;
		CompiledBinding binding20 = compiledBindingExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		popup5.Bind(placementTargetProperty, binding20);
		popup5.Placement = PlacementMode.Center;
		WifiPanel wifiPanel2;
		WifiPanel wifiPanel = (wifiPanel2 = new WifiPanel());
		((ISupportInitialize)wifiPanel).BeginInit();
		popup5.Child = wifiPanel;
		WifiPanel wifiPanel4;
		WifiPanel wifiPanel3 = (wifiPanel4 = wifiPanel2);
		context.PushParent(wifiPanel4);
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EWifi_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBinding compiledBinding = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_1(wifiPanel4, compiledBinding);
		context.PopParent();
		((ISupportInitialize)wifiPanel3).EndInit();
		context.PopParent();
		((ISupportInitialize)popup3).EndInit();
		Controls children25 = grid5.Children;
		Popup popup7;
		Popup popup6 = (popup7 = new Popup());
		((ISupportInitialize)popup6).BeginInit();
		children25.Add(popup6);
		Popup popup8 = (popup4 = popup7);
		context.PushParent(popup4);
		Popup popup9 = popup4;
		StyledProperty<bool> isOpenProperty2 = Popup.IsOpenProperty;
		CompiledBindingExtension compiledBindingExtension22 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EIsExitDialogOpen_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Popup.IsOpenProperty;
		CompiledBinding binding21 = compiledBindingExtension22.ProvideValue(context);
		context.ProvideTargetProperty = null;
		popup9.Bind(isOpenProperty2, binding21);
		StyledProperty<Control?> placementTargetProperty2 = Popup.PlacementTargetProperty;
		CompiledBindingExtension compiledBindingExtension23 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Ancestor(typeof(UserControl), 0).Build());
		context.ProvideTargetProperty = Popup.PlacementTargetProperty;
		CompiledBinding binding22 = compiledBindingExtension23.ProvideValue(context);
		context.ProvideTargetProperty = null;
		popup9.Bind(placementTargetProperty2, binding22);
		popup9.Placement = PlacementMode.Center;
		Border border19;
		Border border18 = (border19 = new Border());
		((ISupportInitialize)border18).BeginInit();
		popup9.Child = border18;
		Border border20 = (border4 = border19);
		context.PushParent(border4);
		Border border21 = border4;
		border21.Classes.Add("card");
		border21.Classes.Add("raised");
		border21.Padding = new Thickness(20.0, 20.0, 20.0, 20.0);
		border21.Width = 400.0;
		StackPanel stackPanel21;
		StackPanel stackPanel20 = (stackPanel21 = new StackPanel());
		((ISupportInitialize)stackPanel20).BeginInit();
		border21.Child = stackPanel20;
		StackPanel stackPanel22 = (stackPanel4 = stackPanel21);
		context.PushParent(stackPanel4);
		StackPanel stackPanel23 = stackPanel4;
		stackPanel23.Spacing = 15.0;
		Controls children26 = stackPanel23.Children;
		TextBlock textBlock47;
		TextBlock textBlock46 = (textBlock47 = new TextBlock());
		((ISupportInitialize)textBlock46).BeginInit();
		children26.Add(textBlock46);
		textBlock47.Text = "Konfirmasi Keluar";
		textBlock47.FontSize = 20.0;
		textBlock47.FontWeight = FontWeight.DemiBold;
		((ISupportInitialize)textBlock47).EndInit();
		Controls children27 = stackPanel23.Children;
		TextBlock textBlock49;
		TextBlock textBlock48 = (textBlock49 = new TextBlock());
		((ISupportInitialize)textBlock48).BeginInit();
		children27.Add(textBlock48);
		textBlock49.Text = "Masukkan password pengawas untuk keluar dari aplikasi ujian.";
		textBlock49.TextWrapping = TextWrapping.Wrap;
		((ISupportInitialize)textBlock49).EndInit();
		Controls children28 = stackPanel23.Children;
		TextBox textBox2;
		TextBox textBox = (textBox2 = new TextBox());
		((ISupportInitialize)textBox).BeginInit();
		children28.Add(textBox);
		TextBox textBox4;
		TextBox textBox3 = (textBox4 = textBox2);
		context.PushParent(textBox4);
		StyledProperty<string?> textProperty10 = TextBox.TextProperty;
		CompiledBindingExtension compiledBindingExtension24 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EExitPassword_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBox.TextProperty;
		CompiledBinding binding23 = compiledBindingExtension24.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBox4.Bind(textProperty10, binding23);
		textBox4.PasswordChar = '●';
		textBox4.PlaceholderText = "Password keluar";
		context.PopParent();
		((ISupportInitialize)textBox3).EndInit();
		Controls children29 = stackPanel23.Children;
		TextBlock textBlock51;
		TextBlock textBlock50 = (textBlock51 = new TextBlock());
		((ISupportInitialize)textBlock50).BeginInit();
		children29.Add(textBlock50);
		TextBlock textBlock52 = (textBlock4 = textBlock51);
		context.PushParent(textBlock4);
		TextBlock textBlock53 = textBlock4;
		StyledProperty<string?> textProperty11 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension25 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EExitErrorMessage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBinding binding24 = compiledBindingExtension25.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock53.Bind(textProperty11, binding24);
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension("DangerBrush");
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		object? obj10 = staticResourceExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_2(textBlock53, obj10);
		textBlock53.TextWrapping = TextWrapping.Wrap;
		StyledProperty<bool> isVisibleProperty5 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension26 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EExitErrorMessage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = ObjectConverters.IsNotNull
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBinding binding25 = compiledBindingExtension26.ProvideValue(context);
		context.ProvideTargetProperty = null;
		textBlock53.Bind(isVisibleProperty5, binding25);
		context.PopParent();
		((ISupportInitialize)textBlock52).EndInit();
		Controls children30 = stackPanel23.Children;
		StackPanel stackPanel25;
		StackPanel stackPanel24 = (stackPanel25 = new StackPanel());
		((ISupportInitialize)stackPanel24).BeginInit();
		children30.Add(stackPanel24);
		StackPanel stackPanel26 = (stackPanel4 = stackPanel25);
		context.PushParent(stackPanel4);
		StackPanel stackPanel27 = stackPanel4;
		stackPanel27.Orientation = Orientation.Horizontal;
		stackPanel27.Spacing = 10.0;
		stackPanel27.HorizontalAlignment = HorizontalAlignment.Right;
		Controls children31 = stackPanel27.Children;
		Button button15;
		Button button14 = (button15 = new Button());
		((ISupportInitialize)button14).BeginInit();
		children31.Add(button14);
		Button button16 = (button4 = button15);
		context.PushParent(button4);
		Button button17 = button4;
		button17.Content = "Batal";
		StyledProperty<ICommand?> commandProperty4 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension27 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002ECloseExitDialogCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBinding binding26 = compiledBindingExtension27.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button17.Bind(commandProperty4, binding26);
		button17.Classes.Add("secondary");
		button17.Padding = new Thickness(15.0, 8.0, 15.0, 8.0);
		context.PopParent();
		((ISupportInitialize)button16).EndInit();
		Controls children32 = stackPanel27.Children;
		Button button19;
		Button button18 = (button19 = new Button());
		((ISupportInitialize)button18).BeginInit();
		children32.Add(button18);
		Button button20 = (button4 = button19);
		context.PushParent(button4);
		Button button21 = button4;
		button21.Content = "Keluar";
		StyledProperty<ICommand?> commandProperty5 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension28 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EConfirmExitCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBinding binding27 = compiledBindingExtension28.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button21.Bind(commandProperty5, binding27);
		StyledProperty<bool> isEnabledProperty2 = InputElement.IsEnabledProperty;
		CompiledBindingExtension compiledBindingExtension29 = new CompiledBindingExtension(new CompiledBindingPathBuilder().Not().Property(XamlIlHelpers.CBT_002EClient_002EViewModels_002EWebViewViewModel_002CCBT_002EClient_002EIsBusy_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = InputElement.IsEnabledProperty;
		CompiledBinding binding28 = compiledBindingExtension29.ProvideValue(context);
		context.ProvideTargetProperty = null;
		button21.Bind(isEnabledProperty2, binding28);
		button21.Classes.Add("danger");
		button21.Padding = new Thickness(15.0, 8.0, 15.0, 8.0);
		context.PopParent();
		((ISupportInitialize)button20).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel26).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel22).EndInit();
		context.PopParent();
		((ISupportInitialize)border20).EndInit();
		context.PopParent();
		((ISupportInitialize)popup8).EndInit();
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
	private static void _0021XamlIlPopulateTrampoline(WebViewView P_0)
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
