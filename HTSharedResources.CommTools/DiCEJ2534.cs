using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.FlashProtocols;

namespace HTSharedResources.CommTools;

public class DiCEJ2534
{
	[CompilerGenerated]
	private J2534Device j2534Device_0;

	[CompilerGenerated]
	private J2534Proxy j2534Proxy_0;

	private List<ChannelReference> list_0 = new List<ChannelReference>();

	private List<FilterReference> list_1 = new List<FilterReference>();

	private List<PeriodicMessageReference> list_2 = new List<PeriodicMessageReference>();

	private string string_0;

	private uint uint_0;

	private bool bool_0;

	private static DiCEJ2534 diCEJ2534_0;

	[SpecialName]
	[CompilerGenerated]
	private J2534Device method_0()
	{
		return j2534Device_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(J2534Device j2534Device_1)
	{
		j2534Device_0 = j2534Device_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private J2534Proxy method_2()
	{
		return j2534Proxy_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_3(J2534Proxy j2534Proxy_1)
	{
		j2534Proxy_0 = j2534Proxy_1;
	}

	public static DiCEJ2534 GetInstance()
	{
		if (diCEJ2534_0 == null)
		{
			diCEJ2534_0 = new DiCEJ2534();
		}
		return diCEJ2534_0;
	}

	private DiCEJ2534()
	{
	}

	public bool Connect(List<BusConnectionParameters> busConnections)
	{
		if (method_0() != null && !bool_0)
		{
			method_3(new J2534Proxy(method_0()));
			try
			{
				string_0 = method_0().Name;
				list_0.Clear();
				if (method_2().PassThruOpen(ref string_0, ref uint_0, method_0()?.IsDiCECompatible ?? false) != ERROR_CODES.STATUS_NOERROR)
				{
					throw new CommToolException("J2534 hardware could not open device!");
				}
				foreach (BusConnectionParameters busConnection in busConnections)
				{
					ChannelReference channelReference = new ChannelReference();
					if (method_2().PassThruConnect(uint_0, busConnection.Protocol, (uint)busConnection.Flags, (uint)busConnection.ConnectionSpeed, ref channelReference.RawReference) == ERROR_CODES.STATUS_NOERROR)
					{
						channelReference.BusParams = busConnection;
						list_0.Add(channelReference);
						continue;
					}
					throw new CommToolException("J2534 hardware could not create channel!");
				}
				bool_0 = true;
				method_2().LoggingState(uint_0, bool_1: false);
				LifecycleLogger.Instance.WriteMessage("Connected comm tool " + method_0().Name + " (" + method_0().Vendor + ")");
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				LifecycleLogger.Instance.WriteMessage("Unable to connect comm tool " + method_0().Name + " (" + method_0().Vendor + ")");
				LifecycleLogger.Instance.WriteMessage(ex.Message);
				bool_0 = false;
			}
			return bool_0;
		}
		return false;
	}

	public bool IsConnected()
	{
		return bool_0;
	}

	public bool Disconnect()
	{
		if (method_2() != null && bool_0)
		{
			foreach (ChannelReference item in list_0)
			{
				try
				{
					method_2().PassThruDisconnect(item.RawReference);
				}
				catch (Exception)
				{
				}
			}
			method_2().PassThruClose(uint_0);
			bool_0 = false;
			list_0.Clear();
			list_1.Clear();
			list_2.Clear();
			return true;
		}
		return false;
	}

	public void method_4()
	{
		if (method_2() != null)
		{
			method_2().UnloadDll();
		}
	}

	public void PassThruIoctl_CLEAR_RX_BUFFER(ChannelReference channelReference)
	{
		if (method_2().PassThruIoctl_CLEAR_RX_BUFFER(channelReference.RawReference) != ERROR_CODES.STATUS_NOERROR)
		{
			throw new CommToolException("J2534 hardware could not configure IOCTL channel " + channelReference.RawReference);
		}
	}

	public void PassThruIoctl_SET_CONFIG(ChannelReference channelReference_0, uint[,] uint_1)
	{
		if (method_2().PassThruIoctl_SET_CONFIG(channelReference_0.RawReference, uint_1) != ERROR_CODES.STATUS_NOERROR)
		{
			throw new CommToolException("J2534 hardware could not configure IOCTL channel " + channelReference_0.RawReference);
		}
	}

	public void PassThruIoctl_CreateXonXoffFilter(ChannelReference channelReference_0, PASSTHRU_MSG passthru_MSG_0, PASSTHRU_MSG passthru_MSG_1, PASSTHRU_MSG passthru_MSG_2, PASSTHRU_MSG passthru_MSG_3, PASSTHRU_MSG passthru_MSG_4, PASSTHRU_MSG passthru_MSG_5)
	{
		if (method_2().PassThruIoctl_CreateXonXoffFilter(channelReference_0.RawReference, passthru_MSG_0, passthru_MSG_1, passthru_MSG_2, passthru_MSG_3, passthru_MSG_4, passthru_MSG_5) != ERROR_CODES.STATUS_NOERROR)
		{
			throw new CommToolException("J2534 hardware could not configure IOCTL XON Filter channel " + channelReference_0.RawReference);
		}
	}

	public void ConfigFilter(ChannelReference channelReference_0, List<FilterParameters> list_3)
	{
		foreach (FilterParameters item in list_3)
		{
			FilterReference filterReference = new FilterReference();
			if (item.FlowMessage == null)
			{
				if (method_2().PassThruStartMsgFilter(channelReference_0.RawReference, item.FilterType, item.MaskMessage, item.PatternMessage, ref filterReference.RawReference) != ERROR_CODES.STATUS_NOERROR)
				{
					throw new CommToolException("J2534 hardware could not create filter!");
				}
			}
			else if (method_2().PassThruStartMsgFilter(channelReference_0.RawReference, item.FilterType, item.MaskMessage, item.PatternMessage, item.FlowMessage, ref filterReference.RawReference) != ERROR_CODES.STATUS_NOERROR)
			{
				throw new CommToolException("J2534 hardware could not create filter!");
			}
			filterReference.FilterParameters = item;
			list_1.Add(filterReference);
		}
	}

	public void StopFilter(ChannelReference channelReference_0, int int_0)
	{
		if (list_1.Count >= int_0)
		{
			method_2().PassThruStopMsgFilter(channelReference_0.RawReference, list_1[int_0].RawReference);
		}
	}

	public int GetNumberOfChannels()
	{
		return list_0.Count;
	}

	public static List<J2534Device> GetAvailableDevices()
	{
		return J2534Detect.ListDevices();
	}

	public static List<J2534Device> GetAvailableDevices(IFlashProtocol iflashProtocol_0)
	{
		if (iflashProtocol_0 == null)
		{
			return null;
		}
		List<J2534Device> list = J2534Detect.ListDevices();
		J2534Device j2534Device_0 = iflashProtocol_0.GetMinimumDeviceRequirements();
		list.RemoveAll((J2534Device device) => !smethod_0(device, j2534Device_0));
		return list;
	}

	public void SetJ2534Device(J2534Device j2534Device_1)
	{
		method_1(j2534Device_1);
	}

	private static bool smethod_0(J2534Device j2534Device_1, J2534Device j2534Device_2)
	{
		if (j2534Device_1 == null)
		{
			return false;
		}
		return (byte)(1u & ((j2534Device_1.CANChannels >= j2534Device_2.CANChannels) ? 1u : 0u) & ((j2534Device_1.ISO14230Channels >= j2534Device_2.ISO14230Channels) ? 1u : 0u) & ((j2534Device_1.ISO15765Channels >= j2534Device_2.ISO15765Channels) ? 1u : 0u) & ((j2534Device_1.ISO9141Channels >= j2534Device_2.ISO9141Channels) ? 1u : 0u) & ((j2534Device_1.J1850PWMChannels >= j2534Device_2.J1850PWMChannels) ? 1u : 0u) & ((j2534Device_1.J1850VPWChannels >= j2534Device_2.J1850VPWChannels) ? 1u : 0u) & ((j2534Device_1.SCI_A_ENGINEChannels >= j2534Device_2.SCI_A_ENGINEChannels) ? 1u : 0u) & ((j2534Device_1.SCI_A_TRANSChannels >= j2534Device_2.SCI_A_TRANSChannels) ? 1u : 0u) & ((j2534Device_1.SCI_B_ENGINEChannels >= j2534Device_2.SCI_B_ENGINEChannels) ? 1u : 0u) & ((j2534Device_1.SCI_B_TRANSChannels >= j2534Device_2.SCI_B_TRANSChannels) ? 1u : 0u) & (((j2534Device_1.IsDiCECompatible && j2534Device_2.RequireDiCEFunctionality) || !j2534Device_2.RequireDiCEFunctionality) ? 1u : 0u)) != 0;
	}

	public void StartPeriodicMessage(PeriodicMessageParameters periodicMessageParameters_0)
	{
		PeriodicMessageReference periodicMessageReference = new PeriodicMessageReference();
		ERROR_CODES eRROR_CODES = method_2().PassThruStartPeriodicMsg(periodicMessageParameters_0.ChannelReference.RawReference, periodicMessageParameters_0.PeriodicMessage, ref periodicMessageReference.RawReference, periodicMessageParameters_0.Interval);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			throw new CommToolException("J2534 hardware could not create periodic message! Error: " + eRROR_CODES);
		}
		periodicMessageReference.MessageParameters = periodicMessageParameters_0;
		list_2.Add(periodicMessageReference);
	}

	public void StopPeriodicMessage(PeriodicMessageParameters periodicMessageParameters_0)
	{
		try
		{
			PeriodicMessageReference periodicMessageReference = list_2.First((PeriodicMessageReference item) => item.MessageParameters.Equals(periodicMessageParameters_0));
			ERROR_CODES eRROR_CODES = method_2().PassThruStopPeriodicMsg(periodicMessageReference.MessageParameters.ChannelReference.RawReference, periodicMessageReference.RawReference);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				throw new CommToolException("J2534 hardware could not stop periodic message! Error: " + eRROR_CODES);
			}
			list_2.Remove(periodicMessageReference);
		}
		catch (Exception ex)
		{
			LifecycleLogger.Instance.WriteMessage(ex.Message);
		}
	}

	public void SendMessage(CANPacket canpacket_0, ChannelReference channelReference_0, CAN_FLAGS can_FLAGS_0, bool bool_1, uint uint_1)
	{
		J2534Message j2534Msgs = canpacket_0.getJ2534Msgs(can_FLAGS_0);
		method_2().PassThruWriteMsgs(uint_0, channelReference_0.RawReference, j2534Msgs.Pointer, (uint)j2534Msgs.Length, uint_1, bool_1);
		Marshal.FreeHGlobal(j2534Msgs.Pointer);
	}

	public List<CANPacket> ReadResponse(ChannelReference channelReference_0, ref uint uint_1, uint uint_2)
	{
		IntPtr intPtr = Marshal.AllocHGlobal((int)(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * uint_1));
		List<CANPacket> list = new List<CANPacket>();
		method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref uint_1, uint_2);
		J2534Message j2534Message = new J2534Message(intPtr, (int)uint_1, (int)(uint_1 + 1));
		for (int i = 0; i < uint_1; i++)
		{
			CANPacket item = new CANPacket(j2534Message[i]);
			list.Add(item);
		}
		Marshal.FreeHGlobal(intPtr);
		return list;
	}

	public List<CANPacket> ReadAddressResponse(ChannelReference channelReference_0, uint uint_1, int int_0, uint uint_2)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * int_0);
		J2534Message j2534Message = null;
		uint num = 250u;
		List<CANPacket> list = new List<CANPacket>();
		for (uint num2 = 0u; num2 <= uint_2 / num; num2++)
		{
			uint pNumMsgs = (uint)(int_0 - list.Count);
			method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref pNumMsgs, num);
			j2534Message = new J2534Message(intPtr, (int)pNumMsgs, (int)(pNumMsgs + 1));
			for (int i = 0; i < pNumMsgs; i++)
			{
				CANPacket cANPacket = new CANPacket(j2534Message[i]);
				uint eID = cANPacket.GetEID();
				if (uint_1 == eID)
				{
					list.Add(cANPacket);
				}
				if (list.Count >= int_0)
				{
					num2 = uint_2 / num + 1;
					break;
				}
			}
		}
		Marshal.FreeHGlobal(intPtr);
		return list;
	}

	public CANPacket ReadSpecificResponse(ChannelReference channelReference_0, byte byte_0, int int_0, uint uint_1)
	{
		uint num = 1u;
		IntPtr intPtr = Marshal.AllocHGlobal((int)(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * 1L));
		J2534Message j2534Message = null;
		uint num2 = 250u;
		for (uint num3 = 0u; num3 <= uint_1 / num2; num3++)
		{
			num = 1u;
			method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref num, num2);
			j2534Message = new J2534Message(intPtr, (int)num, (int)(num + 1));
			for (int i = 0; i < num; i++)
			{
				CANPacket cANPacket = new CANPacket(j2534Message[i]);
				if (cANPacket.data[int_0] == byte_0)
				{
					Marshal.FreeHGlobal(intPtr);
					return cANPacket;
				}
			}
		}
		Marshal.FreeHGlobal(intPtr);
		return null;
	}

	public List<CANPacket> ReadSpecificResponseFromAddressStartingAtByte(ChannelReference channelReference_0, uint uint_1, byte byte_0, byte byte_1, int int_0, int int_1, uint uint_2)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * int_1);
		J2534Message j2534Message = null;
		uint num = 250u;
		List<CANPacket> list = new List<CANPacket>();
		for (uint num2 = 0u; num2 <= uint_2 / num; num2++)
		{
			uint pNumMsgs = (uint)(int_1 - list.Count);
			method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref pNumMsgs, num);
			j2534Message = new J2534Message(intPtr, (int)pNumMsgs, (int)(pNumMsgs + 1));
			for (int i = 0; i < pNumMsgs; i++)
			{
				CANPacket cANPacket = new CANPacket(j2534Message[i]);
				uint eID = cANPacket.GetEID();
				if (uint_1 == eID)
				{
					if (list.Count == 0)
					{
						if (cANPacket.data[int_0] == byte_0 && cANPacket.data[int_0 + 1] == byte_1)
						{
							list.Add(cANPacket);
						}
					}
					else
					{
						list.Add(cANPacket);
					}
				}
				if (list.Count >= int_1)
				{
					num2 = uint_2 / num + 1;
					break;
				}
			}
		}
		Marshal.FreeHGlobal(intPtr);
		return list;
	}

	public List<CANPacket> SendMessageReadResponse(CANPacket canpacket_0, ChannelReference channelReference_0, CAN_FLAGS can_FLAGS_0, int int_0, uint uint_1)
	{
		SendMessage(canpacket_0, channelReference_0, can_FLAGS_0, bool_1: true, 200u);
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * int_0);
		J2534Message j2534Message = null;
		uint num = 250u;
		List<CANPacket> list = new List<CANPacket>();
		for (uint num2 = 0u; num2 <= uint_1 / num; num2++)
		{
			uint pNumMsgs = (uint)(int_0 - list.Count);
			method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref pNumMsgs, num);
			j2534Message = new J2534Message(intPtr, (int)pNumMsgs, (int)(pNumMsgs + 1));
			for (int i = 0; i < pNumMsgs; i++)
			{
				CANPacket item = new CANPacket(j2534Message[i]);
				list.Add(item);
				if (list.Count >= int_0)
				{
					num2 = uint_1 / num + 1;
					break;
				}
			}
		}
		Marshal.FreeHGlobal(intPtr);
		return list;
	}

	public List<CANPacket> SendMessageReadAddressResponse(CANPacket canpacket_0, ChannelReference channelReference_0, CAN_FLAGS can_FLAGS_0, uint uint_1, int int_0, uint uint_2)
	{
		SendMessage(canpacket_0, channelReference_0, can_FLAGS_0, bool_1: true, 500u);
		return ReadAddressResponse(channelReference_0, uint_1, int_0, uint_2);
	}

	public CANPacket SendMessageReadSpecificResponse(CANPacket canpacket_0, ChannelReference channelReference_0, CAN_FLAGS can_FLAGS_0, byte byte_0, int int_0, uint uint_1)
	{
		uint num = 1u;
		SendMessage(canpacket_0, channelReference_0, can_FLAGS_0, bool_1: true, 3000u);
		IntPtr intPtr = Marshal.AllocHGlobal((int)(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * 1L));
		J2534Message j2534Message = null;
		uint num2 = 250u;
		for (uint num3 = 0u; num3 <= uint_1 / num2; num3++)
		{
			num = 1u;
			method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref num, num2);
			j2534Message = new J2534Message(intPtr, (int)num, (int)(num + 1));
			for (int i = 0; i < num; i++)
			{
				CANPacket cANPacket = new CANPacket(j2534Message[i]);
				if (cANPacket.data[int_0] == byte_0)
				{
					Marshal.FreeHGlobal(intPtr);
					return cANPacket;
				}
			}
		}
		Marshal.FreeHGlobal(intPtr);
		return null;
	}

	public CANPacket SendMessageReadSpecificResponse(CANPacket canpacket_0, ChannelReference channelReference_0, CAN_FLAGS can_FLAGS_0, byte byte_0, byte byte_1, int int_0, uint uint_1)
	{
		return SendMessageReadSpecificResponse(canpacket_0, channelReference_0, can_FLAGS_0, byte_0, byte_1, byte_1, int_0, uint_1);
	}

	public CANPacket SendMessageReadSpecificResponse(CANPacket canpacket_0, ChannelReference channelReference_0, CAN_FLAGS can_FLAGS_0, byte byte_0, byte byte_1, byte byte_2, int int_0, uint uint_1)
	{
		uint num = 1u;
		SendMessage(canpacket_0, channelReference_0, can_FLAGS_0, bool_1: true, 3000u);
		IntPtr intPtr = Marshal.AllocHGlobal((int)(Marshal.SizeOf(typeof(PASSTHRU_MSG)) * 1L));
		J2534Message j2534Message = null;
		uint num2 = 250u;
		for (uint num3 = 0u; num3 <= uint_1 / num2; num3++)
		{
			num = 1u;
			method_2().PassThruReadMsgs(uint_0, channelReference_0.RawReference, intPtr, ref num, num2);
			j2534Message = new J2534Message(intPtr, (int)num, (int)(num + 1));
			for (int i = 0; i < num; i++)
			{
				CANPacket cANPacket = new CANPacket(j2534Message[i]);
				byte b = cANPacket.data[int_0];
				byte b2 = cANPacket.data[int_0 + 1];
				if (b == byte_0 && (b2 == byte_1 || b2 == byte_2))
				{
					Marshal.FreeHGlobal(intPtr);
					return cANPacket;
				}
			}
		}
		Marshal.FreeHGlobal(intPtr);
		return null;
	}

	public ChannelReference GetChannelReference(int int_0)
	{
		if (int_0 < list_0.Count && int_0 >= 0)
		{
			return list_0[int_0];
		}
		return null;
	}

	public PeriodicMessageReference GetPeriodicMessageReference(int int_0)
	{
		if (int_0 < list_2.Count && int_0 >= 0)
		{
			return list_2[int_0];
		}
		return null;
	}
}
