using System;

namespace HTSharedResources.FlashProtocols.Volvo;

public class VolvoVINFormat
{
	private static readonly string[] string_0;

	public static string FindVINInString(string string_1)
	{
		string result = "";
		for (int i = 0; i < string_0.Length; i++)
		{
			try
			{
				result = string_1.Substring(string_1.IndexOf(string_0[i]), 17);
			}
			catch (Exception)
			{
				result = "";
				continue;
			}
			break;
		}
		return result;
	}

	static VolvoVINFormat()
	{
		string_0 = new string[3] { "YV", "LV", "PN" };
	}
}
