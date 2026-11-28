using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media;

namespace CompiledAvaloniaXaml;

[CompilerGenerated]
internal class XamlDynamicSetters
{
	public static void _003C_003EXamlDynamicSetter_1(StyledElement P_0, CompiledBinding P_1)
	{
		if (P_1 != null)
		{
			BindingBase binding = P_1;
			P_0.Bind(StyledElement.DataContextProperty, binding);
		}
		else
		{
			P_0.DataContext = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_2(TextBlock P_0, object P_1)
	{
		if (P_1 is UnsetValueType)
		{
			P_0.SetValue(TextBlock.ForegroundProperty, AvaloniaProperty.UnsetValue);
			return;
		}
		if (P_1 is BindingBase)
		{
			BindingBase binding = (BindingBase)P_1;
			P_0.Bind(TextBlock.ForegroundProperty, binding);
			return;
		}
		if (P_1 is IBrush)
		{
			P_0.Foreground = (IBrush?)P_1;
			return;
		}
		if (P_1 == null)
		{
			P_0.Foreground = (IBrush?)P_1;
			return;
		}
		throw new InvalidCastException();
	}

	public static void _003C_003EXamlDynamicSetter_3(ContentControl P_0, CompiledBinding P_1)
	{
		if (P_1 != null)
		{
			BindingBase binding = P_1;
			P_0.Bind(ContentControl.ContentProperty, binding);
		}
		else
		{
			P_0.Content = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_4(Border P_0, object P_1)
	{
		if (P_1 is UnsetValueType)
		{
			P_0.SetValue(Border.BackgroundProperty, AvaloniaProperty.UnsetValue);
			return;
		}
		if (P_1 is BindingBase)
		{
			BindingBase binding = (BindingBase)P_1;
			P_0.Bind(Border.BackgroundProperty, binding);
			return;
		}
		if (P_1 is IBrush)
		{
			P_0.Background = (IBrush?)P_1;
			return;
		}
		if (P_1 == null)
		{
			P_0.Background = (IBrush?)P_1;
			return;
		}
		throw new InvalidCastException();
	}

	public static void _003C_003EXamlDynamicSetter_5(Border P_0, object P_1)
	{
		if (P_1 is UnsetValueType)
		{
			P_0.SetValue(Border.BorderBrushProperty, AvaloniaProperty.UnsetValue);
			return;
		}
		if (P_1 is BindingBase)
		{
			BindingBase binding = (BindingBase)P_1;
			P_0.Bind(Border.BorderBrushProperty, binding);
			return;
		}
		if (P_1 is IBrush)
		{
			P_0.BorderBrush = (IBrush?)P_1;
			return;
		}
		if (P_1 == null)
		{
			P_0.BorderBrush = (IBrush?)P_1;
			return;
		}
		throw new InvalidCastException();
	}

	public static void _003C_003EXamlDynamicSetter_6(SelectingItemsControl P_0, CompiledBinding P_1)
	{
		if (P_1 != null)
		{
			BindingBase binding = P_1;
			P_0.Bind(SelectingItemsControl.SelectedItemProperty, binding);
		}
		else
		{
			P_0.SelectedItem = P_1;
		}
	}
}
