using System;
using System.IO;
using System.Text.Json;

namespace CBT.Shared.Config;

public static class JsonConfigFile
{
	public static T Load<T>(string fileName) where T : new()
	{
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, fileName);
			if (!File.Exists(path))
			{
				return new T();
			}
			T val = JsonSerializer.Deserialize<T>(File.ReadAllText(path), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true,
				ReadCommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			});
			return (val != null) ? val : new T();
		}
		catch
		{
			return new T();
		}
	}
}
