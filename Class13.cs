using System.Reflection;
using System.Windows.Forms;

internal static class Class13
{
	internal static string smethod_0(Assembly assembly)
	{
		if (assembly == typeof(Class13).Assembly)
		{
			return Application.ExecutablePath;
		}
		return assembly.Location;
	}
}
