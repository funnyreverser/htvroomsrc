using System.Runtime.CompilerServices;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.CommTools;

public class FilterParameters
{
	[CompilerGenerated]
	private PASSTHRU_MSG passthru_MSG_0;

	[CompilerGenerated]
	private PASSTHRU_MSG passthru_MSG_1;

	[CompilerGenerated]
	private PASSTHRU_MSG passthru_MSG_2;

	[CompilerGenerated]
	private J2534Proxy.FILTER_TYPE filter_TYPE_0;

	public PASSTHRU_MSG MaskMessage
	{
		[CompilerGenerated]
		get
		{
			return passthru_MSG_0;
		}
		[CompilerGenerated]
		set
		{
			passthru_MSG_0 = value;
		}
	}

	public PASSTHRU_MSG PatternMessage
	{
		[CompilerGenerated]
		get
		{
			return passthru_MSG_1;
		}
		[CompilerGenerated]
		set
		{
			passthru_MSG_1 = value;
		}
	}

	public PASSTHRU_MSG FlowMessage
	{
		[CompilerGenerated]
		get
		{
			return passthru_MSG_2;
		}
		[CompilerGenerated]
		set
		{
			passthru_MSG_2 = value;
		}
	}

	public J2534Proxy.FILTER_TYPE FilterType
	{
		[CompilerGenerated]
		get
		{
			return filter_TYPE_0;
		}
		[CompilerGenerated]
		set
		{
			filter_TYPE_0 = value;
		}
	}
}
