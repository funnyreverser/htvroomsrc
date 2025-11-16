using System;

namespace HTSharedResources.CommTools;

public class ChannelReference : IComparable<ChannelReference>, IEquatable<ChannelReference>
{
	public uint RawReference;

	public BusConnectionParameters BusParams;

	public int CompareTo(ChannelReference other)
	{
		return RawReference.CompareTo(other.RawReference);
	}

	public bool Equals(ChannelReference other)
	{
		return RawReference == other.RawReference;
	}
}
