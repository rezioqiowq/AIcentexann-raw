using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using CBT.Client.ViewModels;

namespace CBT.Client;

public class ViewLocator : IDataTemplate, ITemplate<object?, Control?>
{
	public Control? Build(object? data)
	{
		if (data == null)
		{
			return null;
		}
		string text = data.GetType().FullName.Replace("ViewModel", "View", StringComparison.Ordinal);
		Type type = Type.GetType(text);
		if (type != null)
		{
			Control control = (Control)Activator.CreateInstance(type);
			control.DataContext = data;
			return control;
		}
		return new TextBlock
		{
			Text = "Not Found: " + text
		};
	}

	public bool Match(object? data)
	{
		return data is ViewModelBase;
	}
}
