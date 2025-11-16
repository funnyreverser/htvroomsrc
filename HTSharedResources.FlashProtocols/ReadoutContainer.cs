using System.Runtime.CompilerServices;

namespace HTSharedResources.FlashProtocols;

public class ReadoutContainer
{
	[CompilerGenerated]
	private byte[] byte_0;

	[CompilerGenerated]
	private byte[] byte_1;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private ECUInfo ecuinfo_0;

	public byte[] FlashData
	{
		[CompilerGenerated]
		get
		{
			return byte_0;
		}
		[CompilerGenerated]
		set
		{
			byte_0 = value;
		}
	}

	public byte[] RamData
	{
		[CompilerGenerated]
		get
		{
			return byte_1;
		}
		[CompilerGenerated]
		set
		{
			byte_1 = value;
		}
	}

	public string ModuleType
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public ECUInfo EcuInfo
	{
		[CompilerGenerated]
		get
		{
			return ecuinfo_0;
		}
		[CompilerGenerated]
		set
		{
			ecuinfo_0 = value;
		}
	}
}
