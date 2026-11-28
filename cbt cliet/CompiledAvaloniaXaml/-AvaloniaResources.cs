using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;

namespace CompiledAvaloniaXaml;

[EditorBrowsable(EditorBrowsableState.Never)]
[CompilerGenerated]
public class _0021AvaloniaResources
{
	[CompilerGenerated]
	internal class NamespaceInfo_003A_002FApp_002Eaxaml : IAvaloniaXamlIlXmlNamespaceInfoProvider
	{
		private IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> _xmlNamespaces;

		public static IAvaloniaXamlIlXmlNamespaceInfoProvider Singleton;

		public virtual IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> XmlNamespaces
		{
			get
			{
				if (_xmlNamespaces == null)
				{
					_xmlNamespaces = CreateNamespaces();
				}
				return _xmlNamespaces;
			}
		}

		private static AvaloniaXamlIlXmlNamespaceInfo CreateNamespaceInfo(string P_0, string P_1)
		{
			return new AvaloniaXamlIlXmlNamespaceInfo
			{
				ClrNamespace = P_0,
				ClrAssemblyName = P_1
			};
		}

		private static IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> CreateNamespaces()
		{
			return new Dictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>>(3)
			{
				{
					"",
					new AvaloniaXamlIlXmlNamespaceInfo[34]
					{
						CreateNamespaceInfo("Avalonia", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation.Easings", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data.Converters", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.GestureRecognizers", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.TextInput", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Layout", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.LogicalTree", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Imaging", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Transformation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Styling", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Automation", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Embedding", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Presenters", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Primitives", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Shapes", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Templates", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Notifications", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Chrome", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Documents", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls.WebView"),
						CreateNamespaceInfo("Avalonia.Fonts.Inter", "Avalonia.Fonts.Inter"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent")
					}
				},
				{
					"x",
					new AvaloniaXamlIlXmlNamespaceInfo[0]
				},
				{
					"local",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client", null) }
				}
			};
		}

		static NamespaceInfo_003A_002FApp_002Eaxaml()
		{
			Singleton = new NamespaceInfo_003A_002FApp_002Eaxaml();
		}
	}

	[CompilerGenerated]
	internal class NamespaceInfo_003A_002FTheme_002Eaxaml : IAvaloniaXamlIlXmlNamespaceInfoProvider
	{
		private IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> _xmlNamespaces;

		public static IAvaloniaXamlIlXmlNamespaceInfoProvider Singleton;

		public virtual IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> XmlNamespaces
		{
			get
			{
				if (_xmlNamespaces == null)
				{
					_xmlNamespaces = CreateNamespaces();
				}
				return _xmlNamespaces;
			}
		}

		private static AvaloniaXamlIlXmlNamespaceInfo CreateNamespaceInfo(string P_0, string P_1)
		{
			return new AvaloniaXamlIlXmlNamespaceInfo
			{
				ClrNamespace = P_0,
				ClrAssemblyName = P_1
			};
		}

		private static IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> CreateNamespaces()
		{
			return new Dictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>>(2)
			{
				{
					"",
					new AvaloniaXamlIlXmlNamespaceInfo[34]
					{
						CreateNamespaceInfo("Avalonia", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation.Easings", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data.Converters", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.GestureRecognizers", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.TextInput", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Layout", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.LogicalTree", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Imaging", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Transformation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Styling", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Automation", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Embedding", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Presenters", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Primitives", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Shapes", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Templates", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Notifications", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Chrome", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Documents", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls.WebView"),
						CreateNamespaceInfo("Avalonia.Fonts.Inter", "Avalonia.Fonts.Inter"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent")
					}
				},
				{
					"x",
					new AvaloniaXamlIlXmlNamespaceInfo[0]
				}
			};
		}

		static NamespaceInfo_003A_002FTheme_002Eaxaml()
		{
			Singleton = new NamespaceInfo_003A_002FTheme_002Eaxaml();
		}
	}

	[CompilerGenerated]
	private class XamlClosure_1
	{
		public static object Build_1(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4282537471u)
			};
		}

		public static XamlIlContext.Context<Styles> CreateContext(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = new XamlIlContext.Context<Styles>(P_0, new object[1] { NamespaceInfo_003A_002FTheme_002Eaxaml.Singleton }, "avares://CBT.Client/Theme.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (Styles)service;
				}
			}
			return context;
		}

		public static object Build_2(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4281681632u)
			};
		}

		public static object Build_3(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4281022914u)
			};
		}

		public static object Build_4(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4280823358u)
			};
		}

		public static object Build_5(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4281219158u)
			};
		}

		public static object Build_6(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4283982720u)
			};
		}

		public static object Build_7(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4287863732u)
			};
		}

		public static object Build_8(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4294375419u)
			};
		}

		public static object Build_9(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(uint.MaxValue)
			};
		}

		public static object Build_10(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4293783551u)
			};
		}

		public static object Build_11(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4292468200u)
			};
		}

		public static object Build_12(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4291176488u)
			};
		}

		public static object Build_13(IServiceProvider P_0)
		{
			XamlIlContext.Context<Styles> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = Color.FromUInt32(4294831340u)
			};
		}
	}

	[CompilerGenerated]
	internal class NamespaceInfo_003A_002FViews_002FLoginView_002Eaxaml : IAvaloniaXamlIlXmlNamespaceInfoProvider
	{
		private IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> _xmlNamespaces;

		public static IAvaloniaXamlIlXmlNamespaceInfoProvider Singleton;

		public virtual IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> XmlNamespaces
		{
			get
			{
				if (_xmlNamespaces == null)
				{
					_xmlNamespaces = CreateNamespaces();
				}
				return _xmlNamespaces;
			}
		}

		private static AvaloniaXamlIlXmlNamespaceInfo CreateNamespaceInfo(string P_0, string P_1)
		{
			return new AvaloniaXamlIlXmlNamespaceInfo
			{
				ClrNamespace = P_0,
				ClrAssemblyName = P_1
			};
		}

		private static IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> CreateNamespaces()
		{
			return new Dictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>>(4)
			{
				{
					"",
					new AvaloniaXamlIlXmlNamespaceInfo[34]
					{
						CreateNamespaceInfo("Avalonia", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation.Easings", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data.Converters", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.GestureRecognizers", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.TextInput", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Layout", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.LogicalTree", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Imaging", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Transformation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Styling", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Automation", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Embedding", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Presenters", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Primitives", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Shapes", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Templates", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Notifications", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Chrome", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Documents", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls.WebView"),
						CreateNamespaceInfo("Avalonia.Fonts.Inter", "Avalonia.Fonts.Inter"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent")
					}
				},
				{
					"x",
					new AvaloniaXamlIlXmlNamespaceInfo[0]
				},
				{
					"vm",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client.ViewModels", null) }
				},
				{
					"views",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client.Views", null) }
				}
			};
		}

		static NamespaceInfo_003A_002FViews_002FLoginView_002Eaxaml()
		{
			Singleton = new NamespaceInfo_003A_002FViews_002FLoginView_002Eaxaml();
		}
	}

	[CompilerGenerated]
	internal class NamespaceInfo_003A_002FViews_002FMainWindow_002Eaxaml : IAvaloniaXamlIlXmlNamespaceInfoProvider
	{
		private IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> _xmlNamespaces;

		public static IAvaloniaXamlIlXmlNamespaceInfoProvider Singleton;

		public virtual IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> XmlNamespaces
		{
			get
			{
				if (_xmlNamespaces == null)
				{
					_xmlNamespaces = CreateNamespaces();
				}
				return _xmlNamespaces;
			}
		}

		private static AvaloniaXamlIlXmlNamespaceInfo CreateNamespaceInfo(string P_0, string P_1)
		{
			return new AvaloniaXamlIlXmlNamespaceInfo
			{
				ClrNamespace = P_0,
				ClrAssemblyName = P_1
			};
		}

		private static IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> CreateNamespaces()
		{
			return new Dictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>>(3)
			{
				{
					"",
					new AvaloniaXamlIlXmlNamespaceInfo[34]
					{
						CreateNamespaceInfo("Avalonia", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation.Easings", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data.Converters", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.GestureRecognizers", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.TextInput", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Layout", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.LogicalTree", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Imaging", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Transformation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Styling", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Automation", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Embedding", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Presenters", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Primitives", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Shapes", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Templates", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Notifications", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Chrome", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Documents", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls.WebView"),
						CreateNamespaceInfo("Avalonia.Fonts.Inter", "Avalonia.Fonts.Inter"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent")
					}
				},
				{
					"x",
					new AvaloniaXamlIlXmlNamespaceInfo[0]
				},
				{
					"vm",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client.ViewModels", null) }
				}
			};
		}

		static NamespaceInfo_003A_002FViews_002FMainWindow_002Eaxaml()
		{
			Singleton = new NamespaceInfo_003A_002FViews_002FMainWindow_002Eaxaml();
		}
	}

	[CompilerGenerated]
	internal class NamespaceInfo_003A_002FViews_002FWebViewView_002Eaxaml : IAvaloniaXamlIlXmlNamespaceInfoProvider
	{
		private IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> _xmlNamespaces;

		public static IAvaloniaXamlIlXmlNamespaceInfoProvider Singleton;

		public virtual IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> XmlNamespaces
		{
			get
			{
				if (_xmlNamespaces == null)
				{
					_xmlNamespaces = CreateNamespaces();
				}
				return _xmlNamespaces;
			}
		}

		private static AvaloniaXamlIlXmlNamespaceInfo CreateNamespaceInfo(string P_0, string P_1)
		{
			return new AvaloniaXamlIlXmlNamespaceInfo
			{
				ClrNamespace = P_0,
				ClrAssemblyName = P_1
			};
		}

		private static IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> CreateNamespaces()
		{
			return new Dictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>>(4)
			{
				{
					"",
					new AvaloniaXamlIlXmlNamespaceInfo[34]
					{
						CreateNamespaceInfo("Avalonia", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation.Easings", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data.Converters", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.GestureRecognizers", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.TextInput", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Layout", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.LogicalTree", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Imaging", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Transformation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Styling", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Automation", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Embedding", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Presenters", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Primitives", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Shapes", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Templates", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Notifications", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Chrome", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Documents", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls.WebView"),
						CreateNamespaceInfo("Avalonia.Fonts.Inter", "Avalonia.Fonts.Inter"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent")
					}
				},
				{
					"x",
					new AvaloniaXamlIlXmlNamespaceInfo[0]
				},
				{
					"vm",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client.ViewModels", null) }
				},
				{
					"views",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client.Views", null) }
				}
			};
		}

		static NamespaceInfo_003A_002FViews_002FWebViewView_002Eaxaml()
		{
			Singleton = new NamespaceInfo_003A_002FViews_002FWebViewView_002Eaxaml();
		}
	}

	[CompilerGenerated]
	internal class NamespaceInfo_003A_002FViews_002FWifiPanel_002Eaxaml : IAvaloniaXamlIlXmlNamespaceInfoProvider
	{
		private IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> _xmlNamespaces;

		public static IAvaloniaXamlIlXmlNamespaceInfoProvider Singleton;

		public virtual IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> XmlNamespaces
		{
			get
			{
				if (_xmlNamespaces == null)
				{
					_xmlNamespaces = CreateNamespaces();
				}
				return _xmlNamespaces;
			}
		}

		private static AvaloniaXamlIlXmlNamespaceInfo CreateNamespaceInfo(string P_0, string P_1)
		{
			return new AvaloniaXamlIlXmlNamespaceInfo
			{
				ClrNamespace = P_0,
				ClrAssemblyName = P_1
			};
		}

		private static IReadOnlyDictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>> CreateNamespaces()
		{
			return new Dictionary<string, IReadOnlyList<AvaloniaXamlIlXmlNamespaceInfo>>(3)
			{
				{
					"",
					new AvaloniaXamlIlXmlNamespaceInfo[34]
					{
						CreateNamespaceInfo("Avalonia", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Animation.Easings", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Data.Converters", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.GestureRecognizers", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Input.TextInput", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Layout", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.LogicalTree", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Imaging", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Media.Transformation", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia.Styling", "Avalonia.Base"),
						CreateNamespaceInfo("Avalonia", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Automation", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Embedding", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Presenters", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Primitives", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Shapes", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Templates", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Notifications", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Chrome", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls.Documents", "Avalonia.Controls"),
						CreateNamespaceInfo("Avalonia.Controls", "Avalonia.Controls.WebView"),
						CreateNamespaceInfo("Avalonia.Fonts.Inter", "Avalonia.Fonts.Inter"),
						CreateNamespaceInfo("Avalonia.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Data", "Avalonia.Markup"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml"),
						CreateNamespaceInfo("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent")
					}
				},
				{
					"x",
					new AvaloniaXamlIlXmlNamespaceInfo[0]
				},
				{
					"vm",
					new AvaloniaXamlIlXmlNamespaceInfo[1] { CreateNamespaceInfo("CBT.Client.ViewModels", null) }
				}
			};
		}

		static NamespaceInfo_003A_002FViews_002FWifiPanel_002Eaxaml()
		{
			Singleton = new NamespaceInfo_003A_002FViews_002FWifiPanel_002Eaxaml();
		}
	}

	public unsafe static void Populate_003A_002FTheme_002Eaxaml(IServiceProvider P_0, Styles P_1)
	{
		XamlIlContext.Context<Styles> context = new XamlIlContext.Context<Styles>(P_0, new object[1] { NamespaceInfo_003A_002FTheme_002Eaxaml.Singleton }, "avares://CBT.Client/Theme.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		Styles styles2;
		Styles styles = (styles2 = P_1);
		context.PushParent(styles2);
		if (styles2.Resources is ResourceDictionary resourceDictionary)
		{
			resourceDictionary.EnsureCapacity(resourceDictionary.Count + 14);
		}
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"BrandBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_1), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"BrandHoverBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_2), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"BrandPressedBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_3), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"InkBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_4), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"DeepBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_5), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"SlateBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_6), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"FogBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_7), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"CanvasBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_8), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"PaperBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_9), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"LilacBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_10), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"MistBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_11), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"DangerBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_12), context));
		((ResourceDictionary)styles2.Resources).AddDeferred((object)"DangerWashBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_13), context));
		styles2.Resources.Add("ShadowMd", BoxShadows.Parse("0 4 16 0 #1A282E3E"));
		Style style;
		Style item = (style = new Style());
		context.PushParent(style);
		Style style2 = style;
		style2.Selector = ((Selector?)null).OfType(typeof(Window));
		Setter setter2;
		Setter setter = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter3 = setter2;
		setter3.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension("CanvasBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value = staticResourceExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter3.Value = value;
		context.PopParent();
		style2.Add(setter);
		Setter setter4 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter5 = setter2;
		setter5.Property = TemplatedControl.ForegroundProperty;
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension("InkBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value2 = staticResourceExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter5.Value = value2;
		context.PopParent();
		style2.Add(setter4);
		Setter setter6 = new Setter();
		setter6.Property = TemplatedControl.FontSizeProperty;
		setter6.Value = 14.0;
		style2.Add(setter6);
		context.PopParent();
		styles2.Add(item);
		Style item2 = (style = new Style());
		context.PushParent(style);
		Style style3 = style;
		style3.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("muted");
		Setter setter7 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter8 = setter2;
		setter8.Property = TextBlock.ForegroundProperty;
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension("SlateBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value3 = staticResourceExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter8.Value = value3;
		context.PopParent();
		style3.Add(setter7);
		context.PopParent();
		styles2.Add(item2);
		Style item3 = (style = new Style());
		context.PushParent(style);
		Style style4 = style;
		style4.Selector = ((Selector?)null).OfType(typeof(Border)).Class("card");
		Setter setter9 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter10 = setter2;
		setter10.Property = Border.BackgroundProperty;
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value4 = staticResourceExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter10.Value = value4;
		context.PopParent();
		style4.Add(setter9);
		Setter setter11 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter12 = setter2;
		setter12.Property = Border.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value5 = staticResourceExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter12.Value = value5;
		context.PopParent();
		style4.Add(setter11);
		Setter setter13 = new Setter();
		setter13.Property = Border.BorderThicknessProperty;
		setter13.Value = new Thickness(1.0, 1.0, 1.0, 1.0);
		style4.Add(setter13);
		Setter setter14 = new Setter();
		setter14.Property = Border.CornerRadiusProperty;
		setter14.Value = new CornerRadius(8.0, 8.0, 8.0, 8.0);
		style4.Add(setter14);
		Setter setter15 = new Setter();
		setter15.Property = Visual.ClipToBoundsProperty;
		setter15.Value = true;
		style4.Add(setter15);
		context.PopParent();
		styles2.Add(item3);
		Style item4 = (style = new Style());
		context.PushParent(style);
		Style style5 = style;
		style5.Selector = ((Selector?)null).OfType(typeof(Border)).Class("raised");
		Setter setter16 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter17 = setter2;
		setter17.Property = Border.BoxShadowProperty;
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension("ShadowMd");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value6 = staticResourceExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter17.Value = value6;
		context.PopParent();
		style5.Add(setter16);
		Setter setter18 = new Setter();
		setter18.Property = Visual.ClipToBoundsProperty;
		setter18.Value = false;
		style5.Add(setter18);
		context.PopParent();
		styles2.Add(item4);
		Style item5 = (style = new Style());
		context.PushParent(style);
		Style style6 = style;
		style6.Selector = ((Selector?)null).OfType(typeof(Border)).Class("tablehead");
		Setter setter19 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter20 = setter2;
		setter20.Property = Border.BackgroundProperty;
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value7 = staticResourceExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter20.Value = value7;
		context.PopParent();
		style6.Add(setter19);
		Setter setter21 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter22 = setter2;
		setter22.Property = Border.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value8 = staticResourceExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter22.Value = value8;
		context.PopParent();
		style6.Add(setter21);
		Setter setter23 = new Setter();
		setter23.Property = Border.BorderThicknessProperty;
		setter23.Value = new Thickness(1.0, 1.0, 1.0, 0.0);
		style6.Add(setter23);
		Setter setter24 = new Setter();
		setter24.Property = Border.CornerRadiusProperty;
		setter24.Value = new CornerRadius(8.0, 8.0, 0.0, 0.0);
		style6.Add(setter24);
		context.PopParent();
		styles2.Add(item5);
		Style item6 = (style = new Style());
		context.PushParent(style);
		Style style7 = style;
		style7.Selector = ((Selector?)null).OfType(typeof(Border)).Class("tablehead").Descendant()
			.OfType(typeof(TextBlock));
		Setter setter25 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter26 = setter2;
		setter26.Property = TextBlock.ForegroundProperty;
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension("DeepBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value9 = staticResourceExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter26.Value = value9;
		context.PopParent();
		style7.Add(setter25);
		context.PopParent();
		styles2.Add(item6);
		Style item7 = (style = new Style());
		context.PushParent(style);
		Style style8 = style;
		style8.Selector = ((Selector?)null).OfType(typeof(Border)).Class("tablebody");
		Setter setter27 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter28 = setter2;
		setter28.Property = Border.BackgroundProperty;
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value10 = staticResourceExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter28.Value = value10;
		context.PopParent();
		style8.Add(setter27);
		Setter setter29 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter30 = setter2;
		setter30.Property = Border.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value11 = staticResourceExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter30.Value = value11;
		context.PopParent();
		style8.Add(setter29);
		Setter setter31 = new Setter();
		setter31.Property = Border.BorderThicknessProperty;
		setter31.Value = new Thickness(1.0, 0.0, 1.0, 1.0);
		style8.Add(setter31);
		Setter setter32 = new Setter();
		setter32.Property = Border.CornerRadiusProperty;
		setter32.Value = new CornerRadius(0.0, 0.0, 8.0, 8.0);
		style8.Add(setter32);
		Setter setter33 = new Setter();
		setter33.Property = Visual.ClipToBoundsProperty;
		setter33.Value = true;
		style8.Add(setter33);
		context.PopParent();
		styles2.Add(item7);
		Style item8 = (style = new Style());
		context.PushParent(style);
		Style style9 = style;
		style9.Selector = ((Selector?)null).OfType(typeof(Border)).Class("note");
		Setter setter34 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter35 = setter2;
		setter35.Property = Border.BackgroundProperty;
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value12 = staticResourceExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter35.Value = value12;
		context.PopParent();
		style9.Add(setter34);
		Setter setter36 = new Setter();
		setter36.Property = Border.CornerRadiusProperty;
		setter36.Value = new CornerRadius(8.0, 8.0, 8.0, 8.0);
		style9.Add(setter36);
		context.PopParent();
		styles2.Add(item8);
		Style item9 = (style = new Style());
		context.PushParent(style);
		Style style10 = style;
		style10.Selector = Selectors.Or(new List<Selector>
		{
			((Selector?)null).OfType(typeof(Border)).Class("note").Descendant()
				.OfType(typeof(TextBlock)),
			((Selector?)null).OfType(typeof(Border)).Class("note").Descendant()
				.OfType(typeof(SelectableTextBlock))
		});
		Setter setter37 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter38 = setter2;
		setter38.Property = TextBlock.ForegroundProperty;
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension("DeepBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value13 = staticResourceExtension13.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter38.Value = value13;
		context.PopParent();
		style10.Add(setter37);
		context.PopParent();
		styles2.Add(item9);
		Style item10 = (style = new Style());
		context.PushParent(style);
		Style style11 = style;
		style11.Selector = ((Selector?)null).OfType(typeof(Border)).Class("confirm");
		Setter setter39 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter40 = setter2;
		setter40.Property = Border.BackgroundProperty;
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value14 = staticResourceExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter40.Value = value14;
		context.PopParent();
		style11.Add(setter39);
		Setter setter41 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter42 = setter2;
		setter42.Property = Border.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value15 = staticResourceExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter42.Value = value15;
		context.PopParent();
		style11.Add(setter41);
		Setter setter43 = new Setter();
		setter43.Property = Border.BorderThicknessProperty;
		setter43.Value = new Thickness(1.0, 1.0, 1.0, 1.0);
		style11.Add(setter43);
		Setter setter44 = new Setter();
		setter44.Property = Border.CornerRadiusProperty;
		setter44.Value = new CornerRadius(8.0, 8.0, 8.0, 8.0);
		style11.Add(setter44);
		context.PopParent();
		styles2.Add(item10);
		Style item11 = (style = new Style());
		context.PushParent(style);
		Style style12 = style;
		style12.Selector = ((Selector?)null).OfType(typeof(Button));
		Setter setter45 = new Setter();
		setter45.Property = TemplatedControl.CornerRadiusProperty;
		setter45.Value = new CornerRadius(4.0, 4.0, 4.0, 4.0);
		style12.Add(setter45);
		Setter setter46 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter47 = setter2;
		setter47.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value16 = staticResourceExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter47.Value = value16;
		context.PopParent();
		style12.Add(setter46);
		Setter setter48 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter49 = setter2;
		setter49.Property = TemplatedControl.ForegroundProperty;
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension("InkBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value17 = staticResourceExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter49.Value = value17;
		context.PopParent();
		style12.Add(setter48);
		Setter setter50 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter51 = setter2;
		setter51.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value18 = staticResourceExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter51.Value = value18;
		context.PopParent();
		style12.Add(setter50);
		Setter setter52 = new Setter();
		setter52.Property = TemplatedControl.BorderThicknessProperty;
		setter52.Value = new Thickness(1.0, 1.0, 1.0, 1.0);
		style12.Add(setter52);
		context.PopParent();
		styles2.Add(item11);
		Style item12 = (style = new Style());
		context.PushParent(style);
		Style style13 = style;
		style13.Selector = ((Selector?)null).OfType(typeof(Button)).Class(":pointerover").Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter53 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter54 = setter2;
		setter54.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension("CanvasBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value19 = staticResourceExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter54.Value = value19;
		context.PopParent();
		style13.Add(setter53);
		Setter setter55 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter56 = setter2;
		setter56.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension("FogBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value20 = staticResourceExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter56.Value = value20;
		context.PopParent();
		style13.Add(setter55);
		Setter setter57 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter58 = setter2;
		setter58.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension("InkBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value21 = staticResourceExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter58.Value = value21;
		context.PopParent();
		style13.Add(setter57);
		context.PopParent();
		styles2.Add(item12);
		Style item13 = (style = new Style());
		context.PushParent(style);
		Style style14 = style;
		style14.Selector = ((Selector?)null).OfType(typeof(Button)).Class(":pressed").Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter59 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter60 = setter2;
		setter60.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value22 = staticResourceExtension22.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter60.Value = value22;
		context.PopParent();
		style14.Add(setter59);
		Setter setter61 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter62 = setter2;
		setter62.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension("InkBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value23 = staticResourceExtension23.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter62.Value = value23;
		context.PopParent();
		style14.Add(setter61);
		context.PopParent();
		styles2.Add(item13);
		Style item14 = (style = new Style());
		context.PushParent(style);
		Style style15 = style;
		style15.Selector = ((Selector?)null).OfType(typeof(Button)).Class(":disabled").Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter63 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter64 = setter2;
		setter64.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension("CanvasBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value24 = staticResourceExtension24.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter64.Value = value24;
		context.PopParent();
		style15.Add(setter63);
		Setter setter65 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter66 = setter2;
		setter66.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value25 = staticResourceExtension25.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter66.Value = value25;
		context.PopParent();
		style15.Add(setter65);
		Setter setter67 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter68 = setter2;
		setter68.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension("FogBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value26 = staticResourceExtension26.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter68.Value = value26;
		context.PopParent();
		style15.Add(setter67);
		context.PopParent();
		styles2.Add(item14);
		Style item15 = (style = new Style());
		context.PushParent(style);
		Style style16 = style;
		style16.Selector = ((Selector?)null).OfType(typeof(Button)).Class("primary");
		Setter setter69 = new Setter();
		setter69.Property = TemplatedControl.CornerRadiusProperty;
		setter69.Value = new CornerRadius(200.0, 200.0, 200.0, 200.0);
		style16.Add(setter69);
		Setter setter70 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter71 = setter2;
		setter71.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value27 = staticResourceExtension27.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter71.Value = value27;
		context.PopParent();
		style16.Add(setter70);
		Setter setter72 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter73 = setter2;
		setter73.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value28 = staticResourceExtension28.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter73.Value = value28;
		context.PopParent();
		style16.Add(setter72);
		Setter setter74 = new Setter();
		setter74.Property = TemplatedControl.ForegroundProperty;
		setter74.Value = new ImmutableSolidColorBrush(uint.MaxValue);
		style16.Add(setter74);
		Setter setter75 = new Setter();
		setter75.Property = TemplatedControl.FontWeightProperty;
		setter75.Value = FontWeight.DemiBold;
		style16.Add(setter75);
		context.PopParent();
		styles2.Add(item15);
		Style item16 = (style = new Style());
		context.PushParent(style);
		Style style17 = style;
		style17.Selector = ((Selector?)null).OfType(typeof(Button)).Class("primary").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter76 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter77 = setter2;
		setter77.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension("BrandHoverBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value29 = staticResourceExtension29.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter77.Value = value29;
		context.PopParent();
		style17.Add(setter76);
		Setter setter78 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter79 = setter2;
		setter79.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension("BrandHoverBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value30 = staticResourceExtension30.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter79.Value = value30;
		context.PopParent();
		style17.Add(setter78);
		Setter setter80 = new Setter();
		setter80.Property = ContentPresenter.ForegroundProperty;
		setter80.Value = new ImmutableSolidColorBrush(uint.MaxValue);
		style17.Add(setter80);
		context.PopParent();
		styles2.Add(item16);
		Style item17 = (style = new Style());
		context.PushParent(style);
		Style style18 = style;
		style18.Selector = ((Selector?)null).OfType(typeof(Button)).Class("primary").Class(":pressed")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter81 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter82 = setter2;
		setter82.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension("BrandPressedBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value31 = staticResourceExtension31.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter82.Value = value31;
		context.PopParent();
		style18.Add(setter81);
		Setter setter83 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter84 = setter2;
		setter84.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension("BrandPressedBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value32 = staticResourceExtension32.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter84.Value = value32;
		context.PopParent();
		style18.Add(setter83);
		Setter setter85 = new Setter();
		setter85.Property = ContentPresenter.ForegroundProperty;
		setter85.Value = new ImmutableSolidColorBrush(uint.MaxValue);
		style18.Add(setter85);
		context.PopParent();
		styles2.Add(item17);
		Style item18 = (style = new Style());
		context.PushParent(style);
		Style style19 = style;
		style19.Selector = ((Selector?)null).OfType(typeof(Button)).Class("primary").Class(":disabled")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter86 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter87 = setter2;
		setter87.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value33 = staticResourceExtension33.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter87.Value = value33;
		context.PopParent();
		style19.Add(setter86);
		Setter setter88 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter89 = setter2;
		setter89.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value34 = staticResourceExtension34.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter89.Value = value34;
		context.PopParent();
		style19.Add(setter88);
		Setter setter90 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter91 = setter2;
		setter91.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension("SlateBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value35 = staticResourceExtension35.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter91.Value = value35;
		context.PopParent();
		style19.Add(setter90);
		context.PopParent();
		styles2.Add(item18);
		Style item19 = (style = new Style());
		context.PushParent(style);
		Style style20 = style;
		style20.Selector = ((Selector?)null).OfType(typeof(Button)).Class("secondary");
		Setter setter92 = new Setter();
		setter92.Property = TemplatedControl.CornerRadiusProperty;
		setter92.Value = new CornerRadius(200.0, 200.0, 200.0, 200.0);
		style20.Add(setter92);
		Setter setter93 = new Setter();
		setter93.Property = TemplatedControl.BackgroundProperty;
		setter93.Value = new ImmutableSolidColorBrush(16777215u);
		style20.Add(setter93);
		Setter setter94 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter95 = setter2;
		setter95.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value36 = staticResourceExtension36.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter95.Value = value36;
		context.PopParent();
		style20.Add(setter94);
		Setter setter96 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter97 = setter2;
		setter97.Property = TemplatedControl.ForegroundProperty;
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value37 = staticResourceExtension37.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter97.Value = value37;
		context.PopParent();
		style20.Add(setter96);
		Setter setter98 = new Setter();
		setter98.Property = TemplatedControl.FontWeightProperty;
		setter98.Value = FontWeight.DemiBold;
		style20.Add(setter98);
		context.PopParent();
		styles2.Add(item19);
		Style item20 = (style = new Style());
		context.PushParent(style);
		Style style21 = style;
		style21.Selector = ((Selector?)null).OfType(typeof(Button)).Class("secondary").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter99 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter100 = setter2;
		setter100.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value38 = staticResourceExtension38.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter100.Value = value38;
		context.PopParent();
		style21.Add(setter99);
		Setter setter101 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter102 = setter2;
		setter102.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value39 = staticResourceExtension39.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter102.Value = value39;
		context.PopParent();
		style21.Add(setter101);
		Setter setter103 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter104 = setter2;
		setter104.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value40 = staticResourceExtension40.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter104.Value = value40;
		context.PopParent();
		style21.Add(setter103);
		context.PopParent();
		styles2.Add(item20);
		Style item21 = (style = new Style());
		context.PushParent(style);
		Style style22 = style;
		style22.Selector = ((Selector?)null).OfType(typeof(Button)).Class("secondary").Class(":pressed")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter105 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter106 = setter2;
		setter106.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value41 = staticResourceExtension41.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter106.Value = value41;
		context.PopParent();
		style22.Add(setter105);
		Setter setter107 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter108 = setter2;
		setter108.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension("BrandPressedBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value42 = staticResourceExtension42.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter108.Value = value42;
		context.PopParent();
		style22.Add(setter107);
		context.PopParent();
		styles2.Add(item21);
		Style item22 = (style = new Style());
		context.PushParent(style);
		Style style23 = style;
		style23.Selector = ((Selector?)null).OfType(typeof(Button)).Class("secondary").Class(":disabled")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter109 = new Setter();
		setter109.Property = ContentPresenter.BackgroundProperty;
		setter109.Value = new ImmutableSolidColorBrush(16777215u);
		style23.Add(setter109);
		Setter setter110 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter111 = setter2;
		setter111.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value43 = staticResourceExtension43.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter111.Value = value43;
		context.PopParent();
		style23.Add(setter110);
		Setter setter112 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter113 = setter2;
		setter113.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension("FogBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value44 = staticResourceExtension44.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter113.Value = value44;
		context.PopParent();
		style23.Add(setter112);
		context.PopParent();
		styles2.Add(item22);
		Style item23 = (style = new Style());
		context.PushParent(style);
		Style style24 = style;
		style24.Selector = ((Selector?)null).OfType(typeof(Button)).Class("danger");
		Setter setter114 = new Setter();
		setter114.Property = TemplatedControl.CornerRadiusProperty;
		setter114.Value = new CornerRadius(200.0, 200.0, 200.0, 200.0);
		style24.Add(setter114);
		Setter setter115 = new Setter();
		setter115.Property = TemplatedControl.BackgroundProperty;
		setter115.Value = new ImmutableSolidColorBrush(16777215u);
		style24.Add(setter115);
		Setter setter116 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter117 = setter2;
		setter117.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension("DangerBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value45 = staticResourceExtension45.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter117.Value = value45;
		context.PopParent();
		style24.Add(setter116);
		Setter setter118 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter119 = setter2;
		setter119.Property = TemplatedControl.ForegroundProperty;
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension("DangerBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value46 = staticResourceExtension46.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter119.Value = value46;
		context.PopParent();
		style24.Add(setter118);
		Setter setter120 = new Setter();
		setter120.Property = TemplatedControl.FontWeightProperty;
		setter120.Value = FontWeight.DemiBold;
		style24.Add(setter120);
		context.PopParent();
		styles2.Add(item23);
		Style item24 = (style = new Style());
		context.PushParent(style);
		Style style25 = style;
		style25.Selector = ((Selector?)null).OfType(typeof(Button)).Class("danger").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter121 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter122 = setter2;
		setter122.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension("DangerWashBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value47 = staticResourceExtension47.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter122.Value = value47;
		context.PopParent();
		style25.Add(setter121);
		Setter setter123 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter124 = setter2;
		setter124.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension("DangerBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value48 = staticResourceExtension48.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter124.Value = value48;
		context.PopParent();
		style25.Add(setter123);
		Setter setter125 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter126 = setter2;
		setter126.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension("DangerBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value49 = staticResourceExtension49.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter126.Value = value49;
		context.PopParent();
		style25.Add(setter125);
		context.PopParent();
		styles2.Add(item24);
		Style item25 = (style = new Style());
		context.PushParent(style);
		Style style26 = style;
		style26.Selector = ((Selector?)null).OfType(typeof(Button)).Class("danger").Class(":pressed")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter127 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter128 = setter2;
		setter128.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension("DangerWashBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value50 = staticResourceExtension50.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter128.Value = value50;
		context.PopParent();
		style26.Add(setter127);
		Setter setter129 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter130 = setter2;
		setter130.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension("DangerBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value51 = staticResourceExtension51.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter130.Value = value51;
		context.PopParent();
		style26.Add(setter129);
		context.PopParent();
		styles2.Add(item25);
		Style item26 = (style = new Style());
		context.PushParent(style);
		Style style27 = style;
		style27.Selector = ((Selector?)null).OfType(typeof(Button)).Class("danger").Class(":disabled")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter131 = new Setter();
		setter131.Property = ContentPresenter.BackgroundProperty;
		setter131.Value = new ImmutableSolidColorBrush(16777215u);
		style27.Add(setter131);
		Setter setter132 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter133 = setter2;
		setter133.Property = ContentPresenter.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value52 = staticResourceExtension52.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter133.Value = value52;
		context.PopParent();
		style27.Add(setter132);
		Setter setter134 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter135 = setter2;
		setter135.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension("FogBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value53 = staticResourceExtension53.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter135.Value = value53;
		context.PopParent();
		style27.Add(setter134);
		context.PopParent();
		styles2.Add(item26);
		Style item27 = (style = new Style());
		context.PushParent(style);
		Style style28 = style;
		style28.Selector = ((Selector?)null).OfType(typeof(Button)).Class("link");
		Setter setter136 = new Setter();
		setter136.Property = TemplatedControl.BackgroundProperty;
		setter136.Value = new ImmutableSolidColorBrush(16777215u);
		style28.Add(setter136);
		Setter setter137 = new Setter();
		setter137.Property = TemplatedControl.BorderThicknessProperty;
		setter137.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style28.Add(setter137);
		Setter setter138 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter139 = setter2;
		setter139.Property = TemplatedControl.ForegroundProperty;
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension("BrandBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value54 = staticResourceExtension54.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter139.Value = value54;
		context.PopParent();
		style28.Add(setter138);
		context.PopParent();
		styles2.Add(item27);
		Style item28 = (style = new Style());
		context.PushParent(style);
		Style style29 = style;
		style29.Selector = ((Selector?)null).OfType(typeof(Button)).Class("link").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter140 = new Setter();
		setter140.Property = ContentPresenter.BackgroundProperty;
		setter140.Value = new ImmutableSolidColorBrush(16777215u);
		style29.Add(setter140);
		Setter setter141 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter142 = setter2;
		setter142.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension("BrandHoverBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value55 = staticResourceExtension55.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter142.Value = value55;
		context.PopParent();
		style29.Add(setter141);
		context.PopParent();
		styles2.Add(item28);
		Style item29 = (style = new Style());
		context.PushParent(style);
		Style style30 = style;
		style30.Selector = ((Selector?)null).OfType(typeof(TextBox));
		Setter setter143 = new Setter();
		setter143.Property = TemplatedControl.CornerRadiusProperty;
		setter143.Value = new CornerRadius(4.0, 4.0, 4.0, 4.0);
		style30.Add(setter143);
		Setter setter144 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter145 = setter2;
		setter145.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value56 = staticResourceExtension56.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter145.Value = value56;
		context.PopParent();
		style30.Add(setter144);
		Setter setter146 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter147 = setter2;
		setter147.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value57 = staticResourceExtension57.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter147.Value = value57;
		context.PopParent();
		style30.Add(setter146);
		Setter setter148 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter149 = setter2;
		setter149.Property = TemplatedControl.ForegroundProperty;
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension("InkBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value58 = staticResourceExtension58.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter149.Value = value58;
		context.PopParent();
		style30.Add(setter148);
		context.PopParent();
		styles2.Add(item29);
		Style item30 = (style = new Style());
		context.PushParent(style);
		Style style31 = style;
		style31.Selector = ((Selector?)null).OfType(typeof(ComboBox));
		Setter setter150 = new Setter();
		setter150.Property = TemplatedControl.CornerRadiusProperty;
		setter150.Value = new CornerRadius(4.0, 4.0, 4.0, 4.0);
		style31.Add(setter150);
		Setter setter151 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter152 = setter2;
		setter152.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value59 = staticResourceExtension59.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter152.Value = value59;
		context.PopParent();
		style31.Add(setter151);
		Setter setter153 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter154 = setter2;
		setter154.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value60 = staticResourceExtension60.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter154.Value = value60;
		context.PopParent();
		style31.Add(setter153);
		context.PopParent();
		styles2.Add(item30);
		Style item31 = (style = new Style());
		context.PushParent(style);
		Style style32 = style;
		style32.Selector = ((Selector?)null).OfType(typeof(CalendarDatePicker));
		Setter setter155 = new Setter();
		setter155.Property = TemplatedControl.CornerRadiusProperty;
		setter155.Value = new CornerRadius(4.0, 4.0, 4.0, 4.0);
		style32.Add(setter155);
		Setter setter156 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter157 = setter2;
		setter157.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value61 = staticResourceExtension61.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter157.Value = value61;
		context.PopParent();
		style32.Add(setter156);
		Setter setter158 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter159 = setter2;
		setter159.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value62 = staticResourceExtension62.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter159.Value = value62;
		context.PopParent();
		style32.Add(setter158);
		context.PopParent();
		styles2.Add(item31);
		Style item32 = (style = new Style());
		context.PushParent(style);
		Style style33 = style;
		style33.Selector = ((Selector?)null).OfType(typeof(AutoCompleteBox));
		Setter setter160 = new Setter();
		setter160.Property = TemplatedControl.CornerRadiusProperty;
		setter160.Value = new CornerRadius(4.0, 4.0, 4.0, 4.0);
		style33.Add(setter160);
		Setter setter161 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter162 = setter2;
		setter162.Property = TemplatedControl.BorderBrushProperty;
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension("MistBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value63 = staticResourceExtension63.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter162.Value = value63;
		context.PopParent();
		style33.Add(setter161);
		Setter setter163 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter164 = setter2;
		setter164.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value64 = staticResourceExtension64.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter164.Value = value64;
		context.PopParent();
		style33.Add(setter163);
		context.PopParent();
		styles2.Add(item32);
		Style item33 = (style = new Style());
		context.PushParent(style);
		Style style34 = style;
		style34.Selector = ((Selector?)null).OfType(typeof(ListBox));
		Setter setter165 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter166 = setter2;
		setter166.Property = TemplatedControl.BackgroundProperty;
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension("PaperBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value65 = staticResourceExtension65.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter166.Value = value65;
		context.PopParent();
		style34.Add(setter165);
		context.PopParent();
		styles2.Add(item33);
		Style item34 = (style = new Style());
		context.PushParent(style);
		Style style35 = style;
		style35.Selector = ((Selector?)null).OfType(typeof(ListBoxItem)).Class(":pointerover").Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter167 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter168 = setter2;
		setter168.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension("CanvasBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value66 = staticResourceExtension66.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter168.Value = value66;
		context.PopParent();
		style35.Add(setter167);
		context.PopParent();
		styles2.Add(item34);
		Style item35 = (style = new Style());
		context.PushParent(style);
		Style style36 = style;
		style36.Selector = ((Selector?)null).OfType(typeof(ListBoxItem)).Class(":selected").Template()
			.OfType(typeof(ContentPresenter))
			.Name("PART_ContentPresenter");
		Setter setter169 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter170 = setter2;
		setter170.Property = ContentPresenter.BackgroundProperty;
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension("LilacBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value67 = staticResourceExtension67.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter170.Value = value67;
		context.PopParent();
		style36.Add(setter169);
		Setter setter171 = (setter2 = new Setter());
		context.PushParent(setter2);
		Setter setter172 = setter2;
		setter172.Property = ContentPresenter.ForegroundProperty;
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension("InkBrush");
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		object? value68 = staticResourceExtension68.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter172.Value = value68;
		context.PopParent();
		style36.Add(setter171);
		context.PopParent();
		styles2.Add(item35);
		Style style37 = new Style();
		style37.Selector = ((Selector?)null).OfType(typeof(TabItem));
		Setter setter173 = new Setter();
		setter173.Property = TemplatedControl.FontSizeProperty;
		setter173.Value = 16.0;
		style37.Add(setter173);
		Setter setter174 = new Setter();
		setter174.Property = TemplatedControl.FontWeightProperty;
		setter174.Value = FontWeight.DemiBold;
		style37.Add(setter174);
		Setter setter175 = new Setter();
		setter175.Property = Layoutable.MinHeightProperty;
		setter175.Value = 40.0;
		style37.Add(setter175);
		styles2.Add(style37);
		context.PopParent();
		if (styles is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	public static Styles Build_003A_002FTheme_002Eaxaml(IServiceProvider P_0)
	{
		Styles styles = new Styles();
		Populate_003A_002FTheme_002Eaxaml(P_0, styles);
		return styles;
	}
}
