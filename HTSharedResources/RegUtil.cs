using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace HTSharedResources;

public class RegUtil
{
	private static readonly RegistryKey registryKey_0;

	private static readonly RegistryKey registryKey_1;

	public static bool SetValue(string string_0, object object_0)
	{
		bool result = true;
		try
		{
			using RegistryKey registryKey = registryKey_1.CreateSubKey(Application.ProductName);
			registryKey.SetValue(string_0, object_0);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static object GetValue(string string_0)
	{
		object result = null;
		try
		{
			using RegistryKey registryKey = registryKey_1.CreateSubKey(Application.ProductName);
			result = registryKey.GetValue(string_0);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			result = null;
		}
		return result;
	}

	public static bool DeleteValue(string string_0)
	{
		bool result = true;
		try
		{
			using RegistryKey registryKey = registryKey_1.CreateSubKey(Application.ProductName);
			registryKey.DeleteValue(string_0);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	static RegUtil()
	{
		registryKey_0 = Registry.CurrentUser.CreateSubKey("Software");
		registryKey_1 = registryKey_0.CreateSubKey(Application.CompanyName);
	}
}
