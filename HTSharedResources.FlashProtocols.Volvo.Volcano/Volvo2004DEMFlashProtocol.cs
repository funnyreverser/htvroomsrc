using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using HT.CC;
using HT.CC.Logging;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.DTCs;
using HTSharedResources.Exceptions;

namespace HTSharedResources.FlashProtocols.Volvo.Volcano;

public class Volvo2004DEMFlashProtocol : VolvoVolcanoFlashProtocol
{
	private readonly List<ModuleContainer> list_1 = new List<ModuleContainer>
	{
		new ModuleContainer
		{
			ModuleID = 1u,
			ModuleName = "Brake Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 26u,
			ModuleName = "Differential Electronic Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 32u,
			ModuleName = "Suspension Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 40u,
			ModuleName = "Steering Angle Sensor",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 73u,
			ModuleName = "Steering Wheel Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 80u,
			ModuleName = "Central Electronic Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 110u,
			ModuleName = "Transmission Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 112u,
			ModuleName = "Headlight Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 122u,
			ModuleName = "Engine Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 81u,
			ModuleName = "Driver Information Module",
			ModuleIsOnHighSpeedBus = false
		},
		new ModuleContainer
		{
			ModuleID = 88u,
			ModuleName = "SRS Airbag Module",
			ModuleIsOnHighSpeedBus = false
		}
	};

	protected static readonly CANPacket msgCANSetTime;

	protected static readonly CANPacket msgCANChooseSegmentPrefix;

	protected static readonly CANPacket msgCANCommitSegmentPrefix;

	protected static readonly CANPacket msgCANECUReset;

	protected static readonly CANPacket msgCANEndData;

	protected static readonly CANPacket canpacket_6;

	protected static readonly CANPacket msgCANStartSBL;

	protected static readonly CANPacket msgCANStartPBL;

	protected static readonly CANPacket msgCANReadECMHardwareNumber;

	protected static readonly CANPacket canpacket_7;

	protected static readonly CANPacket msgCANSendPin;

	protected static readonly CANPacket msgCANWritePin;

	protected static readonly CANPacket msgCANWriteKey;

	protected static readonly CANPacket msgCANRelockImmo;

	protected static readonly CANPacket canpacket_8;

	protected static readonly CANPacket msgCEMEngineState;

	private static readonly byte[] byte_0;

	private static readonly byte[] byte_1;

	public Volvo2004DEMFlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override ModuleType GetModule()
	{
		return ModuleType.DEM;
	}

	public override string GetSystemType()
	{
		return "GEN2";
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_250000;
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
		return 28.0;
	}

	public override string ReadVIN()
	{
		return vmethod_1().VIN;
	}

	public override GClass1 vmethod_1()
	{
		GClass1 gClass = new GClass1();
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		StartPeriodicTesterMessageCAN();
		Thread.Sleep(500);
		List<CANPacket> list = instance.SendMessageReadResponse(VolvoVolcanoFlashProtocol.canpacket_1, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 6, 3000u);
		List<CANPacket> list2 = instance.SendMessageReadResponse(VolvoVolcanoFlashProtocol.canpacket_5, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 4, 3000u);
		StopPeriodicTesterMessageCAN();
		byte[] sourceArray = VolvoVolcanoFlashProtocol.accumulateMultiResponseData(list2).ToArray();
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
			AddMessage("Error getting ECU data.");
		}
		string vIN = "";
		if (list.Count > 0)
		{
			vIN = VolvoVINFormat.FindVINInString(HTUtils.smethod_7(VolvoVolcanoFlashProtocol.accumulateMultiResponseString(list)));
		}
		else
		{
			AddMessage("Error identifying vehicle from CEM!");
		}
		gClass.EXENumber = string_;
		gClass.SIGCFGNumber = sIGCFGNumber;
		gClass.SIGCFGAddress = num;
		gClass.EXEAddress = num2;
		gClass.VIN = vIN;
		return gClass;
	}

	protected override void internalFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		object result = e.Result;
		if (result is bool)
		{
			if ((bool)result)
			{
				AddMessage("Flash completed!");
			}
			else
			{
				AddMessage("Flash Failed! Please turn the car off, disconnect the negative terminal to the battery.");
				AddMessage("Let it sit for 30 seconds, reconnect it, reset the key, and try again.");
				AddMessage("If this has failed multilpe times, please try a Recovery Flash from the File menu.");
			}
		}
		base.IsDoneWithOperation = true;
	}

	protected override void internalFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		byte[] obj = e.Argument as byte[];
		if (base.SlowTransmitMode)
		{
			MessageBox.Show("This DiCE unit is only capable of slow transmit mode. The flash may take longer than normal (up to 25 minutes in slow transmit mode).", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		ClearMessages();
		AddMessage("Beginning flash...");
		LifecycleLogger.Instance.WriteMessage("Beginning flash");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		FlashBlockContainer flashBlockContainer = new FlashBlockContainer
		{
			StartAddress = 24576u,
			Data = new byte[8192]
		};
		List<CANPacket> list = VolvoVolcanoFlashProtocol.smethod_1(obj, flashBlockContainer);
		CANPacket cANPacket = new CANPacket(list);
		FlashBlockContainer flashBlockContainer2 = new FlashBlockContainer
		{
			StartAddress = 65536u,
			Data = new byte[196608]
		};
		List<CANPacket> list2 = VolvoVolcanoFlashProtocol.smethod_1(obj, flashBlockContainer2);
		CANPacket cANPacket2 = new CANPacket(list2);
		System.Timers.Timer timer = new System.Timers.Timer();
		Stopwatch stopwatch_0 = Stopwatch.StartNew();
		bool flag = true;
		try
		{
			LifecycleLogger.Instance.WriteMessage("Entering SBL");
			vmethod_2();
			if (!base.SlowTransmitMode)
			{
				timer.Elapsed += delegate
				{
					ClearMessages();
					double num5 = (double)stopwatch_0.ElapsedMilliseconds / 1000.0 / FlashTime();
					AddMessage("Percent Complete: " + ((num5 > 1.0) ? 1.0 : num5).ToString("P", CultureInfo.InvariantCulture));
				};
				timer.Interval = 1000.0;
				stopwatch_0.Start();
				timer.Start();
			}
			LifecycleLogger.Instance.WriteMessage("Erasing ECU");
			sendJumpToSegment(24576u);
			sendEraseSegment();
			sendJumpToSegment(65536u);
			sendEraseSegment();
			sendJumpToSegment(131072u);
			sendEraseSegment();
			sendJumpToSegment(196608u);
			sendEraseSegment();
			LifecycleLogger.Instance.WriteMessage("Flashing segment 1...");
			sendJumpToSegment(flashBlockContainer.StartAddress);
			List<FlashBlockContainer> obj2 = new List<FlashBlockContainer> { flashBlockContainer, flashBlockContainer2 };
			ulong num = 0uL;
			ulong num2 = 0uL;
			foreach (FlashBlockContainer item in obj2)
			{
				num += (ulong)item.Data.Length;
			}
			if (!base.SlowTransmitMode)
			{
				instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 240000u);
			}
			else
			{
				foreach (CANPacket item2 in list)
				{
					if (num2 % 3072L == 0L)
					{
						double num3 = (double)num2 / (double)num;
						ClearMessages();
						AddMessage("Percent Complete: " + num3.ToString("P", CultureInfo.InvariantCulture));
					}
					instance.SendMessage(item2, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 500u);
					num2 += 6L;
				}
			}
			sendJumpToSegment(flashBlockContainer.StartAddress);
			if (!sendValidateData(flashBlockContainer.StartAddress + (uint)flashBlockContainer.Data.Length, getDataBlockChecksum(0, flashBlockContainer.Data.Length, flashBlockContainer.Data)))
			{
				throw new Exception("Checksum Error Flashing Segment 1 ECU!");
			}
			LifecycleLogger.Instance.WriteMessage("Flashing segment 2...");
			sendJumpToSegment(flashBlockContainer2.StartAddress);
			if (!base.SlowTransmitMode)
			{
				instance.SendMessage(cANPacket2, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 480000u);
			}
			else
			{
				foreach (CANPacket item3 in list2)
				{
					if (num2 % 3072L == 0L)
					{
						double num4 = (double)num2 / (double)num;
						ClearMessages();
						AddMessage("Percent Complete: " + num4.ToString("P", CultureInfo.InvariantCulture));
					}
					instance.SendMessage(item3, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 500u);
					num2 += 6L;
				}
			}
			sendJumpToSegment(flashBlockContainer2.StartAddress);
			if (!sendValidateData(flashBlockContainer2.StartAddress + (uint)flashBlockContainer2.Data.Length, getDataBlockChecksum(0, flashBlockContainer2.Data.Length, flashBlockContainer2.Data)))
			{
				throw new Exception("Checksum Error Flashing Segment 2 ECU!");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			Console.WriteLine(ex.ToString());
			LifecycleLogger.Instance.WriteMessage(ex.Message);
		}
		finally
		{
			timer.Stop();
			stopwatch_0.Stop();
			ClearMessages();
			AddMessage("Percent Complete: " + 1.ToString("P", CultureInfo.InvariantCulture));
			internalResetECU_Worker(null, null);
			internalClearDTCsECU_Worker(null, null);
			e.Result = flag;
			LifecycleLogger.Instance.WriteMessage($"Exiting flash. Flash successful?: {flag}");
		}
	}

	protected override void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		if (MessageBox.Show("In order to perform a recovery flash, the DiCE unit must be connected to an external 12v power supply, through use of the barrel connector. Please ensure this is connected now. Would you like to continue?", "Recovery Flash", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
		{
			return;
		}
		ClearMessages();
		AddMessage("Beginning recovery flash...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(0),
			Interval = 5u,
			PeriodicMessage = VolvoVolcanoFlashProtocol.msgCANSilence.getPassThruMsg(GetMsgFlags())
		};
		PeriodicMessageParameters periodicMessageParameters2 = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(1),
			Interval = 5u,
			PeriodicMessage = VolvoVolcanoFlashProtocol.msgCANSilence.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
		};
		instance.StartPeriodicMessage(periodicMessageParameters);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StartPeriodicMessage(periodicMessageParameters2);
		}
		if (MessageBox.Show("Disconnect the negative battery terminal, let it sit off for 10 seconds, and reconnect it. Once this has been completed, click OK to continue.", "Recovery Flash", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			if (GetCANMSBaud() != BAUD_RATE.NULL)
			{
				instance.StopPeriodicMessage(periodicMessageParameters2);
			}
			instance.StopPeriodicMessage(periodicMessageParameters);
			internalResetECU_Worker(null, null);
		}
		else
		{
			if (GetCANMSBaud() != BAUD_RATE.NULL)
			{
				instance.StopPeriodicMessage(periodicMessageParameters2);
			}
			instance.StopPeriodicMessage(periodicMessageParameters);
			internalFlashECU_Worker(null, e);
		}
	}

	protected override void internalRecoveryFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		object result = e.Result;
		if (result is bool)
		{
			if ((bool)result)
			{
				AddMessage("Flash completed!");
			}
			else
			{
				AddMessage("Recovery Flash Failed! Please turn the car off, disconnect the negative terminal to the battery.");
				AddMessage("Let it sit for 30 seconds, reconnect it, reset the key, and try again.");
			}
		}
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		if (e.Result is ReadoutContainer readoutContainer_ && userLicense != null)
		{
			try
			{
				WebInt.SendTune(WebInt.GetOriTune(userLicense, readoutContainer_));
				AddMessage("Read completed!");
			}
			catch (Exception)
			{
				AddMessage("Failed to upload tune to server! Please make sure your internet connection is working and try again.");
			}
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
		ReadoutContainer readoutContainer = new ReadoutContainer
		{
			ModuleType = GetModule().ToString()
		};
		ClearMessages();
		AddMessage("Beginning read...");
		LifecycleLogger.Instance.WriteMessage("Beginning read");
		try
		{
			LifecycleLogger.Instance.WriteMessage("Entering SBL");
			vmethod_2();
			FlashBlockContainer item = new FlashBlockContainer
			{
				StartAddress = 0u,
				Size = 262144u
			};
			List<FlashBlockContainer> list = new List<FlashBlockContainer> { item };
			internalReadECU_Helper(list);
			if (list.Count != 1)
			{
				throw new Exception("Readout Incorrect!");
			}
			readoutContainer.FlashData = list[0].Data;
			readoutContainer.RamData = new byte[4];
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			readoutContainer = null;
			LifecycleLogger.Instance.WriteMessage(ex.Message);
		}
		finally
		{
			internalResetECU_Worker(null, null);
		}
		e.Result = readoutContainer;
	}

	protected override void completeLogging()
	{
		throw new NotImplementedException("Not available for this module!");
	}

	protected override ECUVariables logData(DiCEJ2534 diCEJ2534_0, ECUParameters ecuparameters_0, Stopwatch stopwatch_0)
	{
		throw new NotImplementedException("Not available for this module!");
	}

	protected override void initLogging(ECUParameters ecuparameters_0)
	{
		throw new NotImplementedException("Not available for this module!");
	}

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			CANChannels = 2,
			ISO9141Channels = 1,
			RequireDiCEFunctionality = true
		};
	}

	public override bool Connect(bool slowTransmitMode = false)
	{
		SetSlowTransmitMode(slowTransmitMode);
		return this.Connect2004P2();
	}

	protected virtual void internalReadECU_Helper(List<FlashBlockContainer> list_2)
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
				for (uint num3 = item2.StartAddress; num3 < array.Length + item2.StartAddress; num3 += 6)
				{
					if (num3 % 3072 == 0)
					{
						double num4 = (double)num2 / (double)num;
						ClearMessages();
						AddMessage("Percent Complete: " + num4.ToString("P", CultureInfo.InvariantCulture));
					}
					byte b = (byte)(num3 >> 16);
					byte b2 = (byte)(num3 >> 8);
					byte b3 = (byte)num3;
					CANPacket cANPacket = new CANPacket(new byte[8] { 26, 182, 0, b, b2, b3, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
					int num5 = 1;
					CANPacket cANPacket2;
					do
					{
						cANPacket2 = instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 189, 5, 1000u);
						num5++;
						if (num5 == 5)
						{
							throw new MessageNotReceivedException(cANPacket);
						}
					}
					while (cANPacket2 == null);
					uint num6 = num3 - item2.StartAddress;
					int num7 = (int)((num6 + 6 < array.Length) ? 6L : (array.Length - num6));
					Array.Copy(cANPacket2.data, 6L, array, num6, num7);
					num2 += (ulong)num7;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				array = null;
				LifecycleLogger.Instance.WriteMessage(ex.Message);
			}
			finally
			{
				ClearMessages();
				AddMessage("Percent Complete: " + 1.ToString("P", CultureInfo.InvariantCulture));
			}
			item2.Data = array;
		}
	}

	protected virtual void vmethod_2()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		SilenceVehicle();
		if (instance.SendMessageReadSpecificResponse(msgCANStartPBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 198, 5, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartPBL);
		}
		List<byte[]> list = vmethod_3();
		FlashBlockContainer flashBlockContainer = new FlashBlockContainer
		{
			StartAddress = 0u,
			Data = new byte[list[0].Length]
		};
		FlashBlockContainer flashBlockContainer2 = new FlashBlockContainer
		{
			StartAddress = 0u,
			Data = new byte[list[1].Length]
		};
		List<CANPacket> list2 = VolvoVolcanoFlashProtocol.smethod_1(list[0], flashBlockContainer);
		List<CANPacket> list3 = VolvoVolcanoFlashProtocol.smethod_1(list[1], flashBlockContainer2);
		flashBlockContainer.StartAddress = 49152u;
		flashBlockContainer2.StartAddress = 57344u;
		if (!base.SlowTransmitMode)
		{
			CANPacket cANPacket = new CANPacket(list2);
			sendJumpToSegment(flashBlockContainer.StartAddress);
			instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 10000u);
			sendJumpToSegment(flashBlockContainer.StartAddress);
			if (!sendValidateData(flashBlockContainer.StartAddress + (uint)list[0].Length, getDataBlockChecksum(0, list[0].Length, list[0])))
			{
				throw new NotSupportedException("Slow mode for DEM not implemented yet");
			}
			cANPacket = new CANPacket(list3);
			sendJumpToSegment(flashBlockContainer2.StartAddress);
			instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 10000u);
			sendJumpToSegment(flashBlockContainer2.StartAddress);
			if (!sendValidateData(flashBlockContainer2.StartAddress + (uint)list[1].Length, getDataBlockChecksum(0, list[1].Length, list[1])))
			{
				MessageBox.Show("Fast download mode failed. If you're seeing this message, your DiCE is not operating properly and should be replaced (contact Hilton Tuning for more info), but the software will continue to try and work around the issue. Click Okay to retry with slow download mode...", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			sendJumpToSegment(49152u);
			if (instance.SendMessageReadSpecificResponse(msgCANStartSBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 160, 5, 5000u) == null)
			{
				throw new MessageNotReceivedException(msgCANStartSBL);
			}
			return;
		}
		throw new NotSupportedException("Slow mode for DEM not implemented yet");
	}

	protected void sendJumpToSegment(uint uint_0)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		CANPacket cANPacket = new CANPacket(msgCANChooseSegmentPrefix);
		byte[] bytes = BitConverter.GetBytes(uint_0);
		Array.Reverse(bytes);
		Array.Copy(bytes, 0, cANPacket.data, 6, 4);
		if (instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 156, 5, 5000u) == null)
		{
			throw new MessageNotReceivedException();
		}
	}

	protected bool sendValidateData(uint uint_0, byte byte_2)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		CANPacket cANPacket = new CANPacket(msgCANCommitSegmentPrefix);
		byte[] bytes = BitConverter.GetBytes(uint_0);
		Array.Reverse(bytes);
		Array.Copy(bytes, 0, cANPacket.data, 6, bytes.Length);
		CANPacket cANPacket2 = instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 177, 5, 20000u);
		if (cANPacket2 != null && cANPacket2.data[6] == byte_2)
		{
			return true;
		}
		return false;
	}

	protected void sendEraseSegment()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (instance.SendMessageReadSpecificResponse(canpacket_6, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 249, 0, 5, 15000u) == null)
		{
			throw new MessageNotReceivedException();
		}
	}

	protected override List<ModuleContainer> ModuleList()
	{
		return list_1;
	}

	protected virtual List<byte[]> vmethod_3()
	{
		return new List<byte[]> { byte_0, byte_1 };
	}

	static Volvo2004DEMFlashProtocol()
	{
		msgCANSetTime = new CANPacket(new byte[8] { 207, 81, 176, 7, 1, 255, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANChooseSegmentPrefix = new CANPacket(new byte[8] { 26, 156, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANCommitSegmentPrefix = new CANPacket(new byte[8] { 26, 180, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANECUReset = new CANPacket(new byte[8] { 26, 200, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANEndData = new CANPacket(new byte[8] { 26, 168, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_6 = new CANPacket(new byte[8] { 26, 248, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANStartSBL = new CANPacket(new byte[8] { 26, 160, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANStartPBL = new CANPacket(new byte[8] { 26, 192, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANReadECMHardwareNumber = new CANPacket(new byte[8] { 26, 136, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_7 = new CANPacket(new byte[8] { 203, 26, 185, 240, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANSendPin = new CANPacket(new byte[8] { 206, 26, 163, 50, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANWritePin = new CANPacket(new byte[8] { 206, 26, 184, 1, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANWriteKey = new CANPacket(new byte[8] { 143, 26, 184, 2, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRelockImmo = new CANPacket(new byte[8] { 203, 26, 163, 48, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_8 = new CANPacket(new byte[8], 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCEMEngineState = new CANPacket(new byte[8] { 205, 80, 166, 26, 5, 1, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		byte_0 = new byte[6020]
		{
			165, 90, 165, 165, 209, 128, 230, 18, 3, 12,
			10, 137, 223, 20, 26, 137, 0, 255, 209, 128,
			230, 238, 0, 0, 209, 160, 10, 232, 240, 0,
			26, 232, 124, 127, 230, 234, 48, 0, 10, 134,
			63, 61, 26, 134, 4, 223, 230, 10, 12, 250,
			230, 11, 0, 252, 230, 9, 0, 252, 230, 8,
			0, 242, 204, 0, 230, 240, 72, 243, 230, 241,
			84, 192, 136, 16, 230, 241, 0, 0, 136, 16,
			250, 0, 44, 227, 224, 12, 224, 13, 224, 14,
			230, 241, 106, 192, 136, 16, 230, 241, 0, 0,
			136, 16, 250, 0, 112, 192, 135, 120, 135, 135,
			13, 253, 247, 142, 126, 242, 230, 252, 132, 192,
			136, 192, 230, 252, 0, 0, 136, 192, 250, 0,
			164, 192, 224, 44, 224, 29, 230, 254, 152, 192,
			136, 224, 230, 254, 0, 0, 136, 224, 250, 0,
			60, 215, 152, 48, 152, 32, 209, 32, 236, 243,
			236, 242, 219, 0, 136, 144, 136, 128, 136, 112,
			136, 96, 38, 240, 30, 0, 225, 12, 192, 204,
			224, 13, 6, 252, 128, 2, 22, 253, 8, 0,
			230, 248, 206, 192, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 144, 213, 192, 200, 228, 136,
			33, 242, 9, 193, 73, 194, 141, 236, 243, 252,
			33, 242, 228, 192, 16, 0, 225, 2, 228, 32,
			5, 0, 230, 248, 35, 242, 196, 128, 18, 0,
			230, 249, 35, 242, 196, 144, 14, 0, 228, 32,
			12, 0, 231, 244, 184, 0, 101, 244, 32, 242,
			231, 246, 128, 0, 117, 246, 32, 242, 230, 252,
			28, 193, 136, 192, 230, 252, 0, 0, 136, 192,
			250, 0, 242, 214, 225, 12, 228, 192, 13, 0,
			230, 248, 50, 193, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 254, 214, 230, 248, 66, 193,
			136, 128, 230, 248, 0, 0, 136, 128, 250, 0,
			218, 226, 243, 252, 32, 242, 154, 246, 14, 64,
			230, 248, 90, 193, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 96, 224, 231, 252, 191, 0,
			101, 252, 32, 242, 234, 0, 24, 194, 243, 252,
			32, 242, 154, 246, 85, 48, 230, 248, 23, 239,
			169, 200, 71, 252, 255, 0, 61, 17, 230, 248,
			24, 239, 169, 200, 71, 252, 200, 0, 234, 48,
			4, 194, 230, 248, 23, 239, 169, 200, 228, 192,
			4, 0, 231, 242, 200, 0, 228, 32, 13, 0,
			13, 52, 230, 248, 23, 239, 169, 200, 244, 32,
			16, 0, 65, 194, 61, 17, 230, 248, 23, 239,
			169, 200, 228, 192, 4, 0, 230, 248, 24, 239,
			169, 232, 103, 254, 248, 0, 228, 224, 13, 0,
			230, 248, 24, 239, 169, 232, 105, 231, 13, 28,
			230, 248, 23, 239, 169, 200, 61, 24, 230, 248,
			24, 239, 169, 200, 103, 252, 248, 0, 185, 192,
			71, 252, 208, 0, 45, 3, 71, 252, 216, 0,
			61, 12, 230, 248, 23, 239, 169, 200, 228, 192,
			4, 0, 169, 224, 228, 224, 13, 0, 230, 248,
			24, 239, 169, 232, 105, 231, 244, 192, 13, 0,
			73, 192, 61, 6, 230, 248, 0, 239, 168, 152,
			102, 249, 16, 207, 184, 152, 244, 192, 13, 0,
			71, 252, 168, 0, 234, 48, 102, 196, 73, 224,
			234, 32, 84, 196, 244, 32, 5, 0, 73, 34,
			45, 7, 73, 35, 45, 5, 73, 33, 234, 32,
			146, 195, 234, 0, 28, 196, 212, 128, 26, 0,
			212, 144, 28, 0, 244, 192, 12, 0, 192, 198,
			224, 12, 0, 134, 16, 156, 192, 230, 224, 13,
			0, 134, 16, 157, 40, 129, 56, 144, 34, 248,
			116, 242, 50, 249, 118, 242, 253, 30, 225, 44,
			185, 192, 240, 64, 230, 242, 128, 194, 136, 32,
			230, 242, 0, 0, 136, 32, 250, 0, 100, 215,
			136, 80, 136, 64, 244, 192, 20, 0, 192, 204,
			230, 253, 168, 0, 224, 30, 230, 248, 160, 194,
			136, 128, 230, 248, 0, 0, 136, 128, 250, 0,
			4, 226, 8, 4, 234, 0, 84, 196, 244, 192,
			12, 0, 1, 206, 228, 192, 12, 0, 230, 253,
			25, 239, 234, 0, 138, 195, 153, 205, 212, 128,
			18, 0, 185, 200, 70, 248, 114, 242, 61, 5,
			230, 249, 35, 242, 196, 144, 18, 0, 13, 5,
			212, 128, 18, 0, 8, 129, 196, 128, 18, 0,
			243, 252, 32, 242, 154, 246, 44, 96, 212, 128,
			18, 0, 212, 144, 14, 0, 64, 137, 234, 48,
			136, 195, 225, 12, 228, 192, 12, 0, 231, 242,
			191, 0, 101, 242, 32, 242, 225, 36, 185, 64,
			240, 64, 230, 242, 20, 195, 136, 32, 230, 242,
			0, 0, 136, 32, 250, 0, 100, 215, 136, 80,
			136, 64, 244, 192, 20, 0, 192, 204, 230, 253,
			168, 0, 224, 30, 230, 248, 52, 195, 136, 128,
			230, 248, 0, 0, 136, 128, 250, 0, 4, 226,
			8, 4, 234, 0, 84, 196, 244, 192, 12, 0,
			71, 252, 29, 0, 253, 34, 231, 242, 64, 0,
			117, 242, 32, 242, 225, 20, 185, 64, 240, 141,
			240, 64, 230, 242, 100, 195, 136, 32, 230, 242,
			0, 0, 136, 32, 250, 0, 100, 215, 136, 80,
			136, 64, 244, 192, 20, 0, 192, 204, 230, 253,
			168, 0, 224, 30, 230, 249, 132, 195, 136, 144,
			230, 249, 0, 0, 136, 144, 250, 0, 4, 226,
			8, 4, 240, 216, 41, 225, 73, 224, 237, 149,
			234, 0, 84, 196, 243, 252, 32, 242, 154, 246,
			93, 112, 212, 128, 26, 0, 212, 144, 28, 0,
			192, 230, 224, 12, 0, 134, 16, 156, 40, 129,
			56, 144, 34, 248, 116, 242, 50, 249, 118, 242,
			253, 29, 225, 44, 185, 192, 240, 64, 230, 242,
			206, 195, 136, 32, 230, 242, 0, 0, 136, 32,
			250, 0, 100, 215, 136, 80, 136, 64, 244, 192,
			8, 0, 192, 204, 230, 253, 168, 0, 224, 30,
			230, 248, 238, 195, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 4, 226, 8, 4, 13, 49,
			230, 253, 25, 239, 13, 15, 153, 205, 212, 128,
			26, 0, 212, 144, 26, 0, 212, 192, 28, 0,
			8, 145, 24, 192, 196, 144, 26, 0, 196, 192,
			28, 0, 185, 200, 41, 225, 73, 224, 237, 239,
			13, 28, 225, 44, 185, 192, 240, 64, 230, 242,
			50, 196, 136, 32, 230, 242, 0, 0, 136, 32,
			250, 0, 100, 215, 136, 80, 136, 64, 244, 192,
			8, 0, 192, 204, 230, 253, 168, 0, 224, 30,
			230, 248, 82, 196, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 4, 226, 8, 4, 225, 12,
			228, 192, 13, 0, 230, 248, 0, 239, 168, 152,
			102, 249, 16, 207, 184, 152, 244, 192, 12, 0,
			234, 32, 252, 197, 244, 32, 5, 0, 73, 35,
			61, 17, 212, 192, 26, 0, 212, 208, 28, 0,
			212, 128, 14, 0, 169, 72, 192, 78, 230, 249,
			150, 196, 136, 144, 230, 249, 0, 0, 136, 144,
			250, 0, 216, 208, 13, 18, 244, 192, 5, 0,
			73, 194, 61, 14, 212, 192, 26, 0, 212, 208,
			28, 0, 212, 224, 14, 0, 230, 248, 188, 196,
			136, 128, 230, 248, 0, 0, 136, 128, 250, 0,
			118, 212, 243, 252, 32, 242, 154, 246, 77, 16,
			212, 128, 26, 0, 212, 144, 28, 0, 8, 129,
			24, 144, 196, 128, 26, 0, 196, 144, 28, 0,
			244, 192, 12, 0, 41, 193, 228, 192, 12, 0,
			212, 192, 14, 0, 70, 252, 114, 242, 61, 5,
			230, 253, 35, 242, 196, 208, 14, 0, 13, 5,
			212, 128, 14, 0, 8, 129, 196, 128, 14, 0,
			243, 252, 32, 242, 154, 246, 37, 96, 244, 192,
			12, 0, 71, 252, 9, 0, 157, 32, 231, 242,
			191, 0, 101, 242, 32, 242, 225, 4, 185, 64,
			240, 64, 230, 242, 48, 197, 136, 32, 230, 242,
			0, 0, 136, 32, 250, 0, 100, 215, 136, 80,
			136, 64, 244, 192, 20, 0, 192, 204, 230, 253,
			168, 0, 224, 30, 230, 248, 80, 197, 136, 128,
			230, 248, 0, 0, 136, 128, 250, 0, 4, 226,
			8, 4, 231, 252, 253, 0, 101, 252, 32, 242,
			234, 0, 34, 193, 243, 252, 32, 242, 138, 246,
			2, 0, 234, 0, 34, 193, 243, 252, 32, 242,
			154, 246, 32, 96, 231, 252, 191, 0, 101, 252,
			32, 242, 225, 2, 185, 32, 240, 64, 230, 242,
			144, 197, 136, 32, 230, 242, 0, 0, 136, 32,
			250, 0, 100, 215, 136, 80, 136, 64, 244, 192,
			20, 0, 192, 204, 230, 253, 168, 0, 224, 30,
			230, 248, 176, 197, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 4, 226, 8, 4, 225, 12,
			228, 192, 12, 0, 231, 242, 254, 0, 101, 242,
			32, 242, 225, 36, 185, 64, 240, 64, 230, 242,
			214, 197, 136, 32, 230, 242, 0, 0, 136, 32,
			250, 0, 100, 215, 136, 80, 136, 64, 244, 192,
			20, 0, 192, 204, 230, 253, 168, 0, 224, 30,
			230, 248, 246, 197, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 4, 226, 8, 4, 234, 0,
			34, 193, 244, 192, 13, 0, 71, 252, 200, 0,
			45, 41, 71, 252, 136, 0, 45, 52, 71, 252,
			144, 0, 234, 32, 224, 198, 71, 252, 192, 0,
			234, 32, 78, 199, 71, 252, 152, 0, 234, 32,
			144, 199, 71, 252, 176, 0, 234, 32, 182, 228,
			71, 252, 160, 0, 234, 32, 250, 201, 71, 252,
			216, 0, 234, 32, 124, 202, 71, 252, 208, 0,
			234, 32, 114, 203, 71, 252, 248, 0, 234, 32,
			42, 204, 71, 252, 240, 0, 234, 32, 196, 204,
			234, 0, 28, 207, 244, 192, 4, 0, 71, 252,
			255, 0, 234, 48, 28, 207, 230, 248, 116, 198,
			136, 128, 230, 248, 0, 0, 136, 128, 250, 0,
			96, 215, 73, 224, 234, 48, 28, 207, 225, 12,
			192, 204, 224, 13, 6, 252, 130, 2, 22, 253,
			8, 0, 230, 248, 152, 198, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 144, 213, 192, 200,
			0, 128, 228, 136, 6, 0, 9, 193, 73, 198,
			141, 235, 224, 100, 0, 64, 230, 242, 186, 198,
			136, 32, 230, 242, 0, 0, 136, 32, 250, 0,
			100, 215, 136, 80, 136, 64, 244, 192, 8, 0,
			192, 204, 230, 253, 136, 0, 224, 110, 230, 248,
			218, 198, 136, 128, 230, 248, 0, 0, 136, 128,
			250, 0, 4, 226, 8, 4, 234, 0, 28, 207,
			73, 224, 234, 48, 28, 207, 225, 12, 192, 204,
			224, 13, 6, 252, 10, 2, 22, 253, 8, 0,
			230, 248, 4, 199, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 144, 213, 192, 200, 0, 128,
			228, 136, 20, 0, 9, 193, 73, 198, 141, 235,
			230, 244, 20, 0, 0, 64, 230, 242, 40, 199,
			136, 32, 230, 242, 0, 0, 136, 32, 250, 0,
			100, 215, 136, 80, 136, 64, 244, 192, 8, 0,
			192, 204, 230, 253, 144, 0, 224, 110, 230, 248,
			72, 199, 136, 128, 230, 248, 0, 0, 136, 128,
			250, 0, 4, 226, 8, 4, 234, 0, 28, 207,
			73, 224, 234, 48, 28, 207, 230, 248, 250, 63,
			240, 72, 230, 242, 106, 199, 136, 32, 230, 242,
			0, 0, 136, 32, 250, 0, 100, 215, 136, 80,
			136, 64, 244, 192, 8, 0, 192, 204, 230, 253,
			192, 0, 224, 110, 230, 248, 138, 199, 136, 128,
			230, 248, 0, 0, 136, 128, 250, 0, 4, 226,
			8, 4, 234, 0, 28, 207, 73, 228, 234, 48,
			28, 207, 243, 252, 32, 242, 138, 246, 2, 112,
			234, 0, 28, 207, 230, 248, 178, 199, 136, 128,
			230, 248, 0, 0, 136, 128, 250, 0, 62, 207,
			228, 128, 5, 0, 73, 128, 45, 52, 230, 248,
			28, 239, 169, 200, 192, 198, 224, 8, 102, 246,
			255, 0, 104, 128, 230, 249, 27, 239, 169, 41,
			192, 33, 224, 9, 240, 193, 92, 129, 92, 137,
			124, 140, 112, 156, 102, 241, 0, 255, 104, 144,
			112, 97, 112, 137, 230, 249, 26, 239, 169, 41,
			192, 33, 240, 145, 242, 241, 28, 255, 104, 16,
			102, 249, 255, 0, 112, 97, 112, 137, 230, 249,
			25, 239, 169, 41, 192, 33, 240, 145, 92, 137,
			242, 241, 28, 255, 104, 16, 102, 249, 0, 255,
			112, 97, 112, 137, 196, 96, 26, 0, 196, 128,
			28, 0, 230, 248, 25, 239, 240, 72, 230, 242,
			56, 200, 136, 32, 230, 242, 0, 0, 136, 32,
			250, 0, 100, 215, 136, 80, 136, 64, 244, 192,
			8, 0, 192, 204, 230, 253, 152, 0, 192, 238,
			230, 248, 88, 200, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 4, 226, 8, 4, 234, 0,
			28, 207, 230, 246, 28, 239, 169, 198, 192, 198,
			224, 12, 240, 134, 240, 156, 102, 248, 255, 0,
			104, 144, 230, 246, 27, 239, 169, 198, 192, 198,
			224, 13, 240, 230, 92, 134, 92, 141, 124, 142,
			112, 222, 102, 246, 0, 255, 104, 208, 112, 134,
			112, 157, 230, 246, 26, 239, 169, 198, 192, 198,
			240, 214, 242, 246, 28, 255, 104, 96, 102, 253,
			255, 0, 112, 134, 112, 157, 230, 246, 25, 239,
			169, 198, 192, 198, 240, 214, 92, 141, 242, 246,
			28, 255, 104, 96, 102, 253, 0, 255, 112, 134,
			112, 157, 73, 228, 234, 48, 28, 207, 244, 192,
			5, 0, 234, 32, 28, 207, 243, 242, 32, 242,
			138, 241, 2, 112, 234, 0, 28, 207, 240, 216,
			240, 233, 212, 240, 26, 0, 212, 16, 28, 0,
			32, 223, 48, 225, 234, 240, 28, 207, 240, 216,
			240, 233, 40, 209, 56, 224, 34, 253, 116, 242,
			50, 254, 118, 242, 234, 224, 28, 207, 196, 192,
			2, 0, 234, 0, 176, 201, 244, 192, 5, 0,
			73, 194, 45, 30, 212, 192, 26, 0, 212, 208,
			28, 0, 136, 192, 124, 236, 92, 45, 112, 220,
			152, 192, 102, 252, 255, 63, 212, 224, 26, 0,
			212, 240, 28, 0, 8, 225, 24, 240, 196, 224,
			26, 0, 196, 240, 28, 0, 220, 77, 169, 44,
			192, 44, 212, 208, 2, 0, 0, 220, 196, 208,
			2, 0, 13, 28, 212, 192, 26, 0, 212, 208,
			28, 0, 212, 96, 26, 0, 212, 224, 28, 0,
			8, 97, 24, 224, 196, 96, 26, 0, 196, 224,
			28, 0, 230, 255, 124, 201, 136, 240, 230, 255,
			0, 0, 136, 240, 250, 0, 144, 213, 192, 134,
			212, 192, 2, 0, 0, 198, 196, 192, 2, 0,
			212, 96, 2, 0, 124, 134, 212, 192, 2, 0,
			0, 198, 196, 192, 2, 0, 102, 252, 255, 0,
			196, 192, 2, 0, 230, 246, 176, 201, 136, 96,
			230, 246, 0, 0, 136, 96, 250, 0, 254, 214,
			212, 96, 26, 0, 212, 192, 28, 0, 32, 104,
			48, 201, 141, 167, 224, 40, 0, 128, 240, 72,
			230, 242, 212, 201, 136, 32, 230, 242, 0, 0,
			136, 32, 250, 0, 100, 215, 136, 80, 136, 64,
			244, 192, 8, 0, 192, 204, 230, 253, 176, 0,
			224, 30, 230, 248, 244, 201, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 4, 226, 8, 4,
			234, 0, 28, 207, 73, 224, 234, 48, 28, 207,
			244, 192, 5, 0, 234, 32, 28, 207, 243, 242,
			32, 242, 138, 241, 2, 112, 234, 0, 28, 207,
			230, 248, 25, 239, 240, 72, 230, 242, 42, 202,
			136, 32, 230, 242, 0, 0, 136, 32, 250, 0,
			100, 215, 136, 80, 136, 64, 244, 192, 8, 0,
			192, 204, 230, 253, 160, 0, 192, 238, 230, 248,
			74, 202, 136, 128, 230, 248, 0, 0, 136, 128,
			250, 0, 4, 226, 8, 4, 230, 248, 92, 202,
			136, 128, 230, 248, 0, 0, 136, 128, 250, 0,
			218, 226, 243, 252, 32, 242, 154, 246, 244, 80,
			212, 192, 26, 0, 212, 208, 28, 0, 230, 248,
			124, 202, 136, 128, 230, 248, 0, 0, 136, 128,
			250, 0, 60, 215, 244, 192, 4, 0, 234, 48,
			28, 207, 73, 230, 234, 48, 28, 207, 225, 12,
			192, 204, 224, 13, 6, 252, 130, 2, 22, 253,
			8, 0, 230, 248, 168, 202, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 144, 213, 192, 200,
			0, 128, 228, 136, 6, 0, 9, 193, 73, 198,
			141, 235, 244, 192, 6, 0, 71, 252, 255, 0,
			234, 48, 56, 203, 244, 32, 7, 0, 71, 242,
			255, 0, 61, 54, 244, 64, 8, 0, 71, 244,
			255, 0, 61, 49, 244, 96, 9, 0, 71, 246,
			255, 0, 61, 44, 244, 128, 10, 0, 71, 248,
			255, 0, 61, 39, 244, 160, 11, 0, 71, 250,
			255, 0, 61, 34, 230, 252, 130, 2, 224, 141,
			224, 110, 230, 248, 12, 203, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 214, 211, 225, 12,
			192, 204, 224, 13, 6, 252, 130, 2, 22, 253,
			8, 0, 230, 248, 42, 203, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 144, 213, 192, 200,
			0, 128, 228, 136, 6, 0, 9, 193, 73, 198,
			141, 235, 224, 100, 0, 64, 230, 242, 76, 203,
			136, 32, 230, 242, 0, 0, 136, 32, 250, 0,
			100, 215, 136, 80, 136, 64, 244, 192, 8, 0,
			192, 204, 230, 253, 216, 0, 224, 110, 230, 248,
			108, 203, 136, 128, 230, 248, 0, 0, 136, 128,
			250, 0, 4, 226, 8, 4, 234, 0, 28, 207,
			244, 192, 4, 0, 234, 48, 28, 207, 73, 226,
			234, 48, 28, 207, 230, 248, 25, 239, 169, 40,
			71, 242, 255, 0, 234, 32, 28, 207, 230, 248,
			25, 239, 169, 40, 234, 32, 28, 207, 230, 248,
			26, 239, 169, 40, 192, 45, 102, 253, 31, 0,
			234, 32, 28, 207, 70, 253, 20, 0, 234, 160,
			28, 207, 243, 242, 33, 242, 71, 242, 255, 0,
			61, 33, 230, 252, 128, 2, 224, 141, 224, 46,
			230, 248, 210, 203, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 214, 211, 225, 12, 192, 204,
			224, 13, 6, 252, 128, 2, 22, 253, 8, 0,
			230, 248, 240, 203, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 144, 213, 192, 200, 228, 136,
			33, 242, 9, 193, 73, 194, 141, 236, 230, 248,
			33, 242, 230, 249, 0, 0, 136, 144, 136, 128,
			244, 192, 8, 0, 192, 204, 230, 253, 208, 0,
			224, 46, 230, 255, 36, 204, 136, 240, 230, 255,
			0, 0, 136, 240, 250, 0, 4, 226, 8, 4,
			234, 0, 28, 207, 73, 224, 234, 48, 28, 207,
			244, 192, 5, 0, 73, 195, 45, 3, 225, 34,
			185, 32, 13, 39, 212, 192, 26, 0, 212, 208,
			28, 0, 230, 248, 86, 204, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 84, 210, 243, 252,
			32, 242, 154, 246, 6, 32, 231, 252, 251, 0,
			101, 252, 32, 242, 234, 0, 28, 207, 243, 252,
			32, 242, 154, 246, 7, 16, 231, 252, 253, 0,
			101, 252, 32, 242, 225, 2, 185, 32, 13, 6,
			231, 252, 254, 0, 101, 252, 32, 242, 225, 34,
			185, 32, 240, 64, 230, 242, 158, 204, 136, 32,
			230, 242, 0, 0, 136, 32, 250, 0, 100, 215,
			136, 80, 136, 64, 244, 192, 8, 0, 192, 204,
			230, 253, 248, 0, 224, 30, 230, 248, 190, 204,
			136, 128, 230, 248, 0, 0, 136, 128, 250, 0,
			4, 226, 8, 4, 234, 0, 28, 207, 230, 246,
			28, 239, 169, 198, 192, 198, 224, 12, 240, 134,
			240, 156, 102, 248, 255, 0, 104, 144, 230, 246,
			27, 239, 169, 198, 192, 198, 224, 13, 240, 230,
			92, 134, 92, 141, 124, 142, 112, 222, 102, 246,
			0, 255, 104, 208, 112, 134, 112, 157, 230, 246,
			26, 239, 169, 198, 192, 198, 240, 214, 242, 246,
			28, 255, 104, 96, 102, 253, 255, 0, 112, 134,
			112, 157, 230, 246, 25, 239, 169, 198, 192, 198,
			240, 214, 92, 141, 242, 246, 28, 255, 104, 96,
			102, 253, 0, 255, 112, 134, 112, 157, 73, 228,
			234, 48, 28, 207, 244, 192, 5, 0, 234, 32,
			28, 207, 243, 242, 32, 242, 138, 241, 2, 112,
			234, 0, 28, 207, 240, 216, 240, 233, 212, 240,
			26, 0, 212, 16, 28, 0, 32, 223, 48, 225,
			234, 240, 28, 207, 240, 216, 240, 233, 40, 209,
			56, 224, 34, 253, 116, 242, 50, 254, 118, 242,
			234, 224, 28, 207, 196, 192, 2, 0, 234, 0,
			212, 206, 240, 248, 240, 169, 212, 96, 26, 0,
			212, 112, 28, 0, 32, 246, 48, 167, 240, 207,
			240, 218, 40, 198, 56, 208, 253, 2, 225, 110,
			13, 1, 240, 127, 244, 192, 5, 0, 73, 194,
			61, 47, 225, 12, 13, 20, 212, 192, 26, 0,
			212, 208, 28, 0, 192, 206, 224, 15, 0, 206,
			16, 223, 230, 254, 190, 205, 136, 224, 230, 254,
			0, 0, 136, 224, 250, 0, 144, 213, 192, 204,
			228, 140, 120, 242, 9, 193, 65, 206, 141, 234,
			230, 246, 120, 242, 230, 252, 0, 0, 136, 192,
			136, 96, 244, 32, 8, 0, 192, 44, 230, 253,
			240, 0, 192, 238, 230, 255, 242, 205, 136, 240,
			230, 255, 0, 0, 136, 240, 250, 0, 4, 226,
			8, 4, 234, 0, 192, 206, 212, 96, 26, 0,
			212, 192, 28, 0, 136, 96, 124, 230, 92, 44,
			112, 198, 152, 96, 102, 246, 255, 63, 240, 220,
			92, 237, 112, 109, 124, 44, 136, 192, 136, 96,
			244, 32, 8, 0, 192, 44, 230, 253, 240, 0,
			192, 238, 230, 255, 54, 206, 136, 240, 230, 255,
			0, 0, 136, 240, 250, 0, 4, 226, 8, 4,
			234, 0, 192, 206, 244, 192, 5, 0, 73, 194,
			45, 30, 212, 192, 26, 0, 212, 208, 28, 0,
			136, 192, 124, 236, 92, 45, 112, 220, 152, 192,
			102, 252, 255, 63, 212, 224, 26, 0, 212, 240,
			28, 0, 8, 225, 24, 240, 196, 224, 26, 0,
			196, 240, 28, 0, 220, 77, 169, 44, 192, 44,
			212, 208, 2, 0, 0, 220, 196, 208, 2, 0,
			13, 19, 192, 230, 244, 38, 119, 242, 192, 38,
			212, 192, 2, 0, 0, 198, 196, 192, 2, 0,
			212, 96, 26, 0, 212, 208, 28, 0, 8, 97,
			24, 208, 196, 96, 26, 0, 196, 208, 28, 0,
			212, 96, 2, 0, 124, 134, 212, 192, 2, 0,
			0, 198, 196, 192, 2, 0, 102, 252, 255, 0,
			196, 192, 2, 0, 41, 225, 73, 224, 61, 188,
			230, 246, 212, 206, 136, 96, 230, 246, 0, 0,
			136, 96, 250, 0, 254, 214, 212, 96, 26, 0,
			212, 192, 28, 0, 32, 104, 48, 201, 234, 48,
			114, 205, 224, 40, 0, 128, 240, 72, 230, 242,
			250, 206, 136, 32, 230, 242, 0, 0, 136, 32,
			250, 0, 100, 215, 136, 80, 136, 64, 244, 192,
			8, 0, 192, 204, 230, 253, 176, 0, 224, 30,
			230, 248, 26, 207, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 4, 226, 8, 4, 244, 192,
			13, 0, 73, 192, 234, 32, 34, 193, 230, 248,
			0, 239, 168, 152, 102, 249, 16, 207, 184, 152,
			225, 2, 228, 32, 13, 0, 234, 0, 34, 193,
			219, 0, 230, 254, 28, 239, 169, 46, 192, 33,
			224, 14, 240, 193, 240, 222, 102, 252, 255, 0,
			104, 208, 230, 255, 27, 239, 169, 47, 192, 33,
			224, 15, 240, 33, 92, 129, 92, 143, 124, 130,
			112, 242, 102, 241, 0, 255, 104, 240, 112, 193,
			112, 223, 230, 255, 26, 239, 169, 47, 192, 33,
			240, 241, 242, 241, 28, 255, 104, 16, 102, 255,
			255, 0, 112, 193, 112, 223, 230, 255, 25, 239,
			169, 47, 192, 33, 240, 241, 92, 143, 242, 241,
			28, 255, 104, 16, 102, 255, 0, 255, 112, 193,
			112, 223, 240, 252, 240, 29, 38, 255, 0, 244,
			56, 16, 141, 15, 240, 252, 240, 29, 38, 255,
			255, 249, 56, 16, 237, 9, 230, 252, 255, 249,
			246, 252, 116, 242, 246, 142, 118, 242, 225, 24,
			234, 0, 204, 208, 240, 236, 240, 253, 38, 254,
			0, 252, 56, 240, 141, 15, 240, 236, 240, 253,
			38, 254, 255, 253, 56, 240, 237, 9, 230, 252,
			255, 253, 246, 252, 116, 242, 246, 142, 118, 242,
			225, 24, 234, 0, 204, 208, 240, 236, 240, 253,
			38, 254, 255, 63, 56, 240, 253, 15, 240, 236,
			240, 253, 38, 254, 255, 191, 56, 240, 237, 9,
			230, 252, 255, 191, 246, 252, 116, 242, 246, 142,
			118, 242, 225, 56, 234, 0, 204, 208, 240, 236,
			240, 253, 40, 224, 56, 241, 141, 14, 240, 236,
			240, 253, 38, 254, 255, 255, 56, 243, 237, 8,
			246, 143, 116, 242, 224, 60, 246, 252, 118, 242,
			225, 56, 234, 0, 204, 208, 240, 236, 240, 253,
			40, 224, 54, 255, 8, 0, 141, 16, 240, 236,
			240, 253, 38, 254, 10, 2, 54, 255, 8, 0,
			157, 9, 230, 252, 9, 2, 224, 141, 246, 252,
			116, 242, 246, 253, 118, 242, 225, 40, 13, 45,
			240, 236, 240, 253, 38, 254, 18, 2, 54, 255,
			8, 0, 141, 16, 240, 236, 240, 253, 38, 254,
			128, 2, 54, 255, 8, 0, 157, 9, 230, 252,
			127, 2, 224, 141, 246, 252, 116, 242, 246, 253,
			118, 242, 225, 40, 13, 22, 240, 236, 240, 253,
			38, 254, 136, 2, 54, 255, 8, 0, 141, 14,
			38, 252, 255, 3, 54, 253, 8, 0, 237, 9,
			230, 252, 255, 3, 224, 141, 246, 252, 116, 242,
			246, 253, 118, 242, 225, 40, 13, 1, 225, 8,
			152, 48, 152, 32, 209, 32, 236, 243, 236, 242,
			219, 0, 136, 144, 136, 128, 136, 112, 136, 96,
			243, 242, 126, 242, 45, 5, 73, 33, 234, 32,
			206, 209, 234, 0, 60, 210, 154, 252, 20, 0,
			14, 252, 240, 252, 240, 141, 124, 239, 92, 40,
			112, 143, 240, 252, 102, 255, 255, 63, 220, 72,
			168, 255, 102, 255, 255, 0, 240, 110, 192, 206,
			92, 142, 112, 254, 246, 255, 72, 243, 13, 17,
			240, 252, 240, 141, 124, 239, 92, 40, 112, 143,
			240, 252, 102, 255, 255, 63, 220, 72, 168, 255,
			102, 255, 0, 255, 240, 110, 192, 206, 112, 254,
			246, 255, 72, 243, 240, 156, 240, 109, 136, 144,
			124, 233, 92, 38, 112, 105, 152, 144, 102, 249,
			255, 63, 220, 70, 168, 233, 98, 254, 72, 243,
			66, 254, 72, 243, 45, 5, 225, 28, 117, 252,
			32, 242, 234, 0, 64, 210, 240, 28, 240, 45,
			102, 241, 0, 240, 240, 241, 240, 130, 118, 255,
			170, 10, 240, 49, 240, 162, 118, 243, 84, 5,
			230, 254, 170, 0, 240, 31, 240, 40, 136, 16,
			124, 225, 92, 34, 112, 33, 152, 16, 102, 241,
			255, 63, 220, 66, 184, 225, 230, 255, 85, 0,
			136, 48, 124, 227, 92, 42, 112, 163, 152, 48,
			102, 243, 255, 63, 220, 74, 184, 243, 230, 248,
			160, 0, 220, 66, 184, 129, 242, 247, 72, 243,
			220, 70, 184, 121, 231, 252, 253, 0, 101, 252,
			32, 242, 225, 18, 247, 242, 126, 242, 14, 252,
			240, 252, 240, 141, 136, 240, 124, 239, 92, 40,
			112, 143, 152, 240, 102, 255, 255, 63, 220, 72,
			168, 127, 240, 199, 102, 252, 128, 0, 242, 253,
			72, 243, 102, 253, 128, 0, 64, 205, 61, 6,
			225, 44, 117, 252, 32, 242, 247, 142, 126, 242,
			13, 30, 154, 247, 28, 80, 220, 72, 168, 127,
			102, 247, 128, 0, 242, 252, 72, 243, 102, 252,
			128, 0, 64, 124, 61, 6, 225, 44, 117, 252,
			32, 242, 247, 142, 126, 242, 13, 12, 225, 28,
			117, 252, 32, 242, 230, 252, 240, 0, 220, 72,
			184, 207, 247, 142, 126, 242, 13, 2, 247, 142,
			126, 242, 152, 96, 152, 112, 152, 128, 152, 144,
			152, 48, 152, 32, 209, 32, 236, 243, 236, 242,
			219, 0, 136, 144, 136, 128, 136, 112, 136, 96,
			136, 208, 136, 192, 40, 2, 240, 60, 240, 173,
			102, 243, 0, 240, 240, 19, 240, 42, 118, 241,
			170, 10, 240, 227, 240, 250, 118, 254, 84, 5,
			230, 243, 170, 0, 240, 129, 240, 146, 136, 128,
			124, 232, 92, 41, 112, 152, 152, 128, 102, 248,
			255, 63, 220, 73, 184, 56, 230, 241, 85, 0,
			240, 65, 240, 30, 136, 16, 124, 225, 92, 34,
			112, 33, 152, 16, 102, 241, 255, 63, 220, 66,
			184, 65, 230, 254, 128, 0, 220, 89, 184, 232,
			184, 56, 220, 66, 184, 65, 230, 241, 48, 0,
			240, 140, 240, 154, 102, 248, 0, 255, 136, 128,
			124, 232, 92, 41, 112, 152, 152, 128, 102, 248,
			255, 63, 220, 73, 184, 24, 230, 161, 135, 0,
			230, 252, 74, 76, 230, 242, 242, 210, 136, 32,
			230, 242, 0, 0, 136, 32, 250, 0, 14, 215,
			225, 28, 185, 192, 225, 12, 220, 73, 168, 120,
			154, 247, 4, 112, 225, 46, 117, 254, 32, 242,
			13, 28, 154, 247, 26, 80, 220, 73, 168, 120,
			154, 247, 4, 112, 225, 46, 117, 254, 32, 242,
			13, 18, 225, 30, 117, 254, 32, 242, 230, 252,
			240, 0, 212, 208, 2, 0, 212, 224, 4, 0,
			136, 208, 124, 237, 92, 46, 112, 237, 152, 208,
			102, 253, 255, 63, 220, 78, 184, 205, 230, 247,
			80, 211, 136, 112, 230, 247, 0, 0, 136, 112,
			250, 0, 254, 214, 230, 247, 96, 211, 136, 112,
			230, 247, 0, 0, 136, 112, 250, 0, 42, 215,
			73, 128, 45, 38, 73, 196, 157, 36, 9, 193,
			230, 252, 74, 76, 230, 247, 126, 211, 136, 112,
			230, 247, 0, 0, 136, 112, 250, 0, 14, 215,
			240, 64, 230, 242, 144, 211, 136, 32, 230, 242,
			0, 0, 136, 32, 250, 0, 100, 215, 136, 80,
			136, 64, 194, 252, 33, 242, 230, 253, 248, 0,
			224, 30, 230, 247, 174, 211, 136, 112, 230, 247,
			0, 0, 136, 112, 250, 0, 4, 226, 8, 4,
			243, 254, 32, 242, 138, 247, 4, 16, 243, 254,
			32, 242, 154, 247, 156, 0, 8, 6, 152, 96,
			152, 112, 152, 128, 152, 144, 152, 48, 152, 32,
			209, 32, 236, 243, 236, 242, 219, 0, 136, 144,
			136, 128, 136, 112, 136, 96, 240, 110, 230, 248,
			25, 239, 224, 9, 240, 236, 240, 253, 40, 224,
			54, 255, 8, 0, 157, 28, 225, 14, 13, 23,
			136, 192, 136, 208, 192, 238, 224, 15, 0, 206,
			16, 223, 192, 238, 224, 1, 0, 232, 16, 25,
			169, 46, 192, 46, 230, 241, 30, 212, 136, 16,
			230, 241, 0, 0, 136, 16, 250, 0, 216, 208,
			152, 208, 152, 192, 9, 225, 65, 236, 141, 231,
			13, 28, 225, 14, 136, 192, 136, 208, 192, 238,
			224, 15, 0, 206, 16, 223, 192, 238, 224, 1,
			0, 232, 16, 25, 230, 241, 80, 212, 136, 16,
			230, 241, 0, 0, 136, 16, 250, 0, 118, 212,
			152, 208, 152, 192, 243, 242, 32, 242, 154, 241,
			1, 16, 9, 225, 65, 236, 141, 229, 152, 96,
			152, 112, 152, 128, 152, 144, 152, 48, 152, 32,
			209, 32, 236, 243, 236, 242, 219, 0, 136, 144,
			136, 128, 136, 96, 240, 157, 240, 140, 240, 110,
			230, 252, 146, 212, 136, 192, 230, 252, 0, 0,
			136, 192, 250, 0, 40, 214, 73, 128, 45, 6,
			231, 252, 253, 0, 101, 252, 32, 242, 234, 0,
			126, 213, 243, 242, 126, 242, 45, 5, 73, 33,
			234, 32, 52, 213, 234, 0, 122, 213, 230, 252,
			194, 212, 136, 192, 230, 252, 0, 0, 136, 192,
			250, 0, 144, 214, 102, 226, 254, 255, 224, 44,
			230, 253, 216, 212, 136, 208, 230, 253, 0, 0,
			136, 208, 250, 0, 108, 214, 240, 200, 240, 217,
			40, 192, 54, 253, 8, 0, 124, 140, 230, 253,
			244, 212, 136, 208, 230, 253, 0, 0, 136, 208,
			250, 0, 108, 214, 40, 128, 54, 249, 8, 0,
			240, 200, 230, 248, 12, 213, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 108, 214, 169, 198,
			192, 204, 230, 248, 32, 213, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 108, 214, 118, 226,
			1, 0, 231, 252, 253, 0, 101, 252, 32, 242,
			225, 18, 247, 242, 126, 242, 13, 37, 230, 252,
			68, 213, 136, 192, 230, 252, 0, 0, 136, 192,
			250, 0, 186, 214, 247, 142, 126, 242, 240, 200,
			240, 217, 230, 248, 92, 213, 136, 128, 230, 248,
			0, 0, 136, 128, 250, 0, 144, 213, 240, 22,
			73, 137, 45, 4, 225, 28, 117, 252, 32, 242,
			13, 10, 231, 252, 254, 0, 101, 252, 32, 242,
			225, 34, 117, 242, 32, 242, 13, 2, 247, 142,
			126, 242, 152, 96, 152, 128, 152, 144, 152, 48,
			152, 32, 209, 32, 236, 243, 236, 242, 219, 0,
			136, 144, 136, 128, 136, 96, 240, 157, 240, 140,
			230, 246, 170, 213, 136, 96, 230, 246, 0, 0,
			136, 96, 250, 0, 40, 214, 73, 128, 61, 246,
			102, 226, 254, 255, 224, 60, 230, 246, 196, 213,
			136, 96, 230, 246, 0, 0, 136, 96, 250, 0,
			108, 214, 240, 104, 240, 201, 40, 96, 54, 252,
			8, 0, 240, 198, 124, 140, 230, 246, 226, 213,
			136, 96, 230, 246, 0, 0, 136, 96, 250, 0,
			108, 214, 40, 128, 54, 249, 8, 0, 240, 200,
			230, 248, 250, 213, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 108, 214, 230, 252, 255, 0,
			230, 248, 14, 214, 136, 128, 230, 248, 0, 0,
			136, 128, 250, 0, 108, 214, 241, 200, 118, 226,
			1, 0, 241, 140, 152, 96, 152, 128, 152, 144,
			152, 48, 152, 32, 209, 32, 236, 243, 236, 242,
			219, 0, 136, 96, 102, 226, 254, 255, 224, 92,
			230, 253, 64, 214, 136, 208, 230, 253, 0, 0,
			136, 208, 250, 0, 108, 214, 230, 252, 255, 0,
			230, 253, 84, 214, 136, 208, 230, 253, 0, 0,
			136, 208, 250, 0, 108, 214, 241, 200, 118, 226,
			1, 0, 241, 140, 105, 129, 152, 96, 152, 48,
			152, 32, 209, 32, 236, 243, 236, 242, 219, 0,
			127, 185, 126, 186, 240, 28, 192, 44, 246, 252,
			176, 240, 154, 186, 254, 112, 127, 185, 126, 186,
			243, 248, 178, 240, 152, 48, 152, 32, 209, 32,
			236, 243, 236, 242, 219, 0, 118, 226, 0, 128,
			102, 226, 254, 255, 224, 108, 230, 253, 170, 214,
			136, 208, 230, 253, 0, 0, 136, 208, 250, 0,
			108, 214, 118, 226, 1, 0, 152, 48, 152, 32,
			209, 32, 236, 243, 236, 242, 219, 0, 102, 226,
			254, 255, 224, 76, 230, 253, 208, 214, 136, 208,
			230, 253, 0, 0, 136, 208, 250, 0, 108, 214,
			118, 226, 1, 0, 102, 226, 255, 127, 152, 48,
			152, 32, 209, 32, 236, 243, 236, 242, 219, 0,
			5, 0, 32, 242, 95, 0, 5, 0, 72, 243,
			2, 0, 0, 0, 152, 48, 152, 32, 209, 32,
			236, 243, 236, 242, 219, 0, 86, 224, 0, 16,
			152, 48, 152, 32, 209, 32, 236, 243, 236, 242,
			219, 0, 240, 220, 92, 29, 124, 28, 0, 220,
			246, 253, 66, 254, 174, 161, 111, 161, 152, 48,
			152, 32, 209, 32, 236, 243, 236, 242, 219, 0,
			225, 8, 74, 161, 244, 160, 152, 48, 152, 32,
			209, 32, 236, 243, 236, 242, 219, 0, 240, 93,
			240, 76, 230, 252, 84, 215, 136, 192, 230, 252,
			0, 0, 136, 192, 209, 32, 236, 245, 236, 244,
			219, 0, 152, 48, 152, 32, 209, 32, 236, 243,
			236, 242, 219, 0, 13, 255, 219, 0, 240, 84,
			124, 229, 92, 21, 212, 85, 0, 254, 74, 245,
			244, 14, 74, 245, 244, 31, 124, 37, 152, 32,
			209, 48, 236, 242, 152, 32, 236, 242, 219, 0
		};
		byte_1 = new byte[1490]
		{
			240, 76, 240, 93, 240, 69, 124, 84, 242, 245,
			28, 255, 102, 244, 255, 0, 104, 80, 240, 236,
			240, 253, 240, 31, 124, 94, 124, 95, 92, 177,
			112, 225, 102, 254, 0, 255, 104, 240, 112, 78,
			112, 95, 240, 236, 240, 253, 240, 30, 92, 190,
			92, 191, 124, 81, 112, 241, 104, 224, 102, 255,
			255, 0, 112, 78, 112, 95, 240, 220, 92, 189,
			242, 252, 28, 255, 104, 192, 102, 253, 0, 248,
			112, 76, 112, 93, 152, 48, 152, 32, 209, 32,
			236, 243, 236, 242, 219, 0, 230, 252, 65, 0,
			230, 253, 0, 239, 184, 205, 230, 253, 2, 239,
			168, 237, 102, 254, 255, 248, 184, 237, 243, 242,
			33, 242, 71, 242, 255, 0, 45, 26, 243, 244,
			34, 242, 138, 242, 11, 112, 230, 253, 0, 239,
			168, 237, 79, 254, 184, 237, 230, 253, 199, 122,
			230, 254, 4, 239, 184, 222, 13, 21, 230, 252,
			0, 239, 168, 220, 79, 253, 184, 220, 230, 252,
			129, 62, 230, 253, 4, 239, 184, 205, 13, 10,
			230, 252, 0, 239, 168, 220, 79, 253, 184, 220,
			230, 252, 129, 62, 230, 253, 4, 239, 184, 205,
			230, 252, 255, 255, 230, 253, 8, 239, 184, 205,
			230, 253, 255, 248, 230, 254, 10, 239, 184, 222,
			230, 252, 254, 255, 224, 253, 230, 254, 242, 224,
			136, 224, 230, 254, 0, 0, 136, 224, 250, 0,
			0, 224, 230, 252, 18, 239, 196, 92, 2, 0,
			184, 76, 230, 252, 149, 85, 230, 253, 16, 239,
			184, 205, 231, 242, 132, 0, 230, 253, 22, 239,
			185, 45, 243, 244, 33, 242, 71, 244, 255, 0,
			45, 29, 243, 246, 34, 242, 103, 246, 31, 0,
			41, 97, 192, 109, 240, 237, 224, 28, 224, 13,
			13, 2, 0, 204, 16, 221, 160, 14, 61, 252,
			15, 252, 230, 254, 72, 225, 136, 224, 230, 254,
			0, 0, 136, 224, 250, 0, 0, 224, 230, 252,
			34, 239, 196, 92, 2, 0, 184, 76, 13, 15,
			224, 28, 224, 13, 230, 254, 104, 225, 136, 224,
			230, 254, 0, 0, 136, 224, 250, 0, 0, 224,
			230, 252, 34, 239, 196, 92, 2, 0, 184, 76,
			230, 252, 149, 89, 230, 253, 32, 239, 184, 205,
			231, 242, 140, 0, 230, 253, 38, 239, 185, 45,
			230, 253, 85, 85, 230, 254, 48, 239, 184, 222,
			230, 254, 64, 239, 184, 222, 230, 254, 80, 239,
			184, 222, 230, 254, 96, 239, 184, 222, 230, 254,
			112, 239, 184, 222, 230, 254, 128, 239, 184, 222,
			230, 254, 144, 239, 184, 222, 230, 254, 160, 239,
			184, 222, 230, 254, 176, 239, 184, 222, 230, 254,
			192, 239, 184, 222, 230, 254, 208, 239, 184, 222,
			230, 254, 224, 239, 184, 222, 230, 254, 240, 239,
			184, 222, 230, 254, 0, 239, 168, 254, 191, 255,
			184, 254, 230, 254, 0, 239, 168, 254, 206, 255,
			184, 254, 230, 254, 0, 239, 168, 254, 102, 255,
			190, 255, 184, 254, 152, 48, 152, 32, 209, 32,
			236, 243, 236, 242, 219, 0, 136, 144, 136, 128,
			136, 112, 136, 96, 240, 110, 212, 144, 14, 0,
			212, 128, 12, 0, 13, 12, 240, 124, 136, 208,
			230, 252, 44, 226, 136, 192, 230, 252, 0, 0,
			136, 192, 250, 0, 254, 214, 152, 208, 240, 199,
			230, 247, 0, 239, 168, 119, 154, 247, 239, 176,
			230, 247, 0, 239, 168, 231, 190, 254, 184, 231,
			230, 247, 149, 90, 230, 254, 32, 239, 184, 126,
			230, 247, 39, 239, 240, 28, 240, 199, 230, 247,
			40, 239, 185, 44, 240, 29, 113, 44, 240, 199,
			8, 113, 185, 44, 224, 13, 13, 22, 240, 200,
			240, 233, 8, 129, 24, 144, 92, 46, 74, 252,
			254, 224, 74, 252, 254, 241, 246, 254, 0, 254,
			102, 252, 255, 63, 169, 44, 230, 0, 0, 0,
			240, 199, 8, 113, 185, 44, 240, 29, 9, 33,
			192, 45, 240, 29, 65, 44, 141, 231, 13, 7,
			225, 12, 240, 135, 8, 113, 185, 200, 240, 29,
			9, 33, 192, 45, 240, 109, 73, 198, 141, 246,
			230, 248, 255, 247, 230, 249, 32, 239, 184, 137,
			230, 249, 255, 239, 230, 246, 32, 239, 184, 150,
			152, 96, 152, 112, 152, 128, 152, 144, 152, 48,
			152, 32, 209, 32, 236, 243, 236, 242, 219, 0,
			231, 242, 199, 0, 101, 242, 32, 242, 230, 252,
			0, 239, 168, 204, 154, 252, 4, 240, 231, 244,
			16, 0, 117, 244, 32, 242, 230, 252, 16, 239,
			168, 204, 154, 252, 8, 144, 225, 130, 117, 242,
			32, 242, 230, 252, 255, 253, 230, 253, 16, 239,
			184, 205, 230, 252, 0, 239, 168, 204, 154, 252,
			4, 176, 231, 242, 32, 0, 117, 242, 32, 242,
			152, 48, 152, 32, 209, 32, 236, 243, 236, 242,
			219, 0, 230, 241, 254, 253, 70, 241, 2, 242,
			45, 5, 70, 241, 0, 242, 45, 2, 132, 1,
			28, 255, 182, 241, 0, 253, 61, 245, 230, 0,
			0, 0, 230, 1, 1, 0, 230, 2, 2, 0,
			230, 244, 0, 0, 230, 0, 0, 0, 204, 0,
			152, 84, 72, 81, 45, 92, 72, 85, 45, 80,
			72, 86, 45, 49, 72, 87, 61, 89, 152, 20,
			152, 52, 241, 115, 28, 35, 102, 243, 255, 3,
			246, 243, 2, 254, 26, 241, 64, 192, 152, 36,
			152, 52, 241, 117, 28, 35, 102, 243, 255, 3,
			246, 243, 4, 254, 26, 242, 128, 192, 152, 84,
			152, 100, 160, 5, 61, 2, 160, 6, 45, 16,
			201, 18, 134, 241, 255, 127, 61, 4, 230, 241,
			0, 64, 6, 1, 1, 0, 134, 242, 255, 191,
			61, 241, 230, 242, 0, 128, 6, 2, 1, 0,
			13, 236, 230, 1, 1, 0, 230, 2, 2, 0,
			13, 200, 152, 20, 26, 241, 64, 192, 148, 4,
			2, 254, 8, 66, 152, 36, 26, 242, 128, 192,
			148, 4, 4, 254, 8, 66, 152, 84, 160, 5,
			45, 9, 233, 18, 134, 241, 255, 127, 61, 250,
			230, 241, 0, 64, 6, 1, 1, 0, 13, 245,
			230, 1, 1, 0, 230, 2, 2, 0, 13, 171,
			152, 20, 152, 36, 152, 84, 230, 0, 0, 0,
			160, 5, 45, 161, 233, 18, 8, 17, 13, 251,
			6, 244, 12, 0, 13, 158, 230, 244, 228, 22,
			230, 0, 3, 0, 204, 0, 152, 84, 72, 85,
			45, 49, 72, 86, 45, 31, 72, 87, 61, 55,
			152, 20, 152, 52, 241, 115, 28, 35, 102, 243,
			255, 3, 246, 243, 2, 254, 26, 241, 64, 192,
			152, 84, 152, 100, 160, 5, 61, 2, 160, 6,
			45, 10, 164, 1, 28, 255, 134, 241, 255, 127,
			61, 247, 230, 241, 0, 64, 6, 1, 1, 0,
			13, 242, 230, 1, 1, 0, 13, 220, 152, 20,
			26, 241, 64, 192, 148, 4, 2, 254, 8, 66,
			152, 84, 160, 5, 45, 4, 164, 1, 28, 255,
			8, 17, 13, 250, 230, 1, 1, 0, 13, 204,
			152, 20, 152, 84, 230, 0, 0, 0, 160, 5,
			45, 195, 164, 1, 28, 255, 8, 17, 13, 250,
			230, 0, 0, 0, 152, 32, 209, 48, 236, 242,
			152, 32, 236, 242, 219, 0, 230, 253, 24, 239,
			169, 45, 71, 242, 180, 0, 234, 32, 94, 200,
			169, 45, 71, 242, 182, 0, 234, 48, 188, 229,
			242, 246, 0, 254, 230, 247, 25, 239, 169, 87,
			230, 247, 26, 239, 169, 71, 230, 247, 27, 239,
			169, 55, 230, 247, 28, 239, 169, 39, 230, 247,
			39, 239, 230, 243, 26, 0, 185, 103, 230, 247,
			40, 239, 230, 243, 189, 0, 185, 103, 240, 97,
			240, 114, 124, 230, 92, 39, 112, 118, 246, 247,
			0, 254, 240, 49, 102, 243, 255, 63, 230, 247,
			41, 239, 201, 115, 8, 17, 24, 32, 240, 97,
			240, 114, 124, 230, 92, 39, 112, 118, 246, 247,
			0, 254, 240, 49, 102, 243, 255, 63, 230, 247,
			42, 239, 201, 115, 8, 17, 24, 32, 240, 97,
			240, 114, 124, 230, 92, 39, 112, 118, 246, 247,
			0, 254, 240, 49, 102, 243, 255, 63, 230, 247,
			43, 239, 201, 115, 8, 17, 24, 32, 240, 97,
			240, 114, 124, 230, 92, 39, 112, 118, 246, 247,
			0, 254, 240, 49, 102, 243, 255, 63, 230, 247,
			44, 239, 201, 115, 8, 17, 24, 32, 240, 97,
			240, 114, 124, 230, 92, 39, 112, 118, 246, 247,
			0, 254, 240, 49, 102, 243, 255, 63, 230, 247,
			45, 239, 201, 115, 8, 17, 24, 32, 240, 97,
			240, 114, 124, 230, 92, 39, 112, 118, 246, 247,
			0, 254, 240, 49, 102, 243, 255, 63, 230, 247,
			46, 239, 201, 115, 246, 246, 0, 254, 230, 248,
			255, 247, 230, 249, 32, 239, 184, 137, 230, 249,
			255, 239, 230, 246, 32, 239, 184, 150, 234, 0,
			28, 207, 234, 0, 94, 200, 234, 0, 44, 198
		};
	}
}
