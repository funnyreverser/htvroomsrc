using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HTSharedResources.CommTools;

namespace HTSharedResources.FlashProtocols;

public class FlashBlockContainer
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private byte[] byte_0;

	[CompilerGenerated]
	private List<CANPacket> list_0;

	public uint StartAddress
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

	public uint Size
	{
		[CompilerGenerated]
		get
		{
			return uint_1;
		}
		[CompilerGenerated]
		set
		{
			uint_1 = value;
		}
	}

	public byte[] Data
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

	public List<CANPacket> FlashPacketList
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}
}
