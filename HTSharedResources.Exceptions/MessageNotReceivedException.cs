using System;
using HTSharedResources.CommTools;

namespace HTSharedResources.Exceptions;

public class MessageNotReceivedException : Exception
{
	public CANPacket p;

	public MessageNotReceivedException()
	{
	}

	public MessageNotReceivedException(CANPacket canpacket_0)
	{
		p = canpacket_0;
	}

	public override string ToString()
	{
		if (p != null)
		{
			return base.ToString() + "\r\nMessage: " + p.ToString();
		}
		return base.ToString();
	}
}
