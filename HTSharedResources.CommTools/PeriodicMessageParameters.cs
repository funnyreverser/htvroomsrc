using System;
using System.Runtime.CompilerServices;
using HT.CC;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.CommTools;

public class PeriodicMessageParameters : IEquatable<PeriodicMessageParameters>
{
	[CompilerGenerated]
	private PASSTHRU_MSG passthru_MSG_0;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private ChannelReference channelReference_0;

	public PASSTHRU_MSG PeriodicMessage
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

	public uint Interval
	{
		[CompilerGenerated]
		get
		{
			return uint_0;
		}
		[CompilerGenerated]
		set
		{
			uint_0 = value;
		}
	}

	public ChannelReference ChannelReference
	{
		[CompilerGenerated]
		get
		{
			return channelReference_0;
		}
		[CompilerGenerated]
		set
		{
			channelReference_0 = value;
		}
	}

	public bool Equals(PeriodicMessageParameters other)
	{
		if (HTUtils.CheckEqual(PeriodicMessage.Data, other.PeriodicMessage.Data))
		{
			return ChannelReference.Equals(other.ChannelReference);
		}
		return false;
	}
}
