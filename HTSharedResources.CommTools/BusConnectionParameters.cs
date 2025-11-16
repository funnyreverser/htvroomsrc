using System.Runtime.CompilerServices;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.CommTools;

public class BusConnectionParameters
{
	[CompilerGenerated]
	private PROTOCOL_TYPE protocol_TYPE_0;

	[CompilerGenerated]
	private BAUD_RATE baud_RATE_0;

	[CompilerGenerated]
	private CAN_FLAGS can_FLAGS_0;

	public PROTOCOL_TYPE Protocol
	{
		[CompilerGenerated]
		get
		{
			return protocol_TYPE_0;
		}
		[CompilerGenerated]
		set
		{
			protocol_TYPE_0 = value;
		}
	}

	public BAUD_RATE ConnectionSpeed
	{
		[CompilerGenerated]
		get
		{
			return baud_RATE_0;
		}
		[CompilerGenerated]
		set
		{
			baud_RATE_0 = value;
		}
	}

	public CAN_FLAGS Flags
	{
		[CompilerGenerated]
		get
		{
			return can_FLAGS_0;
		}
		[CompilerGenerated]
		set
		{
			can_FLAGS_0 = value;
		}
	}
}
