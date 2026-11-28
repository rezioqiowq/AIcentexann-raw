using System.Collections.Generic;
using System.Text;

namespace CBT.Shared.Csv;

public static class CsvParser
{
	public static List<string[]> Parse(string text)
	{
		List<string[]> list = new List<string[]>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		text = text.TrimStart('\ufeff');
		char c = DetectDelimiter(text);
		List<string> list2 = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < text.Length; i++)
		{
			char c2 = text[i];
			if (flag)
			{
				if (c2 == '"')
				{
					if (i + 1 < text.Length && text[i + 1] == '"')
					{
						stringBuilder.Append('"');
						i++;
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					stringBuilder.Append(c2);
				}
			}
			else if (c2 == '"')
			{
				flag = true;
			}
			else if (c2 == c)
			{
				list2.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			else if (c2 == '\r' || c2 == '\n')
			{
				if (c2 == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
				{
					i++;
				}
				list2.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				AddRow(list, list2);
				list2 = new List<string>();
			}
			else
			{
				stringBuilder.Append(c2);
			}
		}
		list2.Add(stringBuilder.ToString());
		AddRow(list, list2);
		return list;
	}

	private static void AddRow(List<string[]> rows, List<string> fields)
	{
		if (!fields.TrueForAll(string.IsNullOrWhiteSpace))
		{
			rows.Add(fields.ConvertAll((string f) => f.Trim()).ToArray());
		}
	}

	private static char DetectDelimiter(string text)
	{
		int num = text.IndexOfAny(new char[2] { '\r', '\n' });
		string text2 = ((num < 0) ? text : text.Substring(0, num));
		int num2 = 0;
		int num3 = 0;
		string text3 = text2;
		for (int i = 0; i < text3.Length; i++)
		{
			switch (text3[i])
			{
			case ',':
				num2++;
				break;
			case ';':
				num3++;
				break;
			}
		}
		if (num3 <= num2)
		{
			return ',';
		}
		return ';';
	}
}
