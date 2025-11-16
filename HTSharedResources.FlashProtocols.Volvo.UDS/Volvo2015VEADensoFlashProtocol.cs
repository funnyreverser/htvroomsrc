using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using HT.CC;
using HT.CC.Logging;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.DTCs;

namespace HTSharedResources.FlashProtocols.Volvo.UDS;

public class Volvo2015VEADensoFlashProtocol : VolvoUDSFlashProtocol
{
	private readonly List<ModuleContainer> list_1 = new List<ModuleContainer>
	{
		new ModuleContainer
		{
			ModuleID = 16u,
			ModuleName = "Engine Control Module",
			ModuleIsOnHighSpeedBus = true
		}
	};

	public static readonly CANPacket msgECUReadSectorResponse;

	public static readonly CANPacket msgStartBootDiagnosticSession;

	public static readonly CANPacket msgStartBootloaderTransmission;

	public static readonly CANPacket msgConfirmSBLLoad;

	public static readonly CANPacket canpacket_8;

	public static readonly CANPacket msgBlank29bit;

	public static readonly CANPacket msgStartDataReadout;

	public static readonly CANPacket canpacket_9;

	public static readonly CANPacket msgBlank11bit;

	public static readonly CANPacket msgEraseSector;

	public static readonly CANPacket msgWriteSector;

	public static readonly CANPacket msgFlowCtrlWrite;

	private static readonly byte[] byte_1;

	public Volvo2015VEADensoFlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override ModuleType GetModule()
	{
		return ModuleType.ECM;
	}

	public override PROTOCOL_TYPE GetProtocolType()
	{
		return PROTOCOL_TYPE.CAN;
	}

	public override CAN_FLAGS GetMsgFlags()
	{
		return CAN_FLAGS.CAN_BOTH;
	}

	public override string GetSystemType()
	{
		return "DENSO VEA";
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_500000;
	}

	public override void EditParameters()
	{
		throw new NotImplementedException();
	}

	public override bool IsEditParametersEnabled()
	{
		return false;
	}

	public override bool IsRecoveryFlashSupported()
	{
		return true;
	}

	protected virtual double FlashTime()
	{
		return 124.0;
	}

	public override string ReadVIN()
	{
		return userLicense.VIN;
	}

	protected override void internalFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		AddMessage("Flash completed!");
		base.IsDoneWithOperation = true;
	}

	protected override void internalFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		byte[] array = e.Argument as byte[];
		ClearMessages();
		AddMessage("Beginning flash...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		ConnectSWDLRead();
		try
		{
			AddMessage("Connecting to ECU...");
			List<CANPacket> list = new List<CANPacket>();
			MessageBox.Show("Turn off the ECU. Then click okay and immediately turn it on");
			PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 10u,
				PeriodicMessage = msgStartBootDiagnosticSession.getPassThruMsg(CAN_FLAGS.CAN_EXTENDED)
			};
			instance.StartPeriodicMessage(periodicMessageParameters);
			for (int i = 0; i < 10000; i++)
			{
				list = instance.ReadAddressResponse(instance.GetChannelReference(0), 535490832u, 1, 10u);
				if (list != null && list.Count > 0)
				{
					break;
				}
			}
			instance.StopPeriodicMessage(periodicMessageParameters);
			if (list != null && list.Count > 0)
			{
				method_3();
				List<FlashBlockContainer> list2 = new List<FlashBlockContainer>();
				FlashBlockContainer flashBlockContainer = new FlashBlockContainer
				{
					Data = new byte[8192],
					Size = 8192u,
					StartAddress = 49152u
				};
				flashBlockContainer.FlashPacketList = CopyData(array, flashBlockContainer, msgBlank11bit);
				list2.Add(flashBlockContainer);
				uint num = 57344u;
				uint num2 = 8192u;
				for (uint num3 = 57344u; num3 < array.Length; num3 += num2)
				{
					if (num3 >= 65536 && num3 < 655360)
					{
						num2 = 65536u;
					}
					else if (num3 >= 655360)
					{
						num2 = 131072u;
					}
					FlashBlockContainer flashBlockContainer2 = new FlashBlockContainer
					{
						Data = new byte[num2],
						Size = num2,
						StartAddress = num3
					};
					flashBlockContainer2.FlashPacketList = CopyData(array, flashBlockContainer2, msgBlank11bit);
					list2.Add(flashBlockContainer2);
				}
				ulong ulong_ = 3932160 - num;
				internalFlashECU_Helper(list2, ulong_);
				ClearMessages();
			}
			else
			{
				AddMessage("Failed to connect to ECU!");
			}
		}
		catch (Exception ex)
		{
			ClearMessages();
			AddMessage("An error occurred during flash!");
			LifecycleLogger.Instance.WriteMessage(ex.Message);
		}
		finally
		{
			StopPeriodicTesterMessage();
			AddMessage("Percent Complete: " + 1.ToString("P", CultureInfo.InvariantCulture));
			internalResetECU_Worker(null, null);
			if (sender != null)
			{
				internalClearDTCsECU_Worker(null, null);
			}
		}
	}

	protected override void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new Exception("Unguided flash not currently supported. Please contact Hilton Tuning.");
	}

	protected override void internalRecoveryFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		AddMessage("Recovery flash completed!");
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		if (e.Result is ReadoutContainer readoutContainer && userLicense != null)
		{
			AddMessage("Uploading Tune...");
			Tune oriTune = WebInt.GetOriTune(userLicense, readoutContainer);
			WebInt.SendTune(oriTune);
			if (readoutContainer.EcuInfo is VolvoUDSECUInfo volvoUDSECUInfo_)
			{
				WebInt.smethod_1(WebInt.GetOriVBFExt(userLicense, oriTune, volvoUDSECUInfo_));
			}
			AddMessage("Read completed!");
		}
		else
		{
			AddMessage("Readout Failed! Please turn the car off, disconnect the negative terminal to the battery.");
			AddMessage("Let it sit for 30 seconds, reconnect it, reset the key, and try again.");
		}
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadECU_Worker(object sender, DoWorkEventArgs e)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		VolvoUDSECUInfo volvoUDSECUInfo = ReadUDSECUInfo();
		ConnectSWDLRead();
		ReadoutContainer readoutContainer = new ReadoutContainer
		{
			ModuleType = "ECM"
		};
		ClearMessages();
		AddMessage("Beginning read...");
		try
		{
			AddMessage("Connecting to ECU...");
			List<CANPacket> list = new List<CANPacket>();
			MessageBox.Show("Turn off the ECU. Then click okay and immediately turn it on");
			PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 10u,
				PeriodicMessage = msgStartBootDiagnosticSession.getPassThruMsg(CAN_FLAGS.CAN_EXTENDED)
			};
			instance.StartPeriodicMessage(periodicMessageParameters);
			for (int i = 0; i < 10000; i++)
			{
				list = instance.ReadAddressResponse(instance.GetChannelReference(0), 535490832u, 1, 10u);
				if (list != null && list.Count > 0)
				{
					break;
				}
			}
			instance.StopPeriodicMessage(periodicMessageParameters);
			if (list == null || list.Count <= 0)
			{
				AddMessage("Failed to connect to ECU!");
				return;
			}
			method_3();
			FlashBlockContainer item = new FlashBlockContainer
			{
				Size = 3932160u,
				StartAddress = 0u
			};
			FlashBlockContainer item2 = new FlashBlockContainer
			{
				Size = 2048u,
				StartAddress = 8443904u
			};
			List<FlashBlockContainer> list2 = new List<FlashBlockContainer> { item, item2 };
			internalReadECU_Helper(list2);
			if (list2[0].Data.Length != 3932160)
			{
				throw new Exception("Readout failed! Incorrect flash size received.");
			}
			AddMessage("Readout Successful!");
			byte[] array = new byte[5];
			if (list2[1].Data.Length != 2048)
			{
				throw new Exception("Readout failed! Incorrect ram size received.");
			}
			Array.Copy(list2[1].Data, 1536, array, 0, array.Length);
			volvoUDSECUInfo.Pin = array;
			readoutContainer.FlashData = list2[0].Data;
			readoutContainer.RamData = list2[1].Data;
			readoutContainer.EcuInfo = volvoUDSECUInfo;
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			readoutContainer = null;
		}
		finally
		{
			internalResetECU_Worker(null, null);
		}
		e.Result = readoutContainer;
	}

	protected override void completeLogging()
	{
		AddMessage("Done logging!");
		DiCEJ2534.GetInstance();
	}

	protected override ECUVariables logData(DiCEJ2534 diCEJ2534_0, ECUParameters ecuparameters_0, Stopwatch stopwatch_0)
	{
		return ecuparameters_0.ecuVars;
	}

	protected override void initLogging(ECUParameters ecuparameters_0)
	{
		ClearMessages();
		AddMessage("Logging...");
		DiCEJ2534.GetInstance();
		ECUVariable item = new ECUVariable("Timestamp", "Timestamp", "0x0", "s", word: false, signed: false, 1.0, 0.0, 4);
		ecuparameters_0.ecuVars.Insert(0, item);
		Thread.Sleep(200);
	}

	protected override void internalIdentifyECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Getting ECU Info...");
		Connect(base.SlowTransmitMode);
		VolvoUDSECUInfo volvoUDSECUInfo = ReadUDSECUInfo();
		AddMessage("VIN: " + volvoUDSECUInfo.VIN);
		AddMessage("Hardware Part Number: " + volvoUDSECUInfo.HardwareNumber);
		AddMessage("Boot Part Number: " + volvoUDSECUInfo.BootNumber);
		AddMessage("SIGCFG Part Number: " + volvoUDSECUInfo.SIGCFGNumber);
		AddMessage("EXE Part Number: " + volvoUDSECUInfo.EXENumber);
		AddMessage("DATA Part Number: " + volvoUDSECUInfo.DATANumber);
	}

	protected override void internalIdentifyECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalClearDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Clearing DTCs...");
		DiCEJ2534.GetInstance();
	}

	protected override void internalClearDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Reading DTCs...");
		DiCEJ2534.GetInstance();
	}

	protected override void internalReadDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalResetECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Resetting ECU...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (instance.GetChannelReference(0).BusParams.Protocol != PROTOCOL_TYPE.ISO15765)
		{
			instance.SendMessage(canpacket_9, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: false, 1000u);
			WakeVehicleRaw();
		}
		else
		{
			instance.SendMessage(VolvoUDSFlashProtocol.msgResetECUISO, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, bool_1: false, 1000u);
			WakeVehicle();
		}
		AddMessage("ECU Reset!");
	}

	protected override void internalResetECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			CANChannels = 1,
			RequireDiCEFunctionality = false
		};
	}

	protected override bool ignitionCheck()
	{
		return true;
	}

	protected override bool ignitionLogCheck()
	{
		if (MessageBox.Show("Please start the car and have the engine running. Once this has been completed, click OK to begin logging. Please make sure to stop logging prior to tuning the engine off.", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return false;
		}
		return true;
	}

	public void internalFlashECU_Helper(List<FlashBlockContainer> list_2, ulong ulong_0)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		ulong num = 0uL;
		foreach (FlashBlockContainer item in list_2)
		{
			CANPacket cANPacket = new CANPacket(msgEraseSector);
			CANPacket cANPacket2 = new CANPacket(msgWriteSector);
			item.StartAddress += 2155872256u;
			byte[] bytes = BitConverter.GetBytes(item.StartAddress);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Array.Copy(bytes, 0, cANPacket.data, 8, bytes.Length);
			Array.Copy(bytes, 0, cANPacket2.data, 8, bytes.Length);
			if (instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, 113, 5, 10000u) == null)
			{
				Console.WriteLine("Error erasing sector " + cANPacket.ToString());
			}
			if (instance.SendMessageReadSpecificResponse(cANPacket2, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, 116, 5, 4000u) == null)
			{
				Console.WriteLine("Error writing sector " + cANPacket2.ToString());
			}
			instance.SendMessage(msgFlowCtrlWrite, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: true, 0u);
			Console.WriteLine("Beginning sector " + cANPacket2.ToString());
			int num2 = 0;
			while (num2 < item.FlashPacketList.Count)
			{
				if (num2 % 512 == 0)
				{
					double num3 = (double)num / (double)ulong_0;
					ClearMessages();
					AddMessage("Percent Complete: " + ((num3 > 1.0) ? 1.0 : num3).ToString("P", CultureInfo.InvariantCulture));
				}
				instance.SendMessage(item.FlashPacketList[num2++], instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: false, 0u);
				if (num2 == item.FlashPacketList.Count)
				{
					if (instance.ReadSpecificResponse(instance.GetChannelReference(0), 118, 5, 1500u) != null)
					{
						Console.WriteLine("Wrote Sector: " + cANPacket2.ToString());
					}
					else
					{
						Console.WriteLine("Error writing sector " + cANPacket2.ToString());
					}
				}
				else if (num2 % 32 == 0)
				{
					uint uint_ = 1u;
					List<CANPacket> list = instance.ReadResponse(instance.GetChannelReference(0), ref uint_, 1200u);
					if (list != null && list.Count > 0)
					{
						if (list[0].data[5] != 118)
						{
						}
					}
					else
					{
						Console.WriteLine("Missed ACK");
					}
					instance.SendMessage(msgFlowCtrlWrite, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: false, 0u);
				}
				num += 8L;
			}
		}
	}

	protected void internalReadECU_Helper(List<FlashBlockContainer> list_2)
	{
		ulong num = 0uL;
		ulong num2 = 0uL;
		foreach (FlashBlockContainer item in list_2)
		{
			num += item.Size;
		}
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		foreach (FlashBlockContainer item2 in list_2)
		{
			byte[] array = new byte[item2.Size];
			try
			{
				instance.PassThruIoctl_CLEAR_RX_BUFFER(instance.GetChannelReference(0));
				for (uint num3 = item2.StartAddress; num3 < array.Length + item2.StartAddress; num3 += 2048)
				{
					double num4 = (double)num2 / (double)num;
					ClearMessages();
					AddMessage("Percent Complete: " + num4.ToString("P", CultureInfo.InvariantCulture));
					byte b = (byte)(num3 >> 16);
					byte b2 = (byte)(num3 >> 8);
					byte b3 = (byte)num3;
					CANPacket cANPacket = new CANPacket(msgStartDataReadout);
					cANPacket.data[9] = b;
					cANPacket.data[10] = b2;
					cANPacket.data[11] = b3;
					instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: false, 1000u);
					uint uint_ = 256u;
					byte[] array2 = new byte[2048];
					List<CANPacket> list = instance.ReadResponse(instance.GetChannelReference(0), ref uint_, 10000u);
					if (list != null && list.Count == 256)
					{
						for (int i = 0; i < list.Count; i++)
						{
							Array.Copy(list[i].data, 4, array2, i * 8, 8);
						}
					}
					instance.ReadSpecificResponse(instance.GetChannelReference(0), 99, 5, 3000u);
					uint num5 = num3 - item2.StartAddress;
					Array.Copy(array2, 0L, array, num5, array2.Length);
					num2 += (ulong)array2.Length;
				}
			}
			catch (Exception ex)
			{
				LifecycleLogger.Instance.WriteMessage(ex.Message);
				array = null;
			}
			finally
			{
				ClearMessages();
				AddMessage("Percent Complete: " + 1.ToString("P", CultureInfo.InvariantCulture));
			}
			item2.Data = array;
		}
	}

	protected void method_3()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		CANPacket cANPacket = instance.SendMessageReadSpecificResponse(msgStartBootloaderTransmission, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 252, 5, 1000u);
		if (cANPacket != null)
		{
			FlashBlockContainer flashBlockContainer_ = new FlashBlockContainer
			{
				StartAddress = 0u,
				Data = new byte[byte_1.Length]
			};
			List<CANPacket> list = CopyData(byte_1, flashBlockContainer_, msgBlank29bit);
			for (int i = 0; i < list.Count; i++)
			{
				instance.SendMessage(list[i], instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 100u);
			}
			cANPacket = instance.SendMessageReadSpecificResponse(msgConfirmSBLLoad, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 251, 5, 3000u);
			if (cANPacket == null || cANPacket.data[6] != 168 || cANPacket.data[7] != 232)
			{
				throw new Exception("Failed");
			}
			instance.SendMessage(canpacket_8, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 1000u);
			configSWDLFilterChange();
			instance.PassThruIoctl_CLEAR_RX_BUFFER(instance.GetChannelReference(0));
		}
	}

	protected void configSWDLFilterChange()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		instance.StopFilter(instance.GetChannelReference(0), 0);
		byte[] array = new byte[4] { 0, 0, 7, 255 };
		byte[] array2 = new byte[4] { 0, 0, 7, 232 };
		PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
		{
			ProtocolID = GetProtocolType(),
			RxStatus = 0u,
			TxFlags = 0u,
			Timestamp = 0u,
			ExtraDataIndex = 0u
		};
		array.CopyTo(pASSTHRU_MSG.Data, 0);
		pASSTHRU_MSG.DataSize = (uint)array.Length;
		PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
		{
			ProtocolID = GetProtocolType(),
			RxStatus = 0u,
			TxFlags = 0u,
			Timestamp = 0u,
			ExtraDataIndex = 0u
		};
		array2.CopyTo(pASSTHRU_MSG2.Data, 0);
		pASSTHRU_MSG2.DataSize = (uint)array2.Length;
		List<FilterParameters> list = new List<FilterParameters>();
		FilterParameters item = new FilterParameters
		{
			FilterType = J2534Proxy.FILTER_TYPE.PASS_FILTER,
			MaskMessage = pASSTHRU_MSG,
			PatternMessage = pASSTHRU_MSG2
		};
		list.Add(item);
		try
		{
			instance.ConfigFilter(instance.GetChannelReference(0), list);
		}
		catch (Exception)
		{
			throw new Exception("Failed to configure comm tool!");
		}
	}

	protected static List<CANPacket> CopyData(byte[] byte_2, FlashBlockContainer flashBlockContainer_0, CANPacket canpacket_10)
	{
		List<CANPacket> list = new List<CANPacket>();
		if (byte_2.Length >= flashBlockContainer_0.Data.Length + flashBlockContainer_0.StartAddress)
		{
			Array.Copy(byte_2, flashBlockContainer_0.StartAddress, flashBlockContainer_0.Data, 0L, flashBlockContainer_0.Data.Length);
		}
		int num = 8;
		for (int i = 0; i < flashBlockContainer_0.Data.Length; i += num)
		{
			CANPacket cANPacket = new CANPacket(canpacket_10);
			Array.Copy(flashBlockContainer_0.Data, i, cANPacket.data, 4, (i + num < flashBlockContainer_0.Data.Length) ? num : (flashBlockContainer_0.Data.Length - i));
			list.Add(cANPacket);
		}
		return list;
	}

	protected void sendJumpToSegment(uint uint_0)
	{
		DiCEJ2534.GetInstance();
	}

	protected bool sendValidateData(uint uint_0, byte byte_2)
	{
		DiCEJ2534.GetInstance();
		return false;
	}

	protected void sendEraseSegment()
	{
		DiCEJ2534.GetInstance();
	}

	protected byte getDataBlockChecksum(int int_1, int int_2, byte[] byte_2)
	{
		uint num = 0u;
		for (int i = int_1; i < int_2; i++)
		{
			num += byte_2[i];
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

	protected virtual List<ModuleContainer> ModuleList()
	{
		return list_1;
	}

	public override bool IsBruteForceSupported()
	{
		return false;
	}

	static Volvo2015VEADensoFlashProtocol()
	{
		msgECUReadSectorResponse = new CANPacket(new byte[8] { 3, 99, 66, 73, 255, 254, 192, 16 }, 2024, PROTOCOL_TYPE.CAN);
		msgStartBootDiagnosticSession = new CANPacket(new byte[8] { 2, 16, 2, 0, 0, 0, 0, 0 }, 535433457, PROTOCOL_TYPE.CAN);
		msgStartBootloaderTransmission = new CANPacket(new byte[8] { 7, 188, 255, 248, 67, 0, 13, 8 }, 535433457, PROTOCOL_TYPE.CAN);
		msgConfirmSBLLoad = new CANPacket(new byte[8] { 202, 128, 37, 1, 79, 38, 0, 107 }, 535433457, PROTOCOL_TYPE.CAN);
		canpacket_8 = new CANPacket(new byte[8] { 1, 189, 0, 0, 0, 0, 0, 0 }, 535433457, PROTOCOL_TYPE.CAN);
		msgBlank29bit = new CANPacket(new byte[8], 535433457, PROTOCOL_TYPE.CAN);
		msgStartDataReadout = new CANPacket(new byte[8] { 7, 35, 1, 0, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		canpacket_9 = new CANPacket(new byte[8] { 7, 17, 2, 0, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		msgBlank11bit = new CANPacket(new byte[8], 2016, PROTOCOL_TYPE.CAN);
		msgEraseSector = new CANPacket(new byte[8] { 7, 49, 0, 1, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		msgWriteSector = new CANPacket(new byte[8] { 7, 52, 1, 0, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		msgFlowCtrlWrite = new CANPacket(new byte[8] { 1, 54, 0, 0, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		byte_1 = new byte[3328]
		{
			255, 248, 71, 0, 255, 248, 239, 208, 255, 248,
			71, 64, 255, 248, 71, 64, 255, 248, 71, 64,
			255, 248, 71, 64, 255, 248, 71, 64, 255, 248,
			71, 64, 255, 248, 71, 64, 255, 248, 71, 64,
			255, 248, 71, 64, 255, 248, 71, 164, 255, 248,
			71, 64, 255, 248, 71, 64, 255, 248, 71, 64,
			255, 248, 71, 64, 255, 248, 71, 64, 255, 248,
			71, 64, 255, 248, 71, 64, 255, 248, 71, 64,
			255, 248, 71, 64, 255, 248, 71, 64, 255, 248,
			71, 64, 255, 248, 71, 64, 255, 248, 71, 64,
			255, 248, 71, 64, 255, 248, 71, 64, 255, 248,
			71, 64, 255, 248, 71, 64, 255, 248, 71, 64,
			255, 248, 71, 64, 255, 248, 71, 64, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			255, 248, 71, 80, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 145, 20, 210, 11, 34, 17,
			34, 17, 210, 10, 66, 11, 0, 9, 1, 2,
			5, 240, 255, 15, 33, 89, 65, 14, 1, 240,
			242, 32, 100, 18, 210, 6, 34, 66, 210, 6,
			66, 11, 0, 9, 160, 106, 0, 9, 165, 0,
			0, 0, 255, 254, 0, 0, 255, 248, 76, 232,
			255, 248, 195, 96, 255, 248, 77, 184, 0, 2,
			6, 240, 255, 15, 32, 105, 203, 240, 64, 14,
			175, 254, 0, 9, 71, 241, 79, 34, 255, 11,
			255, 27, 255, 43, 255, 59, 255, 75, 255, 91,
			255, 107, 255, 123, 255, 139, 255, 155, 255, 171,
			255, 187, 79, 82, 79, 98, 6, 224, 192, 17,
			97, 96, 225, 0, 38, 16, 176, 43, 98, 96,
			79, 102, 79, 86, 251, 249, 250, 249, 249, 249,
			248, 249, 247, 249, 246, 249, 245, 249, 244, 249,
			243, 249, 242, 249, 241, 249, 240, 249, 79, 38,
			71, 245, 0, 43, 0, 9, 0, 9, 6, 240,
			8, 0, 1, 0, 150, 16, 38, 17, 100, 97,
			0, 9, 0, 9, 0, 9, 0, 9, 0, 9,
			118, 64, 4, 0, 149, 0, 38, 65, 98, 97,
			0, 9, 0, 9, 0, 9, 0, 9, 0, 9,
			175, 254, 0, 9, 0, 9, 1, 240, 242, 32,
			102, 18, 209, 8, 101, 18, 103, 99, 4, 0,
			51, 144, 55, 88, 55, 70, 139, 6, 5, 240,
			200, 48, 96, 81, 54, 76, 202, 128, 37, 1,
			33, 98, 0, 107, 0, 0, 255, 248, 195, 96,
			209, 32, 210, 33, 99, 16, 34, 50, 210, 32,
			113, 1, 96, 20, 66, 139, 67, 16, 139, 251,
			210, 29, 209, 30, 33, 34, 210, 30, 66, 11,
			0, 9, 210, 29, 209, 30, 34, 18, 215, 30,
			71, 11, 0, 9, 32, 8, 137, 247, 0, 9,
			209, 28, 210, 28, 51, 33, 64, 1, 33, 48,
			1, 0, 0, 17, 51, 16, 230, 127, 137, 82,
			0, 9, 1, 0, 0, 35, 51, 16, 137, 45,
			0, 9, 1, 0, 0, 49, 51, 16, 137, 48,
			0, 9, 1, 0, 0, 52, 51, 16, 137, 51,
			0, 9, 1, 0, 0, 54, 51, 16, 137, 54,
			0, 9, 1, 0, 0, 55, 51, 16, 230, 127,
			137, 56, 0, 9, 230, 16, 160, 53, 0, 9,
			0, 0, 255, 248, 73, 0, 255, 248, 192, 0,
			255, 248, 192, 8, 255, 248, 193, 152, 255, 248,
			73, 96, 255, 248, 193, 156, 0, 0, 0, 0,
			255, 248, 73, 12, 255, 248, 195, 52, 255, 248,
			193, 164, 210, 2, 66, 11, 0, 9, 175, 181,
			0, 9, 0, 0, 255, 248, 75, 52, 210, 2,
			66, 11, 0, 9, 175, 173, 0, 9, 0, 0,
			255, 248, 75, 180, 210, 2, 66, 11, 0, 9,
			175, 165, 0, 9, 0, 0, 255, 248, 74, 32,
			210, 2, 66, 11, 0, 9, 175, 157, 0, 9,
			0, 0, 255, 248, 74, 96, 209, 2, 65, 11,
			0, 9, 175, 149, 0, 9, 0, 0, 255, 248,
			76, 136, 0, 107, 0, 9, 8, 7, 113, 66,
			73, 84, 66, 79, 88, 9, 0, 9, 79, 34,
			230, 0, 209, 14, 96, 17, 200, 4, 137, 21,
			146, 22, 209, 12, 33, 33, 146, 19, 209, 11,
			33, 33, 209, 11, 210, 12, 211, 12, 99, 50,
			50, 60, 99, 22, 34, 50, 114, 4, 99, 18,
			34, 50, 210, 8, 97, 34, 113, 8, 34, 18,
			230, 1, 0, 9, 79, 38, 6, 123, 0, 4,
			0, 0, 255, 255, 208, 66, 255, 255, 208, 90,
			255, 255, 209, 72, 255, 248, 193, 164, 255, 248,
			193, 156, 79, 34, 0, 9, 0, 9, 0, 9,
			209, 18, 98, 18, 83, 17, 50, 55, 139, 48,
			0, 9, 2, 0, 255, 255, 209, 15, 33, 33,
			210, 15, 98, 34, 50, 60, 99, 38, 209, 14,
			33, 50, 99, 34, 209, 14, 33, 50, 146, 16,
			209, 13, 33, 33, 209, 13, 98, 18, 114, 8,
			33, 34, 209, 12, 65, 11, 0, 9, 209, 5,
			96, 17, 200, 2, 137, 248, 0, 9, 0, 9,
			175, 217, 0, 9, 0, 2, 255, 248, 192, 0,
			255, 255, 208, 50, 255, 248, 193, 152, 255, 255,
			209, 40, 255, 255, 209, 44, 255, 255, 208, 34,
			255, 248, 192, 4, 255, 248, 76, 208, 209, 3,
			210, 4, 33, 34, 17, 33, 79, 38, 0, 11,
			0, 9, 0, 0, 255, 248, 192, 0, 0, 0,
			0, 0, 79, 34, 209, 8, 210, 8, 51, 33,
			80, 1, 33, 50, 209, 7, 210, 6, 83, 33,
			33, 50, 228, 81, 209, 6, 65, 11, 0, 9,
			79, 38, 0, 11, 0, 9, 0, 0, 255, 248,
			195, 60, 255, 248, 193, 164, 255, 248, 195, 56,
			255, 248, 76, 80, 79, 34, 209, 9, 210, 9,
			51, 33, 80, 1, 33, 50, 209, 8, 210, 7,
			83, 33, 33, 50, 209, 7, 210, 8, 33, 34,
			228, 116, 209, 7, 65, 11, 0, 9, 79, 38,
			0, 11, 0, 9, 255, 248, 195, 72, 255, 248,
			193, 164, 255, 248, 195, 68, 255, 248, 195, 76,
			0, 0, 0, 0, 255, 248, 76, 80, 79, 34,
			210, 13, 209, 13, 34, 18, 215, 13, 71, 11,
			0, 9, 1, 0, 1, 0, 210, 9, 98, 34,
			50, 16, 139, 246, 0, 9, 209, 9, 65, 75,
			210, 9, 209, 10, 65, 11, 100, 34, 101, 12,
			37, 88, 141, 16, 98, 83, 134, 44, 160, 35,
			96, 35, 0, 0, 255, 248, 193, 156, 0, 0,
			0, 0, 255, 248, 73, 12, 255, 248, 78, 200,
			255, 248, 195, 68, 255, 248, 79, 92, 210, 28,
			108, 34, 110, 34, 221, 28, 2, 240, 169, 4,
			1, 0, 85, 1, 34, 17, 226, 232, 44, 32,
			114, 152, 44, 32, 230, 128, 102, 108, 96, 213,
			70, 16, 143, 252, 78, 155, 226, 208, 96, 83,
			44, 32, 96, 12, 32, 8, 6, 0, 0, 225,
			139, 22, 0, 9, 210, 14, 4, 0, 250, 0,
			177, 153, 101, 34, 102, 12, 38, 104, 6, 0,
			0, 226, 139, 11, 0, 9, 228, 118, 209, 10,
			65, 11, 0, 9, 210, 7, 1, 0, 1, 0,
			99, 34, 51, 28, 34, 50, 160, 3, 0, 9,
			209, 6, 65, 11, 0, 9, 79, 38, 0, 11,
			0, 9, 0, 0, 255, 248, 195, 68, 255, 248,
			193, 164, 255, 248, 76, 80, 255, 248, 76, 136,
			79, 34, 209, 21, 210, 21, 51, 33, 80, 1,
			33, 50, 209, 20, 210, 19, 83, 33, 33, 50,
			209, 19, 226, 0, 33, 34, 209, 15, 210, 17,
			99, 18, 100, 34, 67, 8, 67, 0, 210, 16,
			34, 50, 210, 13, 209, 15, 98, 34, 33, 34,
			210, 15, 66, 11, 0, 9, 209, 14, 226, 0,
			33, 34, 17, 33, 209, 13, 33, 34, 209, 5,
			33, 34, 17, 33, 228, 99, 209, 11, 65, 11,
			0, 9, 79, 38, 0, 11, 0, 9, 255, 248,
			195, 60, 255, 248, 193, 164, 255, 248, 195, 56,
			255, 248, 195, 64, 255, 248, 192, 0, 255, 248,
			193, 152, 255, 248, 73, 96, 255, 248, 193, 156,
			255, 248, 195, 52, 255, 248, 76, 80, 79, 34,
			209, 10, 210, 10, 83, 33, 33, 50, 209, 10,
			210, 8, 51, 33, 80, 1, 33, 50, 1, 0,
			0, 1, 51, 16, 137, 15, 230, 49, 209, 6,
			65, 11, 0, 9, 79, 38, 0, 11, 0, 9,
			0, 0, 255, 248, 195, 80, 255, 248, 193, 164,
			255, 248, 195, 84, 255, 248, 76, 136, 209, 5,
			65, 75, 210, 5, 209, 6, 65, 11, 100, 34,
			98, 12, 34, 40, 137, 8, 114, 16, 160, 20,
			96, 35, 255, 248, 78, 200, 255, 248, 195, 80,
			255, 248, 79, 92, 215, 11, 1, 0, 85, 1,
			39, 17, 229, 32, 228, 208, 210, 9, 98, 34,
			34, 80, 34, 64, 4, 1, 134, 71, 176, 250,
			101, 35, 228, 113, 5, 0, 208, 209, 69, 40,
			209, 4, 65, 11, 0, 9, 79, 38, 0, 11,
			0, 9, 255, 255, 169, 4, 255, 248, 195, 80,
			255, 248, 76, 80, 79, 34, 210, 9, 227, 4,
			34, 50, 210, 8, 225, 3, 34, 16, 50, 65,
			0, 1, 114, 4, 34, 82, 210, 5, 209, 5,
			33, 34, 209, 5, 65, 11, 0, 9, 79, 38,
			0, 11, 0, 9, 255, 248, 192, 0, 255, 248,
			192, 8, 255, 248, 193, 152, 255, 248, 73, 96,
			79, 34, 210, 12, 227, 4, 34, 50, 210, 11,
			225, 3, 34, 16, 225, 127, 50, 17, 0, 1,
			209, 9, 97, 16, 50, 17, 0, 2, 50, 97,
			0, 3, 210, 5, 209, 7, 33, 34, 209, 7,
			65, 11, 0, 9, 79, 38, 0, 11, 0, 9,
			0, 0, 255, 248, 192, 0, 255, 248, 192, 8,
			255, 248, 195, 52, 255, 248, 193, 152, 255, 248,
			73, 96, 79, 34, 1, 0, 1, 0, 65, 16,
			0, 9, 0, 9, 0, 9, 0, 9, 139, 249,
			79, 38, 0, 11, 0, 9, 79, 34, 146, 59,
			209, 31, 33, 33, 209, 31, 49, 25, 16, 1,
			210, 31, 209, 31, 33, 34, 210, 31, 209, 32,
			33, 34, 146, 48, 209, 31, 33, 33, 146, 45,
			209, 31, 33, 33, 210, 31, 209, 31, 33, 34,
			210, 25, 209, 31, 33, 34, 146, 37, 209, 26,
			33, 33, 146, 33, 209, 29, 33, 33, 210, 25,
			209, 28, 33, 34, 210, 19, 209, 28, 33, 34,
			146, 26, 209, 24, 33, 33, 209, 13, 49, 25,
			0, 1, 209, 25, 226, 0, 33, 34, 17, 33,
			146, 13, 209, 23, 33, 33, 146, 10, 209, 23,
			33, 33, 209, 23, 226, 0, 33, 34, 17, 33,
			226, 0, 209, 21, 33, 32, 79, 38, 0, 107,
			255, 255, 0, 8, 7, 8, 3, 8, 255, 255,
			208, 10, 255, 255, 208, 0, 31, 160, 0, 0,
			255, 255, 209, 32, 0, 3, 255, 255, 255, 255,
			209, 36, 255, 255, 209, 48, 255, 255, 209, 16,
			31, 128, 0, 0, 255, 255, 209, 0, 255, 255,
			209, 4, 255, 255, 209, 80, 255, 255, 209, 64,
			255, 255, 209, 68, 255, 248, 193, 156, 255, 255,
			208, 66, 255, 255, 208, 50, 255, 248, 192, 0,
			255, 248, 195, 53, 79, 34, 2, 240, 200, 48,
			97, 33, 7, 240, 63, 255, 134, 31, 5, 224,
			192, 16, 34, 17, 84, 36, 6, 224, 12, 4,
			36, 121, 18, 68, 133, 38, 4, 0, 224, 0,
			134, 15, 129, 38, 96, 80, 2, 0, 15, 255,
			201, 252, 134, 8, 37, 0, 0, 0, 5, 219,
			129, 82, 224, 0, 129, 81, 132, 81, 134, 0,
			128, 81, 103, 97, 39, 41, 39, 75, 38, 113,
			6, 224, 192, 0, 97, 97, 134, 24, 38, 17,
			98, 80, 134, 46, 37, 32, 79, 38, 0, 107,
			0, 9, 0, 9, 0, 9, 0, 9, 0, 9,
			0, 107, 78, 240, 127, 248, 102, 83, 231, 0,
			5, 240, 242, 32, 98, 82, 225, 169, 65, 24,
			238, 7, 47, 34, 31, 113, 87, 241, 55, 66,
			137, 22, 98, 82, 103, 242, 50, 120, 31, 33,
			49, 121, 48, 0, 139, 245, 49, 89, 48, 0,
			143, 1, 238, 0, 238, 5, 49, 73, 48, 0,
			139, 1, 160, 2, 238, 6, 46, 232, 137, 22,
			176, 30, 100, 99, 160, 19, 0, 9, 0, 0,
			204, 1, 231, 0, 129, 19, 31, 113, 230, 100,
			98, 82, 160, 4, 47, 34, 98, 82, 103, 242,
			50, 120, 31, 33, 87, 241, 55, 98, 139, 248,
			0, 0, 204, 0, 129, 19, 211, 3, 67, 75,
			96, 227, 127, 8, 78, 244, 0, 107, 0, 0,
			255, 248, 79, 64, 230, 169, 70, 24, 54, 105,
			48, 0, 139, 6, 6, 240, 168, 16, 54, 73,
			48, 0, 139, 1, 226, 16, 38, 32, 226, 80,
			0, 11, 36, 32, 0, 9, 79, 34, 214, 5,
			98, 96, 34, 40, 139, 13, 211, 4, 67, 75,
			98, 12, 34, 40, 137, 5, 160, 8, 0, 57,
			255, 248, 195, 88, 255, 248, 78, 248, 226, 1,
			214, 2, 38, 32, 224, 0, 79, 38, 0, 107,
			255, 248, 195, 88, 78, 240, 14, 240, 168, 17,
			225, 0, 46, 16, 176, 29, 126, 67, 5, 0,
			196, 1, 4, 0, 252, 1, 46, 81, 14, 240,
			201, 80, 46, 65, 191, 127, 98, 225, 229, 80,
			228, 8, 214, 7, 69, 40, 68, 24, 96, 86,
			68, 16, 143, 252, 70, 171, 6, 0, 252, 0,
			46, 97, 191, 113, 98, 225, 224, 0, 78, 244,
			0, 107, 128, 255, 128, 0, 214, 4, 98, 97,
			34, 40, 137, 7, 1, 0, 170, 0, 38, 17,
			175, 99, 98, 97, 0, 0, 255, 255, 169, 2,
			0, 107, 0, 9, 78, 240, 6, 240, 128, 184,
			70, 40, 52, 98, 143, 4, 226, 0, 2, 0,
			170, 32, 160, 43, 0, 9, 6, 240, 128, 180,
			70, 40, 52, 98, 139, 3, 2, 0, 170, 16,
			160, 34, 0, 9, 6, 240, 128, 176, 70, 40,
			52, 98, 139, 3, 2, 0, 170, 8, 160, 25,
			0, 9, 6, 240, 128, 160, 70, 40, 52, 98,
			139, 3, 2, 0, 170, 4, 160, 16, 0, 9,
			6, 240, 128, 144, 70, 40, 52, 98, 139, 3,
			2, 0, 170, 2, 160, 7, 0, 9, 6, 240,
			128, 128, 70, 40, 52, 98, 139, 1, 2, 0,
			170, 1, 222, 9, 96, 35, 129, 225, 211, 9,
			67, 11, 133, 225, 62, 105, 48, 0, 143, 7,
			224, 0, 0, 0, 170, 0, 129, 225, 211, 4,
			67, 11, 133, 225, 224, 1, 78, 244, 0, 107,
			0, 0, 255, 255, 169, 0, 255, 248, 78, 24,
			79, 34, 5, 240, 200, 48, 96, 81
		};
	}
}
