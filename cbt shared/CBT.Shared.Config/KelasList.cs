using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CBT.Shared.Config;

public static class KelasList
{
	public static readonly string[] Tingkat = new string[3] { "X", "XI", "XII" };

	public const int RombelPerTingkat = 12;

	private static readonly Regex Pattern = new Regex("^(?:KELAS\\s*)?(XII|XI|X|10|11|12)\\s*[-./ ]?\\s*0*(\\d{1,2})$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	public const string FormatHint = "Kelas harus X-1 s.d. X-12, XI-1 s.d. XI-12, atau XII-1 s.d. XII-12.";

	public static IReadOnlyList<string> All { get; } = Tingkat.SelectMany((string t) => from n in Enumerable.Range(1, 12)
		select $"{t}-{n}").ToList();

	public static string? Normalize(string? input)
	{
		if (string.IsNullOrWhiteSpace(input))
		{
			return null;
		}
		Match match = Pattern.Match(input.Trim());
		if (!match.Success)
		{
			return null;
		}
		string text = match.Groups[1].Value.ToUpperInvariant();
		string value = text switch
		{
			"10" => "X", 
			"11" => "XI", 
			"12" => "XII", 
			_ => text, 
		};
		int num = int.Parse(match.Groups[2].Value);
		if (num < 1 || num > 12)
		{
			return null;
		}
		return $"{value}-{num}";
	}

	public static string? TingkatOf(string? kelas)
	{
		string text = Normalize(kelas);
		return text?.Substring(0, text.IndexOf('-'));
	}

	public static int SortKey(string kelas)
	{
		for (int i = 0; i < All.Count; i++)
		{
			if (All[i] == kelas)
			{
				return i;
			}
		}
		return int.MaxValue;
	}
}
