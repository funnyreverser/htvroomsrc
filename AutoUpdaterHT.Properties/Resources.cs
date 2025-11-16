using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace AutoUpdaterHT.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
internal class Resources
{
	private static ResourceManager resourceManager_0;

	private static CultureInfo cultureInfo_0;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceManager_0 == null)
			{
				resourceManager_0 = new ResourceManager("AutoUpdaterHT.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceManager_0;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return cultureInfo_0;
		}
		set
		{
			cultureInfo_0 = value;
		}
	}

	internal static Bitmap download_32 => (Bitmap)ResourceManager.GetObject("download_32", cultureInfo_0);

	internal static Bitmap hand_point => (Bitmap)ResourceManager.GetObject("hand_point", cultureInfo_0);

	internal static Bitmap update => (Bitmap)ResourceManager.GetObject("update", cultureInfo_0);

	internal static byte[] ZipExtractor => (byte[])ResourceManager.GetObject("ZipExtractor", cultureInfo_0);

	internal static string ZipExtractor_exe => ResourceManager.GetString("ZipExtractor_exe", cultureInfo_0);

	internal Resources()
	{
	}
}
