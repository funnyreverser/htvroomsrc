using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace HTSharedResources.CommTools.J2534;

public static class J2534Detect
{
	public static List<J2534Device> ListDevices()
	{
		List<J2534Device> list_0 = new List<J2534Device>();
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\PassThruSupport.04.04", writable: false);
		if (registryKey == null)
		{
			registryKey = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\PassThruSupport.04.04", writable: false);
			if (registryKey == null)
			{
				return list_0;
			}
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		foreach (string name in subKeyNames)
		{
			J2534Device j2534Device_0 = new J2534Device();
			RegistryKey registryKey2 = registryKey.OpenSubKey(name, writable: true);
			if (registryKey2 == null)
			{
				continue;
			}
			j2534Device_0.Vendor = (string)registryKey2.GetValue("Vendor", "");
			j2534Device_0.Name = (string)registryKey2.GetValue("Name", "");
			j2534Device_0.ConfigApplication = (string)registryKey2.GetValue("ConfigApplication", "");
			j2534Device_0.FunctionLibrary = (string)registryKey2.GetValue("FunctionLibrary", "");
			if (j2534Device_0.IsDiCECompatible)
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
			j2534Device_0.CANChannels = (int)registryKey2.GetValue("CAN", 0);
			j2534Device_0.ISO15765Channels = (int)registryKey2.GetValue("ISO15765", 0);
			j2534Device_0.J1850PWMChannels = (int)registryKey2.GetValue("J1850PWM", 0);
			j2534Device_0.J1850VPWChannels = (int)registryKey2.GetValue("J1850VPW", 0);
			j2534Device_0.ISO9141Channels = (int)registryKey2.GetValue("ISO9141", 0);
			j2534Device_0.ISO14230Channels = (int)registryKey2.GetValue("ISO14230", 0);
			j2534Device_0.SCI_A_ENGINEChannels = (int)registryKey2.GetValue("SCI_A_ENGINE", 0);
			j2534Device_0.SCI_A_TRANSChannels = (int)registryKey2.GetValue("SCI_A_TRANS", 0);
			j2534Device_0.SCI_B_ENGINEChannels = (int)registryKey2.GetValue("SCI_B_ENGINE", 0);
			j2534Device_0.SCI_B_TRANSChannels = (int)registryKey2.GetValue("SCI_B_TRANS", 0);
			if (j2534Device_0.IsDiCECompatible)
			{
				Array.ForEach(j2534Device_0.Name.Split(' '), delegate(string s)
				{
					J2534Device j2534Device = j2534Device_0.ShallowCopy();
					j2534Device.Name = s.Trim();
					list_0.Add(j2534Device);
				});
			}
			else
			{
				list_0.Add(j2534Device_0);
			}
		}
		return list_0;
	}
}
