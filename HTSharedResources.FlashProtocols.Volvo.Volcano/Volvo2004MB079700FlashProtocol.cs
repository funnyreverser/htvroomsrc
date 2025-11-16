using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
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

public class Volvo2004MB079700FlashProtocol : VolvoVolcanoFlashProtocol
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

	protected static readonly CANPacket canpacket_6;

	protected static readonly CANPacket msgCANSetTime;

	protected static readonly CANPacket msgCANChooseSegmentPrefix;

	protected static readonly CANPacket msgCANCommitSegmentPrefix;

	protected static readonly CANPacket msgCANECUReset;

	protected static readonly CANPacket msgCANEndData;

	protected static readonly CANPacket canpacket_7;

	protected static readonly CANPacket msgCANStartSBL;

	protected static readonly CANPacket msgCANStartPBL;

	protected static readonly CANPacket msgCANReadECMHardwareNumber;

	protected static readonly CANPacket canpacket_8;

	protected static readonly CANPacket msgCANSendPin;

	protected static readonly CANPacket msgCANWritePin;

	protected static readonly CANPacket msgCANWriteKey;

	protected static readonly CANPacket msgCANRelockImmo;

	protected static readonly CANPacket canpacket_9;

	protected static readonly CANPacket msgCEMEngineState;

	protected static readonly CANPacket canpacket_10;

	protected static readonly CANPacket msgCANClearRecordReqs;

	protected static readonly CANPacket msgCANRequestRecordSetOnce;

	protected static readonly CANPacket msgCANRequestRecordSetFast;

	protected static readonly CANPacket msgCANRequestRecordStop;

	private static readonly byte[] byte_0;

	private static readonly byte[] byte_1;

	public Volvo2004MB079700FlashProtocol(UserLicense userLicense_0, bool bool_2 = false)
		: base(userLicense_0)
	{
	}

	public override ModuleType GetModule()
	{
		return ModuleType.ECM;
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_250000;
	}

	public override string GetSystemType()
	{
		return "DENSO";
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
		return vmethod_1().VIN;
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
		Connect(base.SlowTransmitMode);
		FlashBlockContainer flashBlockContainer = new FlashBlockContainer
		{
			StartAddress = 32768u,
			Data = new byte[24576]
		};
		List<CANPacket> list = VolvoVolcanoFlashProtocol.smethod_0(obj, flashBlockContainer);
		CANPacket cANPacket = new CANPacket(list);
		FlashBlockContainer flashBlockContainer2 = new FlashBlockContainer
		{
			StartAddress = 65536u,
			Data = new byte[983040]
		};
		List<CANPacket> list2 = VolvoVolcanoFlashProtocol.smethod_0(obj, flashBlockContainer2);
		CANPacket cANPacket2 = new CANPacket(list2);
		System.Timers.Timer timer = new System.Timers.Timer();
		Stopwatch stopwatch_0 = Stopwatch.StartNew();
		bool flag = true;
		try
		{
			LifecycleLogger.Instance.WriteMessage("Entering SBL");
			method_4();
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
			sendJumpToSegment(32768u);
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
			AddMessage("Waiting for ECU Reset...");
			Thread.Sleep(10000);
			e.Result = flag;
			LifecycleLogger.Instance.WriteMessage($"Exiting flash. Flash successful?: {flag}");
		}
	}

	protected override void internalReadDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		Connect(base.SlowTransmitMode);
		base.internalReadDTCsECU_Worker(sender, e);
	}

	protected override void internalClearDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		Connect(base.SlowTransmitMode);
		base.internalClearDTCsECU_Worker(sender, e);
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
				LifecycleLogger.Instance.WriteMessage("Read completed");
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
			ModuleType = "ECM"
		};
		ClearMessages();
		Connect(base.SlowTransmitMode);
		AddMessage("Beginning read...");
		LifecycleLogger.Instance.WriteMessage("Beginning read");
		try
		{
			LifecycleLogger.Instance.WriteMessage("Entering SBL");
			enterECMReadSBL();
			FlashBlockContainer item = new FlashBlockContainer
			{
				StartAddress = 0u,
				Size = 1048576u
			};
			FlashBlockContainer item2 = new FlashBlockContainer
			{
				StartAddress = 4278190080u,
				Size = 2048u
			};
			List<FlashBlockContainer> list = new List<FlashBlockContainer> { item, item2 };
			internalReadECU_Helper(list);
			if (list.Count <= 1)
			{
				throw new Exception("Readout Incorrect!");
			}
			readoutContainer.FlashData = list[0].Data;
			readoutContainer.RamData = list[1].Data;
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

	public override GClass1 vmethod_1()
	{
		Connect(base.SlowTransmitMode);
		return base.vmethod_1();
	}

	protected override void completeLogging()
	{
		AddMessage("Done logging!");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		for (int i = 0; i < 5; i++)
		{
			try
			{
				if (instance.SendMessageReadSpecificResponse(msgCANRequestRecordStop, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 127, 6, 500u) == null)
				{
					throw new MessageNotReceivedException(msgCANRequestRecordStop);
				}
			}
			catch (MessageNotReceivedException ex)
			{
				LifecycleLogger.Instance.WriteMessage("No data received from vehicle when stopping logging, ending.");
				Console.WriteLine(ex.ToString());
			}
		}
		try
		{
			if (instance.SendMessageReadSpecificResponse(msgCANClearRecordReqs, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 234, 6, 1000u) == null)
			{
				throw new MessageNotReceivedException(msgCANClearRecordReqs);
			}
		}
		catch (MessageNotReceivedException ex2)
		{
			LifecycleLogger.Instance.WriteMessage("No data received from vehicle when resetting logging, ending.");
			Console.WriteLine(ex2.ToString());
		}
		PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(0),
			Interval = 1000u,
			PeriodicMessage = VolvoVolcanoFlashProtocol.canpacket_3.getPassThruMsg(GetMsgFlags())
		};
		PeriodicMessageParameters periodicMessageParameters2 = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(1),
			Interval = 1000u,
			PeriodicMessage = VolvoVolcanoFlashProtocol.canpacket_3.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
		};
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StopPeriodicMessage(periodicMessageParameters2);
		}
		instance.StopPeriodicMessage(periodicMessageParameters);
	}

	protected override ECUVariables logData(DiCEJ2534 diCEJ2534_0, ECUParameters ecuparameters_0, Stopwatch stopwatch_0)
	{
		uint num = (uint)Math.Ceiling((double)(ecuparameters_0.getTotalDataLength() - 3) / 7.0) + 1;
		List<CANPacket> list = diCEJ2534_0.SendMessageReadResponse(msgCANRequestRecordSetOnce, diCEJ2534_0.GetChannelReference(0), GetMsgFlags(), (int)num, 500u);
		if (list.Count != num)
		{
			LifecycleLogger.Instance.WriteMessage($"Expected {num} messages, but received {list.Count}");
			LifecycleLogger.Instance.WriteMessage("\n\n");
			return null;
		}
		Queue<byte> queue = new Queue<byte>(VolvoVolcanoFlashProtocol.accumulateMultiLogResponseData(list));
		foreach (ECUVariable ecuVar in ecuparameters_0.ecuVars)
		{
			if (ecuVar.name.Contains("Timestamp"))
			{
				ecuVar.result = getDoublePrecision((double)stopwatch_0.ElapsedMilliseconds / 1000.0, ecuVar.precision);
				continue;
			}
			if (ecuVar.word)
			{
				if (ecuVar.signed)
				{
					ecuVar.value = (short)((queue.Dequeue() << 8) + queue.Dequeue());
				}
				else
				{
					ecuVar.value = (uint)((queue.Dequeue() << 8) + queue.Dequeue());
				}
			}
			else if (ecuVar.signed)
			{
				ecuVar.value = (sbyte)queue.Dequeue();
			}
			else
			{
				ecuVar.value = queue.Dequeue();
			}
			double double_ = (double)ecuVar.value * ecuVar.factor + ecuVar.offset;
			ecuVar.result = getDoublePrecision(double_, ecuVar.precision);
		}
		return ecuparameters_0.ecuVars;
	}

	protected override void initLogging(ECUParameters ecuparameters_0)
	{
		ClearMessages();
		AddMessage("Logging...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		Connect(base.SlowTransmitMode);
		PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(0),
			Interval = 1000u,
			PeriodicMessage = VolvoVolcanoFlashProtocol.canpacket_3.getPassThruMsg(GetMsgFlags())
		};
		PeriodicMessageParameters periodicMessageParameters2 = new PeriodicMessageParameters
		{
			ChannelReference = instance.GetChannelReference(1),
			Interval = 1000u,
			PeriodicMessage = VolvoVolcanoFlashProtocol.canpacket_3.getPassThruMsg(GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
		};
		instance.StartPeriodicMessage(periodicMessageParameters);
		instance.SendMessage(VolvoVolcanoFlashProtocol.canpacket_3, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 100u);
		if (GetCANMSBaud() != BAUD_RATE.NULL)
		{
			instance.StartPeriodicMessage(periodicMessageParameters2);
			instance.SendMessage(VolvoVolcanoFlashProtocol.canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
		}
		Thread.Sleep(200);
		try
		{
			if (instance.SendMessageReadSpecificResponse(msgCANClearRecordReqs, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 234, 6, 1000u) == null)
			{
				throw new MessageNotReceivedException(msgCANClearRecordReqs);
			}
		}
		catch (MessageNotReceivedException ex)
		{
			LifecycleLogger.Instance.WriteMessage("No data received from vehicle when resetting logging, initially.");
			Console.WriteLine(ex.ToString());
		}
		foreach (ECUVariable ecuVar in ecuparameters_0.ecuVars)
		{
			byte b = (byte)((!ecuVar.word) ? 1u : 2u);
			uint num = Convert.ToUInt32(ecuVar.address, 16);
			byte[] obj = new byte[8] { 207, 122, 170, 80, 0, 0, 0, 0 };
			obj[4] = (byte)((num >> 16) & 0xFF);
			obj[5] = (byte)((num >> 8) & 0xFF);
			obj[6] = (byte)(num & 0xFF);
			obj[7] = b;
			CANPacket cANPacket = new CANPacket(obj, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
			for (int i = 0; i <= 3; i++)
			{
				if (instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 234, 6, 2000u) != null)
				{
					break;
				}
				if (i < 3)
				{
					Thread.Sleep(100);
					continue;
				}
				throw new MessageNotReceivedException(cANPacket);
			}
			Thread.Sleep(5);
		}
		ECUVariable item = new ECUVariable("Timestamp", "Timestamp", "0x0", "s", word: false, signed: false, 1.0, 0.0, 4);
		ecuparameters_0.ecuVars.Insert(0, item);
		Thread.Sleep(200);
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

	protected virtual void vmethod_2()
	{
		this.Connect2004P2DENSOSWDL();
	}

	public void internalReadECU_Helper(List<FlashBlockContainer> list_2)
	{
		ulong num = 0uL;
		ulong num2 = 0uL;
		foreach (FlashBlockContainer item in list_2)
		{
			num += item.Size;
		}
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		vmethod_2();
		if (instance.SendMessageReadSpecificResponse(canpacket_10, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, byte.MaxValue, 5, 1000u) == null)
		{
			throw new MessageNotReceivedException(canpacket_10);
		}
		foreach (FlashBlockContainer item2 in list_2)
		{
			byte[] array = new byte[item2.Size];
			try
			{
				uint num3 = 64u;
				uint num4;
				for (num4 = item2.StartAddress; num4 < array.Length + item2.StartAddress; num4 += num3)
				{
					double num5 = (double)num2 / (double)num;
					ClearMessages();
					AddMessage("Percent Complete: " + num5.ToString("P", CultureInfo.InvariantCulture));
					num4 = Math.Min(num4, (uint)array.Length + item2.StartAddress);
					byte b = (byte)(num4 >> 24);
					byte b2 = (byte)(num4 >> 16);
					byte b3 = (byte)(num4 >> 8);
					byte b4 = (byte)num4;
					CANPacket cANPacket = new CANPacket(new byte[8]
					{
						82,
						b,
						b2,
						b3,
						b4,
						0,
						(byte)num3,
						0
					}, 0, PROTOCOL_TYPE.CAN_XON_XOFF);
					instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 1000u);
					uint uint_ = 8u;
					byte[] array2 = new byte[num3];
					List<CANPacket> list = instance.ReadResponse(instance.GetChannelReference(0), ref uint_, 10000u);
					if (list != null && list.Count == uint_)
					{
						for (int i = 0; i < list.Count; i++)
						{
							Array.Copy(list[i].data, 4, array2, i * 8, 8);
							num2 += 8L;
						}
						uint num6 = num4 - item2.StartAddress;
						Array.Copy(array2, 0L, array, num6, array2.Length);
					}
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

	protected void enterECMReadSBL()
	{
		uint num = 4294909952u;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		SilenceVehicle();
		if (instance.SendMessageReadSpecificResponse(msgCANStartPBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 198, 5, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartPBL);
		}
		sendJumpToSegment(num);
		FlashBlockContainer flashBlockContainer_ = new FlashBlockContainer
		{
			StartAddress = 0u,
			Data = new byte[byte_0.Length]
		};
		List<CANPacket> list_ = VolvoVolcanoFlashProtocol.smethod_0(byte_0, flashBlockContainer_);
		if (!base.SlowTransmitMode)
		{
			CANPacket cANPacket = new CANPacket(list_);
			instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 10000u);
			sendJumpToSegment(num);
			if (!sendValidateData(num + (uint)byte_0.Length, getDataBlockChecksum(0, byte_0.Length, byte_0)))
			{
				ClearMessages();
				if (!SetSlowTransmitMode(bool_2: true))
				{
					throw new Exception("Checksum Error starting SBL! Failed to try again. If you reveice this error repeatedly, this is most likely a bad DiCE unit.");
				}
				MessageBox.Show("Fast download mode failed. If you're seeing this message, your DiCE is not operating properly and should be replaced (contact Hilton Tuning for more info), but the software will continue to try and work around the issue. Click Okay to retry with slow download mode...", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				sendJumpToSegment(num);
				enterECMReadSBLHelperSlow(list_);
			}
		}
		else
		{
			enterECMReadSBLHelperSlow(list_);
		}
		sendJumpToSegment(num);
		if (instance.SendMessageReadSpecificResponse(msgCANStartSBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 1, 4, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartSBL);
		}
	}

	protected void method_4()
	{
		uint num = 4294909952u;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		SilenceVehicle();
		if (instance.SendMessageReadSpecificResponse(msgCANStartPBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 198, 5, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartPBL);
		}
		sendJumpToSegment(num);
		FlashBlockContainer flashBlockContainer_ = new FlashBlockContainer
		{
			StartAddress = 0u,
			Data = new byte[byte_1.Length]
		};
		List<CANPacket> list_ = VolvoVolcanoFlashProtocol.smethod_0(byte_1, flashBlockContainer_);
		if (!base.SlowTransmitMode)
		{
			CANPacket cANPacket = new CANPacket(list_);
			instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 10000u);
			sendJumpToSegment(num);
			if (!sendValidateData(num + (uint)byte_1.Length, getDataBlockChecksum(0, byte_1.Length, byte_1)))
			{
				ClearMessages();
				if (!SetSlowTransmitMode(bool_2: true))
				{
					throw new Exception("Checksum Error starting SBL! Failed to try again. If you reveice this error repeatedly, this is most likely a bad DiCE unit.");
				}
				MessageBox.Show("Fast download mode failed. If you're seeing this message, your DiCE is not operating properly and should be replaced (contact Hilton Tuning for more info), but the software will continue to try and work around the issue. Click Okay to retry with slow download mode...", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				sendJumpToSegment(num);
				enterECMSBLHelperSlow(list_);
			}
		}
		else
		{
			enterECMSBLHelperSlow(list_);
		}
		sendJumpToSegment(num);
		if (instance.SendMessageReadSpecificResponse(msgCANStartSBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 1, 4, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartSBL);
		}
	}

	protected void enterECMSBLHelperSlow(List<CANPacket> list_2)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		foreach (CANPacket item in list_2)
		{
			instance.SendMessage(item, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 500u);
		}
		sendJumpToSegment(4294909952u);
		if (!sendValidateData((uint)(-57344 + byte_1.Length), getDataBlockChecksum(0, byte_1.Length, byte_1)))
		{
			throw new Exception("Checksum Error starting SBL! If you reveice this error repeatedly, this is most likely a bad DiCE unit.");
		}
	}

	protected void enterECMReadSBLHelperSlow(List<CANPacket> list_2)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		foreach (CANPacket item in list_2)
		{
			instance.SendMessage(item, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 500u);
		}
		sendJumpToSegment(4294909952u);
		if (!sendValidateData((uint)(-57344 + byte_0.Length), getDataBlockChecksum(0, byte_0.Length, byte_0)))
		{
			throw new Exception("Checksum Error starting SBL! If you reveice this error repeatedly, this is most likely a bad DiCE unit.");
		}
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

	protected override void WakeVehicle()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		instance.SendMessage(new CANPacket(new byte[8] { 1, 0, 0, 0, 0, 0, 0, 0 }, 0, GetProtocolType()), instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 4000u);
		base.WakeVehicle();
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
		if (instance.SendMessageReadSpecificResponse(canpacket_7, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 249, 0, 5, 15000u) == null)
		{
			throw new MessageNotReceivedException();
		}
	}

	protected override List<ModuleContainer> ModuleList()
	{
		return list_1;
	}

	static Volvo2004MB079700FlashProtocol()
	{
		canpacket_6 = new CANPacket(new byte[8] { 122, 156, 0, 0, 1, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANSetTime = new CANPacket(new byte[8] { 207, 81, 176, 7, 1, 255, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANChooseSegmentPrefix = new CANPacket(new byte[8] { 122, 156, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANCommitSegmentPrefix = new CANPacket(new byte[8] { 122, 180, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANECUReset = new CANPacket(new byte[8] { 122, 200, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANEndData = new CANPacket(new byte[8] { 122, 168, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_7 = new CANPacket(new byte[8] { 122, 248, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANStartSBL = new CANPacket(new byte[8] { 122, 160, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANStartPBL = new CANPacket(new byte[8] { 122, 192, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANReadECMHardwareNumber = new CANPacket(new byte[8] { 122, 136, 0, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_8 = new CANPacket(new byte[8] { 203, 122, 185, 240, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANSendPin = new CANPacket(new byte[8] { 206, 122, 163, 50, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANWritePin = new CANPacket(new byte[8] { 206, 122, 184, 1, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANWriteKey = new CANPacket(new byte[8] { 143, 122, 184, 2, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRelockImmo = new CANPacket(new byte[8] { 203, 122, 163, 48, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_9 = new CANPacket(new byte[8], 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCEMEngineState = new CANPacket(new byte[8] { 205, 80, 166, 26, 5, 1, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		canpacket_10 = new CANPacket(new byte[8] { 0, 0, 0, 2, 0, 0, 0, 0 }, 0, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANClearRecordReqs = new CANPacket(new byte[8] { 203, 122, 170, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRequestRecordSetOnce = new CANPacket(new byte[8] { 205, 122, 166, 240, 0, 1, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRequestRecordSetFast = new CANPacket(new byte[8] { 205, 122, 166, 240, 0, 4, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRequestRecordStop = new CANPacket(new byte[8] { 205, 122, 166, 240, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		byte_0 = new byte[6438]
		{
			223, 25, 209, 19, 65, 11, 0, 9, 209, 20,
			210, 19, 208, 17, 49, 0, 137, 7, 0, 9,
			99, 32, 32, 48, 114, 1, 112, 1, 49, 0,
			139, 249, 0, 9, 209, 16, 208, 14, 49, 0,
			137, 5, 50, 40, 32, 32, 112, 1, 49, 0,
			139, 251, 0, 9, 209, 13, 65, 11, 0, 9,
			175, 254, 0, 9, 255, 255, 56, 232, 0, 9,
			0, 9, 0, 9, 0, 9, 0, 9, 0, 9,
			255, 255, 32, 112, 255, 255, 80, 0, 255, 255,
			57, 40, 255, 255, 80, 0, 255, 255, 80, 0,
			255, 255, 88, 56, 255, 255, 111, 240, 255, 255,
			54, 234, 47, 230, 110, 243, 111, 227, 110, 246,
			0, 11, 0, 9, 47, 230, 127, 248, 110, 243,
			97, 227, 113, 200, 17, 79, 97, 227, 113, 200,
			17, 94, 0, 9, 126, 8, 111, 227, 110, 246,
			0, 11, 0, 9, 47, 230, 110, 243, 111, 227,
			110, 246, 0, 11, 0, 9, 47, 134, 47, 230,
			79, 34, 127, 212, 110, 243, 97, 227, 113, 236,
			17, 70, 97, 227, 113, 236, 17, 85, 97, 227,
			113, 236, 210, 72, 17, 47, 145, 133, 226, 0,
			33, 32, 145, 131, 98, 16, 227, 1, 34, 59,
			33, 32, 145, 127, 99, 16, 226, 254, 34, 57,
			33, 32, 97, 227, 113, 236, 81, 31, 226, 255,
			33, 32, 145, 118, 226, 165, 33, 32, 97, 227,
			113, 236, 226, 0, 17, 39, 97, 227, 113, 236,
			82, 23, 98, 35, 66, 46, 145, 107, 98, 16,
			227, 1, 34, 59, 33, 32, 0, 9, 0, 9,
			0, 9, 0, 9, 145, 97, 226, 0, 33, 32,
			97, 227, 113, 236, 81, 31, 97, 16, 97, 28,
			33, 24, 141, 22, 0, 9, 97, 227, 113, 236,
			81, 31, 97, 16, 98, 28, 97, 227, 113, 38,
			33, 33, 97, 227, 113, 38, 98, 227, 114, 38,
			99, 33, 146, 75, 34, 59, 33, 33, 97, 227,
			113, 38, 97, 17, 97, 29, 160, 154, 0, 9,
			97, 227, 113, 236, 146, 65, 17, 45, 97, 227,
			113, 236, 210, 33, 17, 44, 97, 227, 113, 236,
			82, 29, 97, 227, 113, 236, 81, 28, 100, 35,
			101, 19, 209, 29, 65, 11, 0, 9, 97, 227,
			113, 236, 210, 28, 17, 43, 104, 227, 120, 23,
			97, 227, 113, 236, 81, 27, 65, 11, 0, 9,
			64, 90, 241, 13, 241, 29, 1, 90, 40, 16,
			97, 227, 113, 23, 97, 16, 97, 28, 33, 24,
			141, 38, 0, 9, 97, 227, 113, 38, 98, 227,
			114, 23, 98, 32, 98, 44, 33, 33, 97, 227,
			113, 38, 98, 227, 114, 38, 99, 33, 146, 14,
			34, 59, 33, 33, 97, 227, 113, 38, 97, 17,
			97, 29, 160, 91, 0, 9, 232, 6, 232, 1,
			232, 2, 232, 4, 232, 0, 1, 0, 15, 160,
			2, 0, 0, 9, 255, 255, 0, 0, 255, 255,
			43, 204, 255, 255, 32, 124, 255, 255, 0, 32,
			145, 83, 226, 90, 33, 32, 97, 227, 113, 236,
			98, 227, 114, 236, 82, 38, 17, 41, 97, 227,
			113, 236, 98, 227, 114, 236, 82, 37, 17, 40,
			97, 227, 113, 236, 82, 24, 97, 227, 113, 236,
			81, 25, 100, 35, 101, 19, 209, 32, 65, 11,
			0, 9, 97, 227, 113, 236, 210, 30, 17, 43,
			104, 227, 120, 23, 97, 227, 113, 236, 81, 27,
			65, 11, 0, 9, 64, 90, 241, 13, 241, 29,
			1, 90, 40, 16, 145, 41, 226, 0, 33, 32,
			97, 227, 113, 23, 97, 16, 97, 28, 33, 24,
			141, 21, 0, 9, 97, 227, 113, 38, 98, 227,
			114, 23, 98, 32, 98, 44, 33, 33, 97, 227,
			113, 38, 98, 227, 114, 38, 99, 33, 146, 20,
			34, 59, 33, 33, 97, 227, 113, 38, 97, 17,
			97, 29, 160, 1, 0, 9, 225, 0, 65, 90,
			241, 13, 241, 29, 0, 90, 126, 44, 111, 227,
			79, 38, 110, 246, 104, 246, 0, 11, 0, 9,
			232, 4, 4, 0, 0, 9, 255, 255, 32, 124,
			255, 255, 0, 16, 47, 134, 47, 230, 79, 34,
			127, 220, 110, 243, 98, 67, 97, 227, 33, 32,
			97, 227, 113, 228, 226, 0, 17, 40, 97, 227,
			113, 228, 82, 24, 98, 35, 66, 46, 97, 227,
			113, 228, 210, 72, 17, 47, 145, 132, 226, 0,
			33, 32, 145, 130, 99, 16, 226, 254, 34, 57,
			33, 32, 145, 126, 98, 16, 227, 1, 34, 59,
			33, 32, 97, 227, 113, 228, 81, 31, 226, 255,
			33, 32, 145, 117, 226, 165, 33, 32, 145, 115,
			98, 16, 227, 1, 34, 59, 33, 32, 209, 59,
			65, 11, 0, 9, 209, 57, 65, 11, 0, 9,
			209, 56, 65, 11, 0, 9, 209, 54, 65, 11,
			0, 9, 145, 97, 226, 0, 33, 32, 97, 227,
			113, 228, 81, 31, 97, 16, 97, 28, 33, 24,
			141, 22, 0, 9, 97, 227, 113, 228, 81, 31,
			97, 16, 98, 28, 97, 227, 113, 30, 33, 33,
			97, 227, 113, 30, 98, 227, 114, 30, 99, 33,
			146, 75, 34, 59, 33, 33, 97, 227, 113, 30,
			97, 17, 97, 29, 160, 147, 0, 9, 97, 227,
			113, 228, 146, 65, 17, 45, 97, 227, 113, 228,
			210, 34, 17, 44, 97, 227, 113, 228, 82, 29,
			97, 227, 113, 228, 81, 28, 100, 35, 101, 19,
			209, 30, 65, 11, 0, 9, 97, 227, 113, 228,
			210, 29, 17, 43, 104, 227, 120, 15, 97, 227,
			113, 228, 81, 27, 65, 11, 0, 9, 64, 90,
			241, 13, 241, 29, 1, 90, 40, 16, 97, 227,
			113, 15, 97, 16, 97, 28, 33, 24, 141, 40,
			0, 9, 97, 227, 113, 30, 98, 227, 114, 15,
			98, 32, 98, 44, 33, 33, 97, 227, 113, 30,
			98, 227, 114, 30, 99, 33, 146, 14, 34, 59,
			33, 33, 97, 227, 113, 30, 97, 17, 97, 29,
			160, 84, 0, 9, 232, 6, 232, 1, 232, 2,
			232, 4, 232, 0, 1, 0, 15, 160, 2, 0,
			0, 9, 255, 255, 0, 0, 255, 255, 32, 154,
			255, 255, 43, 204, 255, 255, 32, 124, 255, 255,
			0, 32, 145, 74, 226, 90, 33, 32, 97, 227,
			113, 228, 98, 227, 98, 32, 98, 44, 17, 41,
			97, 227, 113, 228, 81, 25, 100, 19, 229, 0,
			209, 31, 65, 11, 0, 9, 97, 227, 113, 228,
			210, 30, 17, 43, 104, 227, 120, 15, 97, 227,
			113, 228, 81, 27, 65, 11, 0, 9, 64, 90,
			241, 13, 241, 29, 1, 90, 40, 16, 145, 41,
			226, 0, 33, 32, 97, 227, 113, 15, 97, 16,
			97, 28, 33, 24, 141, 21, 0, 9, 97, 227,
			113, 30, 98, 227, 114, 15, 98, 32, 98, 44,
			33, 33, 97, 227, 113, 30, 98, 227, 114, 30,
			99, 33, 146, 20, 34, 59, 33, 33, 97, 227,
			113, 30, 97, 17, 97, 29, 160, 1, 0, 9,
			225, 0, 65, 90, 241, 13, 241, 29, 0, 90,
			126, 36, 111, 227, 79, 38, 110, 246, 104, 246,
			0, 11, 0, 9, 232, 4, 8, 0, 255, 255,
			32, 124, 255, 255, 0, 16, 47, 230, 110, 243,
			145, 74, 113, 16, 99, 17, 146, 72, 34, 57,
			33, 33, 145, 68, 113, 18, 99, 17, 146, 67,
			34, 57, 33, 33, 145, 62, 113, 16, 99, 17,
			146, 62, 34, 59, 33, 33, 145, 56, 113, 18,
			99, 17, 226, 207, 34, 57, 33, 33, 145, 50,
			113, 54, 99, 17, 146, 51, 34, 59, 33, 33,
			145, 44, 113, 56, 99, 17, 226, 243, 34, 57,
			33, 33, 145, 38, 113, 54, 98, 17, 227, 8,
			34, 59, 33, 33, 145, 32, 113, 58, 99, 17,
			226, 191, 34, 57, 33, 33, 145, 31, 113, 18,
			99, 17, 146, 29, 34, 57, 33, 33, 145, 25,
			113, 18, 99, 17, 146, 18, 34, 57, 33, 33,
			145, 19, 113, 56, 99, 17, 226, 247, 34, 57,
			33, 33, 145, 13, 113, 56, 99, 17, 146, 12,
			34, 57, 33, 33, 111, 227, 110, 246, 0, 11,
			0, 9, 247, 32, 247, 255, 255, 63, 4, 0,
			2, 0, 247, 38, 251, 255, 253, 255, 47, 230,
			79, 34, 127, 252, 110, 243, 97, 227, 113, 196,
			17, 79, 160, 10, 0, 9, 209, 11, 65, 11,
			0, 9, 97, 227, 113, 196, 98, 227, 114, 196,
			82, 47, 114, 255, 17, 47, 97, 227, 113, 196,
			81, 31, 33, 24, 143, 240, 0, 9, 126, 4,
			111, 227, 79, 38, 110, 246, 0, 11, 0, 9,
			0, 9, 255, 255, 43, 100, 47, 230, 79, 34,
			127, 252, 110, 243, 98, 67, 97, 227, 33, 33,
			145, 24, 113, 56, 99, 17, 146, 22, 34, 59,
			33, 33, 228, 20, 209, 10, 65, 11, 0, 9,
			145, 14, 113, 56, 99, 17, 146, 13, 34, 57,
			33, 33, 228, 20, 209, 5, 65, 11, 0, 9,
			126, 4, 111, 227, 79, 38, 110, 246, 0, 11,
			0, 9, 247, 38, 2, 0, 253, 255, 255, 255,
			37, 88, 47, 230, 79, 34, 110, 243, 145, 29,
			113, 56, 99, 17, 226, 247, 34, 57, 33, 33,
			145, 23, 113, 56, 99, 17, 146, 21, 34, 57,
			33, 33, 228, 20, 209, 9, 65, 11, 0, 9,
			145, 13, 113, 56, 98, 17, 227, 8, 34, 59,
			33, 33, 228, 20, 209, 4, 65, 11, 0, 9,
			111, 227, 79, 38, 110, 246, 0, 11, 0, 9,
			247, 38, 253, 255, 255, 255, 37, 88, 47, 230,
			79, 34, 110, 243, 145, 19, 113, 56, 99, 17,
			226, 247, 34, 57, 33, 33, 145, 13, 113, 56,
			99, 17, 146, 11, 34, 57, 33, 33, 228, 20,
			209, 4, 65, 11, 0, 9, 111, 227, 79, 38,
			110, 246, 0, 11, 0, 9, 247, 38, 253, 255,
			255, 255, 37, 88, 47, 230, 79, 34, 127, 248,
			110, 243, 98, 67, 97, 227, 33, 33, 97, 227,
			113, 7, 226, 0, 33, 32, 160, 38, 0, 9,
			97, 227, 97, 17, 98, 29, 145, 47, 33, 41,
			33, 24, 141, 8, 0, 9, 145, 43, 113, 18,
			99, 17, 146, 39, 34, 59, 33, 33, 160, 6,
			0, 9, 145, 35, 113, 18, 99, 17, 146, 33,
			34, 57, 33, 33, 228, 20, 209, 15, 65, 11,
			0, 9, 97, 227, 98, 227, 98, 33, 50, 44,
			33, 33, 97, 227, 113, 7, 98, 227, 114, 7,
			98, 32, 114, 1, 33, 32, 97, 227, 113, 7,
			97, 16, 98, 28, 225, 10, 50, 22, 143, 210,
			0, 9, 126, 8, 111, 227, 79, 38, 110, 246,
			0, 11, 0, 9, 4, 0, 247, 38, 251, 255,
			255, 255, 37, 156, 47, 230, 79, 34, 110, 243,
			209, 8, 65, 11, 0, 9, 145, 11, 100, 19,
			209, 6, 65, 11, 0, 9, 209, 6, 65, 11,
			0, 9, 111, 227, 79, 38, 110, 246, 0, 11,
			0, 9, 4, 192, 255, 255, 37, 232, 255, 255,
			38, 108, 255, 255, 38, 52, 47, 230, 79, 34,
			110, 243, 209, 14, 65, 11, 0, 9, 160, 3,
			0, 9, 209, 12, 65, 11, 0, 9, 145, 16,
			113, 18, 97, 17, 98, 29, 145, 13, 33, 41,
			97, 29, 33, 24, 141, 243, 0, 9, 209, 7,
			65, 11, 0, 9, 111, 227, 79, 38, 110, 246,
			0, 11, 0, 9, 247, 38, 8, 0, 0, 9,
			255, 255, 37, 232, 255, 255, 43, 100, 255, 255,
			38, 52, 47, 230, 79, 34, 127, 244, 110, 243,
			97, 227, 113, 204, 17, 77, 97, 227, 113, 204,
			98, 227, 114, 204, 83, 45, 146, 89, 50, 60,
			17, 46, 209, 45, 65, 11, 0, 9, 97, 227,
			113, 204, 81, 30, 97, 29, 65, 90, 241, 13,
			241, 29, 4, 90, 209, 40, 65, 11, 0, 9,
			228, 20, 209, 39, 65, 11, 0, 9, 97, 227,
			113, 204, 226, 0, 17, 46, 97, 227, 113, 11,
			226, 0, 33, 32, 160, 35, 0, 9, 97, 227,
			113, 204, 98, 227, 114, 204, 82, 46, 50, 44,
			17, 46, 145, 52, 113, 18, 97, 17, 98, 29,
			145, 49, 33, 41, 97, 29, 33, 24, 141, 7,
			0, 9, 97, 227, 113, 204, 98, 227, 114, 204,
			82, 46, 114, 1, 17, 46, 228, 20, 209, 20,
			65, 11, 0, 9, 97, 227, 113, 11, 98, 227,
			114, 11, 98, 32, 114, 1, 33, 32, 97, 227,
			113, 11, 97, 16, 98, 28, 225, 15, 50, 22,
			143, 213, 0, 9, 209, 12, 65, 11, 0, 9,
			97, 227, 113, 204, 81, 30, 97, 29, 65, 90,
			241, 13, 241, 29, 0, 90, 126, 12, 111, 227,
			79, 38, 110, 246, 0, 11, 0, 9, 6, 0,
			247, 38, 8, 0, 255, 255, 37, 232, 255, 255,
			38, 108, 255, 255, 37, 156, 255, 255, 38, 52,
			47, 230, 79, 34, 127, 244, 110, 243, 99, 67,
			98, 83, 97, 227, 113, 4, 33, 49, 97, 227,
			33, 33, 97, 227, 113, 8, 98, 227, 114, 4,
			99, 33, 146, 73, 50, 60, 33, 33, 209, 38,
			65, 11, 0, 9, 97, 227, 113, 8, 97, 17,
			97, 29, 100, 19, 209, 35, 65, 11, 0, 9,
			97, 227, 113, 11, 226, 0, 33, 32, 160, 35,
			0, 9, 97, 227, 97, 17, 65, 17, 141, 8,
			0, 9, 145, 49, 113, 18, 99, 17, 146, 47,
			34, 59, 33, 33, 160, 6, 0, 9, 145, 41,
			113, 18, 99, 17, 146, 40, 34, 57, 33, 33,
			228, 20, 209, 21, 65, 11, 0, 9, 97, 227,
			98, 227, 98, 33, 50, 44, 33, 33, 97, 227,
			113, 11, 98, 227, 114, 11, 98, 32, 114, 1,
			33, 32, 97, 227, 113, 11, 97, 16, 98, 28,
			225, 15, 50, 22, 143, 213, 0, 9, 209, 11,
			65, 11, 0, 9, 209, 10, 65, 11, 0, 9,
			126, 12, 111, 227, 79, 38, 110, 246, 0, 11,
			0, 9, 5, 0, 247, 38, 4, 0, 251, 255,
			0, 9, 255, 255, 37, 232, 255, 255, 38, 108,
			255, 255, 37, 156, 255, 255, 38, 52, 255, 255,
			39, 44, 47, 230, 127, 248, 110, 243, 97, 227,
			113, 200, 210, 46, 98, 34, 17, 47, 97, 227,
			113, 200, 98, 227, 114, 200, 82, 47, 66, 9,
			66, 1, 66, 9, 17, 47, 97, 227, 113, 200,
			98, 227, 114, 200, 83, 47, 210, 38, 50, 60,
			17, 47, 97, 227, 113, 200, 81, 31, 99, 29,
			97, 227, 113, 200, 81, 31, 98, 19, 66, 41,
			97, 227, 113, 200, 3, 39, 2, 26, 17, 47,
			97, 227, 113, 200, 98, 227, 114, 200, 83, 47,
			210, 28, 50, 60, 17, 47, 209, 28, 113, 2,
			97, 16, 97, 28, 98, 19, 66, 40, 66, 24,
			209, 24, 113, 3, 97, 16, 97, 28, 65, 40,
			50, 28, 209, 21, 113, 4, 97, 16, 97, 28,
			65, 24, 99, 35, 51, 28, 209, 18, 113, 5,
			97, 16, 97, 28, 98, 19, 97, 227, 113, 200,
			50, 60, 17, 46, 98, 227, 114, 200, 97, 227,
			113, 200, 82, 47, 81, 30, 50, 16, 143, 5,
			0, 9, 209, 10, 226, 1, 33, 34, 160, 3,
			0, 9, 209, 7, 226, 0, 33, 34, 126, 8,
			111, 227, 110, 246, 0, 11, 0, 9, 255, 255,
			88, 36, 243, 88, 154, 222, 33, 2, 0, 1,
			255, 255, 88, 40, 255, 255, 88, 24, 47, 134,
			47, 230, 79, 34, 127, 248, 110, 243, 97, 227,
			113, 200, 17, 78, 104, 227, 120, 6, 228, 32,
			209, 63, 65, 11, 0, 9, 64, 90, 241, 13,
			241, 29, 1, 90, 40, 17, 146, 116, 97, 227,
			113, 5, 114, 1, 98, 32, 33, 32, 97, 227,
			113, 6, 97, 17, 97, 29, 100, 19, 209, 54,
			65, 11, 0, 9, 97, 67, 98, 28, 97, 227,
			113, 5, 97, 16, 49, 44, 98, 28, 97, 227,
			113, 200, 81, 30, 33, 32, 97, 227, 113, 200,
			81, 30, 98, 19, 114, 1, 97, 227, 113, 6,
			97, 17, 97, 29, 97, 25, 97, 31, 99, 28,
			97, 227, 113, 5, 97, 16, 103, 51, 55, 24,
			97, 115, 97, 28, 34, 16, 97, 227, 113, 200,
			81, 30, 113, 2, 98, 227, 114, 6, 98, 33,
			98, 45, 66, 25, 98, 45, 99, 44, 98, 227,
			114, 5, 98, 32, 50, 60, 98, 44, 33, 32,
			97, 227, 113, 200, 81, 30, 113, 3, 98, 227,
			114, 6, 98, 33, 99, 44, 98, 227, 114, 5,
			98, 32, 103, 51, 55, 40, 98, 115, 98, 44,
			33, 32, 97, 227, 113, 200, 81, 30, 97, 16,
			97, 28, 98, 19, 66, 40, 66, 24, 97, 227,
			113, 200, 81, 30, 113, 1, 97, 16, 97, 28,
			65, 40, 50, 28, 97, 227, 113, 200, 81, 30,
			113, 2, 97, 16, 97, 28, 65, 24, 50, 28,
			97, 227, 113, 200, 81, 30, 113, 3, 97, 16,
			97, 28, 50, 28, 209, 6, 33, 34, 126, 8,
			111, 227, 79, 38, 110, 246, 104, 246, 0, 11,
			0, 9, 236, 16, 255, 255, 39, 120, 255, 255,
			56, 166, 255, 255, 88, 36, 47, 230, 79, 34,
			110, 243, 209, 10, 97, 18, 33, 24, 143, 11,
			0, 9, 209, 8, 98, 18, 225, 23, 50, 22,
			143, 2, 0, 9, 175, 254, 0, 9, 209, 5,
			65, 11, 0, 9, 111, 227, 79, 38, 110, 246,
			0, 11, 0, 9, 255, 255, 88, 24, 255, 255,
			80, 0, 255, 255, 41, 48, 47, 230, 79, 34,
			110, 243, 209, 21, 98, 18, 209, 21, 50, 21,
			1, 10, 65, 9, 65, 1, 65, 9, 227, 40,
			1, 55, 1, 26, 99, 35, 51, 24, 97, 51,
			33, 24, 143, 10, 0, 9, 145, 22, 146, 21,
			114, 18, 98, 33, 99, 45, 146, 18, 34, 58,
			98, 45, 113, 18, 33, 33, 209, 9, 65, 11,
			0, 9, 209, 6, 97, 18, 98, 19, 114, 1,
			209, 4, 33, 34, 111, 227, 79, 38, 110, 246,
			0, 11, 0, 9, 247, 38, 128, 0, 255, 255,
			80, 4, 204, 204, 204, 205, 255, 255, 43, 40,
			47, 230, 110, 243, 145, 16, 146, 15, 114, 18,
			98, 33, 99, 45, 146, 12, 34, 58, 98, 45,
			113, 18, 33, 33, 0, 9, 0, 9, 0, 9,
			0, 9, 111, 227, 110, 246, 0, 11, 0, 9,
			247, 38, 128, 0, 47, 230, 79, 34, 127, 252,
			110, 243, 97, 227, 113, 196, 17, 79, 160, 3,
			0, 9, 209, 43, 65, 11, 0, 9, 145, 77,
			113, 2, 97, 17, 97, 29, 226, 4, 33, 41,
			97, 29, 33, 24, 141, 243, 0, 9, 146, 67,
			145, 67, 49, 44, 99, 16, 226, 240, 34, 57,
			227, 8, 34, 59, 33, 32, 145, 60, 98, 227,
			114, 196, 82, 47, 98, 34, 33, 34, 145, 55,
			98, 227, 114, 196, 82, 47, 82, 33, 33, 34,
			145, 46, 113, 34, 98, 17, 227, 2, 34, 59,
			33, 33, 160, 3, 0, 9, 209, 22, 65, 11,
			0, 9, 145, 35, 113, 2, 97, 17, 97, 29,
			226, 4, 33, 41, 97, 29, 33, 24, 141, 243,
			0, 9, 160, 3, 0, 9, 209, 14, 65, 11,
			0, 9, 145, 20, 113, 50, 97, 17, 97, 29,
			227, 2, 33, 57, 97, 29, 33, 24, 141, 243,
			0, 9, 145, 10, 113, 50, 98, 17, 227, 2,
			34, 59, 33, 33, 126, 4, 111, 227, 79, 38,
			110, 246, 0, 11, 0, 9, 208, 0, 1, 37,
			209, 40, 209, 44, 0, 9, 255, 255, 43, 100,
			47, 230, 79, 34, 127, 252, 110, 243, 97, 227,
			113, 196, 17, 79, 160, 3, 0, 9, 209, 20,
			65, 11, 0, 9, 145, 33, 113, 66, 97, 17,
			97, 29, 226, 1, 33, 41, 97, 29, 33, 24,
			141, 243, 0, 9, 145, 24, 98, 18, 97, 227,
			113, 196, 81, 31, 33, 34, 97, 227, 113, 196,
			81, 31, 113, 4, 146, 15, 98, 34, 33, 34,
			145, 10, 113, 66, 98, 17, 227, 1, 34, 59,
			33, 33, 126, 4, 111, 227, 79, 38, 110, 246,
			0, 11, 0, 9, 208, 0, 209, 8, 209, 12,
			255, 255, 43, 100, 47, 230, 127, 252, 110, 243,
			145, 103, 113, 82, 226, 255, 33, 33, 145, 99,
			113, 80, 226, 255, 33, 33, 97, 227, 113, 3,
			226, 0, 33, 32, 160, 22, 0, 9, 146, 89,
			97, 227, 113, 3, 97, 16, 97, 28, 65, 8,
			49, 28, 65, 8, 50, 28, 145, 81, 49, 44,
			98, 16, 227, 7, 34, 59, 33, 32, 97, 227,
			113, 3, 98, 227, 114, 3, 98, 32, 114, 1,
			33, 32, 97, 227, 113, 3, 97, 16, 98, 28,
			225, 31, 50, 22, 143, 226, 0, 9, 146, 59,
			145, 60, 49, 44, 226, 0, 33, 32, 146, 54,
			145, 56, 49, 44, 226, 4, 33, 32, 146, 49,
			145, 52, 49, 44, 226, 0, 33, 32, 146, 44,
			145, 48, 49, 44, 226, 0, 33, 32, 146, 39,
			145, 44, 49, 44, 226, 0, 33, 32, 146, 34,
			145, 40, 49, 44, 226, 4, 33, 32, 146, 29,
			145, 36, 49, 44, 226, 0, 33, 32, 146, 24,
			145, 32, 49, 44, 226, 0, 33, 32, 146, 19,
			145, 19, 49, 44, 99, 16, 226, 248, 34, 57,
			227, 2, 34, 59, 33, 32, 146, 10, 145, 19,
			49, 44, 99, 16, 226, 248, 34, 57, 33, 32,
			126, 4, 111, 227, 110, 246, 0, 11, 0, 9,
			208, 0, 1, 4, 1, 0, 1, 1, 1, 2,
			1, 3, 1, 32, 1, 33, 1, 34, 1, 35,
			1, 36, 47, 230, 79, 34, 110, 243, 209, 6,
			226, 0, 33, 32, 209, 5, 100, 19, 209, 5,
			65, 11, 0, 9, 111, 227, 79, 38, 110, 246,
			0, 11, 0, 9, 0, 9, 255, 255, 88, 28,
			255, 255, 43, 248, 47, 230, 79, 34, 110, 243,
			209, 5, 226, 1, 33, 32, 209, 3, 100, 19,
			209, 3, 65, 11, 0, 9, 175, 254, 0, 9,
			0, 9, 255, 255, 88, 28, 255, 255, 43, 248,
			47, 134, 47, 230, 79, 34, 127, 228, 110, 243,
			97, 227, 113, 220, 17, 73, 97, 227, 113, 15,
			226, 8, 33, 32, 97, 227, 113, 220, 81, 25,
			97, 16, 97, 28, 98, 19, 66, 40, 66, 24,
			97, 227, 113, 220, 81, 25, 113, 1, 97, 16,
			97, 28, 65, 40, 50, 28, 97, 227, 113, 220,
			81, 25, 113, 2, 97, 16, 97, 28, 65, 24,
			50, 28, 97, 227, 113, 220, 81, 25, 113, 3,
			97, 16, 97, 28, 50, 28, 97, 227, 113, 220,
			17, 47, 97, 227, 113, 220, 81, 25, 113, 4,
			97, 16, 97, 28, 98, 19, 66, 24, 97, 227,
			113, 220, 81, 25, 113, 5, 97, 16, 97, 28,
			50, 28, 97, 227, 113, 220, 17, 43, 97, 227,
			113, 220, 82, 31, 209, 87, 50, 22, 143, 18,
			0, 9, 97, 227, 113, 220, 82, 31, 209, 84,
			50, 22, 141, 11, 0, 9, 98, 227, 114, 220,
			97, 227, 113, 220, 82, 47, 81, 27, 50, 28,
			209, 80, 50, 22, 143, 2, 0, 9, 160, 163,
			0, 9, 97, 227, 113, 220, 226, 0, 17, 46,
			97, 227, 113, 220, 98, 227, 114, 220, 83, 47,
			146, 139, 34, 57, 17, 47, 98, 227, 114, 220,
			97, 227, 113, 220, 82, 43, 81, 30, 50, 24,
			97, 227, 113, 15, 97, 16, 97, 28, 50, 18,
			141, 14, 0, 9, 97, 227, 113, 220, 81, 27,
			99, 28, 97, 227, 113, 220, 81, 30, 98, 28,
			97, 227, 113, 15, 96, 51, 48, 40, 98, 3,
			33, 32, 97, 227, 113, 220, 226, 0, 17, 45,
			160, 54, 0, 9, 98, 227, 114, 220, 97, 227,
			113, 220, 82, 47, 81, 29, 49, 44, 65, 1,
			97, 29, 65, 90, 241, 13, 104, 227, 120, 6,
			241, 29, 4, 90, 209, 47, 65, 11, 0, 9,
			64, 90, 241, 13, 241, 29, 1, 90, 40, 17,
			97, 227, 113, 220, 81, 29, 113, 1, 98, 227,
			114, 6, 98, 33, 99, 44, 210, 40, 96, 19,
			2, 52, 97, 227, 113, 6, 97, 17, 97, 29,
			65, 25, 97, 29, 98, 28, 211, 35, 97, 227,
			113, 220, 81, 29, 49, 60, 33, 32, 97, 227,
			113, 220, 98, 227, 114, 220, 82, 45, 114, 2,
			17, 45, 97, 227, 113, 15, 97, 16, 98, 28,
			97, 227, 113, 220, 81, 29, 50, 22, 141, 192,
			0, 9, 97, 227, 113, 15, 97, 16, 99, 28,
			97, 227, 113, 220, 98, 227, 114, 220, 82, 47,
			50, 60, 17, 47, 209, 18, 100, 19, 209, 18,
			65, 11, 0, 9, 97, 227, 113, 15, 97, 16,
			99, 28, 97, 227, 113, 220, 98, 227, 114, 220,
			82, 46, 50, 60, 17, 46, 98, 227, 114, 220,
			97, 227, 113, 220, 82, 46, 81, 27, 50, 18,
			141, 2, 0, 9, 175, 120, 0, 9, 160, 95,
			0, 9, 7, 255, 254, 255, 255, 255, 255, 0,
			15, 255, 255, 0, 16, 0, 255, 255, 39, 120,
			255, 255, 88, 28, 255, 255, 43, 248, 97, 227,
			113, 220, 226, 0, 17, 46, 98, 227, 114, 220,
			97, 227, 113, 220, 82, 43, 81, 30, 50, 24,
			97, 227, 113, 15, 97, 16, 97, 28, 50, 18,
			141, 14, 0, 9, 97, 227, 113, 220, 81, 27,
			99, 28, 97, 227, 113, 220, 81, 30, 98, 28,
			97, 227, 113, 15, 103, 51, 55, 40, 98, 115,
			33, 32, 97, 227, 113, 220, 82, 31, 97, 227,
			113, 15, 97, 16, 97, 28, 211, 25, 100, 51,
			101, 35, 102, 19, 209, 24, 65, 11, 0, 9,
			209, 21, 100, 19, 209, 22, 65, 11, 0, 9,
			97, 227, 113, 15, 97, 16, 99, 28, 97, 227,
			113, 220, 98, 227, 114, 220, 82, 46, 50, 60,
			17, 46, 97, 227, 113, 15, 97, 16, 99, 28,
			97, 227, 113, 220, 98, 227, 114, 220, 82, 47,
			50, 60, 17, 47, 98, 227, 114, 220, 97, 227,
			113, 220, 82, 46, 81, 27, 50, 18, 143, 178,
			0, 9, 126, 28, 111, 227, 79, 38, 110, 246,
			104, 246, 0, 11, 0, 9, 0, 9, 255, 255,
			88, 28, 255, 255, 57, 4, 255, 255, 43, 248,
			47, 230, 79, 34, 127, 244, 110, 243, 97, 227,
			113, 204, 17, 77, 97, 227, 113, 204, 81, 29,
			97, 16, 97, 28, 65, 24, 99, 29, 97, 227,
			113, 204, 81, 29, 113, 1, 97, 16, 97, 28,
			98, 19, 97, 227, 113, 4, 50, 60, 33, 33,
			97, 227, 113, 6, 226, 8, 33, 33, 97, 227,
			113, 204, 226, 0, 17, 47, 97, 227, 113, 4,
			97, 17, 98, 29, 97, 227, 113, 204, 81, 31,
			50, 24, 97, 227, 113, 6, 97, 17, 97, 29,
			50, 18, 141, 13, 0, 9, 97, 227, 113, 204,
			81, 31, 98, 29, 97, 227, 113, 6, 99, 227,
			115, 4, 99, 49, 103, 51, 55, 40, 98, 115,
			33, 33, 209, 28, 100, 19, 209, 28, 65, 11,
			0, 9, 97, 227, 113, 204, 82, 31, 209, 26,
			99, 35, 51, 28, 97, 227, 113, 6, 97, 17,
			97, 29, 210, 20, 100, 51, 101, 35, 102, 19,
			209, 21, 65, 11, 0, 9, 97, 227, 113, 6,
			97, 17, 99, 29, 97, 227, 113, 204, 98, 227,
			114, 204, 82, 47, 50, 60, 17, 47, 97, 227,
			113, 4, 97, 17, 98, 29, 97, 227, 113, 204,
			81, 31, 50, 22, 141, 185, 0, 9, 209, 10,
			226, 2, 33, 32, 209, 9, 100, 19, 209, 9,
			65, 11, 0, 9, 126, 12, 111, 227, 79, 38,
			110, 246, 0, 11, 0, 9, 255, 255, 88, 40,
			255, 255, 44, 188, 255, 255, 80, 8, 255, 255,
			57, 4, 255, 255, 88, 28, 255, 255, 43, 248,
			47, 230, 79, 34, 127, 240, 110, 243, 97, 227,
			113, 208, 17, 77, 98, 83, 97, 227, 33, 33,
			97, 227, 113, 208, 226, 0, 17, 47, 160, 37,
			0, 9, 98, 227, 114, 208, 97, 227, 113, 208,
			82, 45, 81, 31, 99, 35, 51, 28, 97, 227,
			113, 208, 82, 31, 209, 26, 49, 44, 100, 51,
			101, 19, 209, 25, 65, 11, 0, 9, 97, 3,
			98, 227, 114, 10, 34, 17, 97, 227, 113, 10,
			97, 17, 97, 29, 33, 24, 143, 19, 0, 9,
			97, 227, 113, 208, 98, 227, 114, 208, 83, 47,
			146, 27, 50, 60, 17, 47, 97, 227, 97, 17,
			98, 29, 97, 227, 113, 208, 81, 31, 50, 22,
			141, 210, 0, 9, 160, 1, 0, 9, 0, 9,
			97, 227, 113, 10, 97, 17, 97, 29, 65, 90,
			241, 13, 241, 29, 0, 90, 126, 16, 111, 227,
			79, 38, 110, 246, 0, 11, 0, 9, 0, 128,
			255, 255, 80, 8, 255, 255, 32, 166, 47, 134,
			47, 230, 79, 34, 127, 236, 110, 243, 97, 227,
			113, 212, 17, 75, 97, 227, 113, 212, 81, 27,
			97, 16, 97, 28, 98, 19, 66, 40, 66, 24,
			97, 227, 113, 212, 81, 27, 113, 1, 97, 16,
			97, 28, 65, 40, 50, 28, 97, 227, 113, 212,
			81, 27, 113, 2, 97, 16, 97, 28, 65, 24,
			99, 35, 51, 28, 97, 227, 113, 212, 81, 27,
			113, 3, 97, 16, 97, 28, 98, 19, 97, 227,
			113, 212, 50, 60, 17, 46, 97, 227, 113, 212,
			81, 27, 113, 4, 97, 16, 97, 28, 65, 24,
			99, 29, 97, 227, 113, 212, 81, 27, 113, 5,
			97, 16, 97, 28, 98, 19, 97, 227, 113, 10,
			50, 60, 33, 33, 97, 227, 113, 212, 82, 30,
			209, 120, 50, 22, 141, 50, 0, 9, 97, 227,
			113, 10, 97, 17, 98, 29, 97, 227, 113, 212,
			81, 30, 50, 28, 209, 115, 50, 22, 141, 38,
			0, 9, 97, 227, 113, 10, 97, 17, 98, 29,
			104, 227, 120, 8, 97, 227, 113, 212, 81, 30,
			100, 19, 101, 35, 209, 109, 65, 11, 0, 9,
			64, 90, 241, 13, 241, 29, 1, 90, 40, 17,
			97, 227, 113, 8, 97, 17, 97, 29, 65, 25,
			97, 29, 98, 28, 209, 102, 113, 1, 33, 32,
			97, 227, 113, 8, 97, 17, 98, 28, 209, 99,
			113, 2, 33, 32, 160, 171, 0, 9, 97, 227,
			113, 212, 82, 30, 209, 96, 50, 22, 143, 19,
			0, 9, 97, 227, 113, 212, 82, 30, 209, 93,
			50, 22, 141, 12, 0, 9, 97, 227, 113, 10,
			97, 17, 98, 29, 97, 227, 113, 212, 81, 30,
			50, 28, 209, 88, 50, 22, 143, 2, 0, 9,
			160, 107, 0, 9, 97, 227, 113, 212, 226, 0,
			17, 47, 97, 227, 113, 212, 98, 227, 114, 212,
			83, 46, 146, 147, 34, 57, 17, 46, 98, 227,
			114, 212, 97, 227, 113, 212, 82, 46, 81, 31,
			49, 44, 65, 1, 104, 227, 120, 6, 100, 19,
			209, 75, 65, 11, 0, 9, 64, 90, 241, 13,
			241, 29, 1, 90, 40, 17, 97, 227, 113, 212,
			81, 31, 113, 1, 210, 70, 96, 19, 1, 44,
			97, 28, 99, 19, 210, 67, 97, 227, 113, 212,
			81, 31, 49, 44, 97, 16, 97, 28, 65, 24,
			98, 29, 97, 227, 113, 8, 50, 60, 33, 33,
			98, 227, 114, 6, 97, 227, 113, 8, 98, 33,
			98, 45, 97, 17, 97, 29, 50, 16, 141, 24,
			0, 9, 209, 56, 65, 11, 0, 9, 98, 227,
			114, 212, 97, 227, 113, 212, 82, 46, 81, 31,
			49, 44, 65, 1, 97, 29, 65, 90, 241, 13,
			97, 227, 113, 8, 97, 17, 97, 29, 241, 29,
			4, 90, 101, 19, 209, 47, 65, 11, 0, 9,
			97, 227, 113, 212, 98, 227, 114, 212, 82, 47,
			114, 2, 17, 47, 97, 227, 113, 10, 97, 17,
			98, 29, 97, 227, 113, 212, 81, 31, 50, 22,
			141, 163, 0, 9, 160, 36, 0, 9, 97, 227,
			113, 212, 226, 0, 17, 47, 98, 227, 114, 212,
			97, 227, 113, 212, 82, 46, 81, 31, 49, 44,
			211, 28, 98, 227, 114, 212, 82, 47, 50, 60,
			98, 32, 98, 44, 33, 32, 97, 227, 113, 212,
			98, 227, 114, 212, 82, 47, 114, 1, 17, 47,
			97, 227, 113, 10, 97, 17, 98, 29, 97, 227,
			113, 212, 81, 31, 50, 22, 141, 224, 0, 9,
			209, 11, 226, 87, 33, 32, 209, 9, 100, 19,
			209, 16, 65, 11, 0, 9, 126, 20, 111, 227,
			79, 38, 110, 246, 104, 246, 0, 11, 0, 9,
			7, 255, 0, 9, 0, 15, 255, 255, 0, 16,
			0, 0, 255, 255, 50, 32, 255, 255, 88, 28,
			254, 255, 255, 255, 255, 0, 15, 255, 255, 0,
			16, 0, 255, 255, 39, 120, 255, 255, 80, 8,
			255, 255, 38, 248, 255, 255, 40, 92, 255, 255,
			43, 248, 47, 230, 79, 34, 127, 240, 110, 243,
			97, 227, 113, 208, 17, 76, 97, 227, 113, 208,
			81, 28, 97, 16, 97, 28, 98, 19, 66, 40,
			66, 24, 97, 227, 113, 208, 81, 28, 113, 1,
			97, 16, 97, 28, 65, 40, 50, 28, 97, 227,
			113, 208, 81, 28, 113, 2, 97, 16, 97, 28,
			65, 24, 99, 35, 51, 28, 97, 227, 113, 208,
			81, 28, 113, 3, 97, 16, 97, 28, 98, 19,
			97, 227, 113, 208, 50, 60, 17, 46, 97, 227,
			113, 208, 82, 30, 145, 111, 50, 22, 141, 14,
			0, 9, 97, 227, 113, 208, 81, 30, 65, 25,
			65, 9, 65, 9, 98, 28, 97, 227, 113, 15,
			227, 7, 34, 57, 33, 32, 160, 52, 0, 9,
			97, 227, 113, 208, 82, 30, 145, 90, 50, 22,
			143, 13, 0, 9, 97, 227, 113, 208, 82, 30,
			209, 42, 50, 22, 141, 6, 0, 9, 97, 227,
			113, 15, 226, 8, 33, 32, 160, 32, 0, 9,
			97, 227, 113, 208, 82, 30, 209, 36, 50, 22,
			143, 25, 0, 9, 97, 227, 113, 208, 82, 30,
			209, 33, 50, 22, 141, 18, 0, 9, 97, 227,
			113, 208, 81, 30, 65, 41, 65, 1, 98, 28,
			97, 227, 113, 15, 227, 7, 34, 57, 33, 32,
			97, 227, 113, 15, 98, 227, 114, 15, 98, 32,
			114, 8, 33, 32, 97, 227, 113, 15, 97, 16,
			97, 28, 100, 19, 209, 21, 65, 11, 0, 9,
			97, 3, 98, 227, 114, 6, 34, 17, 97, 227,
			113, 6, 97, 17, 97, 29, 65, 25, 97, 29,
			98, 28, 209, 15, 113, 1, 33, 32, 97, 227,
			113, 6, 97, 17, 98, 28, 209, 11, 113, 2,
			33, 32, 209, 10, 226, 69, 33, 32, 209, 8,
			100, 19, 209, 8, 65, 11, 0, 9, 126, 16,
			111, 227, 79, 38, 110, 246, 0, 11, 0, 9,
			127, 255, 0, 1, 255, 255, 0, 15, 255, 255,
			255, 255, 34, 172, 255, 255, 88, 28, 255, 255,
			43, 248, 47, 230, 110, 243, 145, 20, 113, 32,
			99, 17, 146, 18, 34, 59, 33, 33, 145, 14,
			113, 34, 99, 17, 226, 254, 34, 57, 33, 33,
			145, 10, 113, 32, 99, 17, 146, 6, 34, 59,
			33, 33, 111, 227, 110, 246, 0, 11, 0, 9,
			247, 32, 1, 0, 247, 38, 47, 230, 79, 34,
			127, 252, 110, 243, 97, 227, 113, 196, 226, 15,
			17, 47, 97, 227, 113, 196, 98, 227, 114, 196,
			82, 47, 66, 8, 66, 8, 17, 47, 97, 227,
			113, 196, 98, 227, 114, 196, 82, 47, 147, 117,
			34, 57, 17, 47, 0, 2, 227, 255, 67, 24,
			115, 15, 32, 57, 97, 227, 113, 196, 81, 31,
			99, 19, 32, 59, 64, 14, 209, 53, 226, 0,
			33, 34, 209, 53, 226, 0, 33, 34, 209, 52,
			226, 0, 33, 34, 145, 95, 113, 50, 97, 17,
			97, 29, 226, 2, 33, 41, 97, 29, 33, 24,
			141, 6, 0, 9, 145, 85, 113, 50, 98, 17,
			227, 2, 34, 59, 33, 33, 209, 44, 65, 11,
			0, 9, 209, 43, 210, 44, 99, 34, 33, 50,
			82, 33, 17, 33, 209, 42, 100, 19, 209, 42,
			65, 11, 0, 9, 209, 38, 100, 19, 209, 41,
			65, 11, 0, 9, 209, 40, 65, 11, 0, 9,
			209, 40, 65, 11, 0, 9, 209, 39, 100, 19,
			209, 39, 65, 11, 0, 9, 209, 37, 97, 16,
			97, 28, 226, 2, 49, 32, 143, 2, 0, 9,
			160, 74, 0, 9, 226, 2, 49, 39, 141, 9,
			0, 9, 33, 24, 141, 24, 0, 9, 226, 1,
			49, 32, 141, 25, 0, 9, 160, 88, 0, 9,
			226, 82, 49, 32, 143, 2, 0, 9, 160, 62,
			0, 9, 226, 87, 49, 32, 143, 2, 0, 9,
			160, 70, 0, 9, 226, 69, 49, 32, 141, 59,
			0, 9, 160, 70, 0, 9, 209, 19, 65, 11,
			0, 9, 160, 65, 0, 9, 209, 17, 65, 11,
			0, 9, 160, 60, 0, 9, 0, 240, 208, 0,
			0, 9, 255, 255, 80, 4, 255, 255, 80, 0,
			255, 255, 88, 24, 255, 255, 36, 172, 255, 255,
			88, 28, 255, 255, 57, 32, 255, 255, 88, 30,
			255, 255, 42, 8, 255, 255, 43, 248, 255, 255,
			45, 36, 255, 255, 54, 180, 255, 255, 88, 40,
			255, 255, 44, 188, 255, 255, 46, 18, 255, 255,
			46, 60, 209, 14, 100, 19, 209, 14, 65, 11,
			0, 9, 160, 20, 0, 9, 209, 11, 100, 19,
			209, 12, 65, 11, 0, 9, 160, 13, 0, 9,
			209, 7, 100, 19, 209, 9, 65, 11, 0, 9,
			160, 6, 0, 9, 209, 4, 100, 19, 209, 7,
			65, 11, 0, 9, 0, 9, 175, 139, 0, 9,
			0, 9, 255, 255, 88, 41, 255, 255, 49, 28,
			255, 255, 46, 96, 255, 255, 53, 96, 255, 255,
			50, 200, 68, 36, 0, 11, 52, 74, 68, 33,
			68, 33, 68, 33, 68, 33, 68, 33, 68, 33,
			68, 41, 68, 25, 0, 11, 100, 78, 68, 33,
			68, 33, 68, 33, 68, 33, 68, 33, 68, 33,
			68, 33, 68, 41, 0, 11, 100, 79, 68, 33,
			68, 33, 68, 33, 68, 33, 68, 33, 68, 33,
			68, 33, 68, 33, 68, 33, 68, 33, 68, 33,
			68, 33, 68, 33, 68, 33, 0, 11, 68, 33,
			0, 11, 0, 9, 0, 0, 68, 106, 209, 5,
			96, 73, 203, 24, 202, 16, 98, 9, 33, 34,
			202, 8, 99, 9, 0, 11, 17, 49, 0, 9,
			255, 255, 88, 48, 97, 67, 160, 3, 118, 1,
			98, 84, 33, 32, 113, 1, 70, 16, 143, 250,
			96, 67, 0, 11, 0, 9, 0, 0, 255, 255,
			32, 166, 1, 255, 0, 0, 0, 0
		};
		byte_1 = new byte[8960]
		{
			211, 81, 127, 252, 67, 46, 146, 124, 145, 124,
			33, 33, 146, 123, 237, 0, 34, 210, 147, 121,
			144, 121, 32, 50, 158, 120, 147, 120, 35, 225,
			114, 10, 96, 33, 34, 1, 145, 116, 0, 2,
			32, 25, 203, 224, 64, 14, 210, 71, 66, 11,
			0, 9, 147, 109, 67, 11, 0, 9, 210, 69,
			147, 106, 67, 11, 34, 1, 220, 68, 147, 103,
			98, 48, 144, 102, 44, 32, 97, 2, 113, 255,
			47, 18, 146, 97, 96, 16, 102, 34, 148, 95,
			201, 7, 147, 94, 67, 11, 101, 3, 146, 92,
			66, 11, 0, 9, 147, 90, 67, 11, 0, 9,
			146, 88, 66, 11, 0, 9, 147, 86, 35, 208,
			210, 55, 34, 208, 145, 83, 33, 208, 147, 82,
			35, 208, 144, 81, 98, 0, 34, 40, 139, 2,
			210, 51, 66, 11, 0, 9, 152, 75, 153, 75,
			106, 147, 155, 74, 122, 224, 157, 73, 72, 11,
			0, 9, 146, 71, 66, 11, 0, 9, 96, 13,
			32, 8, 139, 1, 160, 213, 0, 9, 146, 64,
			66, 11, 0, 9, 98, 192, 100, 3, 99, 64,
			101, 3, 51, 32, 141, 2, 117, 1, 160, 134,
			0, 9, 96, 80, 145, 52, 96, 12, 32, 233,
			48, 16, 137, 87, 145, 48, 48, 16, 137, 79,
			145, 46, 48, 16, 137, 86, 145, 44, 48, 16,
			137, 88, 145, 23, 48, 16, 137, 90, 145, 39,
			48, 16, 137, 62, 145, 37, 48, 16, 137, 89,
			145, 35, 48, 16, 160, 47, 0, 9, 60, 4,
			247, 10, 236, 0, 15, 255, 236, 4, 0, 248,
			236, 8, 255, 15, 174, 46, 176, 24, 15, 224,
			223, 164, 0, 160, 170, 168, 171, 82, 172, 36,
			174, 226, 193, 217, 193, 218, 193, 219, 223, 168,
			170, 212, 0, 232, 0, 255, 255, 7, 171, 94,
			171, 46, 0, 128, 0, 136, 0, 144, 0, 152,
			0, 168, 0, 176, 0, 192, 0, 0, 255, 255,
			192, 224, 255, 255, 184, 224, 255, 255, 223, 224,
			255, 255, 193, 220, 255, 255, 193, 216, 255, 255,
			192, 28, 137, 42, 145, 104, 48, 16, 137, 49,
			145, 102, 48, 16, 137, 41, 160, 117, 0, 9,
			147, 98, 67, 11, 0, 9, 160, 112, 0, 9,
			147, 94, 67, 11, 0, 9, 160, 107, 0, 9,
			147, 90, 67, 11, 0, 9, 160, 102, 0, 9,
			147, 86, 67, 11, 0, 9, 160, 97, 0, 9,
			147, 82, 67, 11, 0, 9, 160, 92, 0, 9,
			147, 78, 67, 11, 0, 9, 160, 87, 0, 9,
			147, 74, 67, 11, 0, 9, 160, 82, 0, 9,
			147, 70, 67, 11, 0, 9, 160, 77, 0, 9,
			147, 66, 67, 11, 0, 9, 160, 72, 0, 9,
			147, 62, 67, 11, 0, 9, 160, 67, 0, 9,
			99, 64, 35, 56, 139, 30, 96, 80, 96, 12,
			145, 53, 32, 233, 48, 16, 137, 4, 145, 50,
			48, 16, 137, 16, 160, 53, 0, 9, 96, 80,
			96, 12, 32, 217, 136, 3, 139, 4, 146, 41,
			66, 11, 0, 9, 160, 43, 0, 9, 146, 37,
			66, 11, 0, 9, 160, 38, 0, 9, 146, 33,
			66, 11, 0, 9, 160, 33, 0, 9, 98, 64,
			98, 44, 50, 176, 139, 28, 98, 80, 98, 44,
			34, 233, 50, 160, 139, 22, 146, 20, 66, 11,
			0, 9, 160, 19, 0, 9, 0, 240, 0, 248,
			162, 218, 167, 184, 163, 102, 167, 208, 162, 104,
			167, 232, 167, 246, 168, 44, 163, 148, 164, 20,
			0, 216, 0, 224, 163, 98, 163, 94, 163, 106,
			168, 68, 50, 144, 146, 3, 66, 11, 0, 9,
			175, 28, 0, 9, 170, 140, 47, 230, 99, 67,
			146, 127, 79, 34, 127, 244, 31, 65, 132, 49,
			96, 12, 32, 41, 136, 4, 139, 41, 100, 51,
			145, 118, 116, 2, 65, 11, 31, 66, 147, 115,
			35, 2, 147, 114, 96, 48, 96, 12, 136, 1,
			143, 14, 238, 0, 177, 126, 228, 0, 47, 224,
			102, 243, 148, 105, 147, 105, 67, 11, 229, 1,
			146, 103, 34, 224, 211, 56, 35, 224, 145, 96,
			33, 224, 146, 98, 99, 32, 35, 56, 137, 3,
			145, 95, 96, 16, 32, 8, 139, 4, 86, 242,
			148, 91, 147, 86, 67, 11, 229, 4, 146, 86,
			34, 224, 127, 12, 79, 38, 0, 11, 110, 246,
			79, 34, 147, 71, 127, 244, 31, 65, 116, 1,
			96, 64, 96, 12, 32, 57, 136, 7, 139, 9,
			146, 69, 96, 32, 96, 12, 136, 1, 139, 46,
			145, 67, 65, 11, 0, 9, 160, 42, 0, 9,
			96, 64, 148, 54, 201, 7, 128, 248, 98, 64,
			34, 40, 139, 5, 145, 47, 226, 1, 36, 32,
			146, 53, 66, 11, 100, 18, 132, 248, 101, 3,
			84, 241, 147, 48, 67, 11, 116, 2, 146, 46,
			66, 11, 0, 9, 96, 13, 32, 8, 139, 16,
			147, 34, 98, 48, 34, 40, 139, 3, 177, 44,
			228, 1, 160, 9, 0, 9, 146, 33, 101, 243,
			66, 11, 100, 243, 147, 30, 48, 50, 139, 1,
			177, 33, 228, 1, 127, 12, 79, 38, 0, 11,
			0, 9, 0, 11, 0, 9, 0, 11, 0, 9,
			0, 11, 0, 9, 0, 11, 0, 9, 255, 7,
			168, 96, 223, 160, 193, 217, 0, 168, 170, 168,
			193, 219, 223, 168, 193, 218, 0, 152, 175, 140,
			172, 30, 171, 244, 171, 94, 172, 44, 1, 0,
			0, 0, 255, 255, 193, 216, 47, 230, 47, 214,
			79, 34, 127, 252, 147, 49, 132, 65, 96, 12,
			32, 56, 139, 40, 157, 45, 158, 45, 146, 45,
			97, 32, 33, 24, 139, 5, 225, 1, 47, 16,
			102, 243, 101, 19, 78, 11, 100, 211, 147, 36,
			146, 36, 66, 11, 100, 50, 100, 3, 36, 72,
			137, 15, 226, 2, 102, 243, 47, 32, 229, 1,
			78, 11, 100, 211, 147, 22, 96, 48, 96, 12,
			136, 1, 139, 10, 209, 11, 65, 11, 0, 9,
			160, 6, 0, 9, 226, 0, 102, 243, 47, 32,
			229, 1, 78, 11, 100, 211, 127, 4, 79, 38,
			109, 246, 0, 11, 110, 246, 255, 7, 0, 248,
			170, 168, 223, 168, 223, 160, 172, 140, 0, 0,
			255, 255, 183, 252, 47, 230, 99, 67, 146, 112,
			47, 214, 47, 198, 47, 182, 47, 166, 47, 150,
			47, 134, 79, 34, 127, 248, 31, 65, 132, 49,
			96, 12, 32, 41, 136, 4, 139, 88, 144, 98,
			84, 241, 110, 2, 147, 96, 67, 11, 116, 2,
			212, 50, 62, 70, 141, 4, 109, 3, 99, 211,
			115, 255, 51, 70, 139, 45, 211, 47, 62, 50,
			139, 10, 209, 46, 62, 22, 137, 7, 96, 211,
			112, 255, 48, 50, 139, 3, 96, 211, 112, 255,
			48, 22, 139, 31, 211, 42, 62, 50, 139, 12,
			145, 69, 62, 22, 137, 9, 98, 211, 211, 38,
			114, 255, 50, 50, 139, 4, 147, 61, 97, 211,
			113, 255, 49, 54, 139, 15, 209, 35, 62, 18,
			139, 41, 210, 34, 62, 38, 137, 38, 97, 211,
			211, 31, 113, 255, 49, 50, 139, 33, 211, 30,
			97, 211, 113, 255, 49, 54, 137, 28, 61, 230,
			152, 40, 153, 40, 154, 40, 143, 13, 235, 6,
			108, 211, 60, 232, 60, 182, 143, 1, 102, 227,
			108, 179, 101, 195, 73, 11, 100, 163, 72, 11,
			62, 204, 61, 230, 137, 242, 146, 19, 101, 211,
			211, 18, 67, 11, 100, 34, 102, 243, 148, 19,
			47, 0, 73, 11, 229, 1, 127, 8, 79, 38,
			104, 246, 105, 246, 106, 246, 107, 246, 108, 246,
			109, 246, 0, 11, 110, 246, 255, 7, 223, 160,
			168, 96, 223, 255, 170, 140, 170, 168, 0, 240,
			0, 176, 0, 7, 255, 255, 0, 48, 0, 0,
			0, 51, 255, 255, 255, 255, 96, 0, 0, 128,
			0, 0, 0, 131, 255, 255, 255, 255, 168, 134,
			79, 34, 127, 252, 146, 119, 47, 66, 99, 32,
			35, 56, 139, 44, 99, 242, 145, 114, 132, 49,
			96, 12, 32, 25, 136, 1, 139, 37, 149, 109,
			100, 83, 210, 61, 66, 11, 116, 255, 99, 242,
			148, 104, 132, 50, 101, 3, 96, 92, 136, 0,
			137, 7, 136, 1, 137, 8, 136, 2, 137, 9,
			136, 3, 137, 10, 160, 11, 0, 9, 146, 91,
			160, 4, 0, 9, 145, 89, 160, 4, 0, 9,
			226, 92, 160, 2, 36, 33, 225, 37, 36, 17,
			127, 4, 211, 47, 149, 76, 100, 83, 116, 255,
			67, 43, 79, 38, 127, 4, 79, 38, 0, 11,
			0, 9, 47, 230, 47, 214, 79, 34, 127, 248,
			149, 67, 31, 65, 148, 66, 147, 66, 67, 11,
			237, 0, 146, 61, 110, 3, 83, 241, 35, 56,
			141, 15, 102, 34, 228, 127, 36, 105, 36, 72,
			137, 7, 149, 54, 97, 227, 49, 76, 49, 82,
			139, 2, 109, 83, 61, 72, 62, 216, 226, 128,
			46, 41, 62, 220, 227, 0, 62, 54, 139, 58,
			145, 38, 101, 227, 146, 39, 66, 11, 100, 18,
			32, 8, 137, 48, 147, 24, 98, 48, 34, 40,
			139, 8, 224, 2, 148, 30, 102, 243, 146, 29,
			47, 0, 66, 11, 229, 1, 160, 39, 0, 9,
			146, 24, 66, 11, 0, 9, 211, 15, 67, 11,
			0, 9, 146, 19, 225, 1, 144, 19, 147, 17,
			34, 48, 160, 26, 32, 16, 223, 168, 255, 7,
			228, 1, 228, 2, 3, 92, 1, 92, 193, 188,
			193, 192, 172, 44, 0, 128, 173, 26, 0, 168,
			170, 168, 171, 82, 223, 236, 0, 170, 193, 218,
			255, 255, 190, 152, 255, 255, 190, 182, 255, 255,
			183, 252, 146, 113, 66, 11, 100, 227, 127, 8,
			79, 38, 109, 246, 0, 11, 110, 246, 144, 106,
			103, 92, 71, 21, 143, 11, 230, 0, 98, 64,
			98, 44, 50, 0, 137, 1, 0, 11, 224, 255,
			118, 1, 98, 108, 50, 115, 143, 245, 116, 1,
			224, 0, 0, 11, 0, 9, 127, 252, 146, 87,
			99, 76, 51, 32, 141, 3, 47, 50, 144, 83,
			51, 0, 139, 2, 226, 0, 160, 3, 38, 32,
			210, 42, 99, 32, 38, 48, 118, 1, 52, 92,
			38, 64, 96, 92, 228, 0, 99, 67, 51, 2,
			141, 6, 118, 1, 116, 1, 99, 116, 52, 2,
			38, 48, 143, 250, 118, 1, 0, 11, 127, 4,
			79, 34, 147, 57, 127, 252, 67, 11, 0, 9,
			147, 54, 98, 48, 34, 40, 143, 67, 101, 3,
			100, 93, 150, 49, 226, 104, 52, 35, 139, 22,
			209, 25, 96, 16, 32, 8, 139, 18, 98, 96,
			34, 40, 139, 8, 225, 1, 148, 38, 102, 243,
			147, 37, 47, 16, 67, 11, 101, 19, 160, 3,
			0, 9, 211, 18, 67, 11, 228, 0, 226, 1,
			211, 15, 160, 39, 35, 32, 36, 72, 139, 36,
			208, 13, 97, 0, 33, 24, 137, 32, 98, 96,
			34, 40, 139, 23, 148, 14, 225, 0, 147, 13,
			102, 243, 47, 16, 67, 11, 229, 1, 160, 18,
			0, 9, 172, 66, 0, 255, 0, 224, 0, 216,
			171, 94, 193, 219, 223, 168, 0, 168, 170, 168,
			255, 255, 193, 220, 255, 255, 193, 216, 255, 255,
			184, 24, 211, 23, 67, 11, 228, 1, 226, 0,
			211, 22, 35, 32, 127, 4, 79, 38, 0, 11,
			0, 9, 47, 230, 79, 34, 147, 28, 127, 252,
			132, 65, 96, 12, 201, 248, 48, 48, 139, 18,
			146, 22, 97, 32, 33, 24, 137, 14, 210, 13,
			99, 32, 35, 56, 143, 8, 238, 1, 47, 224,
			102, 243, 148, 12, 147, 12, 67, 11, 229, 1,
			210, 7, 34, 224, 147, 8, 35, 224, 127, 4,
			79, 38, 0, 11, 110, 246, 0, 152, 193, 217,
			0, 168, 170, 168, 193, 219, 0, 0, 255, 255,
			184, 24, 255, 255, 193, 216, 132, 65, 96, 12,
			147, 127, 32, 56, 139, 4, 150, 125, 148, 125,
			145, 125, 65, 43, 229, 6, 0, 11, 0, 9,
			132, 65, 96, 12, 147, 115, 32, 56, 139, 4,
			150, 116, 148, 116, 145, 113, 65, 43, 229, 6,
			0, 11, 0, 9, 147, 111, 116, 2, 146, 110,
			35, 66, 145, 109, 65, 43, 100, 34, 99, 67,
			146, 97, 79, 34, 127, 248, 31, 65, 132, 49,
			96, 12, 32, 41, 136, 4, 139, 12, 100, 51,
			176, 40, 116, 2, 147, 92, 101, 3, 176, 55,
			100, 50, 47, 0, 102, 243, 148, 88, 147, 81,
			67, 11, 229, 1, 127, 8, 79, 38, 0, 11,
			0, 9, 132, 65, 96, 12, 147, 69, 32, 56,
			139, 4, 150, 76, 148, 76, 145, 67, 65, 43,
			229, 6, 0, 11, 0, 9, 132, 65, 96, 12,
			147, 57, 32, 56, 139, 6, 0, 2, 145, 65,
			32, 25, 203, 240, 64, 14, 175, 254, 0, 9,
			0, 11, 0, 9, 132, 65, 96, 12, 98, 64,
			64, 40, 99, 3, 98, 44, 132, 66, 66, 40,
			96, 12, 64, 24, 51, 12, 66, 24, 132, 67,
			51, 44, 96, 12, 100, 51, 52, 12, 0, 11,
			96, 67, 47, 230, 47, 214, 109, 67, 47, 198,
			108, 83, 47, 182, 61, 194, 79, 34, 155, 31,
			141, 10, 238, 0, 98, 212, 98, 44, 62, 44,
			100, 237, 68, 25, 52, 236, 75, 11, 110, 76,
			61, 194, 139, 245, 79, 38, 96, 227, 107, 246,
			108, 246, 109, 246, 0, 11, 110, 246, 255, 7,
			15, 236, 0, 136, 170, 168, 15, 248, 0, 144,
			223, 164, 223, 160, 190, 88, 0, 176, 15, 228,
			0, 192, 255, 15, 170, 140, 0, 0, 47, 230,
			79, 34, 149, 142, 100, 83, 211, 80, 67, 11,
			116, 255, 228, 0, 146, 137, 34, 65, 147, 136,
			35, 65, 222, 77, 145, 134, 33, 225, 114, 6,
			34, 225, 115, 6, 212, 75, 35, 65, 113, 6,
			33, 65, 114, 14, 34, 65, 147, 124, 144, 124,
			32, 49, 113, 16, 147, 122, 114, 250, 47, 22,
			47, 54, 47, 38, 226, 1, 147, 117, 47, 54,
			47, 38, 211, 67, 47, 54, 103, 35, 230, 8,
			101, 35, 210, 65, 66, 11, 228, 0, 230, 8,
			147, 106, 47, 54, 146, 105, 115, 220, 145, 104,
			47, 38, 47, 22, 226, 1, 47, 54, 103, 35,
			47, 38, 227, 33, 47, 54, 100, 35, 210, 56,
			66, 11, 229, 0, 127, 48, 149, 80, 100, 83,
			211, 54, 67, 11, 116, 255, 146, 86, 34, 225,
			147, 85, 145, 85, 33, 49, 144, 84, 32, 225,
			79, 38, 0, 11, 110, 246, 79, 34, 150, 79,
			127, 252, 47, 66, 148, 77, 99, 97, 99, 61,
			35, 72, 139, 3, 127, 4, 79, 38, 0, 11,
			224, 0, 149, 69, 99, 81, 99, 61, 35, 72,
			137, 4, 37, 65, 127, 4, 79, 38, 0, 11,
			224, 255, 38, 65, 229, 0, 211, 36, 151, 45,
			102, 242, 67, 11, 228, 8, 224, 1, 127, 4,
			79, 38, 0, 11, 0, 9, 47, 230, 47, 214,
			47, 198, 109, 92, 222, 30, 77, 21, 79, 34,
			143, 10, 231, 0, 98, 124, 99, 227, 115, 2,
			50, 60, 119, 1, 99, 100, 34, 48, 98, 124,
			50, 211, 139, 245, 96, 67, 147, 28, 48, 92,
			101, 76, 53, 48, 141, 3, 128, 225, 145, 23,
			53, 16, 139, 38, 227, 0, 160, 39, 46, 48,
			228, 1, 228, 6, 228, 8, 228, 10, 1, 92,
			228, 2, 228, 176, 228, 4, 228, 40, 228, 184,
			228, 20, 228, 22, 99, 0, 228, 30, 228, 28,
			228, 14, 1, 0, 228, 26, 0, 224, 0, 216,
			255, 255, 190, 152, 0, 0, 254, 255, 0, 0,
			255, 255, 0, 15, 255, 254, 255, 255, 190, 212,
			255, 255, 190, 182, 255, 255, 191, 170, 255, 255,
			193, 196, 210, 14, 97, 32, 46, 16, 156, 20,
			157, 20, 98, 193, 98, 45, 34, 216, 139, 251,
			145, 16, 33, 209, 102, 227, 211, 9, 229, 0,
			151, 12, 67, 11, 228, 8, 98, 193, 34, 219,
			44, 33, 79, 38, 108, 246, 109, 246, 0, 11,
			110, 246, 228, 6, 2, 0, 228, 10, 228, 184,
			0, 0, 255, 255, 193, 220, 255, 255, 191, 196,
			148, 116, 96, 64, 96, 12, 200, 128, 137, 6,
			210, 60, 36, 33, 147, 110, 210, 59, 97, 49,
			33, 42, 35, 17, 0, 11, 0, 9, 146, 104,
			127, 248, 47, 64, 96, 83, 128, 244, 99, 32,
			35, 56, 139, 5, 132, 244, 101, 3, 100, 240,
			147, 94, 67, 43, 127, 8, 132, 244, 101, 3,
			100, 240, 101, 92, 211, 48, 100, 76, 67, 43,
			127, 8, 47, 230, 79, 34, 222, 46, 100, 225,
			211, 46, 100, 77, 145, 76, 68, 8, 98, 16,
			68, 0, 34, 40, 143, 5, 52, 60, 146, 71,
			66, 11, 0, 9, 160, 3, 0, 9, 210, 40,
			66, 11, 0, 9, 136, 1, 143, 17, 101, 3,
			100, 225, 100, 77, 211, 35, 68, 8, 210, 36,
			68, 0, 66, 11, 52, 60, 99, 225, 115, 1,
			46, 49, 99, 61, 146, 49, 51, 35, 139, 1,
			225, 0, 46, 17, 79, 38, 147, 44, 67, 43,
			110, 246, 148, 42, 211, 25, 101, 65, 98, 65,
			101, 93, 145, 35, 114, 1, 36, 33, 69, 8,
			69, 0, 98, 45, 50, 19, 143, 2, 53, 60,
			224, 0, 36, 1, 0, 11, 96, 83, 227, 0,
			146, 23, 34, 49, 209, 14, 0, 11, 33, 49,
			210, 13, 145, 17, 100, 33, 99, 17, 100, 77,
			99, 61, 52, 56, 68, 17, 137, 1, 144, 7,
			52, 12, 0, 11, 96, 67, 236, 16, 247, 56,
			223, 168, 169, 192, 169, 122, 3, 0, 166, 194,
			193, 206, 0, 0, 165, 61, 0, 0, 128, 0,
			255, 255, 184, 106, 255, 255, 193, 204, 255, 255,
			136, 0, 255, 255, 184, 62, 255, 255, 167, 100,
			79, 34, 149, 101, 148, 101, 211, 54, 67, 11,
			230, 1, 147, 98, 146, 95, 97, 49, 33, 43,
			35, 17, 149, 94, 148, 94, 98, 80, 98, 44,
			34, 72, 137, 251, 79, 38, 0, 11, 0, 9,
			79, 34, 149, 81, 148, 81, 211, 44, 67, 11,
			230, 0, 147, 78, 146, 75, 97, 49, 33, 43,
			35, 17, 149, 74, 148, 74, 98, 80, 98, 44,
			34, 72, 139, 251, 79, 38, 0, 11, 0, 9,
			47, 214, 103, 92, 209, 35, 237, 0, 61, 76,
			71, 21, 148, 61, 143, 10, 230, 0, 118, 1,
			96, 66, 99, 212, 1, 52, 99, 108, 98, 66,
			51, 115, 114, 1, 36, 34, 139, 245, 0, 11,
			109, 246, 147, 47, 0, 11, 35, 66, 145, 43,
			226, 0, 0, 11, 33, 34, 150, 39, 99, 98,
			35, 56, 137, 4, 211, 20, 36, 50, 145, 34,
			98, 18, 37, 34, 0, 11, 96, 98, 225, 0,
			208, 16, 149, 26, 160, 4, 102, 67, 3, 108,
			118, 1, 1, 52, 113, 1, 98, 82, 54, 34,
			139, 248, 97, 82, 49, 70, 137, 2, 226, 0,
			160, 2, 37, 34, 49, 72, 37, 18, 149, 9,
			99, 82, 51, 76, 0, 11, 37, 50, 1, 0,
			247, 70, 247, 64, 232, 0, 0, 128, 193, 208,
			193, 212, 0, 0, 255, 255, 192, 0, 255, 255,
			112, 4, 47, 230, 47, 214, 79, 34, 176, 255,
			110, 67, 146, 103, 62, 34, 139, 36, 209, 53,
			62, 22, 137, 33, 225, 100, 211, 52, 98, 49,
			98, 45, 50, 23, 139, 4, 146, 92, 96, 32,
			96, 12, 136, 1, 139, 20, 191, 116, 0, 9,
			211, 47, 67, 11, 228, 0, 101, 227, 146, 82,
			66, 11, 100, 227, 210, 45, 99, 32, 35, 56,
			143, 3, 109, 3, 211, 41, 67, 11, 228, 1,
			191, 119, 0, 9, 160, 23, 0, 9, 160, 21,
			237, 255, 211, 39, 62, 50, 139, 16, 209, 38,
			62, 22, 137, 13, 211, 38, 62, 50, 139, 4,
			209, 37, 62, 22, 137, 1, 160, 7, 237, 0,
			101, 227, 146, 51, 66, 11, 100, 227, 160, 1,
			109, 3, 237, 8, 79, 38, 96, 211, 109, 246,
			0, 11, 110, 246, 47, 230, 47, 214, 110, 99,
			147, 34, 47, 198, 47, 182, 62, 50, 79, 34,
			107, 67, 143, 50, 109, 83, 210, 16, 97, 211,
			49, 236, 113, 255, 49, 38, 137, 43, 191, 50,
			0, 9, 210, 14, 66, 11, 228, 0, 102, 227,
			147, 18, 101, 211, 67, 11, 100, 179, 211, 11,
			98, 48, 34, 40, 143, 3, 108, 3, 210, 8,
			66, 11, 228, 1, 191, 52, 0, 9, 160, 59,
			0, 9, 16, 0, 223, 168, 176, 72, 181, 116,
			178, 26, 0, 0, 0, 7, 255, 255, 255, 255,
			223, 224, 255, 255, 184, 24, 255, 255, 193, 216,
			0, 48, 0, 0, 0, 51, 255, 255, 0, 48,
			64, 0, 0, 48, 95, 255, 211, 55, 62, 50,
			139, 12, 97, 211, 210, 54, 49, 236, 113, 255,
			49, 38, 137, 6, 102, 227, 147, 95, 101, 211,
			67, 11, 100, 179, 160, 21, 108, 3, 211, 49,
			62, 50, 139, 12, 97, 211, 210, 48, 49, 236,
			113, 255, 49, 38, 137, 6, 102, 227, 211, 46,
			101, 211, 67, 11, 100, 179, 160, 4, 0, 9,
			102, 227, 101, 211, 176, 8, 100, 179, 108, 3,
			96, 195, 79, 38, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 211, 38, 54, 50, 139, 5,
			97, 83, 146, 58, 49, 108, 113, 255, 49, 38,
			139, 8, 211, 31, 54, 50, 139, 17, 210, 33,
			97, 83, 49, 108, 113, 255, 49, 38, 137, 11,
			227, 0, 53, 54, 139, 6, 117, 255, 99, 68,
			226, 0, 38, 48, 53, 38, 141, 249, 118, 1,
			160, 1, 228, 0, 228, 8, 0, 11, 96, 67,
			229, 0, 212, 23, 102, 67, 160, 8, 118, 95,
			52, 98, 137, 2, 117, 8, 160, 3, 116, 1,
			144, 20, 0, 11, 0, 9, 98, 64, 34, 40,
			137, 244, 150, 15, 160, 3, 0, 9, 117, 1,
			102, 108, 70, 1, 98, 108, 99, 64, 99, 60,
			35, 40, 137, 247, 96, 83, 0, 11, 0, 9,
			182, 78, 223, 255, 3, 0, 0, 128, 0, 0,
			0, 48, 0, 0, 0, 51, 255, 255, 0, 128,
			0, 0, 0, 128, 0, 255, 255, 255, 184, 252,
			255, 255, 96, 0, 0, 131, 255, 255, 0, 48,
			64, 0, 79, 34, 127, 252, 212, 35, 99, 64,
			35, 56, 139, 28, 214, 34, 225, 1, 36, 16,
			100, 99, 160, 3, 116, 95, 54, 66, 137, 20,
			118, 1, 98, 96, 34, 40, 137, 249, 148, 48,
			160, 2, 0, 9, 100, 76, 68, 1, 98, 76,
			99, 96, 99, 60, 35, 40, 137, 248, 99, 96,
			229, 1, 100, 71, 36, 57, 47, 64, 191, 32,
			100, 243, 127, 4, 79, 38, 0, 11, 0, 9,
			227, 0, 210, 16, 0, 11, 34, 48, 228, 0,
			214, 16, 231, 8, 213, 16, 47, 214, 157, 19,
			145, 19, 99, 20, 96, 67, 5, 52, 116, 1,
			99, 212, 52, 115, 38, 48, 143, 247, 118, 1,
			144, 10, 96, 0, 128, 88, 144, 8, 128, 89,
			128, 90, 128, 91, 0, 11, 109, 246, 0, 128,
			15, 248, 15, 236, 15, 244, 0, 255, 0, 0,
			255, 255, 194, 252, 0, 48, 64, 0, 255, 255,
			194, 244, 255, 255, 194, 232, 47, 230, 110, 67,
			47, 214, 237, 0, 47, 198, 108, 211, 47, 182,
			47, 166, 47, 150, 106, 83, 47, 134, 101, 211,
			153, 106, 62, 162, 79, 34, 152, 102, 141, 14,
			235, 9, 53, 147, 139, 2, 72, 11, 0, 9,
			101, 211, 96, 226, 136, 255, 137, 1, 160, 4,
			108, 179, 126, 4, 62, 162, 143, 242, 117, 1,
			79, 38, 96, 195, 104, 246, 105, 246, 106, 246,
			107, 246, 108, 246, 109, 246, 0, 11, 110, 246,
			47, 230, 47, 214, 47, 198, 47, 182, 47, 166,
			47, 150, 47, 134, 79, 34, 208, 36, 96, 0,
			96, 12, 136, 85, 139, 44, 176, 52, 0, 9,
			109, 3, 218, 33, 232, 0, 153, 59, 99, 221,
			222, 32, 67, 21, 143, 31, 235, 6, 99, 221,
			51, 179, 143, 2, 102, 225, 160, 1, 108, 179,
			108, 211, 102, 109, 211, 27, 103, 163, 148, 44,
			70, 8, 210, 26, 70, 0, 54, 60, 66, 11,
			101, 204, 99, 204, 98, 225, 58, 60, 114, 1,
			46, 33, 98, 45, 50, 147, 143, 1, 108, 204,
			46, 129, 61, 200, 98, 221, 66, 21, 137, 224,
			210, 13, 147, 23, 34, 48, 79, 38, 104, 246,
			105, 246, 106, 246, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 208, 12, 0, 11, 96, 1,
			212, 10, 224, 0, 128, 65, 36, 0, 144, 5,
			0, 11, 128, 66, 170, 140, 1, 0, 3, 0,
			0, 168, 0, 170, 255, 255, 96, 2, 255, 255,
			96, 3, 255, 255, 193, 204, 255, 255, 136, 0,
			255, 255, 166, 130, 255, 255, 96, 0, 47, 230,
			47, 214, 47, 198, 47, 182, 47, 166, 235, 0,
			157, 144, 47, 150, 47, 134, 232, 1, 158, 141,
			79, 34, 127, 220, 31, 72, 31, 87, 31, 179,
			212, 71, 99, 67, 115, 8, 101, 67, 31, 54,
			31, 84, 160, 174, 31, 85, 90, 245, 106, 162,
			147, 126, 58, 50, 137, 2, 225, 16, 58, 18,
			137, 2, 96, 179, 160, 2, 128, 244, 96, 131,
			128, 244, 83, 244, 82, 49, 31, 34, 83, 246,
			82, 49, 114, 255, 47, 34, 83, 248, 50, 50,
			137, 1, 160, 137, 0, 9, 83, 247, 81, 242,
			49, 54, 139, 1, 160, 131, 0, 9, 105, 179,
			147, 97, 96, 48, 201, 191, 35, 0, 115, 1,
			96, 48, 201, 191, 35, 0, 77, 11, 228, 100,
			78, 11, 0, 9, 101, 242, 147, 85, 67, 11,
			84, 242, 136, 9, 139, 111, 132, 244, 96, 12,
			156, 77, 60, 12, 96, 192, 203, 64, 44, 0,
			77, 11, 228, 1, 78, 11, 0, 9, 147, 70,
			35, 176, 146, 69, 34, 176, 97, 173, 65, 25,
			35, 16, 78, 11, 34, 160, 160, 83, 31, 129,
			96, 192, 203, 32, 44, 0, 77, 11, 228, 100,
			78, 11, 0, 9, 96, 192, 203, 2, 44, 0,
			234, 10, 148, 50, 77, 11, 0, 9, 78, 11,
			0, 9, 74, 16, 139, 248, 96, 192, 201, 253,
			44, 0, 77, 11, 228, 10, 78, 11, 0, 9,
			96, 192, 201, 223, 44, 0, 77, 11, 228, 10,
			78, 11, 0, 9, 96, 192, 203, 8, 44, 0,
			77, 11, 228, 6, 78, 11, 0, 9, 90, 242,
			99, 242, 58, 54, 137, 26, 105, 179, 227, 255,
			42, 50, 77, 11, 228, 2, 78, 11, 0, 9,
			100, 162, 96, 67, 136, 255, 137, 11, 160, 14,
			105, 131, 191, 236, 170, 140, 1, 0, 232, 0,
			175, 56, 232, 2, 232, 3, 3, 232, 255, 255,
			193, 20, 98, 242, 122, 4, 58, 38, 139, 228,
			96, 192, 201, 247, 44, 0, 77, 11, 228, 4,
			78, 11, 0, 9, 98, 158, 34, 40, 137, 6,
			83, 241, 115, 1, 31, 49, 226, 100, 81, 241,
			49, 38, 139, 168, 96, 158, 136, 1, 137, 17,
			83, 243, 115, 1, 31, 51, 82, 246, 114, 8,
			31, 38, 81, 244, 113, 8, 31, 20, 83, 245,
			115, 8, 31, 53, 81, 243, 226, 16, 49, 34,
			137, 1, 175, 76, 0, 9, 147, 87, 96, 48,
			201, 191, 35, 0, 115, 1, 96, 48, 201, 191,
			35, 0, 77, 11, 228, 100, 78, 11, 0, 9,
			105, 158, 41, 152, 139, 1, 160, 1, 100, 179,
			228, 2, 96, 67, 127, 36, 79, 38, 104, 246,
			105, 246, 106, 246, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 227, 3, 47, 230, 47, 214,
			47, 198, 109, 99, 47, 182, 236, 0, 47, 166,
			35, 216, 47, 150, 106, 83, 47, 134, 104, 67,
			79, 34, 141, 2, 100, 195, 160, 32, 228, 255,
			155, 41, 160, 26, 233, 128, 102, 211, 38, 153,
			101, 195, 110, 195, 100, 211, 54, 188, 227, 0,
			58, 54, 139, 7, 52, 98, 137, 5, 122, 255,
			117, 1, 126, 1, 53, 178, 143, 245, 116, 1,
			102, 211, 101, 227, 176, 20, 100, 131, 100, 3,
			36, 72, 139, 4, 61, 236, 56, 236, 227, 0,
			58, 54, 137, 226, 96, 67, 79, 38, 104, 246,
			105, 246, 106, 246, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 232, 0, 0, 128, 227, 128,
			209, 70, 98, 99, 47, 230, 34, 57, 47, 214,
			50, 18, 47, 198, 47, 182, 47, 166, 107, 83,
			47, 150, 47, 134, 79, 34, 127, 220, 31, 69,
			47, 98, 31, 33, 141, 3, 238, 0, 224, 16,
			160, 3, 15, 228, 225, 1, 224, 16, 15, 20,
			86, 241, 218, 58, 221, 59, 148, 105, 99, 242,
			54, 50, 141, 9, 101, 227, 103, 92, 96, 115,
			118, 1, 13, 68, 10, 68, 99, 242, 54, 50,
			143, 247, 117, 1, 156, 92, 99, 92, 102, 179,
			51, 195, 141, 26, 103, 227, 99, 108, 67, 21,
			139, 11, 96, 92, 98, 3, 50, 220, 80, 245,
			118, 255, 3, 124, 117, 1, 34, 48, 99, 92,
			51, 195, 143, 241, 119, 1, 99, 92, 51, 195,
			137, 7, 102, 92, 96, 99, 13, 68, 117, 1,
			99, 92, 51, 195, 143, 248, 10, 68, 231, 3,
			39, 185, 39, 120, 137, 14, 85, 245, 227, 4,
			102, 227, 51, 120, 103, 51, 226, 0, 50, 114,
			141, 6, 53, 188, 118, 1, 37, 64, 98, 108,
			50, 114, 143, 250, 117, 1, 224, 16, 146, 41,
			3, 252, 99, 60, 51, 44, 31, 51, 96, 48,
			203, 64, 35, 0, 147, 34, 67, 11, 228, 1,
			146, 32, 66, 11, 0, 9, 147, 30, 67, 11,
			0, 9, 232, 1, 123, 3, 75, 9, 224, 32,
			160, 151, 15, 180, 224, 28, 15, 228, 101, 227,
			84, 241, 230, 0, 54, 220, 99, 100, 36, 48,
			117, 1, 98, 92, 50, 195, 143, 249, 116, 1,
			226, 6, 56, 38, 137, 14, 160, 14, 229, 30,
			0, 255, 0, 128, 232, 0, 191, 236, 170, 140,
			170, 212, 0, 0, 0, 4, 0, 0, 255, 255,
			194, 96, 255, 255, 193, 224, 149, 142, 224, 16,
			176, 157, 4, 252, 83, 243, 96, 48, 203, 4,
			35, 0, 147, 135, 67, 11, 228, 4, 91, 241,
			99, 242, 59, 50, 141, 5, 105, 227, 99, 242,
			123, 1, 59, 50, 143, 251, 121, 1, 145, 123,
			65, 11, 0, 9, 146, 121, 66, 11, 0, 9,
			224, 32, 0, 252, 128, 248, 224, 24, 15, 228,
			132, 248, 96, 12, 64, 21, 139, 47, 147, 107,
			226, 255, 43, 34, 67, 11, 228, 2, 226, 6,
			56, 38, 141, 8, 100, 178, 101, 156, 97, 83,
			49, 172, 99, 83, 51, 220, 96, 50, 32, 75,
			33, 2, 101, 156, 53, 220, 224, 24, 6, 252,
			102, 108, 80, 245, 6, 110, 36, 106, 100, 71,
			36, 107, 96, 67, 136, 255, 141, 3, 37, 66,
			226, 1, 224, 28, 15, 36, 132, 248, 121, 4,
			112, 255, 128, 248, 224, 24, 3, 252, 115, 4,
			224, 24, 15, 52, 132, 248, 96, 12, 64, 21,
			141, 208, 123, 4, 147, 60, 67, 11, 0, 9,
			146, 58, 66, 11, 0, 9, 83, 243, 96, 48,
			201, 251, 35, 0, 147, 49, 67, 11, 228, 2,
			226, 6, 56, 38, 137, 14, 85, 241, 100, 227,
			230, 0, 54, 172, 99, 100, 37, 48, 116, 1,
			98, 76, 50, 195, 143, 249, 117, 1, 229, 10,
			224, 16, 176, 46, 4, 252, 224, 28, 2, 252,
			34, 40, 137, 5, 120, 1, 147, 26, 56, 54,
			137, 1, 175, 100, 0, 9, 83, 243, 96, 48,
			201, 191, 35, 0, 147, 14, 67, 11, 228, 100,
			146, 12, 66, 11, 0, 9, 147, 10, 67, 11,
			0, 9, 224, 28, 2, 252, 34, 40, 139, 6,
			160, 6, 100, 227, 0, 200, 191, 236, 170, 140,
			170, 212, 3, 232, 228, 3, 96, 67, 127, 36,
			79, 38, 104, 246, 105, 246, 106, 246, 107, 246,
			108, 246, 109, 246, 0, 11, 110, 246, 96, 67,
			47, 230, 47, 214, 47, 198, 47, 182, 79, 34,
			127, 248, 155, 44, 128, 244, 75, 11, 47, 82,
			156, 41, 76, 11, 0, 9, 132, 244, 157, 38,
			96, 12, 61, 12, 96, 208, 203, 16, 45, 0,
			158, 33, 78, 11, 228, 50, 75, 11, 0, 9,
			76, 11, 0, 9, 96, 208, 203, 1, 45, 0,
			78, 11, 100, 242, 96, 208, 201, 254, 75, 11,
			45, 0, 76, 11, 0, 9, 78, 11, 228, 5,
			96, 208, 201, 239, 45, 0, 78, 11, 228, 5,
			127, 8, 79, 38, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 170, 140, 170, 212, 232, 0,
			191, 236, 47, 230, 47, 214, 47, 198, 47, 182,
			47, 166, 235, 4, 47, 150, 234, 0, 47, 134,
			232, 4, 79, 34, 127, 248, 47, 66, 31, 81,
			212, 56, 229, 0, 110, 83, 105, 83, 59, 76,
			160, 38, 58, 76, 108, 178, 98, 242, 124, 255,
			60, 34, 143, 27, 109, 162, 81, 241, 61, 22,
			137, 23, 146, 92, 101, 195, 66, 11, 100, 211,
			136, 9, 139, 17, 176, 35, 100, 211, 110, 3,
			46, 232, 139, 20, 100, 211, 52, 198, 137, 9,
			98, 65, 98, 45, 211, 41, 50, 48, 137, 1,
			160, 3, 110, 131, 116, 2, 52, 198, 139, 245,
			46, 232, 139, 5, 121, 1, 123, 4, 122, 4,
			226, 7, 57, 34, 139, 214, 96, 227, 127, 8,
			79, 38, 104, 246, 105, 246, 106, 246, 107, 246,
			108, 246, 109, 246, 0, 11, 110, 246, 47, 230,
			47, 214, 110, 67, 213, 27, 79, 34, 212, 27,
			36, 81, 151, 43, 214, 27, 38, 113, 211, 27,
			36, 49, 36, 81, 38, 113, 100, 227, 146, 36,
			36, 33, 147, 35, 67, 11, 228, 50, 221, 18,
			101, 211, 176, 169, 100, 227, 136, 254, 141, 250,
			100, 3, 96, 67, 136, 255, 139, 0, 228, 4,
			79, 38, 96, 67, 109, 246, 0, 11, 110, 246,
			47, 230, 47, 214, 237, 0, 47, 198, 108, 83,
			47, 182, 107, 99, 47, 166, 47, 150, 47, 134,
			105, 67, 79, 34, 100, 211, 160, 48, 234, 2,
			175, 56, 85, 85, 48, 48, 191, 236, 255, 255,
			193, 156, 0, 0, 255, 255, 0, 0, 170, 170,
			0, 32, 170, 170, 0, 32, 85, 84, 0, 0,
			128, 128, 146, 113, 232, 254, 66, 11, 40, 185,
			147, 110, 67, 11, 0, 9, 101, 211, 110, 211,
			100, 179, 102, 131, 118, 2, 226, 0, 60, 38,
			139, 7, 52, 98, 137, 5, 124, 255, 117, 1,
			126, 1, 53, 162, 143, 245, 116, 1, 102, 179,
			101, 227, 176, 18, 100, 147, 100, 3, 36, 72,
			139, 4, 59, 236, 57, 236, 227, 0, 60, 54,
			137, 220, 96, 67, 79, 38, 104, 246, 105, 246,
			106, 246, 107, 246, 108, 246, 109, 246, 0, 11,
			110, 246, 47, 214, 79, 34, 237, 254, 127, 248,
			45, 105, 99, 243, 115, 4, 47, 50, 96, 211,
			98, 209, 48, 98, 35, 33, 141, 4, 231, 0,
			112, 1, 48, 98, 143, 252, 119, 1, 102, 243,
			118, 4, 224, 2, 55, 2, 141, 10, 54, 124,
			226, 0, 53, 38, 143, 3, 119, 1, 117, 255,
			97, 68, 38, 16, 55, 2, 143, 246, 118, 1,
			101, 211, 100, 242, 176, 4, 100, 65, 127, 8,
			79, 38, 0, 11, 109, 246, 47, 230, 47, 214,
			110, 67, 211, 14, 79, 34, 212, 12, 36, 49,
			146, 21, 209, 13, 33, 33, 211, 13, 36, 49,
			109, 83, 45, 225, 101, 227, 176, 22, 100, 211,
			136, 254, 141, 250, 100, 3, 36, 72, 137, 0,
			228, 5, 79, 38, 96, 67, 109, 246, 0, 11,
			110, 246, 170, 212, 170, 140, 85, 85, 0, 32,
			170, 170, 0, 0, 170, 170, 0, 32, 85, 84,
			0, 0, 160, 160, 47, 230, 103, 93, 79, 34,
			127, 252, 99, 65, 47, 49, 102, 241, 102, 109,
			54, 112, 137, 6, 227, 32, 38, 56, 137, 7,
			100, 65, 100, 77, 52, 112, 139, 1, 160, 3,
			238, 0, 160, 1, 238, 255, 238, 254, 146, 6,
			66, 11, 0, 9, 96, 227, 127, 4, 79, 38,
			0, 11, 110, 246, 170, 140, 0, 0, 149, 122,
			228, 0, 150, 121, 231, 8, 37, 64, 119, 255,
			38, 64, 39, 120, 118, 1, 143, 249, 117, 1,
			151, 113, 37, 112, 117, 1, 38, 112, 118, 1,
			231, 3, 119, 255, 37, 64, 39, 120, 38, 64,
			118, 1, 143, 249, 117, 1, 0, 11, 0, 9,
			214, 53, 149, 98, 99, 81, 35, 105, 146, 96,
			35, 43, 37, 49, 148, 94, 68, 16, 139, 253,
			98, 81, 38, 41, 0, 11, 37, 97, 149, 88,
			211, 47, 98, 81, 34, 57, 97, 76, 65, 24,
			65, 8, 65, 8, 65, 0, 34, 27, 37, 33,
			100, 76, 36, 72, 139, 2, 228, 10, 68, 16,
			139, 253, 0, 11, 0, 9, 145, 63, 132, 24,
			96, 12, 136, 85, 137, 1, 0, 11, 224, 255,
			230, 0, 96, 19, 231, 8, 101, 67, 99, 4,
			118, 1, 37, 48, 54, 114, 143, 250, 117, 1,
			144, 48, 128, 24, 224, 1, 0, 11, 0, 9,
			47, 230, 158, 41, 151, 41, 96, 227, 97, 227,
			113, 8, 98, 16, 98, 44, 50, 112, 139, 251,
			103, 76, 146, 37, 55, 32, 137, 2, 145, 35,
			55, 16, 139, 2, 226, 0, 160, 3, 32, 32,
			211, 18, 97, 48, 32, 16, 96, 67, 48, 92,
			128, 225, 97, 227, 113, 2, 103, 92, 71, 21,
			143, 7, 228, 0, 116, 1, 99, 100, 98, 76,
			33, 48, 50, 115, 143, 249, 113, 1, 224, 85,
			128, 232, 0, 11, 110, 246, 223, 228, 223, 240,
			0, 170, 247, 56, 16, 0, 3, 232, 247, 70,
			0, 224, 0, 216, 0, 0, 0, 0, 239, 255,
			0, 0, 223, 255, 255, 255, 193, 220, 147, 114,
			146, 114, 34, 48, 225, 0, 144, 112, 32, 16,
			145, 111, 227, 9, 33, 48, 146, 109, 147, 109,
			35, 32, 160, 160, 0, 9, 47, 230, 231, 0,
			47, 214, 110, 83, 47, 198, 109, 99, 47, 182,
			99, 115, 47, 166, 62, 54, 79, 34, 143, 36,
			108, 115, 102, 115, 51, 226, 141, 6, 101, 211,
			118, 1, 99, 68, 54, 226, 37, 48, 143, 250,
			117, 1, 230, 0, 101, 227, 176, 30, 100, 211,
			234, 2, 62, 166, 143, 11, 235, 10, 229, 2,
			176, 130, 100, 211, 96, 12, 32, 8, 141, 1,
			125, 2, 108, 179, 126, 254, 62, 166, 137, 244,
			101, 227, 176, 119, 100, 211, 96, 12, 32, 8,
			137, 0, 108, 179, 96, 195, 79, 38, 106, 246,
			107, 246, 108, 246, 109, 246, 0, 11, 110, 246,
			224, 1, 47, 230, 110, 67, 47, 214, 32, 233,
			79, 34, 136, 1, 127, 252, 143, 2, 109, 99,
			126, 255, 117, 1, 101, 92, 117, 1, 69, 33,
			99, 220, 35, 56, 143, 4, 47, 80, 212, 15,
			211, 16, 67, 11, 0, 9, 101, 240, 103, 211,
			212, 14, 102, 227, 52, 236, 176, 186, 68, 1,
			109, 220, 45, 216, 139, 6, 212, 11, 127, 4,
			211, 11, 79, 38, 109, 246, 67, 43, 110, 246,
			127, 4, 79, 38, 109, 246, 0, 11, 110, 246,
			0, 128, 240, 32, 240, 34, 240, 33, 0, 248,
			240, 38, 4, 192, 0, 0, 255, 255, 188, 56,
			255, 128, 0, 0, 4, 0, 0, 0, 255, 255,
			188, 82, 47, 230, 224, 1, 47, 214, 109, 67,
			79, 34, 110, 211, 127, 252, 32, 233, 47, 80,
			136, 1, 100, 240, 139, 1, 126, 255, 116, 1,
			101, 76, 117, 1, 212, 50, 102, 227, 69, 33,
			52, 236, 176, 100, 68, 1, 100, 240, 100, 76,
			96, 67, 136, 1, 139, 2, 100, 208, 160, 6,
			100, 76, 136, 2, 139, 2, 100, 209, 160, 1,
			100, 77, 100, 210, 96, 67, 127, 4, 79, 38,
			109, 246, 0, 11, 110, 246, 214, 38, 149, 71,
			160, 76, 228, 0, 47, 230, 96, 83, 47, 214,
			110, 67, 47, 198, 228, 0, 47, 182, 108, 227,
			47, 166, 109, 67, 79, 34, 106, 67, 127, 244,
			235, 1, 128, 244, 132, 244, 100, 3, 96, 227,
			32, 185, 136, 1, 143, 3, 100, 76, 124, 255,
			116, 1, 106, 179, 116, 1, 68, 1, 102, 243,
			31, 66, 101, 67, 212, 20, 52, 204, 176, 42,
			68, 1, 132, 244, 96, 12, 136, 1, 139, 15,
			106, 172, 42, 168, 139, 3, 100, 241, 100, 77,
			160, 1, 68, 25, 100, 241, 99, 224, 98, 76,
			99, 60, 51, 32, 137, 9, 109, 179, 160, 7,
			46, 64, 99, 225, 98, 241, 51, 32, 137, 2,
			98, 241, 109, 179, 46, 33, 96, 211, 127, 12,
			79, 38, 106, 246, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 0, 128, 0, 0, 255, 128,
			0, 0, 0, 128, 0, 0, 47, 230, 110, 83,
			211, 41, 98, 236, 47, 214, 66, 21, 47, 198,
			109, 76, 47, 182, 108, 99, 47, 166, 77, 40,
			219, 38, 79, 34, 218, 36, 143, 9, 61, 60,
			74, 11, 100, 211, 61, 188, 44, 1, 126, 255,
			99, 236, 67, 21, 141, 247, 124, 2, 79, 38,
			106, 246, 107, 246, 108, 246, 109, 246, 0, 11,
			110, 246, 47, 230, 47, 214, 110, 76, 47, 198,
			109, 83, 47, 182, 108, 99, 47, 166, 99, 220,
			219, 25, 67, 21, 47, 150, 47, 134, 79, 34,
			127, 252, 216, 21, 47, 112, 217, 19, 154, 31,
			143, 20, 78, 40, 100, 193, 100, 77, 211, 19,
			52, 236, 67, 11, 52, 140, 98, 240, 34, 40,
			139, 4, 97, 161, 33, 186, 211, 16, 67, 11,
			42, 17, 62, 156, 125, 255, 98, 220, 66, 21,
			141, 236, 124, 2, 127, 4, 79, 38, 104, 246,
			105, 246, 106, 246, 107, 246, 108, 246, 109, 246,
			0, 11, 110, 246, 247, 56, 0, 0, 6, 0,
			0, 0, 255, 255, 188, 16, 0, 1, 0, 0,
			5, 0, 0, 0, 0, 0, 128, 0, 255, 255,
			188, 108, 255, 255, 188, 134, 47, 230, 47, 214,
			79, 34, 147, 40, 96, 49, 203, 255, 35, 1,
			150, 37, 211, 19, 98, 97, 34, 57, 101, 92,
			37, 43, 38, 81, 158, 31, 210, 17, 97, 225,
			33, 41, 100, 76, 36, 27, 46, 65, 230, 0,
			221, 14, 229, 32, 77, 11, 100, 227, 230, 0,
			229, 16, 77, 11, 100, 227, 228, 5, 68, 16,
			139, 253, 230, 1, 229, 16, 77, 11, 100, 227,
			230, 1, 229, 32, 77, 11, 100, 227, 79, 38,
			109, 246, 0, 11, 110, 246, 247, 102, 247, 108,
			247, 70, 0, 0, 255, 0, 0, 0, 255, 248,
			255, 255, 192, 0, 79, 34, 127, 252, 176, 120,
			47, 66, 229, 2, 176, 166, 100, 242, 176, 214,
			0, 9, 47, 1, 149, 99, 148, 99, 211, 52,
			67, 11, 230, 0, 96, 241, 127, 4, 79, 38,
			0, 11, 0, 9, 79, 34, 176, 101, 47, 70,
			229, 2, 176, 147, 100, 242, 149, 83, 127, 4,
			210, 44, 230, 0, 148, 80, 66, 43, 79, 38,
			79, 34, 176, 88, 47, 70, 229, 2, 176, 134,
			100, 242, 230, 0, 149, 69, 127, 4, 210, 37,
			148, 67, 66, 43, 79, 38, 79, 34, 176, 75,
			47, 70, 229, 4, 176, 121, 100, 242, 149, 57,
			127, 4, 210, 31, 230, 0, 148, 54, 66, 43,
			79, 38, 230, 1, 148, 50, 101, 99, 47, 230,
			47, 214, 47, 198, 47, 182, 47, 166, 47, 150,
			47, 134, 79, 34, 220, 23, 76, 11, 117, 127,
			228, 9, 68, 16, 139, 253, 152, 35, 235, 0,
			153, 34, 154, 34, 221, 19, 158, 33, 98, 225,
			98, 45, 34, 136, 139, 11, 99, 179, 35, 168,
			6, 41, 101, 211, 76, 11, 100, 227, 210, 14,
			66, 11, 0, 9, 123, 1, 59, 146, 139, 239,
			149, 11, 148, 11, 76, 11, 230, 0, 79, 38,
			104, 246, 105, 246, 106, 246, 107, 246, 108, 246,
			109, 246, 0, 11, 110, 246, 0, 128, 247, 120,
			8, 0, 112, 0, 4, 0, 247, 56, 0, 0,
			255, 255, 192, 0, 0, 0, 128, 0, 255, 255,
			170, 212, 47, 230, 47, 214, 79, 34, 158, 142,
			211, 77, 98, 225, 34, 57, 46, 33, 146, 138,
			145, 138, 96, 33, 32, 27, 34, 1, 230, 0,
			148, 134, 210, 73, 66, 11, 101, 19, 157, 131,
			211, 72, 98, 209, 34, 57, 145, 128, 34, 27,
			45, 33, 230, 1, 148, 125, 101, 99, 210, 66,
			66, 11, 117, 127, 211, 66, 98, 209, 34, 57,
			45, 33, 210, 62, 96, 225, 32, 41, 203, 16,
			46, 1, 145, 106, 208, 62, 99, 17, 35, 9,
			33, 49, 79, 38, 109, 246, 0, 11, 110, 246,
			47, 230, 47, 214, 47, 198, 150, 100, 127, 252,
			96, 96, 201, 135, 38, 0, 151, 92, 211, 52,
			98, 113, 34, 57, 39, 33, 157, 91, 96, 208,
			201, 11, 203, 32, 45, 0, 231, 0, 158, 86,
			47, 66, 148, 85, 160, 10, 108, 243, 98, 96,
			98, 44, 34, 72, 137, 251, 99, 196, 46, 48,
			96, 96, 201, 127, 38, 0, 119, 1, 98, 92,
			55, 34, 139, 242, 228, 4, 99, 96, 99, 60,
			35, 72, 137, 251, 96, 208, 201, 11, 45, 0,
			127, 4, 108, 246, 109, 246, 0, 11, 110, 246,
			127, 252, 148, 52, 96, 64, 201, 135, 36, 0,
			149, 45, 211, 29, 98, 81, 34, 57, 145, 42,
			34, 27, 37, 33, 150, 42, 96, 96, 201, 11,
			203, 16, 38, 0, 229, 64, 99, 64, 99, 60,
			35, 88, 137, 251, 146, 35, 97, 32, 47, 16,
			96, 64, 201, 191, 36, 0, 103, 240, 103, 124,
			71, 24, 98, 64, 98, 44, 34, 88, 137, 251,
			145, 22, 101, 16, 96, 64, 201, 191, 36, 0,
			101, 92, 55, 92, 96, 96, 201, 11, 38, 0,
			96, 115, 0, 11, 127, 4, 247, 50, 247, 48,
			4, 0, 247, 56, 247, 92, 2, 0, 247, 120,
			240, 36, 240, 34, 240, 35, 0, 128, 240, 37,
			0, 0, 0, 0, 255, 207, 255, 255, 192, 0,
			0, 0, 253, 255, 0, 0, 251, 255, 68, 43,
			0, 9, 228, 100, 68, 16, 139, 253, 147, 19,
			98, 49, 98, 45, 209, 10, 34, 24, 139, 5,
			146, 14, 96, 32, 201, 254, 34, 0, 160, 7,
			0, 9, 0, 11, 0, 9, 0, 2, 147, 6,
			32, 57, 203, 240, 64, 14, 175, 254, 0, 9,
			237, 24, 247, 8, 255, 15, 0, 0, 0, 0,
			128, 0, 96, 64, 230, 8, 203, 1, 36, 0,
			148, 146, 99, 80, 99, 60, 35, 104, 139, 3,
			116, 255, 227, 0, 52, 54, 137, 247, 0, 11,
			0, 9, 230, 8, 96, 64, 201, 254, 36, 0,
			148, 131, 99, 80, 99, 60, 35, 104, 137, 3,
			116, 255, 227, 0, 52, 54, 137, 247, 0, 11,
			0, 9, 47, 230, 96, 76, 47, 214, 227, 0,
			47, 198, 112, 8, 47, 182, 236, 15, 79, 18,
			44, 9, 127, 252, 60, 54, 94, 246, 91, 250,
			93, 251, 143, 7, 228, 1, 97, 77, 100, 19,
			68, 0, 124, 255, 227, 0, 60, 54, 137, 248,
			81, 248, 98, 71, 47, 33, 101, 92, 37, 78,
			224, 31, 99, 19, 5, 26, 99, 49, 34, 57,
			34, 91, 33, 33, 81, 249, 99, 19, 98, 241,
			99, 49, 0, 252, 35, 41, 96, 12, 32, 78,
			0, 26, 35, 11, 33, 49, 99, 124, 45, 96,
			35, 56, 143, 14, 228, 7, 96, 124, 64, 8,
			64, 0, 36, 233, 68, 8, 68, 8, 68, 0,
			48, 76, 128, 212, 78, 9, 78, 1, 96, 227,
			160, 28, 128, 213, 96, 227, 64, 41, 64, 9,
			32, 73, 64, 8, 64, 8, 64, 0, 103, 124,
			71, 8, 71, 0, 48, 124, 99, 3, 96, 227,
			64, 41, 201, 3, 48, 60, 128, 212, 96, 227,
			64, 41, 64, 9, 64, 9, 64, 1, 128, 213,
			96, 227, 128, 214, 78, 25, 96, 227, 128, 215,
			229, 0, 228, 8, 43, 80, 68, 16, 143, 252,
			123, 1, 127, 4, 79, 22, 107, 246, 108, 246,
			109, 246, 0, 11, 110, 246, 96, 76, 99, 92,
			51, 3, 137, 6, 117, 1, 99, 116, 98, 92,
			38, 48, 50, 3, 143, 249, 118, 1, 0, 11,
			0, 9, 160, 11, 96, 83, 15, 160, 101, 96,
			39, 80, 99, 92, 98, 112, 98, 44, 50, 48,
			139, 249, 119, 1, 118, 1, 112, 1, 99, 12,
			98, 76, 51, 35, 139, 241, 0, 11, 0, 9,
			0, 0, 229, 0, 68, 8, 68, 0, 53, 66,
			137, 2, 117, 1, 53, 66, 139, 252, 0, 11,
			0, 9, 99, 65, 102, 109, 38, 104, 139, 3,
			101, 87, 35, 89, 0, 11, 36, 49, 35, 91,
			36, 49, 0, 11, 0, 9, 0, 80, 0, 0,
			79, 34, 211, 9, 67, 11, 0, 9, 146, 12,
			100, 3, 101, 77, 53, 39, 137, 2, 145, 8,
			53, 19, 137, 2, 210, 4, 66, 43, 79, 38,
			79, 38, 0, 11, 0, 9, 3, 242, 1, 240,
			255, 255, 192, 140, 255, 255, 192, 76, 153, 21,
			236, 0, 221, 12, 218, 10, 219, 10, 222, 12,
			98, 210, 114, 1, 50, 178, 143, 8, 45, 34,
			96, 224, 202, 32, 46, 0, 101, 224, 101, 92,
			74, 11, 228, 6, 45, 194, 73, 11, 0, 9,
			175, 239, 0, 9, 170, 140, 255, 255, 187, 164,
			0, 11, 73, 48, 255, 255, 194, 228, 255, 255,
			194, 225, 149, 34, 99, 80, 230, 0, 37, 96,
			148, 31, 98, 64, 36, 96, 150, 29, 147, 29,
			35, 96, 96, 80, 201, 223, 37, 0, 226, 11,
			36, 32, 96, 80, 201, 239, 203, 32, 37, 0,
			99, 64, 99, 60, 35, 104, 137, 251, 96, 80,
			201, 223, 37, 0, 96, 64, 201, 127, 36, 0,
			147, 9, 96, 49, 96, 13, 64, 9, 64, 9,
			0, 11, 64, 9, 248, 89, 248, 88, 0, 128,
			247, 47, 248, 70, 0, 0, 255, 255, 190, 136,
			255, 255, 223, 160, 255, 255, 190, 136, 255, 255,
			223, 160, 255, 255, 190, 136, 255, 255, 190, 136,
			255, 255, 190, 136, 255, 255, 190, 136, 255, 255,
			190, 136, 255, 255, 190, 136, 255, 255, 190, 136,
			255, 255, 190, 92, 255, 255, 190, 126, 0, 0,
			1, 0, 0, 0, 0, 0, 0, 0, 2, 0,
			0, 0, 16, 0, 0, 0, 4, 0, 0, 0,
			32, 0, 0, 0, 8, 0, 0, 0, 48, 0,
			0, 0, 16, 0, 0, 0, 64, 0, 0, 0,
			32, 0, 0, 0, 80, 0, 0, 0, 64, 0,
			0, 0, 96, 0, 0, 0, 128, 0, 0, 0,
			112, 0, 0, 0, 0, 1, 0, 0, 128, 0,
			0, 0, 0, 2, 0, 1, 0, 0, 0, 0,
			0, 4, 0, 2, 0, 0, 0, 0, 0, 8,
			0, 3, 0, 0, 0, 0, 0, 16, 0, 4,
			0, 0, 0, 0, 0, 32, 0, 5, 0, 0,
			0, 0, 0, 64, 0, 6, 0, 0, 0, 0,
			0, 128, 0, 7, 0, 0, 0, 0, 0, 0,
			0, 8, 0, 0, 0, 48, 0, 0, 0, 48,
			64, 0, 0, 48, 96, 0, 0, 48, 128, 0,
			0, 49, 0, 0, 0, 50, 0, 0, 0, 51,
			0, 0, 0, 52, 0, 0, 0, 0, 0, 0,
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
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0
		};
	}
}
