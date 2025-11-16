using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using HT.CC;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.DTCs;

namespace HTSharedResources.FlashProtocols.Volvo.Volcano;

public abstract class VolvoVolcanoFlashProtocol : IFlashProtocol
{
	private PeriodicMessageParameters periodicMessageParameters_0;

	private PeriodicMessageParameters periodicMessageParameters_1;

	protected static readonly CANPacket canpacket_0;

	protected static readonly CANPacket msgCANClearFaultCodes;

	protected static readonly CANPacket msgCANSendECMDataPrefix;

	protected static readonly CANPacket canpacket_1;

	protected static readonly CANPacket canpacket_2;

	protected static readonly CANPacket canpacket_3;

	protected static readonly CANPacket msgCANSilence;

	protected static readonly CANPacket canpacket_4;

	protected static readonly CANPacket msgCANSendDEMDataPrefix;

	protected static readonly CANPacket canpacket_5;

	public override PROTOCOL_TYPE GetProtocolType()
	{
		return PROTOCOL_TYPE.CAN_XON_XOFF;
	}

	public override CAN_FLAGS GetMsgFlags()
	{
		return CAN_FLAGS.CAN_EXTENDED;
	}

	public virtual BAUD_RATE GetCANMSBaud()
	{
		return BAUD_RATE.CAN_125000;
	}

	public VolvoVolcanoFlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public void StartPeriodicTesterMessageCAN()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (periodicMessageParameters_0 == null)
		{
			periodicMessageParameters_0 = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 1000u,
				PeriodicMessage = canpacket_3.getPassThruMsg(GetMsgFlags())
			};
			instance.StartPeriodicMessage(periodicMessageParameters_0);
			instance.SendMessage(canpacket_3, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 100u);
		}
		if (GetCANMSBaud() != BAUD_RATE.NULL && periodicMessageParameters_1 == null)
		{
			periodicMessageParameters_1 = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(1),
				Interval = 1000u,
				PeriodicMessage = canpacket_3.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
			};
			instance.StartPeriodicMessage(periodicMessageParameters_1);
			instance.SendMessage(canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
		}
	}

	public void StopPeriodicTesterMessageCAN()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (periodicMessageParameters_0 != null)
		{
			try
			{
				instance.StopPeriodicMessage(periodicMessageParameters_0);
			}
			catch (Exception)
			{
			}
		}
		if (periodicMessageParameters_1 != null)
		{
			try
			{
				instance.StopPeriodicMessage(periodicMessageParameters_1);
			}
			catch (Exception)
			{
			}
		}
		periodicMessageParameters_0 = null;
		periodicMessageParameters_1 = null;
	}

	public virtual GClass1 vmethod_1()
	{
		LifecycleLogger.Instance.WriteMessage("Identifying ECU...");
		GClass1 gClass = new GClass1();
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		StartPeriodicTesterMessageCAN();
		Thread.Sleep(500);
		List<CANPacket> list = instance.SendMessageReadResponse(canpacket_1, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 6, 3000u);
		List<CANPacket> list_ = instance.SendMessageReadResponse(canpacket_2, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 4, 3000u);
		StopPeriodicTesterMessageCAN();
		byte[] sourceArray = accumulateMultiResponseData(list_).ToArray();
		string sIGCFGNumber = "";
		int num = 0;
		string string_ = "";
		int num2 = 0;
		try
		{
			byte[] array = new byte[8];
			byte[] array2 = new byte[4];
			byte[] array3 = new byte[8];
			byte[] array4 = new byte[4];
			Array.Copy(sourceArray, 0, array, 0, array.Length);
			Array.Copy(sourceArray, 8, array2, 0, array2.Length);
			Array.Copy(sourceArray, 12, array3, 0, array3.Length);
			Array.Copy(sourceArray, 20, array4, 0, array4.Length);
			num = BitConverter.ToInt32(array2, 0);
			num2 = BitConverter.ToInt32(array4, 0);
			num = IPAddress.NetworkToHostOrder(num);
			num2 = IPAddress.NetworkToHostOrder(num2);
			sIGCFGNumber = BitConverter.ToString(array, 0, 5).Replace("-", "").TrimStart('0') + Encoding.ASCII.GetString(array, 5, 3);
			string_ = BitConverter.ToString(array3, 0, 5).Replace("-", "").TrimStart('0') + Encoding.ASCII.GetString(array3, 5, 3);
		}
		catch (Exception)
		{
			LifecycleLogger.Instance.WriteMessage("Error getting ECU data!");
			AddMessage("Error getting ECU data!");
		}
		string vIN = "";
		if (list.Count > 0)
		{
			vIN = VolvoVINFormat.FindVINInString(HTUtils.smethod_7(accumulateMultiResponseString(list)));
		}
		else
		{
			LifecycleLogger.Instance.WriteMessage("Error identifying vehicle from CEM!");
			AddMessage("Error identifying vehicle from CEM!");
		}
		gClass.EXENumber = string_;
		gClass.SIGCFGNumber = sIGCFGNumber;
		gClass.SIGCFGAddress = num;
		gClass.EXEAddress = num2;
		gClass.VIN = vIN;
		LifecycleLogger.Instance.WriteMessage("Finished identifying ECU");
		return gClass;
	}

	protected static string accumulateMultiResponseString(List<CANPacket> list_1)
	{
		return BitConverter.ToString(accumulateMultiResponseData(list_1).ToArray()).Replace("-", "");
	}

	protected static List<byte> accumulateMultiResponseData(List<CANPacket> list_1)
	{
		int num = 0;
		List<byte> list = new List<byte>();
		foreach (CANPacket item in list_1)
		{
			byte[] array = ((num++ != 0) ? new byte[7] : new byte[4]);
			Array.Copy(item.data, item.data.Length - array.Length, array, 0, array.Length);
			list.AddRange(array);
		}
		return list;
	}

	protected static List<byte> accumulateMultiLogResponseData(List<CANPacket> list_1)
	{
		int num = 0;
		List<byte> list = new List<byte>();
		foreach (CANPacket item in list_1)
		{
			byte[] array = ((num++ != 0) ? new byte[7] : new byte[3]);
			Array.Copy(item.data, item.data.Length - array.Length, array, 0, array.Length);
			list.AddRange(array);
		}
		return list;
	}

	protected byte getDataBlockChecksum(int int_1, int int_2, byte[] byte_0)
	{
		uint num = 0u;
		for (int i = int_1; i < int_2; i++)
		{
			num += byte_0[i];
		}
		do
		{
			num = ((num >> 24) & 0xFF) + ((num >> 16) & 0xFF) + ((num >> 8) & 0xFF) + (num & 0xFF);
		}
		while (((num >> 8) & 0xFFFFFF) != 0);
		return (byte)num;
	}

	protected string getDoublePrecision(double double_0, int int_1)
	{
		string text = "0";
		if (int_1 > 0)
		{
			text += ".";
			for (int i = 0; i < int_1; i++)
			{
				text += "0";
			}
		}
		return double_0.ToString(text);
	}

	protected static List<CANPacket> smethod_0(byte[] byte_0, FlashBlockContainer flashBlockContainer_0)
	{
		return smethod_2(byte_0, flashBlockContainer_0, msgCANSendECMDataPrefix);
	}

	protected static List<CANPacket> smethod_1(byte[] byte_0, FlashBlockContainer flashBlockContainer_0)
	{
		return smethod_2(byte_0, flashBlockContainer_0, msgCANSendDEMDataPrefix);
	}

	private static List<CANPacket> smethod_2(byte[] byte_0, FlashBlockContainer flashBlockContainer_0, CANPacket canpacket_6)
	{
		List<CANPacket> list = new List<CANPacket>();
		if (byte_0.Length >= flashBlockContainer_0.Data.Length + flashBlockContainer_0.StartAddress)
		{
			Array.Copy(byte_0, flashBlockContainer_0.StartAddress, flashBlockContainer_0.Data, 0L, flashBlockContainer_0.Data.Length);
		}
		for (int i = 0; i < flashBlockContainer_0.Data.Length; i += 6)
		{
			CANPacket cANPacket = new CANPacket(canpacket_6);
			Array.Copy(flashBlockContainer_0.Data, i, cANPacket.data, 6, (i + 6 < flashBlockContainer_0.Data.Length) ? 6 : (flashBlockContainer_0.Data.Length - i));
			if (i + 6 >= flashBlockContainer_0.Data.Length)
			{
				cANPacket.data[5] = (byte)(cANPacket.data[5] - (6 - (flashBlockContainer_0.Data.Length - i)));
			}
			list.Add(cANPacket);
		}
		return list;
	}

	protected void SilenceVehicle()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(0),
			Interval = 5u,
			PeriodicMessage = msgCANSilence.getPassThruMsg(GetMsgFlags())
		};
		PeriodicMessageParameters periodicMessageParameters2 = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(1),
			Interval = 5u,
			PeriodicMessage = msgCANSilence.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
		};
		instance.StartPeriodicMessage(periodicMessageParameters);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StartPeriodicMessage(periodicMessageParameters2);
		}
		Thread.Sleep(3000);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StopPeriodicMessage(periodicMessageParameters2);
		}
		instance.StopPeriodicMessage(periodicMessageParameters);
	}

	protected virtual void WakeVehicle()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		instance.SendMessage(canpacket_4, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 4000u);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.SendMessage(canpacket_4, instance.GetChannelReference(1), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 4000u);
		}
	}

	public override bool IsBruteForceSupported()
	{
		return false;
	}

	protected override void internalBruteForceECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalBruteForceECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalIdentifyECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Getting ECU Info...");
		GClass1 gClass = vmethod_1();
		AddMessage("VIN: " + gClass.VIN);
		AddMessage("SIGCFG Part Number: " + gClass.SIGCFGNumber);
		AddMessage("Addr: 0x" + $"{gClass.SIGCFGAddress:X}");
		AddMessage("EXE Part Number: " + gClass.EXENumber);
		AddMessage("Addr: 0x" + $"{gClass.EXEAddress:X}");
	}

	protected override void internalIdentifyECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalClearDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Clearing DTCs...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(0),
			Interval = 1000u,
			PeriodicMessage = canpacket_3.getPassThruMsg(GetMsgFlags())
		};
		PeriodicMessageParameters periodicMessageParameters2 = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(1),
			Interval = 1000u,
			PeriodicMessage = canpacket_3.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
		};
		instance.StartPeriodicMessage(periodicMessageParameters);
		instance.SendMessage(canpacket_3, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 100u);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StartPeriodicMessage(periodicMessageParameters2);
			instance.SendMessage(canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
		}
		Thread.Sleep(200);
		CANPacket cANPacket = new CANPacket(canpacket_0);
		CANPacket cANPacket2 = new CANPacket(msgCANClearFaultCodes);
		foreach (ModuleContainer item in ModuleList())
		{
			cANPacket.data[5] = (byte)item.ModuleID;
			cANPacket2.data[5] = (byte)item.ModuleID;
			ChannelReference channelReference = instance.GetChannelReference((!item.ModuleIsOnHighSpeedBus) ? 1 : 0);
			CAN_FLAGS can_FLAGS_ = (CAN_FLAGS)(0x100 | ((!item.ModuleIsOnHighSpeedBus) ? 536870912 : 0));
			AddMessage("Clearing " + item.ModuleName);
			instance.SendMessageReadResponse(cANPacket, channelReference, can_FLAGS_, 5, 250u);
			instance.SendMessageReadSpecificResponse(cANPacket2, channelReference, can_FLAGS_, 239, 6, 100u);
		}
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StopPeriodicMessage(periodicMessageParameters2);
		}
		instance.StopPeriodicMessage(periodicMessageParameters);
	}

	protected override void internalClearDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		AddMessage("Codes Cleared!");
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Reading DTCs...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(0),
			Interval = 1000u,
			PeriodicMessage = canpacket_3.getPassThruMsg(GetMsgFlags())
		};
		PeriodicMessageParameters periodicMessageParameters2 = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(1),
			Interval = 1000u,
			PeriodicMessage = canpacket_3.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
		};
		instance.StartPeriodicMessage(periodicMessageParameters);
		instance.SendMessage(canpacket_3, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 100u);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StartPeriodicMessage(periodicMessageParameters2);
			instance.SendMessage(canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
		}
		Thread.Sleep(200);
		CANPacket cANPacket = new CANPacket(canpacket_0);
		foreach (ModuleContainer item in ModuleList())
		{
			item.Codes.Clear();
			cANPacket.data[5] = (byte)item.ModuleID;
			ChannelReference channelReference = instance.GetChannelReference((!item.ModuleIsOnHighSpeedBus) ? 1 : 0);
			CAN_FLAGS can_FLAGS_ = (CAN_FLAGS)(0x100 | ((!item.ModuleIsOnHighSpeedBus) ? 536870912 : 0));
			AddMessage("Reading " + item.ModuleName);
			foreach (string item2 in accumulateMultiResponseString(instance.SendMessageReadResponse(cANPacket, channelReference, can_FLAGS_, 5, 200u)).SplitInParts(4))
			{
				if (!item2.Equals("0000"))
				{
					item.Codes.Add(new DiagnosticTroubleCode
					{
						Message = item2
					});
				}
			}
		}
		List<ModuleContainer> list = (from x in ModuleList()
			where x.Codes.Count > 0
			select x).ToList();
		ClearMessages();
		AddMessage("Faulted Modules:");
		foreach (ModuleContainer item3 in list)
		{
			item3.Codes.RemoveAll((DiagnosticTroubleCode x) => x.Message.Length < 4);
			AddMessage(item3.ModuleName + " Codes");
			item3.Codes.ForEach(delegate(DiagnosticTroubleCode diagnosticTroubleCode_0)
			{
				AddMessage(diagnosticTroubleCode_0.Message);
			});
		}
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StopPeriodicMessage(periodicMessageParameters2);
		}
		instance.StopPeriodicMessage(periodicMessageParameters);
	}

	protected override void internalReadDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalResetECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Resetting ECU...");
		WakeVehicle();
	}

	protected override void internalResetECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		AddMessage("ECU Reset!");
		base.IsDoneWithOperation = true;
	}

	protected abstract List<ModuleContainer> ModuleList();

	static VolvoVolcanoFlashProtocol()
	{
		canpacket_0 = new CANPacket(new byte[8] { 203, 0, 174, 17, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANClearFaultCodes = new CANPacket(new byte[8] { 203, 0, 175, 17, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANSendECMDataPrefix = new CANPacket(new byte[8] { 122, 174, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_1 = new CANPacket(new byte[8] { 203, 80, 185, 251, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_2 = new CANPacket(new byte[8] { 203, 122, 185, 245, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_3 = new CANPacket(new byte[8] { 216, 0, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANSilence = new CANPacket(new byte[8] { 255, 134, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_4 = new CANPacket(new byte[8] { 255, 200, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANSendDEMDataPrefix = new CANPacket(new byte[8] { 26, 174, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_5 = new CANPacket(new byte[8] { 203, 26, 185, 245, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
	}

	[CompilerGenerated]
	private void method_3(DiagnosticTroubleCode diagnosticTroubleCode_0)
	{
		AddMessage(diagnosticTroubleCode_0.Message);
	}
}
