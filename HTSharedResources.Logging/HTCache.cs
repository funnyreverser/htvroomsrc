using System;
using System.IO;
using HT.CC;
using HT.CC.Logging;

namespace HTSharedResources.Logging;

public static class HTCache
{
	private static readonly string string_0;

	private static readonly string string_1;

	public static void CacheParameters(ECUParameters ecuparameters_0, LoggingParameters loggingParameters_0)
	{
		if (DateTime.Compare(DateTime.Now, loggingParameters_0.ExpDate) < 0)
		{
			ClearCachedParameters();
			ecuparameters_0.expDate = DateTime.Now.AddDays(7.0);
			string tempFileName = Path.GetTempFileName();
			RegUtil.SetValue("EPCK", tempFileName);
			byte[] inArray = HTUtils.smethod_3(HTUtils.Compress(ecuparameters_0.GetByteArr()), Convert.FromBase64String(string_0), Convert.FromBase64String(string_1));
			File.WriteAllText(tempFileName, Convert.ToBase64String(inArray));
		}
		else
		{
			ClearCachedParameters();
		}
	}

	public static void ClearCachedParameters()
	{
		string text = (string)(RegUtil.GetValue("EPCK") ?? "");
		if (!string.IsNullOrWhiteSpace(text))
		{
			try
			{
				File.Delete(text);
			}
			catch
			{
			}
		}
		RegUtil.DeleteValue("EPCK");
	}

	public static ECUParameters GetCachedParameters()
	{
		ECUParameters eCUParameters = ECUParameters.ReadStream(new MemoryStream(HTUtils.Decompress(HTUtils.smethod_4(Convert.FromBase64String(File.ReadAllText((string)RegUtil.GetValue("EPCK"))), Convert.FromBase64String(string_0), Convert.FromBase64String(string_1)))));
		if (DateTime.Compare(DateTime.Now, eCUParameters.expDate) < 0)
		{
			return eCUParameters;
		}
		ClearCachedParameters();
		return null;
	}

	static HTCache()
	{
		string_0 = "AIfc+ExEf5kmBhPvSlgXSF9ZxXYIhAPLgDxFkayfWFU=";
		string_1 = "/aaeNQrZhNkRKh14vYTSbQ==";
	}
}
