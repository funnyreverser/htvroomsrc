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

public class Volvo2004ME7FlashProtocol : VolvoVolcanoFlashProtocol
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

	protected static readonly CANPacket msgCANClearRecordReqs;

	protected static readonly CANPacket msgCANRequestRecordSetOnce;

	protected static readonly CANPacket msgCANRequestRecordSetFast;

	protected static readonly CANPacket msgCANRequestRecordStop;

	private static readonly byte[] byte_0;

	public Volvo2004ME7FlashProtocol(UserLicense userLicense_0, bool bool_2 = false)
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
		return "ME7";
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
		AddMessage("Beginning read...");
		LifecycleLogger.Instance.WriteMessage("Beginning read");
		try
		{
			LifecycleLogger.Instance.WriteMessage("Entering SBL");
			method_4();
			FlashBlockContainer item = new FlashBlockContainer
			{
				StartAddress = 0u,
				Size = 1048576u
			};
			FlashBlockContainer item2 = new FlashBlockContainer
			{
				StartAddress = 3145728u,
				Size = 65536u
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

	protected override void completeLogging()
	{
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
				continue;
			}
			break;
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
		ECUVariables eCUVariables = new ECUVariables();
		foreach (ECUVariable ecuVar in ecuparameters_0.ecuVars)
		{
			if (ecuVar.name.Contains("Timestamp"))
			{
				ecuVar.result = getDoublePrecision((double)stopwatch_0.ElapsedMilliseconds / 1000.0, ecuVar.precision);
			}
			else
			{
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
			eCUVariables.Add(new ECUVariable(ecuVar));
		}
		return eCUVariables;
	}

	protected override void initLogging(ECUParameters ecuparameters_0)
	{
		ClearMessages();
		AddMessage("Logging...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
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

	public void internalReadECU_Helper(List<FlashBlockContainer> list_2)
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
				sendJumpToSegment(item2.StartAddress);
				uint num3 = 126u;
				uint num4 = item2.StartAddress + 126;
				while (num4 <= array.Length + item2.StartAddress)
				{
					double num5 = (double)num2 / (double)num;
					ClearMessages();
					AddMessage("Percent Complete: " + num5.ToString("P", CultureInfo.InvariantCulture));
					num4 = Math.Min(num4, (uint)array.Length + item2.StartAddress);
					byte b = (byte)(num4 >> 24);
					byte b2 = (byte)(num4 >> 16);
					byte b3 = (byte)(num4 >> 8);
					byte b4 = (byte)num4;
					CANPacket cANPacket = new CANPacket(new byte[8] { 122, 188, b, b2, b3, b4, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
					instance.SendMessage(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, bool_1: false, 1000u);
					uint uint_ = (uint)Math.Ceiling((double)num3 / 6.0);
					List<CANPacket> list = instance.ReadResponse(instance.GetChannelReference(0), ref uint_, 10000u);
					if (list != null && list.Count == uint_)
					{
						for (int i = 0; i < list.Count; i++)
						{
							uint num6 = num4 - num3 - item2.StartAddress + (uint)(i * 6);
							int num7 = (int)((num6 + 6 < array.Length) ? 6L : (array.Length - num6));
							Array.Copy(list[i].data, 6L, array, num6, num7);
							num2 += (ulong)num7;
						}
					}
					if (num4 != (uint)((int)item2.StartAddress + array.Length) && num4 + num3 > (uint)((int)item2.StartAddress + array.Length))
					{
						num3 = (uint)((int)item2.StartAddress + array.Length) - num4;
						num4 = item2.StartAddress + (uint)array.Length;
					}
					else
					{
						num4 += num3;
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

	protected void method_4()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		SilenceVehicle();
		if (instance.SendMessageReadSpecificResponse(msgCANStartPBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 198, 5, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartPBL);
		}
		sendJumpToSegment(3260416u);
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
			sendJumpToSegment(3260416u);
			if (!sendValidateData((uint)(3260416 + byte_0.Length), getDataBlockChecksum(0, byte_0.Length, byte_0)))
			{
				ClearMessages();
				if (!SetSlowTransmitMode(bool_2: true))
				{
					throw new Exception("Checksum Error starting SBL! Failed to try again. If you reveice this error repeatedly, this is most likely a bad DiCE unit.");
				}
				MessageBox.Show("Fast download mode failed. If you're seeing this message, your DiCE is not operating properly and should be replaced (contact Hilton Tuning for more info), but the software will continue to try and work around the issue. Click Okay to retry with slow download mode...", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				sendJumpToSegment(3260416u);
				enterECMSBLHelperSlow(list_);
			}
		}
		else
		{
			enterECMSBLHelperSlow(list_);
		}
		sendJumpToSegment(3260416u);
		if (instance.SendMessageReadSpecificResponse(msgCANStartSBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 160, 5, 5000u) == null)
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
		sendJumpToSegment(3260416u);
		if (!sendValidateData((uint)(3260416 + byte_0.Length), getDataBlockChecksum(0, byte_0.Length, byte_0)))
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

	protected bool sendValidateData(uint uint_0, byte byte_1)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		CANPacket cANPacket = new CANPacket(msgCANCommitSegmentPrefix);
		byte[] bytes = BitConverter.GetBytes(uint_0);
		Array.Reverse(bytes);
		Array.Copy(bytes, 0, cANPacket.data, 6, bytes.Length);
		CANPacket cANPacket2 = instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 177, 5, 20000u);
		if (cANPacket2 != null && cANPacket2.data[6] == byte_1)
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

	static Volvo2004ME7FlashProtocol()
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
		msgCANClearRecordReqs = new CANPacket(new byte[8] { 203, 122, 170, 0, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRequestRecordSetOnce = new CANPacket(new byte[8] { 205, 122, 166, 240, 0, 1, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRequestRecordSetFast = new CANPacket(new byte[8] { 205, 122, 166, 240, 0, 4, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		msgCANRequestRecordStop = new CANPacket(new byte[8] { 205, 122, 166, 240, 0, 0, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
		byte_0 = new byte[6770]
		{
			230, 244, 96, 2, 230, 245, 140, 248, 230, 246,
			24, 249, 230, 247, 0, 239, 230, 2, 199, 0,
			230, 215, 1, 0, 167, 88, 167, 167, 240, 5,
			240, 22, 240, 39, 187, 18, 167, 88, 167, 167,
			202, 0, 190, 203, 138, 244, 250, 64, 240, 5,
			240, 22, 240, 39, 202, 0, 160, 194, 240, 5,
			240, 22, 240, 39, 202, 0, 216, 194, 13, 239,
			219, 0, 236, 245, 236, 246, 236, 247, 240, 80,
			240, 97, 240, 115, 230, 240, 164, 249, 225, 18,
			228, 32, 0, 0, 225, 2, 228, 32, 3, 0,
			231, 242, 127, 0, 228, 32, 4, 0, 231, 242,
			255, 0, 228, 32, 5, 0, 231, 242, 240, 0,
			228, 32, 6, 0, 231, 242, 132, 0, 228, 32,
			7, 0, 231, 242, 149, 0, 228, 32, 1, 0,
			231, 242, 85, 0, 228, 32, 2, 0, 230, 240,
			172, 249, 225, 34, 228, 32, 0, 0, 225, 2,
			228, 32, 3, 0, 225, 2, 228, 32, 4, 0,
			225, 18, 228, 32, 5, 0, 225, 130, 228, 32,
			6, 0, 231, 242, 140, 0, 228, 32, 7, 0,
			231, 242, 149, 0, 228, 32, 1, 0, 231, 242,
			89, 0, 228, 32, 2, 0, 240, 5, 230, 241,
			128, 0, 230, 242, 32, 0, 230, 243, 96, 0,
			202, 0, 116, 214, 240, 6, 230, 241, 128, 0,
			230, 242, 32, 0, 230, 243, 96, 0, 202, 0,
			116, 214, 246, 143, 22, 248, 246, 142, 24, 248,
			246, 142, 20, 248, 246, 142, 40, 248, 236, 0,
			230, 0, 1, 0, 242, 240, 8, 32, 70, 240,
			255, 255, 45, 10, 230, 241, 10, 32, 230, 240,
			52, 248, 232, 1, 8, 2, 232, 1, 8, 2,
			232, 1, 13, 20, 230, 240, 52, 248, 225, 2,
			228, 32, 0, 0, 225, 2, 228, 32, 1, 0,
			225, 2, 228, 32, 2, 0, 225, 2, 228, 32,
			3, 0, 225, 2, 228, 32, 4, 0, 225, 2,
			228, 32, 5, 0, 242, 240, 0, 32, 70, 240,
			255, 255, 45, 10, 230, 241, 2, 32, 230, 240,
			58, 248, 232, 1, 8, 2, 232, 1, 8, 2,
			232, 1, 13, 20, 230, 240, 58, 248, 225, 2,
			228, 32, 0, 0, 225, 2, 228, 32, 1, 0,
			225, 2, 228, 32, 2, 0, 225, 2, 228, 32,
			3, 0, 225, 2, 228, 32, 4, 0, 225, 2,
			228, 32, 5, 0, 230, 240, 64, 248, 225, 2,
			228, 32, 0, 0, 225, 2, 228, 32, 1, 0,
			225, 2, 228, 32, 2, 0, 225, 2, 228, 32,
			3, 0, 225, 18, 228, 32, 4, 0, 225, 82,
			228, 32, 5, 0, 230, 240, 70, 248, 225, 2,
			228, 32, 0, 0, 225, 2, 228, 32, 1, 0,
			225, 2, 228, 32, 2, 0, 225, 2, 228, 32,
			3, 0, 225, 18, 228, 32, 4, 0, 231, 242,
			16, 0, 228, 32, 5, 0, 252, 0, 230, 240,
			76, 248, 230, 241, 32, 0, 132, 0, 28, 255,
			8, 2, 40, 17, 61, 251, 230, 240, 76, 248,
			230, 241, 66, 195, 196, 16, 34, 0, 230, 241,
			96, 195, 196, 16, 36, 0, 230, 241, 126, 195,
			196, 16, 38, 0, 230, 241, 176, 195, 196, 16,
			40, 0, 230, 241, 60, 196, 196, 16, 42, 0,
			230, 241, 118, 200, 196, 16, 44, 0, 230, 241,
			76, 201, 196, 16, 46, 0, 230, 241, 200, 201,
			196, 16, 48, 0, 230, 241, 230, 201, 196, 16,
			50, 0, 230, 241, 240, 201, 196, 16, 52, 0,
			230, 241, 30, 202, 196, 16, 56, 0, 230, 241,
			142, 202, 196, 16, 58, 0, 230, 241, 10, 203,
			196, 16, 62, 0, 240, 6, 230, 241, 160, 0,
			0, 23, 202, 0, 112, 213, 240, 6, 230, 241,
			180, 249, 240, 39, 202, 0, 214, 213, 110, 168,
			230, 168, 65, 71, 126, 207, 111, 168, 239, 168,
			202, 0, 230, 196, 246, 240, 30, 248, 230, 215,
			1, 255, 222, 244, 252, 247, 252, 246, 252, 245,
			203, 0, 236, 245, 236, 246, 236, 247, 240, 80,
			240, 97, 240, 114, 240, 18, 202, 0, 146, 214,
			240, 5, 240, 22, 240, 36, 202, 0, 252, 215,
			240, 32, 240, 5, 240, 22, 202, 0, 48, 216,
			240, 64, 240, 6, 240, 23, 202, 0, 2, 215,
			252, 247, 252, 246, 252, 245, 203, 0, 236, 245,
			236, 246, 236, 247, 236, 248, 240, 80, 240, 97,
			240, 114, 154, 244, 7, 112, 242, 248, 26, 248,
			242, 243, 28, 248, 171, 8, 138, 244, 32, 112,
			240, 5, 202, 0, 164, 213, 45, 28, 202, 0,
			230, 203, 73, 0, 45, 18, 240, 48, 105, 103,
			246, 243, 28, 248, 103, 240, 248, 0, 124, 32,
			6, 240, 76, 248, 168, 128, 45, 7, 246, 248,
			26, 248, 240, 5, 240, 22, 240, 39, 171, 8,
			13, 6, 246, 142, 26, 248, 240, 5, 240, 19,
			202, 0, 164, 215, 252, 248, 252, 247, 252, 246,
			252, 245, 203, 0, 138, 244, 12, 240, 236, 241,
			240, 1, 230, 241, 142, 0, 202, 0, 112, 213,
			252, 240, 230, 241, 52, 248, 224, 98, 202, 0,
			214, 213, 203, 0, 138, 244, 12, 240, 236, 241,
			240, 1, 230, 241, 150, 0, 202, 0, 112, 213,
			252, 240, 230, 241, 58, 248, 224, 98, 202, 0,
			214, 213, 203, 0, 138, 244, 22, 240, 236, 241,
			236, 240, 240, 1, 230, 241, 156, 0, 202, 0,
			112, 213, 252, 240, 252, 241, 230, 242, 0, 248,
			202, 0, 192, 215, 230, 240, 0, 248, 230, 241,
			8, 248, 232, 16, 8, 18, 200, 16, 202, 0,
			104, 200, 203, 0, 236, 245, 236, 246, 236, 247,
			236, 248, 236, 249, 236, 250, 236, 251, 240, 80,
			240, 97, 240, 114, 240, 131, 110, 244, 240, 148,
			230, 250, 180, 249, 240, 184, 72, 176, 45, 8,
			240, 5, 202, 0, 164, 213, 185, 10, 8, 161,
			236, 240, 40, 177, 13, 246, 240, 5, 240, 22,
			240, 39, 240, 56, 240, 73, 236, 4, 230, 250,
			202, 195, 236, 250, 242, 250, 2, 248, 236, 250,
			242, 250, 0, 248, 236, 250, 219, 0, 240, 184,
			72, 176, 45, 3, 252, 240, 40, 177, 13, 251,
			138, 244, 12, 96, 230, 241, 160, 0, 112, 24,
			240, 6, 202, 0, 112, 213, 240, 6, 230, 241,
			180, 249, 240, 40, 202, 0, 214, 213, 252, 251,
			252, 250, 252, 249, 252, 248, 252, 247, 252, 246,
			252, 245, 203, 0, 138, 244, 82, 240, 236, 245,
			236, 246, 236, 248, 236, 249, 240, 80, 240, 97,
			240, 131, 154, 244, 5, 112, 202, 0, 92, 198,
			138, 244, 47, 208, 13, 64, 230, 240, 8, 248,
			202, 0, 218, 199, 72, 1, 61, 27, 240, 145,
			246, 242, 0, 254, 72, 128, 45, 53, 240, 5,
			202, 0, 164, 213, 185, 9, 8, 145, 224, 16,
			4, 240, 8, 248, 20, 142, 10, 248, 70, 249,
			0, 64, 141, 7, 230, 240, 8, 248, 202, 0,
			218, 199, 246, 242, 0, 254, 240, 145, 40, 129,
			13, 232, 72, 2, 61, 11, 246, 241, 32, 248,
			246, 242, 50, 248, 246, 248, 40, 248, 202, 0,
			92, 198, 138, 244, 1, 208, 13, 18, 222, 244,
			240, 6, 230, 241, 169, 0, 202, 0, 112, 213,
			240, 6, 224, 33, 202, 0, 112, 213, 240, 5,
			240, 24, 202, 0, 164, 215, 202, 0, 104, 200,
			246, 142, 40, 248, 252, 249, 252, 248, 252, 246,
			252, 245, 203, 0, 230, 240, 144, 144, 202, 0,
			84, 199, 230, 0, 0, 0, 242, 242, 2, 0,
			236, 242, 230, 241, 252, 203, 230, 240, 180, 208,
			70, 242, 171, 34, 45, 32, 230, 240, 40, 210,
			70, 242, 88, 34, 45, 27, 230, 240, 40, 210,
			70, 242, 88, 0, 45, 22, 230, 240, 180, 208,
			70, 242, 214, 0, 45, 17, 230, 240, 208, 207,
			70, 242, 82, 34, 45, 12, 230, 240, 72, 208,
			70, 242, 32, 32, 45, 7, 230, 240, 208, 207,
			70, 242, 87, 34, 45, 2, 224, 0, 224, 1,
			102, 240, 255, 63, 118, 240, 0, 64, 246, 240,
			36, 248, 246, 241, 38, 248, 230, 240, 240, 240,
			224, 1, 202, 0, 84, 199, 252, 240, 203, 0,
			236, 244, 236, 245, 236, 246, 236, 247, 236, 248,
			242, 243, 36, 248, 38, 243, 12, 0, 230, 1,
			199, 0, 224, 5, 224, 6, 224, 8, 6, 243,
			12, 0, 224, 2, 228, 67, 10, 0, 8, 129,
			212, 19, 0, 0, 66, 241, 30, 255, 61, 245,
			212, 19, 2, 0, 66, 241, 30, 255, 61, 240,
			242, 243, 36, 248, 38, 243, 12, 0, 240, 120,
			40, 113, 45, 35, 6, 243, 12, 0, 212, 19,
			0, 0, 168, 32, 64, 18, 61, 247, 212, 19,
			2, 0, 212, 32, 2, 0, 64, 18, 61, 241,
			8, 97, 212, 19, 8, 0, 246, 241, 0, 254,
			242, 241, 30, 255, 212, 35, 4, 0, 212, 67,
			6, 0, 167, 88, 167, 167, 72, 30, 61, 3,
			40, 65, 61, 250, 13, 223, 228, 35, 10, 0,
			8, 81, 13, 219, 72, 80, 45, 39, 230, 240,
			128, 128, 202, 0, 84, 199, 202, 0, 120, 199,
			242, 243, 36, 248, 38, 243, 12, 0, 240, 120,
			40, 113, 45, 19, 6, 243, 12, 0, 244, 3,
			10, 0, 45, 249, 212, 35, 8, 0, 246, 242,
			0, 254, 212, 35, 4, 0, 230, 240, 48, 48,
			184, 2, 246, 0, 50, 248, 246, 242, 32, 248,
			13, 235, 230, 240, 32, 3, 40, 1, 45, 3,
			168, 18, 154, 241, 251, 48, 72, 96, 61, 2,
			242, 245, 30, 255, 240, 5, 252, 248, 252, 247,
			252, 246, 252, 245, 252, 244, 203, 0, 242, 240,
			50, 248, 246, 240, 0, 254, 236, 247, 236, 248,
			242, 248, 32, 248, 154, 244, 45, 112, 168, 8,
			66, 240, 42, 248, 234, 48, 74, 199, 242, 240,
			46, 248, 4, 240, 8, 248, 20, 142, 10, 248,
			0, 128, 70, 248, 0, 64, 141, 30, 230, 240,
			8, 248, 202, 0, 218, 199, 72, 0, 61, 19,
			240, 5, 242, 241, 40, 248, 45, 13, 202, 0,
			164, 215, 240, 6, 230, 241, 169, 0, 202, 0,
			112, 213, 240, 6, 224, 33, 202, 0, 112, 213,
			202, 0, 104, 200, 126, 244, 13, 69, 240, 129,
			246, 242, 50, 248, 246, 242, 0, 254, 126, 244,
			242, 240, 40, 248, 45, 60, 154, 248, 18, 0,
			14, 248, 242, 240, 8, 248, 14, 240, 246, 240,
			8, 248, 240, 5, 202, 0, 164, 213, 241, 240,
			169, 232, 224, 16, 36, 240, 40, 248, 224, 32,
			246, 240, 46, 248, 13, 30, 242, 240, 40, 248,
			72, 1, 61, 13, 240, 5, 202, 0, 164, 213,
			241, 224, 244, 248, 1, 0, 224, 16, 36, 240,
			40, 248, 224, 16, 246, 240, 46, 248, 13, 13,
			240, 5, 202, 0, 164, 213, 241, 224, 240, 5,
			202, 0, 164, 213, 241, 240, 224, 32, 36, 240,
			40, 248, 246, 240, 46, 248, 242, 240, 50, 248,
			240, 24, 240, 39, 187, 40, 246, 247, 42, 248,
			138, 244, 1, 208, 127, 244, 246, 248, 32, 248,
			252, 248, 252, 247, 203, 0, 230, 0, 2, 0,
			230, 242, 170, 170, 246, 242, 170, 42, 230, 0,
			1, 0, 145, 32, 246, 242, 84, 21, 230, 0,
			2, 0, 204, 0, 204, 0, 246, 240, 170, 42,
			203, 0, 230, 0, 2, 0, 230, 242, 170, 170,
			246, 242, 170, 42, 230, 0, 1, 0, 145, 32,
			246, 242, 84, 21, 203, 0, 236, 244, 236, 245,
			236, 246, 240, 64, 240, 81, 246, 244, 0, 254,
			168, 101, 66, 246, 30, 255, 45, 7, 64, 98,
			45, 5, 252, 246, 252, 245, 252, 244, 223, 244,
			13, 18, 240, 98, 230, 240, 160, 160, 187, 204,
			246, 244, 0, 254, 204, 0, 204, 0, 204, 0,
			204, 0, 184, 101, 204, 0, 204, 0, 204, 0,
			204, 0, 252, 246, 252, 245, 252, 244, 203, 0,
			242, 243, 48, 248, 187, 3, 246, 243, 48, 248,
			203, 0, 236, 244, 236, 245, 230, 0, 199, 0,
			240, 80, 224, 4, 102, 243, 255, 63, 38, 243,
			14, 0, 6, 243, 14, 0, 212, 3, 0, 0,
			66, 240, 30, 255, 61, 5, 212, 3, 2, 0,
			66, 240, 30, 255, 45, 39, 212, 3, 2, 0,
			212, 21, 2, 0, 64, 16, 141, 238, 237, 5,
			212, 3, 0, 0, 168, 21, 64, 16, 141, 232,
			212, 3, 6, 0, 212, 21, 2, 0, 64, 16,
			237, 226, 141, 5, 212, 3, 4, 0, 168, 21,
			64, 16, 237, 220, 168, 5, 212, 21, 2, 0,
			240, 35, 8, 32, 40, 14, 56, 26, 212, 19,
			8, 0, 0, 16, 244, 131, 12, 0, 244, 67,
			10, 0, 225, 5, 240, 4, 252, 245, 252, 244,
			203, 0, 236, 240, 242, 240, 38, 248, 246, 240,
			48, 248, 252, 240, 203, 0, 138, 244, 104, 240,
			236, 245, 236, 246, 236, 247, 236, 249, 240, 80,
			240, 97, 240, 1, 230, 241, 177, 0, 202, 0,
			112, 213, 240, 5, 224, 1, 230, 242, 4, 248,
			202, 0, 192, 215, 224, 7, 230, 240, 0, 248,
			202, 0, 218, 199, 72, 0, 45, 72, 240, 145,
			246, 242, 0, 254, 242, 240, 0, 248, 246, 240,
			12, 248, 242, 240, 2, 248, 246, 240, 14, 248,
			242, 240, 4, 248, 242, 241, 6, 248, 34, 240,
			12, 248, 246, 240, 16, 248, 50, 241, 14, 248,
			246, 241, 18, 248, 13, 41, 167, 88, 167, 167,
			224, 16, 66, 240, 16, 248, 61, 3, 66, 142,
			18, 248, 45, 2, 154, 249, 5, 0, 153, 9,
			1, 224, 25, 224, 224, 16, 13, 5, 152, 9,
			1, 224, 17, 225, 25, 224, 224, 32, 4, 240,
			12, 248, 20, 142, 14, 248, 36, 240, 16, 248,
			52, 142, 18, 248, 70, 249, 0, 64, 141, 9,
			230, 240, 12, 248, 202, 0, 218, 199, 72, 0,
			45, 10, 240, 145, 246, 242, 0, 254, 66, 142,
			16, 248, 61, 212, 66, 142, 18, 248, 61, 209,
			13, 0, 240, 6, 241, 46, 202, 0, 112, 213,
			252, 249, 252, 247, 252, 246, 252, 245, 203, 0,
			234, 0, 116, 216, 236, 246, 236, 245, 236, 244,
			236, 243, 236, 242, 224, 1, 230, 242, 0, 248,
			202, 0, 192, 215, 230, 244, 0, 248, 168, 84,
			240, 53, 124, 229, 102, 243, 255, 63, 8, 66,
			168, 36, 102, 242, 255, 0, 92, 34, 0, 82,
			224, 2, 220, 69, 169, 131, 228, 130, 180, 249,
			8, 49, 70, 243, 0, 64, 61, 6, 224, 3,
			8, 81, 70, 245, 64, 0, 141, 1, 224, 5,
			8, 33, 72, 38, 141, 239, 230, 240, 24, 249,
			230, 241, 190, 0, 202, 0, 112, 213, 230, 240,
			24, 249, 230, 241, 180, 249, 224, 98, 202, 0,
			214, 213, 252, 242, 252, 243, 252, 244, 252, 245,
			252, 246, 203, 0, 138, 244, 12, 240, 236, 241,
			240, 1, 230, 241, 198, 0, 202, 0, 112, 213,
			252, 240, 230, 241, 64, 248, 224, 98, 202, 0,
			214, 213, 203, 0, 138, 244, 2, 240, 183, 72,
			183, 183, 203, 0, 138, 244, 20, 240, 236, 241,
			240, 1, 230, 241, 210, 0, 202, 0, 112, 213,
			252, 240, 230, 241, 30, 248, 168, 33, 224, 3,
			92, 130, 112, 50, 168, 33, 124, 130, 112, 50,
			184, 49, 224, 34, 202, 0, 214, 213, 203, 0,
			236, 245, 236, 246, 236, 241, 240, 1, 230, 241,
			226, 0, 202, 0, 112, 213, 230, 241, 180, 249,
			132, 1, 20, 248, 148, 1, 182, 249, 148, 1,
			184, 249, 230, 241, 56, 248, 168, 97, 102, 246,
			0, 240, 124, 198, 45, 5, 242, 245, 182, 249,
			12, 86, 246, 245, 182, 249, 242, 245, 184, 249,
			168, 97, 102, 246, 0, 15, 124, 134, 45, 1,
			44, 86, 230, 241, 62, 248, 168, 97, 80, 86,
			246, 245, 184, 249, 242, 245, 182, 249, 80, 86,
			246, 245, 182, 249, 230, 241, 180, 249, 252, 240,
			224, 34, 202, 0, 214, 213, 252, 246, 252, 245,
			203, 0, 236, 240, 236, 242, 236, 243, 236, 245,
			236, 246, 236, 247, 236, 241, 240, 1, 230, 241,
			233, 0, 202, 0, 112, 213, 240, 5, 202, 0,
			164, 213, 247, 240, 186, 249, 240, 5, 202, 0,
			164, 213, 247, 240, 187, 249, 240, 5, 202, 0,
			164, 213, 247, 240, 188, 249, 240, 5, 202, 0,
			164, 213, 247, 240, 189, 249, 224, 5, 230, 241,
			182, 249, 230, 242, 186, 249, 0, 21, 168, 49,
			72, 62, 61, 9, 8, 82, 72, 84, 61, 249,
			252, 240, 224, 1, 202, 0, 112, 213, 254, 244,
			13, 5, 252, 240, 224, 17, 202, 0, 112, 213,
			255, 244, 252, 247, 252, 246, 252, 245, 252, 243,
			252, 242, 252, 240, 203, 0, 138, 244, 87, 240,
			236, 245, 240, 81, 154, 244, 36, 112, 242, 241,
			50, 248, 246, 241, 0, 254, 242, 241, 32, 248,
			168, 17, 66, 241, 30, 255, 61, 11, 126, 244,
			240, 5, 230, 241, 249, 0, 202, 0, 112, 213,
			240, 5, 224, 1, 202, 0, 112, 213, 13, 61,
			154, 207, 59, 112, 240, 5, 230, 241, 249, 0,
			202, 0, 112, 213, 240, 5, 224, 17, 202, 0,
			112, 213, 126, 207, 230, 41, 0, 0, 13, 46,
			242, 240, 36, 248, 45, 34, 126, 207, 230, 41,
			0, 0, 230, 240, 0, 248, 202, 0, 100, 197,
			72, 0, 61, 10, 240, 5, 230, 241, 249, 0,
			202, 0, 112, 213, 240, 5, 224, 1, 202, 0,
			112, 213, 13, 24, 66, 240, 30, 255, 61, 10,
			240, 5, 230, 241, 249, 0, 202, 0, 112, 213,
			240, 5, 224, 33, 202, 0, 112, 213, 13, 11,
			127, 244, 13, 9, 240, 5, 230, 241, 249, 0,
			202, 0, 112, 213, 240, 5, 224, 33, 202, 0,
			112, 213, 252, 245, 203, 0, 242, 240, 80, 254,
			34, 240, 20, 248, 66, 240, 22, 248, 157, 5,
			242, 242, 20, 248, 45, 2, 246, 240, 22, 248,
			66, 240, 24, 248, 253, 2, 246, 240, 24, 248,
			246, 40, 20, 248, 203, 0, 230, 241, 28, 149,
			153, 65, 45, 4, 73, 13, 45, 4, 41, 65,
			61, 252, 242, 240, 28, 255, 203, 0, 0, 0,
			48, 0, 255, 63, 48, 0, 0, 0, 192, 0,
			1, 0, 0, 64, 48, 0, 255, 127, 48, 0,
			0, 0, 193, 0, 1, 0, 0, 128, 48, 0,
			255, 191, 48, 0, 0, 0, 194, 0, 1, 0,
			0, 192, 48, 0, 255, 255, 48, 0, 0, 0,
			195, 0, 1, 0, 0, 0, 49, 0, 255, 63,
			49, 0, 0, 0, 196, 0, 1, 0, 0, 64,
			49, 0, 255, 127, 49, 0, 0, 0, 197, 0,
			1, 0, 0, 128, 49, 0, 255, 191, 49, 0,
			0, 0, 198, 0, 1, 0, 0, 128, 0, 0,
			255, 191, 0, 0, 0, 0, 2, 0, 2, 0,
			0, 192, 0, 0, 255, 223, 0, 0, 0, 0,
			3, 0, 2, 0, 0, 0, 1, 0, 255, 63,
			1, 0, 0, 0, 4, 0, 2, 0, 0, 64,
			1, 0, 255, 127, 1, 0, 0, 0, 5, 0,
			2, 0, 0, 128, 1, 0, 255, 191, 1, 0,
			0, 0, 6, 0, 2, 0, 0, 192, 1, 0,
			255, 255, 1, 0, 0, 0, 7, 0, 2, 0,
			0, 0, 2, 0, 255, 63, 2, 0, 0, 0,
			8, 0, 2, 0, 0, 64, 2, 0, 255, 127,
			2, 0, 0, 0, 9, 0, 2, 0, 0, 128,
			2, 0, 255, 191, 2, 0, 0, 0, 10, 0,
			2, 0, 0, 192, 2, 0, 255, 255, 2, 0,
			0, 0, 11, 0, 2, 0, 0, 0, 3, 0,
			255, 63, 3, 0, 0, 0, 12, 0, 2, 0,
			0, 64, 3, 0, 255, 127, 3, 0, 0, 0,
			13, 0, 2, 0, 0, 128, 3, 0, 255, 191,
			3, 0, 0, 0, 14, 0, 2, 0, 0, 192,
			3, 0, 255, 255, 3, 0, 0, 0, 15, 0,
			2, 0, 0, 0, 4, 0, 255, 63, 4, 0,
			0, 0, 16, 0, 2, 0, 0, 64, 4, 0,
			255, 127, 4, 0, 0, 0, 17, 0, 2, 0,
			0, 128, 4, 0, 255, 191, 4, 0, 0, 0,
			18, 0, 2, 0, 0, 192, 4, 0, 255, 255,
			4, 0, 0, 0, 19, 0, 2, 0, 0, 0,
			5, 0, 255, 63, 5, 0, 0, 0, 20, 0,
			2, 0, 0, 64, 5, 0, 255, 127, 5, 0,
			0, 0, 21, 0, 2, 0, 0, 128, 5, 0,
			255, 191, 5, 0, 0, 0, 22, 0, 2, 0,
			0, 192, 5, 0, 255, 255, 5, 0, 0, 0,
			23, 0, 2, 0, 0, 0, 6, 0, 255, 63,
			6, 0, 0, 0, 24, 0, 2, 0, 0, 64,
			6, 0, 255, 127, 6, 0, 0, 0, 25, 0,
			2, 0, 0, 128, 6, 0, 255, 191, 6, 0,
			0, 0, 26, 0, 2, 0, 0, 192, 6, 0,
			255, 255, 6, 0, 0, 0, 27, 0, 2, 0,
			0, 0, 7, 0, 255, 63, 7, 0, 0, 0,
			28, 0, 2, 0, 0, 64, 7, 0, 255, 127,
			7, 0, 0, 0, 29, 0, 2, 0, 0, 128,
			7, 0, 255, 191, 7, 0, 0, 0, 30, 0,
			2, 0, 0, 192, 7, 0, 255, 255, 7, 0,
			0, 0, 31, 0, 2, 0, 0, 0, 8, 0,
			255, 63, 8, 0, 0, 0, 32, 0, 2, 0,
			0, 64, 8, 0, 255, 127, 8, 0, 0, 0,
			33, 0, 2, 0, 0, 128, 8, 0, 255, 191,
			8, 0, 0, 0, 34, 0, 2, 0, 0, 192,
			8, 0, 255, 255, 8, 0, 0, 0, 35, 0,
			2, 0, 0, 0, 9, 0, 255, 63, 9, 0,
			0, 0, 36, 0, 2, 0, 0, 64, 9, 0,
			255, 127, 9, 0, 0, 0, 37, 0, 2, 0,
			0, 128, 9, 0, 255, 191, 9, 0, 0, 0,
			38, 0, 2, 0, 0, 192, 9, 0, 255, 255,
			9, 0, 0, 0, 39, 0, 2, 0, 0, 0,
			10, 0, 255, 63, 10, 0, 0, 0, 40, 0,
			2, 0, 0, 64, 10, 0, 255, 127, 10, 0,
			0, 0, 41, 0, 2, 0, 0, 128, 10, 0,
			255, 191, 10, 0, 0, 0, 42, 0, 2, 0,
			0, 192, 10, 0, 255, 255, 10, 0, 0, 0,
			43, 0, 2, 0, 0, 0, 11, 0, 255, 63,
			11, 0, 0, 0, 44, 0, 2, 0, 0, 64,
			11, 0, 255, 127, 11, 0, 0, 0, 45, 0,
			2, 0, 0, 128, 11, 0, 255, 191, 11, 0,
			0, 0, 46, 0, 2, 0, 0, 192, 11, 0,
			255, 255, 11, 0, 0, 0, 47, 0, 2, 0,
			0, 0, 12, 0, 255, 63, 12, 0, 0, 0,
			48, 0, 2, 0, 0, 64, 12, 0, 255, 127,
			12, 0, 0, 0, 49, 0, 2, 0, 0, 128,
			12, 0, 255, 191, 12, 0, 0, 0, 50, 0,
			2, 0, 0, 192, 12, 0, 255, 255, 12, 0,
			0, 0, 51, 0, 2, 0, 0, 0, 13, 0,
			255, 63, 13, 0, 0, 0, 52, 0, 2, 0,
			0, 64, 13, 0, 255, 127, 13, 0, 0, 0,
			53, 0, 2, 0, 0, 128, 13, 0, 255, 191,
			13, 0, 0, 0, 54, 0, 2, 0, 0, 192,
			13, 0, 255, 255, 13, 0, 0, 0, 55, 0,
			2, 0, 0, 0, 14, 0, 255, 63, 14, 0,
			0, 0, 56, 0, 2, 0, 0, 64, 14, 0,
			255, 127, 14, 0, 0, 0, 57, 0, 2, 0,
			0, 128, 14, 0, 255, 191, 14, 0, 0, 0,
			58, 0, 2, 0, 0, 192, 14, 0, 255, 255,
			14, 0, 0, 0, 59, 0, 2, 0, 0, 0,
			15, 0, 255, 63, 15, 0, 0, 0, 60, 0,
			2, 0, 0, 64, 15, 0, 255, 127, 15, 0,
			0, 0, 61, 0, 2, 0, 0, 128, 15, 0,
			255, 191, 15, 0, 0, 0, 62, 0, 2, 0,
			0, 192, 15, 0, 255, 255, 15, 0, 0, 0,
			63, 0, 2, 0, 255, 255, 255, 255, 255, 255,
			255, 255, 0, 0, 0, 0, 0, 0, 0, 96,
			0, 0, 0, 96, 0, 16, 0, 0, 0, 0,
			0, 0, 1, 0, 0, 0, 0, 32, 0, 0,
			0, 0, 0, 0, 1, 0, 0, 64, 0, 32,
			0, 0, 0, 0, 0, 0, 1, 0, 0, 0,
			0, 64, 2, 0, 0, 0, 0, 0, 1, 0,
			0, 0, 0, 64, 3, 0, 0, 0, 0, 0,
			1, 0, 0, 0, 0, 64, 4, 0, 0, 0,
			0, 0, 1, 0, 0, 0, 0, 64, 5, 0,
			0, 0, 0, 0, 1, 0, 0, 0, 0, 64,
			6, 0, 0, 0, 0, 0, 1, 0, 0, 0,
			0, 64, 7, 0, 0, 0, 255, 255, 255, 255,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 96,
			0, 0, 0, 96, 0, 16, 0, 0, 0, 0,
			0, 0, 1, 0, 0, 0, 0, 48, 0, 0,
			0, 0, 0, 0, 1, 0, 0, 0, 0, 64,
			2, 0, 0, 0, 0, 0, 1, 0, 0, 0,
			0, 64, 3, 0, 0, 0, 0, 0, 1, 0,
			0, 0, 0, 64, 4, 0, 0, 0, 0, 0,
			1, 0, 0, 0, 0, 64, 5, 0, 0, 0,
			0, 0, 1, 0, 0, 0, 0, 64, 6, 0,
			0, 0, 0, 0, 1, 0, 0, 0, 0, 64,
			7, 0, 0, 0, 255, 255, 255, 255, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 2, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 16, 3, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 4, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			5, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 6, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 7, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 8, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 9, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			10, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 11, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 12, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 13, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 14, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			15, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 16, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 17, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 18, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 19, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			20, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 21, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 22, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 23, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 24, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			25, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 26, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 27, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 28, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 29, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			30, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 31, 0, 0, 0, 255, 255, 255, 255,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 2, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 16, 3, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			4, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 5, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 6, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 7, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 8, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			9, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 10, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 11, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 12, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 13, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			14, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 15, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 16, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 17, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 18, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			19, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 20, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 21, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 22, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 23, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			24, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 25, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 26, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 27, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 28, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			29, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 30, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 31, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 32, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 33, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			34, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 35, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 36, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 37, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 38, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			39, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 40, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 41, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 42, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 43, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			44, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 45, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 46, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 47, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 48, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			49, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 50, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 51, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 52, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 53, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			54, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 55, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 56, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 57, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 58, 0,
			0, 0, 0, 128, 0, 0, 0, 0, 0, 32,
			59, 0, 0, 0, 0, 128, 0, 0, 0, 0,
			0, 32, 60, 0, 0, 0, 0, 128, 0, 0,
			0, 0, 0, 32, 61, 0, 0, 0, 0, 128,
			0, 0, 0, 0, 0, 32, 62, 0, 0, 0,
			0, 128, 0, 0, 0, 0, 0, 32, 63, 0,
			0, 0, 255, 255, 255, 255, 0, 0, 0, 0,
			0, 0, 0, 0, 28, 134, 136, 144, 156, 160,
			161, 162, 163, 164, 165, 166, 168, 169, 170, 171,
			172, 173, 174, 180, 188, 192, 200, 208, 224, 236,
			244, 248, 240, 16, 224, 16, 212, 33, 6, 0,
			45, 16, 224, 32, 212, 49, 8, 0, 64, 35,
			253, 11, 224, 48, 212, 49, 10, 0, 64, 35,
			141, 6, 224, 64, 212, 49, 4, 0, 64, 35,
			141, 1, 224, 80, 203, 0, 212, 16, 6, 0,
			212, 0, 4, 0, 32, 1, 203, 0, 240, 32,
			212, 2, 6, 0, 212, 50, 4, 0, 64, 3,
			157, 18, 8, 1, 196, 2, 6, 0, 240, 2,
			6, 240, 12, 0, 212, 50, 0, 0, 0, 3,
			185, 32, 8, 49, 212, 2, 4, 0, 64, 48,
			141, 1, 224, 3, 196, 50, 0, 0, 203, 0,
			240, 32, 224, 0, 212, 18, 6, 0, 45, 19,
			40, 17, 196, 18, 6, 0, 240, 18, 6, 241,
			12, 0, 212, 50, 2, 0, 0, 19, 169, 1,
			8, 49, 212, 18, 4, 0, 64, 49, 141, 1,
			224, 3, 196, 50, 2, 0, 62, 136, 203, 0,
			236, 244, 236, 245, 236, 246, 240, 64, 240, 81,
			187, 193, 64, 2, 141, 27, 72, 32, 45, 23,
			212, 4, 6, 0, 0, 2, 196, 4, 6, 0,
			212, 4, 0, 0, 240, 20, 6, 241, 12, 0,
			212, 100, 4, 0, 240, 49, 0, 48, 233, 53,
			8, 1, 64, 6, 141, 1, 224, 0, 40, 33,
			61, 247, 196, 4, 0, 0, 224, 0, 13, 1,
			224, 96, 252, 246, 252, 245, 252, 244, 203, 0,
			236, 244, 236, 245, 236, 246, 240, 64, 240, 81,
			212, 4, 6, 0, 64, 2, 141, 25, 72, 32,
			45, 21, 32, 2, 196, 4, 6, 0, 212, 4,
			2, 0, 240, 20, 6, 241, 12, 0, 212, 100,
			4, 0, 240, 49, 0, 48, 217, 83, 8, 1,
			64, 6, 141, 1, 224, 0, 40, 33, 61, 247,
			196, 4, 2, 0, 224, 0, 13, 1, 224, 96,
			252, 246, 252, 245, 252, 244, 203, 0, 236, 240,
			236, 241, 230, 241, 140, 0, 202, 0, 100, 216,
			252, 241, 252, 240, 196, 16, 4, 0, 196, 32,
			8, 0, 196, 48, 10, 0, 203, 0, 236, 245,
			236, 246, 236, 247, 236, 248, 240, 96, 230, 247,
			164, 249, 244, 231, 0, 0, 225, 15, 230, 240,
			16, 0, 11, 112, 242, 247, 14, 254, 0, 113,
			244, 7, 1, 0, 105, 2, 45, 31, 231, 240,
			253, 0, 228, 7, 1, 0, 240, 135, 8, 135,
			153, 8, 71, 240, 122, 0, 45, 3, 71, 240,
			255, 0, 61, 18, 153, 168, 240, 6, 192, 161,
			202, 0, 112, 213, 105, 167, 240, 6, 240, 24,
			192, 162, 202, 0, 214, 213, 73, 6, 45, 4,
			244, 7, 1, 0, 105, 2, 45, 1, 79, 244,
			252, 248, 252, 247, 252, 246, 252, 245, 203, 0,
			236, 245, 236, 246, 236, 247, 236, 248, 230, 247,
			172, 249, 244, 231, 0, 0, 225, 15, 230, 242,
			16, 0, 11, 114, 242, 247, 14, 254, 0, 113,
			240, 96, 202, 0, 56, 213, 73, 1, 45, 38,
			244, 7, 1, 0, 138, 240, 34, 80, 231, 240,
			251, 0, 228, 7, 1, 0, 240, 135, 8, 135,
			231, 240, 122, 0, 185, 8, 8, 129, 240, 6,
			202, 0, 164, 213, 185, 8, 8, 129, 240, 80,
			105, 167, 240, 6, 240, 24, 240, 37, 202, 0,
			38, 214, 231, 240, 246, 0, 228, 7, 1, 0,
			231, 240, 191, 0, 228, 7, 0, 0, 231, 240,
			239, 0, 228, 7, 1, 0, 252, 248, 252, 247,
			252, 246, 252, 245, 203, 0, 236, 244, 240, 16,
			225, 64, 244, 65, 4, 0, 73, 67, 61, 9,
			225, 32, 244, 65, 1, 0, 138, 242, 4, 112,
			225, 16, 138, 242, 1, 96, 225, 0, 252, 244,
			203, 0, 236, 244, 236, 245, 240, 81, 45, 7,
			240, 64, 240, 4, 202, 0, 164, 213, 45, 2,
			40, 81, 61, 250, 252, 245, 252, 244, 203, 0,
			236, 244, 236, 245, 236, 246, 236, 247, 240, 64,
			240, 81, 224, 71, 240, 98, 45, 1, 8, 100,
			240, 4, 202, 0, 164, 213, 45, 11, 72, 96,
			45, 1, 137, 6, 72, 80, 45, 4, 192, 1,
			240, 5, 202, 0, 112, 213, 40, 113, 61, 241,
			252, 247, 252, 246, 252, 245, 252, 244, 203, 0,
			236, 245, 236, 246, 240, 81, 240, 98, 154, 246,
			16, 0, 202, 0, 56, 213, 73, 1, 45, 2,
			73, 2, 61, 10, 240, 5, 231, 242, 169, 0,
			202, 0, 112, 213, 240, 5, 225, 2, 202, 0,
			112, 213, 14, 246, 240, 6, 252, 246, 252, 245,
			203, 0, 236, 245, 236, 246, 240, 81, 240, 98,
			138, 246, 16, 0, 202, 0, 56, 213, 73, 4,
			45, 2, 73, 5, 61, 10, 240, 5, 231, 242,
			169, 0, 202, 0, 112, 213, 240, 5, 225, 18,
			202, 0, 112, 213, 15, 246, 240, 6, 252, 246,
			252, 245, 203, 0, 72, 16, 45, 5, 164, 0,
			28, 255, 8, 1, 40, 17, 61, 251, 203, 0,
			138, 244, 57, 240, 236, 249, 236, 248, 236, 247,
			236, 246, 236, 245, 236, 243, 236, 242, 236, 244,
			224, 1, 230, 242, 0, 248, 202, 0, 192, 215,
			230, 244, 2, 248, 168, 148, 230, 244, 0, 248,
			168, 132, 230, 244, 10, 248, 168, 36, 230, 244,
			8, 248, 168, 20, 242, 246, 0, 254, 202, 0,
			98, 217, 230, 247, 180, 249, 202, 0, 66, 217,
			202, 0, 66, 217, 202, 0, 66, 217, 230, 244,
			10, 248, 184, 36, 230, 244, 8, 248, 184, 20,
			246, 246, 0, 254, 202, 0, 6, 217, 252, 244,
			202, 0, 236, 216, 252, 242, 252, 243, 252, 245,
			252, 246, 252, 247, 252, 248, 252, 249, 203, 0,
			64, 41, 234, 128, 0, 217, 64, 24, 234, 128,
			0, 217, 102, 244, 127, 255, 234, 0, 4, 217,
			118, 244, 128, 0, 203, 0, 236, 241, 236, 242,
			230, 240, 24, 249, 230, 241, 190, 0, 202, 0,
			112, 213, 230, 240, 24, 249, 230, 241, 180, 249,
			224, 98, 202, 0, 214, 213, 252, 242, 252, 241,
			203, 0, 236, 246, 236, 247, 240, 97, 240, 114,
			124, 230, 92, 39, 112, 118, 246, 247, 0, 254,
			252, 247, 252, 246, 203, 0, 202, 0, 42, 217,
			240, 49, 102, 243, 255, 63, 64, 41, 234, 128,
			88, 217, 64, 24, 234, 144, 90, 217, 200, 115,
			8, 114, 8, 18, 24, 32, 203, 0, 230, 247,
			180, 249, 224, 3, 184, 55, 8, 114, 184, 55,
			8, 114, 184, 55, 203, 0, 203, 0, 203, 0,
			230, 247, 180, 249, 224, 3, 184, 55, 8, 114,
			184, 55, 8, 114, 184, 55, 203, 0, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255
		};
	}
}
