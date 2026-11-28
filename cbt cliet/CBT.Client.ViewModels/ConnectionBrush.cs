using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace CBT.Client.ViewModels;

public sealed class ConnectionBrush : IValueConverter
{
	public static readonly ConnectionBrush Instance = new ConnectionBrush();

	private static readonly IBrush Connected = new SolidColorBrush(Color.Parse("#586380"));

	private static readonly IBrush Disconnected = new SolidColorBrush(Color.Parse("#c62828"));

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (!(value is bool) || !(bool)value)
		{
			return Disconnected;
		}
		return Connected;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
