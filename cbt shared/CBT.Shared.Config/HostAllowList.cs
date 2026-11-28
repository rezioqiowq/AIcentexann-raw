using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CBT.Shared.Config;

public static class HostAllowList
{
	private static readonly Regex PatternRegex = new Regex("^(\\*\\.)?([a-z0-9-]+\\.)+[a-z]{2,}$", RegexOptions.Compiled);

	public static bool IsValidPattern(string pattern)
	{
		return PatternRegex.IsMatch(pattern.Trim().ToLowerInvariant());
	}

	public static List<string> Parse(string text)
	{
		return (from p in text.Split(new char[5] { '\r', '\n', ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
			select p.Trim().ToLowerInvariant() into p
			where p.Length > 0
			select p).Distinct().ToList();
	}

	public static bool IsAllowed(Uri uri, IEnumerable<string> patterns, Uri? examUrl = null)
	{
		if (uri.Scheme == "about")
		{
			return true;
		}
		if (uri.Scheme != Uri.UriSchemeHttps)
		{
			return false;
		}
		string host = uri.Host.ToLowerInvariant();
		if (examUrl != null && host == examUrl.Host.ToLowerInvariant())
		{
			return true;
		}
		return patterns.Any((string raw) =>
		{
			string text = raw.Trim().ToLowerInvariant();
			return text.StartsWith("*.") ? (host == text.Substring(2) || host.EndsWith(text.Substring(1))) : (host == text);
		});
	}
}
