using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.CommTools;

public class CANPacket
{
	[CompilerGenerated]
	private byte[] byte_0;

	private PROTOCOL_TYPE protocol_TYPE_0;

	public byte[] data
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

	public CANPacket(byte[] byte_1, int int_0, PROTOCOL_TYPE protocol_TYPE_1)
	{
		byte[] array = new byte[4];
		array[3] = (byte)int_0;
		array[2] = (byte)(int_0 >> 8);
		array[1] = (byte)(int_0 >> 16);
		array[0] = (byte)(int_0 >> 24);
		method_0(byte_1, array);
		protocol_TYPE_0 = protocol_TYPE_1;
	}

	public CANPacket(byte[] byte_1, byte[] byte_2)
	{
		method_0(byte_1, byte_2);
	}

	public CANPacket(byte[] byte_1, byte[] byte_2, PROTOCOL_TYPE protocol_TYPE_1)
	{
		method_0(byte_1, byte_2);
		protocol_TYPE_0 = protocol_TYPE_1;
	}

	private void method_0(byte[] byte_1, byte[] byte_2)
	{
		data = new byte[byte_1.Length + byte_2.Length];
		byte_2.CopyTo(data, 0);
		byte_1.CopyTo(data, 4);
		protocol_TYPE_0 = PROTOCOL_TYPE.ISO15765;
	}

	public CANPacket(CANPacket canpacket_0)
	{
		data = new byte[canpacket_0.data.Length];
		canpacket_0.data.CopyTo(data, 0);
		protocol_TYPE_0 = canpacket_0.protocol_TYPE_0;
	}

	public CANPacket(PASSTHRU_MSG passthru_MSG_0)
	{
		data = new byte[passthru_MSG_0.DataSize];
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = passthru_MSG_0.Data[i];
		}
		protocol_TYPE_0 = passthru_MSG_0.ProtocolID;
	}

	public CANPacket(List<CANPacket> list_0)
	{
		if (list_0.Count < 1)
		{
			throw new Exception();
		}
		byte[] array = new byte[4 + list_0.Count * (list_0[0].data.Length - 4)];
		for (int i = 0; i < 4; i++)
		{
			array[i] = list_0[0].data[i];
		}
		Queue<CANPacket> queue = new Queue<CANPacket>(list_0);
		int num = 4;
		while (queue.Count > 0)
		{
			byte[] array2 = queue.Dequeue().data;
			for (int j = 4; j < array2.Length; j++)
			{
				array[num++] = array2[j];
			}
		}
		data = array;
		protocol_TYPE_0 = list_0[0].protocol_TYPE_0;
	}

	public uint GetEID()
	{
		byte[] array = new byte[4];
		Array.Copy(data, array, 4);
		Array.Reverse(array);
		return BitConverter.ToUInt32(array, 0);
	}

	public void SetEID(int int_0)
	{
		byte[] array = new byte[4];
		array[3] = (byte)int_0;
		array[2] = (byte)(int_0 >> 8);
		array[1] = (byte)(int_0 >> 16);
		array[0] = (byte)(int_0 >> 24);
		array.CopyTo(data, 0);
	}

	public PASSTHRU_MSG getPassThruMsg(CAN_FLAGS can_FLAGS_0)
	{
		PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
		{
			DataSize = (uint)data.Length,
			ProtocolID = protocol_TYPE_0,
			TxFlags = (uint)can_FLAGS_0
		};
		if (data.Length > 4128)
		{
			throw new Exception0();
		}
		data.CopyTo(pASSTHRU_MSG.Data, 0);
		return pASSTHRU_MSG;
	}

	public J2534Message getJ2534Msgs(CAN_FLAGS can_FLAGS_0)
	{
		PASSTHRU_MSG[] array = new PASSTHRU_MSG[data.Length / 4100 + 1];
		J2534Message j2534Message = new J2534Message(Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * array.Length), array.Length, array.Length + 1);
		int num = 0;
		int num2 = 4;
		while (num2 < data.Length)
		{
			byte[] array2 = new byte[4128];
			int num3 = num;
			array[num3] = new PASSTHRU_MSG
			{
				ProtocolID = protocol_TYPE_0,
				TxFlags = (uint)can_FLAGS_0
			};
			int num4 = 0;
			for (int i = 0; i < 4; i++)
			{
				array2[i] = data[i];
			}
			for (int j = 4; j < Math.Min(4100, data.Length); j++)
			{
				array2[j] = data[num2++];
				if (num2 == data.Length)
				{
					j++;
					num4 = j + (j - 4) % 8;
					break;
				}
			}
			array[num3].Data = array2;
			array[num3].DataSize = (uint)((data.Length <= 4100 || num4 == 0) ? Math.Min(4100, data.Length) : num4);
			j2534Message[num3] = array[num3];
			num++;
		}
		return j2534Message;
	}

	public override string ToString()
	{
		string text = "";
		for (int i = 0; i < data.Length; i++)
		{
			text = text + "0x" + $"{data[i]:X}" + " ";
		}
		return text;
	}

	public void setProtocolType(PROTOCOL_TYPE protocol_TYPE_1)
	{
		protocol_TYPE_0 = protocol_TYPE_1;
	}

	public override bool Equals(object obj)
	{
		CANPacket cANPacket = (CANPacket)obj;
		bool flag = true;
		if (cANPacket.data.Length == data.Length)
		{
			for (int i = 0; i < data.Length; i++)
			{
				flag &= cANPacket.data[i] == data[i];
			}
			return flag;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
