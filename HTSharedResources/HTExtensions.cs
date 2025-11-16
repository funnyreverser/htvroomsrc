using System;
using System.Collections.Generic;

namespace HTSharedResources;

public static class HTExtensions
{
	public static IEnumerable<string> SplitInParts(this string string_0, int int_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("s");
		}
		if (int_0 <= 0)
		{
			throw new ArgumentException("Part length has to be positive.", "partLength");
		}
		for (int i = 0; i < string_0.Length; i += int_0)
		{
			yield return string_0.Substring(i, Math.Min(int_0, string_0.Length - i));
		}
	}
}
