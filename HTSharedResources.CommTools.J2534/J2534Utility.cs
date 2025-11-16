using System;
using Microsoft.Win32;

namespace HTSharedResources.CommTools.J2534;

public static class J2534Utility
{
	public static void DisableLogging()
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\PassThruSupport.04.04", writable: false);
		if (registryKey == null)
		{
			registryKey = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\PassThruSupport.04.04", writable: false);
			if (registryKey == null)
			{
				throw new Exception("Unable to locate DiCE unit.");
			}
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		foreach (string name in subKeyNames)
		{
			J2534Device j2534Device = new J2534Device();
			RegistryKey registryKey2 = registryKey.OpenSubKey(name, writable: true);
			if (registryKey2 == null)
			{
				continue;
			}
			j2534Device.Vendor = (string)registryKey2.GetValue("Vendor", "");
			j2534Device.Name = (string)registryKey2.GetValue("Name", "");
			if (j2534Device.IsDiCECompatible)
			{
				if (!string.IsNullOrWhiteSpace((string)registryKey2.GetValue("LogFile", "")))
				{
					registryKey2.SetValue("LogFile", "");
				}
				if ((int)registryKey2.GetValue("LogLevel", 0) != 0)
				{
					registryKey2.SetValue("LogLevel", 0);
				}
			}
		}
	}
}
