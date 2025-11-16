using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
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

public class Volvo2006ME9FlashProtocol : VolvoVolcanoFlashProtocol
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
			ModuleID = 40u,
			ModuleName = "Steering Angle Sensor",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 48u,
			ModuleName = "Electronic Power Steering",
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

	public Volvo2006ME9FlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override ModuleType GetModule()
	{
		return ModuleType.ECM;
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_500000;
	}

	public override string GetSystemType()
	{
		return "ME9";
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
		return 130.0;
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
			StartAddress = 131072u,
			Data = new byte[458752]
		};
		List<CANPacket> list = VolvoVolcanoFlashProtocol.smethod_0(obj, flashBlockContainer);
		CANPacket cANPacket = new CANPacket(list);
		FlashBlockContainer flashBlockContainer2 = new FlashBlockContainer
		{
			StartAddress = 655360u,
			Data = new byte[1376256]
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
			sendJumpToSegment(flashBlockContainer.StartAddress);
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
				throw new Exception("Error Flashing ECU!");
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
				throw new Exception("Error Flashing ECU!");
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
			Thread.Sleep(6000);
			e.Result = flag;
			LifecycleLogger.Instance.WriteMessage($"Exiting flash. Flash successful?: {flag}");
		}
	}

	protected override void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		if (MessageBox.Show("In order to perform a recovery flash, the DiCE unit must be connected to an external 12v power supply, through use of the barrel connector. Please ensure this is connected now. Would you like to continue?", "Recovery Flash", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
		{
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
			instance.StartPeriodicMessage(periodicMessageParameters2);
			if (MessageBox.Show("Disconnect the negative battery terminal, let it sit off for 10 seconds, and reconnect it. Once this has been completed, click OK to continue.", "Recovery Flash", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
			{
				instance.StopPeriodicMessage(periodicMessageParameters2);
				instance.StopPeriodicMessage(periodicMessageParameters);
				internalResetECU_Worker(null, null);
			}
			else
			{
				instance.StopPeriodicMessage(periodicMessageParameters2);
				instance.StopPeriodicMessage(periodicMessageParameters);
				internalFlashECU_Worker(null, e);
			}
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
				Size = 2097152u
			};
			FlashBlockContainer item2 = new FlashBlockContainer
			{
				StartAddress = 8355840u,
				Size = 73728u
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
		instance.StopPeriodicMessage(periodicMessageParameters2);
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
		instance.StartPeriodicMessage(periodicMessageParameters2);
		instance.SendMessage(VolvoVolcanoFlashProtocol.canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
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
		instance.StartPeriodicMessage(periodicMessageParameters2);
		instance.SendMessage(VolvoVolcanoFlashProtocol.canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
		Thread.Sleep(200);
		CANPacket cANPacket = new CANPacket(VolvoVolcanoFlashProtocol.canpacket_0);
		CANPacket cANPacket2 = new CANPacket(VolvoVolcanoFlashProtocol.msgCANClearFaultCodes);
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
		instance.StopPeriodicMessage(periodicMessageParameters2);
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
		instance.StartPeriodicMessage(periodicMessageParameters2);
		instance.SendMessage(VolvoVolcanoFlashProtocol.canpacket_3, instance.GetChannelReference(1), (CAN_FLAGS)536871168u, bool_1: false, 100u);
		Thread.Sleep(200);
		CANPacket cANPacket = new CANPacket(VolvoVolcanoFlashProtocol.canpacket_0);
		foreach (ModuleContainer item in ModuleList())
		{
			item.Codes.Clear();
			cANPacket.data[5] = (byte)item.ModuleID;
			ChannelReference channelReference = instance.GetChannelReference((!item.ModuleIsOnHighSpeedBus) ? 1 : 0);
			CAN_FLAGS can_FLAGS_ = (CAN_FLAGS)(0x100 | ((!item.ModuleIsOnHighSpeedBus) ? 536870912 : 0));
			AddMessage("Reading " + item.ModuleName);
			foreach (string item2 in VolvoVolcanoFlashProtocol.accumulateMultiResponseString(instance.SendMessageReadResponse(cANPacket, channelReference, can_FLAGS_, 5, 200u)).SplitInParts(4))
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
		instance.StopPeriodicMessage(periodicMessageParameters2);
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

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			CANChannels = 2,
			RequireDiCEFunctionality = true
		};
	}

	public override bool Connect(bool slowTransmitMode = false)
	{
		SetSlowTransmitMode(slowTransmitMode);
		return this.Connect2006P1();
	}

	protected override bool ignitionCheck()
	{
		if (MessageBox.Show("Please place the car in ignition mode (position 2, all the way turned towards start without starting). Once this has been completed, click OK.", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return false;
		}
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
					CANPacket cANPacket = new CANPacket(new byte[8] { 122, 188, 0, b, b2, b3, 0, 0 }, 1048574, PROTOCOL_TYPE.CAN_XON_XOFF);
					int num5 = 1;
					CANPacket cANPacket2;
					do
					{
						cANPacket2 = instance.SendMessageReadSpecificResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 188, 5, 1000u);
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

	protected void method_4()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		SilenceVehicle();
		if (instance.SendMessageReadSpecificResponse(msgCANStartPBL, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 198, 5, 5000u) == null)
		{
			throw new MessageNotReceivedException(msgCANStartPBL);
		}
		sendJumpToSegment(8356304u);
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
			sendJumpToSegment(8356304u);
			if (!sendValidateData((uint)(8356304 + byte_0.Length), getDataBlockChecksum(0, byte_0.Length, byte_0)))
			{
				ClearMessages();
				if (!SetSlowTransmitMode(bool_2: true))
				{
					throw new Exception("Checksum Error starting SBL! Failed to try again. If you reveice this error repeatedly, this is most likely a bad DiCE unit.");
				}
				MessageBox.Show("Fast download mode failed. If you're seeing this message, your DiCE is not operating properly and should be replaced (contact Hilton Tuning for more info), but the software will continue to try and work around the issue. Click Okay to retry with slow download mode...", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				sendJumpToSegment(8356304u);
				enterECMSBLHelperSlow(list_);
			}
		}
		else
		{
			enterECMSBLHelperSlow(list_);
		}
		sendJumpToSegment(8356304u);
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
		sendJumpToSegment(8356304u);
		if (!sendValidateData((uint)(8356304 + byte_0.Length), getDataBlockChecksum(0, byte_0.Length, byte_0)))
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
			throw new MessageNotReceivedException(cANPacket);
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
		if (instance.SendMessageReadSpecificResponse(canpacket_7, instance.GetChannelReference(0), CAN_FLAGS.CAN_EXTENDED, 0, 6, 30000u) == null)
		{
			throw new MessageNotReceivedException(canpacket_7);
		}
	}

	protected override List<ModuleContainer> ModuleList()
	{
		return list_1;
	}

	static Volvo2006ME9FlashProtocol()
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
		byte_0 = new byte[11496]
		{
			148, 33, 255, 240, 124, 8, 2, 166, 147, 225,
			0, 12, 144, 1, 0, 20, 61, 128, 0, 128,
			61, 96, 0, 112, 57, 107, 112, 128, 145, 108,
			173, 128, 61, 64, 0, 128, 129, 74, 173, 128,
			59, 234, 0, 150, 127, 227, 251, 120, 72, 0,
			22, 65, 72, 0, 0, 29, 72, 0, 15, 133,
			131, 225, 0, 12, 128, 1, 0, 20, 124, 8,
			3, 166, 56, 33, 0, 16, 72, 0, 1, 64,
			148, 33, 255, 248, 124, 8, 2, 166, 144, 1,
			0, 12, 61, 128, 0, 128, 57, 96, 0, 0,
			153, 108, 173, 81, 61, 64, 0, 128, 61, 32,
			0, 128, 137, 41, 173, 81, 153, 42, 173, 80,
			61, 128, 0, 128, 57, 96, 0, 0, 145, 108,
			173, 92, 61, 64, 0, 128, 57, 32, 0, 0,
			153, 42, 173, 78, 61, 128, 0, 128, 61, 96,
			0, 128, 137, 107, 173, 78, 153, 108, 173, 77,
			61, 64, 0, 128, 61, 32, 0, 128, 137, 41,
			173, 77, 153, 42, 173, 76, 61, 128, 0, 128,
			57, 96, 0, 0, 153, 108, 173, 82, 61, 64,
			0, 128, 61, 32, 0, 128, 137, 41, 173, 82,
			153, 42, 173, 81, 61, 128, 0, 128, 61, 96,
			0, 128, 137, 107, 173, 81, 153, 108, 173, 80,
			61, 64, 0, 128, 61, 32, 0, 128, 137, 41,
			173, 80, 153, 42, 173, 79, 61, 128, 0, 128,
			57, 96, 0, 0, 145, 108, 173, 92, 61, 64,
			0, 128, 57, 32, 0, 0, 145, 42, 173, 96,
			61, 128, 0, 128, 57, 96, 0, 0, 145, 108,
			173, 120, 61, 64, 0, 128, 61, 32, 0, 128,
			129, 41, 173, 120, 145, 42, 173, 116, 61, 128,
			0, 128, 61, 96, 0, 128, 129, 107, 173, 116,
			145, 108, 173, 112, 61, 64, 0, 128, 61, 32,
			0, 128, 129, 41, 173, 112, 145, 42, 173, 108,
			61, 128, 0, 128, 61, 96, 0, 128, 129, 107,
			173, 108, 145, 108, 173, 104, 61, 64, 0, 128,
			61, 32, 0, 128, 129, 41, 173, 104, 145, 42,
			173, 100, 61, 128, 0, 128, 57, 96, 0, 0,
			145, 108, 173, 124, 61, 64, 0, 128, 61, 32,
			0, 128, 57, 41, 128, 128, 145, 42, 173, 132,
			128, 1, 0, 12, 124, 8, 3, 166, 56, 33,
			0, 8, 78, 128, 0, 32, 148, 33, 255, 248,
			124, 8, 2, 166, 144, 1, 0, 12, 61, 128,
			0, 128, 129, 140, 173, 128, 161, 140, 0, 36,
			85, 140, 7, 188, 44, 12, 0, 0, 65, 130,
			0, 28, 60, 96, 0, 128, 56, 99, 173, 184,
			72, 0, 20, 5, 60, 96, 0, 128, 56, 99,
			173, 185, 72, 0, 17, 197, 124, 108, 66, 230,
			61, 128, 0, 128, 129, 140, 173, 100, 124, 108,
			24, 80, 61, 96, 0, 4, 97, 107, 196, 180,
			124, 3, 88, 64, 64, 129, 255, 180, 72, 0,
			13, 213, 75, 255, 255, 172, 128, 1, 0, 12,
			124, 8, 3, 166, 56, 33, 0, 8, 78, 128,
			0, 32, 148, 33, 255, 240, 124, 8, 2, 166,
			147, 193, 0, 8, 147, 225, 0, 12, 144, 1,
			0, 20, 124, 127, 27, 120, 137, 159, 255, 255,
			44, 12, 0, 122, 64, 130, 0, 144, 61, 128,
			0, 128, 129, 127, 0, 1, 145, 108, 173, 96,
			61, 64, 255, 254, 61, 32, 0, 128, 129, 41,
			173, 96, 125, 74, 74, 20, 61, 128, 0, 29,
			97, 140, 255, 255, 124, 10, 96, 64, 65, 129,
			0, 100, 61, 128, 255, 247, 61, 96, 0, 128,
			129, 107, 173, 96, 125, 140, 90, 20, 61, 64,
			0, 1, 124, 12, 80, 64, 65, 128, 0, 72,
			59, 192, 0, 0, 87, 204, 6, 62, 44, 12,
			0, 8, 64, 128, 0, 44, 61, 128, 0, 128,
			57, 140, 173, 83, 87, 203, 6, 62, 125, 140,
			90, 20, 87, 202, 6, 62, 125, 95, 82, 20,
			137, 74, 255, 255, 153, 76, 0, 0, 59, 222,
			0, 1, 75, 255, 255, 208, 60, 96, 0, 128,
			56, 99, 173, 83, 72, 0, 19, 197, 131, 193,
			0, 8, 131, 225, 0, 12, 128, 1, 0, 20,
			124, 8, 3, 166, 56, 33, 0, 16, 78, 128,
			0, 32, 148, 33, 255, 240, 124, 8, 2, 166,
			147, 225, 0, 12, 144, 1, 0, 20, 61, 128,
			0, 128, 137, 140, 173, 184, 44, 12, 0, 122,
			64, 130, 2, 176, 61, 128, 0, 128, 129, 140,
			173, 96, 61, 96, 0, 2, 124, 12, 88, 64,
			65, 130, 0, 124, 61, 128, 0, 128, 129, 140,
			173, 96, 61, 96, 0, 30, 124, 12, 88, 64,
			65, 130, 0, 104, 61, 128, 0, 128, 57, 96,
			0, 122, 153, 108, 173, 83, 61, 64, 0, 128,
			57, 32, 0, 249, 153, 42, 173, 84, 61, 128,
			0, 128, 57, 96, 0, 2, 153, 108, 173, 85,
			59, 224, 0, 3, 87, 236, 6, 62, 44, 12,
			0, 8, 64, 128, 0, 36, 61, 128, 0, 128,
			57, 140, 173, 83, 87, 235, 6, 62, 125, 140,
			90, 20, 57, 64, 0, 0, 153, 76, 0, 0,
			59, 255, 0, 1, 75, 255, 255, 216, 60, 96,
			0, 128, 56, 99, 173, 83, 72, 0, 19, 5,
			72, 0, 2, 36, 72, 0, 19, 221, 61, 128,
			0, 128, 57, 96, 0, 122, 153, 108, 173, 83,
			61, 64, 0, 128, 57, 32, 0, 249, 153, 42,
			173, 84, 61, 128, 0, 128, 57, 96, 0, 1,
			153, 108, 173, 85, 59, 224, 0, 3, 87, 236,
			6, 62, 44, 12, 0, 8, 64, 128, 0, 36,
			61, 128, 0, 128, 57, 140, 173, 83, 87, 235,
			6, 62, 125, 140, 90, 20, 57, 64, 0, 0,
			153, 76, 0, 0, 59, 255, 0, 1, 75, 255,
			255, 216, 60, 96, 0, 128, 56, 99, 173, 83,
			72, 0, 18, 157, 61, 96, 0, 128, 129, 107,
			173, 96, 61, 64, 0, 2, 124, 11, 80, 64,
			64, 130, 0, 224, 61, 128, 0, 128, 129, 140,
			173, 132, 129, 140, 0, 4, 129, 140, 0, 0,
			44, 12, 255, 255, 65, 130, 0, 68, 61, 128,
			0, 128, 57, 96, 0, 0, 145, 108, 173, 184,
			61, 64, 0, 128, 129, 74, 173, 132, 128, 106,
			0, 4, 61, 128, 0, 128, 129, 140, 173, 132,
			128, 140, 0, 4, 56, 160, 0, 0, 72, 0,
			33, 17, 60, 96, 0, 128, 56, 99, 173, 184,
			56, 128, 0, 4, 72, 0, 33, 157, 72, 0,
			30, 201, 72, 0, 11, 121, 59, 224, 0, 0,
			87, 236, 6, 62, 44, 12, 0, 3, 64, 128,
			0, 224, 87, 236, 6, 62, 44, 12, 0, 1,
			64, 130, 0, 60, 61, 128, 0, 128, 137, 140,
			128, 20, 44, 12, 0, 32, 64, 130, 0, 80,
			61, 128, 0, 128, 57, 140, 151, 116, 87, 235,
			29, 120, 124, 140, 88, 46, 61, 64, 0, 128,
			57, 74, 151, 112, 87, 233, 29, 120, 124, 106,
			72, 46, 72, 0, 19, 237, 72, 0, 0, 40,
			61, 128, 0, 128, 57, 140, 151, 116, 87, 235,
			29, 120, 124, 140, 88, 46, 61, 64, 0, 128,
			57, 74, 151, 112, 87, 233, 29, 120, 124, 106,
			72, 46, 72, 0, 19, 197, 59, 255, 0, 1,
			75, 255, 255, 136, 61, 128, 0, 128, 129, 140,
			173, 132, 129, 140, 0, 8, 129, 140, 0, 0,
			44, 12, 255, 255, 65, 130, 0, 68, 61, 128,
			0, 128, 57, 96, 0, 0, 145, 108, 173, 184,
			61, 64, 0, 128, 129, 74, 173, 132, 128, 106,
			0, 8, 61, 128, 0, 128, 129, 140, 173, 132,
			128, 140, 0, 8, 56, 160, 0, 0, 72, 0,
			32, 53, 60, 96, 0, 128, 56, 99, 173, 184,
			56, 128, 0, 4, 72, 0, 32, 193, 72, 0,
			29, 237, 72, 0, 10, 157, 60, 96, 0, 30,
			60, 128, 0, 30, 96, 132, 255, 255, 72, 0,
			19, 81, 61, 128, 0, 128, 57, 96, 0, 122,
			153, 108, 173, 83, 61, 64, 0, 128, 57, 32,
			0, 249, 153, 42, 173, 84, 59, 224, 0, 2,
			87, 236, 6, 62, 44, 12, 0, 8, 64, 128,
			0, 36, 61, 128, 0, 128, 57, 140, 173, 83,
			87, 235, 6, 62, 125, 140, 90, 20, 57, 64,
			0, 0, 153, 76, 0, 0, 59, 255, 0, 1,
			75, 255, 255, 216, 60, 96, 0, 128, 56, 99,
			173, 83, 72, 0, 16, 237, 61, 96, 0, 128,
			57, 64, 0, 1, 153, 75, 173, 76, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 78, 128, 0, 32, 148, 33,
			255, 240, 124, 8, 2, 166, 147, 225, 0, 12,
			144, 1, 0, 20, 61, 128, 0, 128, 137, 140,
			173, 184, 44, 12, 0, 122, 64, 130, 1, 68,
			61, 128, 0, 128, 137, 140, 173, 76, 44, 12,
			0, 0, 65, 130, 0, 212, 61, 128, 0, 128,
			57, 96, 0, 0, 153, 108, 173, 193, 61, 64,
			0, 128, 57, 32, 0, 8, 153, 42, 173, 80,
			61, 128, 0, 128, 57, 96, 0, 0, 153, 108,
			173, 81, 61, 64, 0, 128, 61, 32, 0, 128,
			129, 41, 173, 96, 145, 42, 173, 116, 61, 128,
			0, 128, 61, 96, 0, 128, 129, 107, 173, 116,
			57, 107, 0, 1, 145, 108, 173, 120, 124, 108,
			66, 230, 61, 64, 0, 128, 144, 106, 173, 104,
			60, 96, 0, 128, 56, 99, 173, 184, 60, 128,
			0, 128, 128, 132, 173, 116, 60, 160, 0, 128,
			128, 165, 173, 120, 72, 0, 34, 113, 61, 64,
			0, 128, 57, 74, 173, 185, 61, 128, 0, 128,
			137, 140, 173, 81, 125, 74, 96, 174, 44, 10,
			0, 0, 65, 130, 0, 168, 72, 0, 9, 89,
			59, 224, 0, 0, 87, 236, 4, 62, 61, 96,
			0, 0, 97, 107, 156, 64, 124, 12, 88, 0,
			64, 128, 0, 12, 59, 255, 0, 1, 75, 255,
			255, 232, 61, 128, 0, 128, 57, 140, 173, 185,
			61, 96, 0, 128, 137, 107, 173, 81, 124, 108,
			90, 20, 72, 0, 12, 237, 72, 0, 9, 29,
			72, 0, 0, 100, 61, 128, 0, 128, 57, 96,
			0, 122, 153, 108, 173, 83, 61, 64, 0, 128,
			57, 32, 0, 169, 153, 42, 173, 84, 61, 128,
			0, 128, 57, 96, 0, 2, 153, 108, 173, 85,
			59, 224, 0, 3, 87, 236, 4, 62, 44, 12,
			0, 8, 64, 128, 0, 36, 61, 128, 0, 128,
			57, 140, 173, 83, 87, 235, 4, 62, 125, 140,
			90, 20, 57, 64, 0, 0, 153, 76, 0, 0,
			59, 255, 0, 1, 75, 255, 255, 216, 60, 96,
			0, 128, 56, 99, 173, 83, 72, 0, 15, 109,
			131, 225, 0, 12, 128, 1, 0, 20, 124, 8,
			3, 166, 56, 33, 0, 16, 78, 128, 0, 32,
			148, 33, 255, 224, 124, 8, 2, 166, 191, 129,
			0, 16, 144, 1, 0, 36, 57, 97, 0, 8,
			61, 128, 0, 128, 57, 140, 151, 136, 124, 236,
			36, 170, 124, 235, 37, 170, 59, 192, 0, 0,
			59, 160, 0, 0, 59, 128, 0, 0, 61, 128,
			0, 128, 129, 140, 173, 172, 61, 140, 255, 247,
			61, 96, 0, 1, 124, 12, 88, 64, 65, 128,
			6, 92, 87, 204, 6, 62, 44, 12, 0, 0,
			65, 130, 0, 16, 87, 204, 6, 62, 44, 12,
			0, 4, 64, 130, 2, 244, 87, 204, 6, 62,
			44, 12, 0, 4, 64, 130, 0, 220, 61, 128,
			0, 128, 61, 96, 0, 128, 57, 107, 173, 184,
			61, 64, 0, 128, 137, 74, 173, 81, 125, 107,
			82, 20, 145, 108, 173, 124, 61, 128, 0, 128,
			61, 32, 0, 128, 129, 41, 173, 172, 145, 44,
			173, 116, 59, 192, 0, 0, 59, 160, 0, 0,
			59, 128, 0, 0, 61, 32, 0, 128, 61, 64,
			0, 128, 137, 74, 173, 81, 57, 74, 0, 4,
			153, 73, 173, 81, 61, 128, 0, 128, 57, 140,
			173, 185, 61, 96, 0, 128, 137, 107, 173, 81,
			125, 140, 88, 174, 85, 140, 6, 56, 44, 12,
			0, 168, 65, 130, 0, 32, 61, 128, 0, 128,
			57, 140, 173, 185, 61, 96, 0, 128, 137, 107,
			173, 81, 125, 140, 88, 174, 44, 12, 0, 0,
			64, 130, 0, 20, 61, 128, 0, 128, 57, 96,
			0, 1, 153, 108, 173, 77, 72, 0, 0, 16,
			61, 128, 0, 128, 57, 96, 0, 0, 153, 108,
			173, 77, 61, 128, 0, 128, 61, 96, 0, 128,
			129, 107, 173, 116, 57, 107, 0, 1, 145, 108,
			173, 120, 60, 96, 0, 128, 128, 99, 173, 124,
			60, 128, 0, 128, 128, 132, 173, 116, 60, 160,
			0, 128, 128, 165, 173, 120, 72, 0, 32, 165,
			72, 0, 5, 248, 61, 128, 0, 128, 57, 140,
			173, 185, 61, 96, 0, 128, 137, 107, 173, 81,
			125, 140, 88, 174, 85, 140, 6, 56, 44, 12,
			0, 168, 64, 130, 1, 176, 61, 128, 0, 128,
			57, 140, 173, 185, 61, 96, 0, 128, 137, 107,
			173, 81, 125, 140, 88, 174, 85, 156, 7, 126,
			87, 138, 6, 62, 44, 10, 0, 4, 65, 128,
			0, 184, 61, 128, 0, 128, 61, 96, 0, 128,
			57, 107, 173, 186, 61, 64, 0, 128, 137, 74,
			173, 81, 125, 107, 82, 20, 145, 108, 173, 124,
			61, 128, 0, 128, 61, 32, 0, 128, 129, 41,
			173, 172, 145, 44, 173, 116, 59, 220, 0, 252,
			87, 203, 6, 62, 44, 11, 0, 0, 65, 130,
			0, 40, 61, 128, 0, 128, 57, 96, 0, 1,
			153, 108, 173, 77, 61, 64, 0, 128, 61, 32,
			0, 128, 137, 41, 173, 81, 57, 41, 0, 6,
			153, 42, 173, 81, 72, 0, 0, 36, 61, 128,
			0, 128, 57, 96, 0, 0, 153, 108, 173, 77,
			61, 64, 0, 128, 61, 32, 0, 128, 137, 41,
			173, 81, 57, 41, 0, 8, 153, 42, 173, 81,
			61, 128, 0, 128, 61, 96, 0, 128, 129, 107,
			173, 116, 57, 107, 0, 1, 145, 108, 173, 120,
			60, 96, 0, 128, 128, 99, 173, 124, 60, 128,
			0, 128, 128, 132, 173, 116, 60, 160, 0, 128,
			128, 165, 173, 120, 72, 0, 31, 173, 72, 0,
			5, 0, 61, 128, 0, 128, 61, 96, 0, 128,
			137, 107, 173, 81, 57, 107, 0, 2, 153, 108,
			173, 81, 59, 224, 0, 0, 87, 236, 6, 62,
			87, 139, 6, 62, 124, 12, 88, 0, 64, 128,
			0, 52, 87, 236, 6, 62, 125, 129, 98, 20,
			61, 96, 0, 128, 57, 107, 173, 184, 61, 64,
			0, 128, 137, 74, 173, 81, 125, 107, 82, 20,
			87, 233, 6, 62, 125, 107, 72, 174, 153, 108,
			0, 8, 59, 255, 0, 1, 75, 255, 255, 196,
			61, 128, 0, 128, 57, 97, 0, 8, 145, 108,
			173, 124, 61, 64, 0, 128, 61, 32, 0, 128,
			129, 41, 173, 172, 145, 42, 173, 116, 59, 192,
			0, 0, 59, 160, 0, 0, 59, 128, 0, 0,
			61, 32, 0, 128, 61, 128, 0, 128, 137, 140,
			173, 81, 57, 140, 0, 6, 153, 137, 173, 81,
			61, 96, 0, 128, 61, 64, 0, 128, 129, 74,
			173, 116, 57, 74, 0, 1, 145, 75, 173, 120,
			60, 96, 0, 128, 128, 99, 173, 124, 60, 128,
			0, 128, 128, 132, 173, 116, 60, 160, 0, 128,
			128, 165, 173, 120, 72, 0, 30, 229, 61, 64,
			0, 128, 57, 128, 0, 0, 153, 138, 173, 77,
			72, 0, 4, 44, 61, 128, 0, 128, 57, 140,
			173, 185, 61, 96, 0, 128, 137, 107, 173, 81,
			125, 140, 88, 174, 44, 12, 0, 0, 65, 130,
			0, 28, 72, 0, 5, 117, 72, 0, 5, 181,
			61, 128, 0, 128, 57, 96, 0, 0, 153, 108,
			173, 77, 72, 0, 3, 248, 72, 0, 5, 93,
			72, 0, 5, 157, 72, 0, 3, 236, 61, 128,
			0, 128, 57, 140, 173, 185, 87, 203, 6, 62,
			125, 140, 90, 20, 61, 64, 0, 128, 137, 74,
			173, 81, 125, 140, 80, 174, 85, 140, 6, 56,
			44, 12, 0, 168, 64, 130, 2, 44, 61, 128,
			0, 128, 57, 140, 173, 187, 61, 96, 0, 128,
			137, 107, 173, 81, 125, 140, 88, 174, 85, 157,
			7, 126, 87, 170, 6, 62, 44, 10, 0, 1,
			64, 130, 0, 232, 61, 128, 0, 128, 61, 96,
			0, 128, 137, 107, 173, 81, 57, 107, 0, 2,
			153, 108, 173, 81, 61, 64, 0, 128, 57, 74,
			173, 184, 61, 128, 0, 128, 137, 140, 173, 81,
			125, 74, 98, 20, 61, 96, 0, 128, 57, 107,
			173, 182, 61, 32, 0, 128, 137, 41, 173, 81,
			125, 107, 72, 174, 153, 106, 0, 0, 61, 128,
			0, 128, 57, 140, 173, 185, 61, 64, 0, 128,
			137, 74, 173, 81, 125, 140, 82, 20, 61, 96,
			0, 128, 57, 107, 173, 183, 61, 32, 0, 128,
			137, 41, 173, 81, 125, 107, 72, 174, 153, 108,
			0, 0, 61, 128, 0, 128, 57, 140, 173, 187,
			61, 64, 0, 128, 137, 74, 173, 81, 125, 140,
			82, 20, 57, 96, 0, 255, 153, 108, 0, 0,
			61, 32, 0, 128, 61, 64, 0, 128, 129, 74,
			173, 172, 145, 73, 173, 116, 61, 128, 0, 128,
			61, 96, 0, 128, 57, 107, 173, 184, 61, 32,
			0, 128, 137, 41, 173, 81, 125, 107, 74, 20,
			145, 108, 173, 124, 61, 128, 0, 128, 61, 64,
			0, 128, 137, 74, 173, 81, 57, 74, 0, 8,
			153, 76, 173, 81, 59, 192, 0, 0, 59, 160,
			0, 0, 59, 128, 0, 0, 61, 64, 0, 128,
			57, 96, 0, 0, 153, 106, 173, 77, 72, 0,
			0, 240, 61, 128, 0, 128, 61, 96, 0, 128,
			137, 107, 173, 81, 57, 107, 0, 2, 153, 108,
			173, 81, 61, 64, 0, 128, 57, 74, 173, 184,
			61, 128, 0, 128, 137, 140, 173, 81, 125, 74,
			98, 20, 61, 96, 0, 128, 57, 107, 173, 182,
			61, 32, 0, 128, 137, 41, 173, 81, 125, 107,
			72, 174, 153, 106, 0, 0, 61, 128, 0, 128,
			57, 140, 173, 185, 61, 64, 0, 128, 137, 74,
			173, 81, 125, 140, 82, 20, 61, 96, 0, 128,
			57, 107, 173, 183, 61, 32, 0, 128, 137, 41,
			173, 81, 125, 107, 72, 174, 153, 108, 0, 0,
			61, 128, 0, 128, 61, 64, 0, 128, 57, 74,
			173, 184, 61, 32, 0, 128, 137, 41, 173, 81,
			125, 74, 74, 20, 145, 76, 173, 124, 59, 221,
			0, 254, 87, 203, 6, 62, 44, 11, 0, 0,
			65, 130, 0, 40, 61, 128, 0, 128, 57, 96,
			0, 1, 153, 108, 173, 77, 61, 64, 0, 128,
			61, 32, 0, 128, 137, 41, 173, 81, 57, 41,
			0, 4, 153, 42, 173, 81, 72, 0, 0, 36,
			61, 128, 0, 128, 57, 96, 0, 0, 153, 108,
			173, 77, 61, 64, 0, 128, 61, 32, 0, 128,
			137, 41, 173, 81, 57, 41, 0, 8, 153, 42,
			173, 81, 61, 128, 0, 128, 61, 96, 0, 128,
			129, 107, 173, 172, 145, 108, 173, 116, 61, 128,
			0, 128, 61, 96, 0, 128, 129, 107, 173, 116,
			57, 107, 0, 1, 145, 108, 173, 120, 60, 96,
			0, 128, 128, 99, 173, 124, 60, 128, 0, 128,
			128, 132, 173, 116, 60, 160, 0, 128, 128, 165,
			173, 120, 72, 0, 28, 73, 72, 0, 1, 156,
			61, 128, 0, 128, 57, 140, 173, 185, 87, 203,
			6, 62, 125, 140, 90, 20, 61, 64, 0, 128,
			137, 74, 173, 81, 125, 140, 80, 174, 44, 12,
			0, 0, 65, 130, 0, 212, 59, 224, 0, 0,
			87, 236, 6, 62, 87, 203, 6, 62, 124, 12,
			88, 0, 64, 128, 0, 52, 87, 236, 6, 62,
			125, 129, 98, 20, 61, 96, 0, 128, 57, 107,
			173, 184, 61, 64, 0, 128, 137, 74, 173, 81,
			125, 107, 82, 20, 87, 233, 6, 62, 125, 107,
			72, 174, 153, 108, 0, 8, 59, 255, 0, 1,
			75, 255, 255, 196, 61, 128, 0, 128, 57, 97,
			0, 8, 145, 108, 173, 124, 61, 64, 0, 128,
			61, 32, 0, 128, 129, 41, 173, 172, 145, 42,
			173, 116, 61, 128, 0, 128, 57, 96, 0, 0,
			153, 108, 173, 77, 61, 64, 0, 128, 61, 32,
			0, 128, 137, 41, 173, 81, 61, 128, 0, 128,
			137, 140, 173, 81, 125, 128, 30, 112, 124, 0,
			1, 148, 28, 0, 0, 8, 125, 128, 96, 80,
			33, 140, 0, 8, 125, 41, 98, 20, 153, 42,
			173, 81, 61, 96, 0, 128, 61, 64, 0, 128,
			129, 74, 173, 116, 57, 74, 0, 1, 145, 75,
			173, 120, 60, 96, 0, 128, 128, 99, 173, 124,
			60, 128, 0, 128, 128, 132, 173, 116, 60, 160,
			0, 128, 128, 165, 173, 120, 72, 0, 27, 85,
			72, 0, 0, 168, 72, 0, 2, 13, 72, 0,
			2, 77, 72, 0, 0, 156, 61, 128, 0, 128,
			57, 96, 0, 122, 153, 108, 173, 83, 61, 64,
			0, 128, 57, 32, 0, 169, 153, 42, 173, 84,
			61, 128, 0, 128, 57, 96, 0, 2, 153, 108,
			173, 85, 59, 224, 0, 3, 87, 236, 6, 62,
			44, 12, 0, 8, 64, 128, 0, 36, 61, 128,
			0, 128, 57, 140, 173, 83, 87, 235, 6, 62,
			125, 140, 90, 20, 57, 64, 0, 0, 153, 76,
			0, 0, 59, 255, 0, 1, 75, 255, 255, 216,
			60, 96, 0, 128, 56, 99, 173, 83, 72, 0,
			8, 89, 61, 96, 0, 128, 61, 64, 0, 9,
			145, 75, 173, 96, 61, 32, 0, 128, 57, 41,
			173, 185, 61, 128, 0, 128, 137, 140, 173, 81,
			125, 41, 98, 20, 57, 96, 0, 0, 153, 105,
			0, 0, 61, 64, 0, 128, 57, 128, 0, 0,
			153, 138, 173, 77, 72, 0, 0, 52, 61, 128,
			0, 128, 57, 140, 173, 185, 61, 96, 0, 128,
			137, 107, 173, 81, 125, 140, 88, 174, 85, 140,
			6, 56, 44, 12, 0, 168, 65, 130, 248, 220,
			61, 128, 0, 128, 137, 140, 173, 77, 44, 12,
			0, 0, 64, 130, 248, 204, 187, 129, 0, 16,
			128, 1, 0, 36, 124, 8, 3, 166, 56, 33,
			0, 32, 78, 128, 0, 32, 148, 33, 255, 232,
			124, 8, 2, 166, 191, 129, 0, 8, 144, 1,
			0, 28, 61, 128, 0, 128, 137, 140, 173, 184,
			44, 12, 0, 122, 64, 130, 0, 244, 61, 128,
			0, 128, 131, 172, 173, 186, 61, 96, 0, 128,
			129, 107, 173, 96, 124, 11, 232, 64, 64, 128,
			0, 220, 59, 224, 0, 0, 61, 96, 0, 128,
			61, 64, 0, 128, 129, 74, 173, 96, 145, 75,
			173, 92, 61, 128, 0, 128, 129, 140, 173, 92,
			124, 12, 232, 64, 64, 128, 0, 92, 63, 128,
			0, 128, 131, 156, 173, 92, 137, 124, 0, 0,
			127, 255, 90, 20, 61, 64, 0, 128, 57, 156,
			0, 1, 145, 138, 173, 92, 87, 233, 4, 62,
			44, 9, 0, 255, 64, 129, 0, 12, 87, 236,
			6, 62, 59, 236, 0, 1, 124, 108, 66, 230,
			61, 128, 0, 128, 129, 140, 173, 100, 124, 108,
			24, 80, 61, 96, 0, 4, 97, 107, 196, 180,
			124, 3, 88, 64, 64, 129, 255, 164, 72, 0,
			0, 121, 75, 255, 255, 156, 61, 128, 0, 128,
			57, 96, 0, 122, 153, 108, 173, 83, 61, 64,
			0, 128, 57, 32, 0, 177, 153, 42, 173, 84,
			61, 128, 0, 128, 155, 236, 173, 85, 59, 192,
			0, 3, 87, 204, 4, 62, 44, 12, 0, 8,
			64, 128, 0, 36, 61, 128, 0, 128, 57, 140,
			173, 83, 87, 203, 4, 62, 125, 140, 90, 20,
			57, 64, 0, 0, 153, 76, 0, 0, 59, 222,
			0, 1, 75, 255, 255, 216, 60, 96, 0, 128,
			56, 99, 173, 83, 72, 0, 6, 205, 187, 129,
			0, 8, 128, 1, 0, 28, 124, 8, 3, 166,
			56, 33, 0, 24, 78, 128, 0, 32, 148, 33,
			255, 248, 124, 8, 2, 166, 144, 1, 0, 12,
			61, 128, 0, 112, 57, 96, 85, 108, 177, 108,
			192, 14, 61, 64, 0, 112, 61, 32, 0, 0,
			97, 41, 170, 57, 177, 42, 192, 14, 124, 108,
			66, 230, 61, 128, 0, 128, 144, 108, 173, 100,
			128, 1, 0, 12, 124, 8, 3, 166, 56, 33,
			0, 8, 78, 128, 0, 32, 148, 33, 255, 240,
			124, 8, 2, 166, 147, 225, 0, 12, 144, 1,
			0, 20, 124, 108, 66, 230, 61, 128, 0, 128,
			129, 140, 173, 104, 125, 131, 96, 80, 40, 12,
			1, 156, 65, 128, 3, 80, 61, 128, 0, 128,
			61, 96, 0, 128, 129, 107, 173, 104, 57, 107,
			1, 156, 145, 108, 173, 104, 61, 64, 0, 128,
			129, 74, 173, 128, 161, 74, 0, 36, 85, 74,
			7, 188, 44, 10, 0, 0, 65, 130, 0, 116,
			61, 128, 0, 128, 57, 140, 173, 184, 61, 96,
			0, 128, 137, 107, 173, 80, 124, 108, 90, 20,
			72, 0, 5, 85, 61, 64, 0, 128, 57, 32,
			0, 1, 153, 42, 173, 79, 61, 96, 0, 128,
			61, 128, 0, 128, 57, 140, 173, 185, 61, 64,
			0, 128, 137, 74, 173, 80, 125, 140, 80, 174,
			153, 139, 173, 82, 61, 96, 0, 128, 61, 32,
			0, 128, 137, 41, 173, 80, 57, 41, 0, 8,
			153, 43, 173, 80, 61, 128, 0, 128, 57, 140,
			173, 185, 61, 96, 0, 128, 137, 107, 173, 80,
			125, 140, 90, 20, 57, 64, 0, 0, 153, 76,
			0, 0, 61, 128, 0, 128, 137, 140, 173, 79,
			44, 12, 0, 0, 64, 130, 0, 20, 61, 128,
			0, 128, 137, 140, 173, 78, 44, 12, 0, 0,
			65, 130, 1, 252, 61, 128, 0, 128, 57, 96,
			0, 0, 153, 108, 173, 79, 61, 64, 0, 128,
			137, 74, 173, 82, 85, 74, 6, 56, 44, 10,
			0, 168, 64, 130, 0, 56, 61, 128, 0, 128,
			137, 140, 173, 80, 61, 96, 0, 128, 137, 107,
			173, 81, 124, 12, 88, 0, 64, 128, 2, 92,
			61, 128, 0, 128, 137, 140, 173, 81, 61, 96,
			0, 128, 137, 107, 173, 80, 125, 139, 96, 80,
			44, 12, 0, 16, 65, 129, 2, 64, 61, 128,
			0, 128, 137, 140, 173, 78, 44, 12, 0, 0,
			64, 130, 0, 128, 61, 128, 0, 128, 57, 96,
			0, 122, 153, 108, 173, 83, 61, 64, 0, 128,
			57, 32, 0, 169, 153, 42, 173, 84, 61, 128,
			0, 128, 57, 96, 0, 1, 153, 108, 173, 85,
			59, 224, 0, 3, 87, 236, 6, 62, 44, 12,
			0, 8, 64, 128, 0, 36, 61, 128, 0, 128,
			57, 140, 173, 83, 87, 235, 6, 62, 125, 140,
			90, 20, 57, 64, 0, 0, 153, 76, 0, 0,
			59, 255, 0, 1, 75, 255, 255, 216, 60, 96,
			0, 128, 56, 99, 173, 83, 72, 0, 4, 205,
			61, 96, 0, 128, 57, 64, 0, 1, 153, 75,
			173, 78, 124, 108, 66, 230, 61, 32, 0, 128,
			144, 105, 173, 108, 72, 0, 1, 180, 61, 128,
			0, 128, 137, 140, 173, 77, 44, 12, 0, 0,
			65, 130, 0, 36, 124, 108, 66, 230, 61, 128,
			0, 128, 129, 140, 173, 108, 125, 131, 96, 80,
			61, 96, 0, 9, 97, 107, 198, 215, 124, 12,
			88, 64, 65, 128, 1, 132, 61, 128, 0, 128,
			137, 140, 173, 77, 44, 12, 0, 0, 64, 130,
			0, 44, 61, 128, 0, 128, 57, 96, 0, 0,
			153, 108, 173, 85, 61, 64, 0, 128, 57, 32,
			0, 0, 153, 42, 173, 78, 61, 128, 0, 128,
			57, 96, 0, 0, 153, 108, 173, 82, 72, 0,
			0, 92, 61, 128, 0, 128, 137, 140, 173, 82,
			85, 140, 6, 56, 44, 12, 0, 168, 65, 130,
			0, 20, 61, 128, 0, 128, 137, 140, 173, 82,
			44, 12, 0, 0, 64, 130, 0, 20, 61, 128,
			0, 128, 137, 140, 173, 77, 44, 12, 0, 0,
			65, 130, 0, 40, 61, 128, 0, 128, 57, 96,
			0, 1, 153, 108, 173, 85, 61, 64, 0, 128,
			57, 32, 0, 1, 153, 42, 173, 78, 124, 108,
			66, 230, 61, 128, 0, 128, 144, 108, 173, 108,
			61, 128, 0, 128, 57, 96, 0, 122, 153, 108,
			173, 83, 61, 64, 0, 128, 57, 32, 0, 169,
			153, 42, 173, 84, 59, 224, 0, 3, 87, 236,
			6, 62, 44, 12, 0, 8, 64, 128, 0, 36,
			61, 128, 0, 128, 57, 140, 173, 83, 87, 235,
			6, 62, 125, 140, 90, 20, 57, 64, 0, 0,
			153, 76, 0, 0, 59, 255, 0, 1, 75, 255,
			255, 216, 60, 96, 0, 128, 56, 99, 173, 83,
			72, 0, 3, 157, 72, 0, 0, 156, 61, 128,
			0, 128, 137, 140, 173, 77, 44, 12, 0, 0,
			64, 130, 0, 140, 61, 128, 0, 128, 137, 140,
			173, 78, 44, 12, 0, 0, 65, 130, 0, 124,
			61, 128, 0, 128, 57, 96, 0, 122, 153, 108,
			173, 83, 61, 64, 0, 128, 57, 32, 0, 169,
			153, 42, 173, 84, 61, 128, 0, 128, 57, 96,
			0, 0, 153, 108, 173, 85, 59, 224, 0, 3,
			87, 236, 6, 62, 44, 12, 0, 8, 64, 128,
			0, 36, 61, 128, 0, 128, 57, 140, 173, 83,
			87, 235, 6, 62, 125, 140, 90, 20, 57, 64,
			0, 0, 153, 76, 0, 0, 59, 255, 0, 1,
			75, 255, 255, 216, 60, 96, 0, 128, 56, 99,
			173, 83, 72, 0, 3, 25, 61, 96, 0, 128,
			57, 64, 0, 0, 153, 75, 173, 78, 61, 32,
			0, 128, 57, 128, 0, 0, 153, 137, 173, 82,
			131, 225, 0, 12, 128, 1, 0, 20, 124, 8,
			3, 166, 56, 33, 0, 16, 78, 128, 0, 32,
			148, 33, 255, 240, 124, 8, 2, 166, 147, 193,
			0, 8, 147, 225, 0, 12, 144, 1, 0, 20,
			124, 127, 27, 120, 61, 128, 0, 128, 137, 140,
			173, 78, 44, 12, 0, 0, 65, 130, 0, 112,
			61, 128, 0, 128, 57, 96, 0, 122, 153, 108,
			173, 83, 61, 64, 0, 128, 57, 32, 0, 169,
			153, 42, 173, 84, 61, 128, 0, 128, 57, 96,
			0, 0, 153, 108, 173, 85, 59, 192, 0, 3,
			87, 204, 6, 62, 44, 12, 0, 8, 64, 128,
			0, 36, 61, 128, 0, 128, 57, 140, 173, 83,
			87, 203, 6, 62, 125, 140, 90, 20, 57, 64,
			0, 0, 153, 76, 0, 0, 59, 222, 0, 1,
			75, 255, 255, 216, 61, 128, 0, 128, 57, 96,
			0, 0, 153, 108, 173, 78, 60, 96, 0, 128,
			56, 99, 173, 83, 72, 0, 2, 89, 137, 127,
			0, 0, 44, 11, 0, 172, 65, 129, 0, 76,
			65, 130, 0, 228, 44, 11, 0, 168, 65, 129,
			0, 36, 65, 130, 0, 216, 44, 11, 0, 136,
			65, 130, 0, 112, 44, 11, 0, 144, 65, 130,
			0, 132, 44, 11, 0, 156, 65, 130, 0, 180,
			72, 0, 0, 252, 44, 11, 0, 169, 65, 130,
			0, 180, 44, 11, 0, 170, 65, 130, 0, 172,
			44, 11, 0, 171, 65, 130, 0, 164, 72, 0,
			0, 224, 44, 11, 0, 192, 65, 129, 0, 36,
			65, 130, 0, 108, 44, 11, 0, 173, 65, 130,
			0, 140, 44, 11, 0, 174, 65, 130, 0, 132,
			44, 11, 0, 180, 65, 130, 0, 132, 72, 0,
			23, 96, 44, 11, 0, 200, 65, 130, 0, 136,
			44, 11, 0, 248, 65, 130, 0, 120, 72, 0,
			0, 164, 61, 128, 0, 128, 129, 140, 173, 132,
			129, 140, 0, 0, 125, 136, 3, 166, 56, 127,
			255, 255, 78, 128, 0, 33, 72, 0, 0, 136,
			61, 128, 0, 128, 129, 140, 173, 132, 129, 140,
			0, 0, 125, 136, 3, 166, 56, 127, 255, 255,
			78, 128, 0, 33, 72, 0, 0, 108, 61, 128,
			0, 128, 129, 140, 173, 132, 129, 140, 0, 0,
			125, 136, 3, 166, 56, 127, 255, 255, 78, 128,
			0, 33, 72, 0, 0, 80, 127, 227, 251, 120,
			75, 255, 236, 253, 72, 0, 0, 68, 75, 255,
			240, 157, 72, 0, 0, 60, 75, 255, 249, 133,
			72, 0, 0, 52, 75, 255, 237, 173, 72, 0,
			0, 44, 61, 128, 0, 128, 137, 140, 173, 184,
			44, 12, 0, 255, 64, 130, 0, 28, 61, 128,
			0, 128, 129, 140, 173, 128, 61, 96, 0, 0,
			97, 107, 128, 0, 177, 108, 0, 0, 72, 0,
			0, 29, 131, 193, 0, 8, 131, 225, 0, 12,
			128, 1, 0, 20, 124, 8, 3, 166, 56, 33,
			0, 16, 78, 128, 0, 32, 148, 33, 255, 240,
			124, 8, 2, 166, 147, 225, 0, 12, 144, 1,
			0, 20, 56, 96, 41, 66, 124, 96, 1, 36,
			59, 224, 0, 0, 57, 64, 0, 0, 177, 95,
			0, 0, 72, 0, 0, 0, 131, 225, 0, 12,
			128, 1, 0, 20, 124, 8, 3, 166, 56, 33,
			0, 16, 78, 128, 0, 32, 0, 2, 0, 0,
			0, 8, 255, 255, 0, 64, 64, 0, 0, 71,
			255, 255, 0, 10, 0, 0, 0, 31, 255, 255,
			255, 255, 255, 255, 148, 33, 255, 216, 124, 8,
			2, 166, 191, 33, 0, 12, 144, 1, 0, 44,
			124, 127, 27, 120, 59, 160, 0, 0, 61, 96,
			0, 128, 129, 107, 173, 128, 59, 107, 0, 36,
			161, 91, 0, 0, 85, 74, 7, 254, 177, 91,
			0, 0, 61, 128, 0, 128, 129, 140, 173, 128,
			161, 140, 0, 144, 85, 158, 6, 54, 61, 96,
			0, 128, 129, 107, 173, 128, 59, 75, 0, 144,
			161, 90, 0, 0, 85, 74, 7, 46, 177, 90,
			0, 0, 61, 128, 0, 128, 129, 140, 173, 128,
			59, 140, 0, 150, 129, 124, 0, 0, 145, 127,
			0, 0, 133, 92, 0, 4, 145, 95, 0, 4,
			61, 32, 0, 128, 129, 41, 173, 128, 59, 41,
			0, 144, 161, 153, 0, 0, 97, 140, 0, 64,
			177, 153, 0, 0, 61, 96, 0, 128, 129, 107,
			173, 128, 163, 203, 0, 10, 59, 160, 0, 1,
			87, 163, 6, 62, 187, 33, 0, 12, 128, 1,
			0, 44, 124, 8, 3, 166, 56, 33, 0, 40,
			78, 128, 0, 32, 148, 33, 255, 216, 124, 8,
			2, 166, 191, 1, 0, 8, 144, 1, 0, 44,
			124, 127, 27, 120, 59, 160, 0, 0, 59, 192,
			0, 1, 61, 64, 0, 128, 129, 74, 173, 128,
			161, 74, 0, 36, 127, 202, 80, 56, 85, 74,
			4, 62, 87, 204, 4, 62, 124, 10, 96, 0,
			64, 130, 0, 28, 61, 128, 0, 128, 129, 140,
			173, 128, 59, 108, 0, 36, 161, 123, 0, 0,
			125, 107, 240, 120, 177, 123, 0, 0, 61, 128,
			0, 128, 129, 140, 173, 128, 59, 76, 0, 128,
			161, 122, 0, 0, 85, 107, 7, 46, 177, 122,
			0, 0, 61, 64, 0, 128, 129, 74, 173, 128,
			59, 42, 0, 128, 161, 153, 0, 0, 97, 140,
			0, 128, 177, 153, 0, 0, 61, 96, 0, 128,
			129, 107, 173, 128, 59, 139, 0, 134, 129, 95,
			0, 0, 145, 92, 0, 0, 129, 159, 0, 4,
			149, 156, 0, 4, 61, 32, 0, 128, 129, 41,
			173, 128, 59, 9, 0, 128, 161, 120, 0, 0,
			97, 107, 0, 192, 177, 120, 0, 0, 61, 128,
			0, 128, 129, 140, 173, 128, 163, 204, 0, 10,
			59, 160, 0, 1, 87, 163, 6, 62, 187, 1,
			0, 8, 128, 1, 0, 44, 124, 8, 3, 166,
			56, 33, 0, 40, 78, 128, 0, 32, 148, 33,
			255, 240, 124, 8, 2, 166, 147, 225, 0, 12,
			144, 1, 0, 20, 59, 224, 0, 0, 61, 128,
			0, 0, 57, 140, 2, 28, 85, 140, 244, 190,
			124, 12, 248, 64, 64, 129, 0, 48, 61, 128,
			0, 112, 57, 140, 128, 0, 87, 235, 16, 58,
			125, 140, 90, 20, 61, 64, 0, 128, 57, 74,
			171, 48, 87, 233, 16, 58, 125, 74, 72, 46,
			145, 76, 0, 0, 59, 255, 0, 1, 75, 255,
			255, 196, 75, 239, 230, 141, 131, 225, 0, 12,
			128, 1, 0, 20, 124, 8, 3, 166, 56, 33,
			0, 16, 72, 0, 0, 4, 148, 33, 255, 248,
			124, 8, 2, 166, 144, 1, 0, 12, 56, 96,
			0, 0, 72, 0, 0, 41, 61, 96, 0, 112,
			61, 64, 0, 112, 129, 74, 193, 0, 85, 74,
			6, 44, 145, 75, 193, 0, 128, 1, 0, 12,
			124, 8, 3, 166, 56, 33, 0, 8, 78, 128,
			0, 32, 148, 33, 255, 240, 124, 8, 2, 166,
			147, 225, 0, 12, 144, 1, 0, 20, 124, 127,
			27, 120, 61, 128, 0, 112, 61, 96, 0, 112,
			129, 107, 192, 0, 85, 107, 4, 24, 101, 107,
			0, 2, 145, 108, 192, 0, 61, 128, 0, 112,
			61, 64, 0, 112, 129, 74, 192, 44, 101, 74,
			2, 0, 145, 76, 192, 44, 87, 236, 6, 62,
			44, 12, 0, 0, 65, 130, 0, 28, 61, 128,
			0, 112, 61, 96, 0, 112, 129, 107, 192, 40,
			85, 107, 1, 202, 145, 108, 192, 40, 72, 0,
			0, 24, 61, 128, 0, 112, 61, 96, 0, 112,
			129, 107, 192, 40, 101, 107, 2, 0, 145, 108,
			192, 40, 131, 225, 0, 12, 128, 1, 0, 20,
			124, 8, 3, 166, 56, 33, 0, 16, 78, 128,
			0, 32, 148, 33, 255, 240, 124, 8, 2, 166,
			147, 193, 0, 8, 147, 225, 0, 12, 144, 1,
			0, 20, 124, 127, 27, 120, 124, 158, 35, 120,
			127, 227, 251, 120, 127, 196, 243, 120, 72, 0,
			0, 49, 75, 255, 247, 21, 72, 0, 3, 245,
			84, 99, 4, 62, 44, 3, 1, 0, 65, 130,
			255, 240, 131, 193, 0, 8, 131, 225, 0, 12,
			128, 1, 0, 20, 124, 8, 3, 166, 56, 33,
			0, 16, 78, 128, 0, 32, 148, 33, 255, 240,
			124, 8, 2, 166, 147, 193, 0, 8, 147, 225,
			0, 12, 144, 1, 0, 20, 124, 127, 27, 120,
			124, 158, 35, 120, 61, 128, 0, 128, 147, 236,
			173, 140, 61, 96, 0, 128, 147, 203, 173, 144,
			61, 64, 0, 128, 57, 32, 0, 0, 145, 42,
			173, 148, 127, 227, 251, 120, 72, 0, 0, 33,
			84, 99, 4, 62, 131, 193, 0, 8, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 78, 128, 0, 32, 148, 33,
			255, 240, 124, 8, 2, 166, 147, 225, 0, 12,
			144, 1, 0, 20, 124, 127, 27, 120, 61, 128,
			0, 64, 97, 140, 64, 0, 124, 31, 96, 64,
			64, 128, 0, 136, 61, 128, 0, 128, 57, 96,
			0, 0, 145, 108, 173, 160, 61, 96, 0, 128,
			137, 107, 128, 12, 44, 11, 0, 1, 65, 130,
			0, 24, 44, 11, 0, 2, 65, 130, 0, 44,
			44, 11, 0, 4, 65, 130, 0, 64, 72, 0,
			0, 124, 61, 128, 0, 128, 57, 96, 0, 0,
			145, 108, 173, 136, 61, 64, 0, 128, 57, 32,
			0, 0, 145, 42, 173, 164, 72, 0, 0, 96,
			61, 128, 0, 128, 57, 96, 0, 1, 145, 108,
			173, 136, 61, 64, 0, 128, 57, 32, 0, 1,
			145, 42, 173, 164, 72, 0, 0, 68, 61, 128,
			0, 128, 57, 96, 0, 2, 145, 108, 173, 136,
			61, 64, 0, 128, 57, 32, 0, 2, 145, 42,
			173, 164, 72, 0, 0, 40, 61, 128, 0, 128,
			61, 96, 0, 64, 145, 108, 173, 160, 61, 64,
			0, 128, 57, 32, 0, 3, 145, 42, 173, 136,
			61, 128, 0, 128, 57, 96, 0, 3, 145, 108,
			173, 164, 61, 128, 0, 128, 61, 96, 0, 128,
			129, 107, 173, 160, 145, 108, 173, 156, 61, 96,
			0, 128, 129, 107, 173, 136, 44, 11, 0, 0,
			65, 130, 0, 32, 44, 11, 0, 1, 65, 130,
			0, 192, 44, 11, 0, 2, 65, 130, 1, 104,
			44, 11, 0, 3, 65, 130, 1, 224, 72, 0,
			2, 84, 61, 128, 0, 128, 129, 140, 173, 160,
			61, 96, 0, 255, 97, 107, 0, 255, 145, 108,
			0, 0, 61, 64, 0, 128, 129, 74, 173, 160,
			61, 32, 0, 144, 97, 41, 0, 144, 145, 42,
			0, 0, 61, 128, 0, 128, 129, 140, 173, 160,
			129, 140, 0, 0, 61, 96, 0, 137, 97, 107,
			0, 137, 124, 12, 88, 64, 64, 130, 0, 48,
			61, 128, 0, 128, 129, 140, 173, 160, 129, 140,
			0, 4, 61, 96, 0, 128, 57, 107, 166, 108,
			61, 64, 0, 128, 129, 74, 173, 164, 85, 74,
			40, 52, 125, 107, 80, 46, 124, 12, 88, 64,
			65, 130, 0, 32, 61, 128, 0, 128, 129, 140,
			173, 160, 61, 96, 0, 255, 97, 107, 0, 255,
			145, 108, 0, 0, 56, 96, 0, 32, 72, 0,
			1, 204, 61, 128, 0, 128, 129, 140, 173, 160,
			61, 96, 0, 255, 97, 107, 0, 255, 145, 108,
			0, 0, 56, 96, 0, 0, 72, 0, 1, 176,
			61, 128, 0, 128, 129, 140, 173, 160, 57, 96,
			0, 240, 145, 108, 0, 0, 61, 64, 0, 128,
			129, 74, 173, 160, 57, 32, 0, 170, 145, 42,
			21, 84, 61, 128, 0, 128, 129, 140, 173, 160,
			57, 96, 0, 85, 145, 108, 10, 168, 61, 64,
			0, 128, 129, 74, 173, 160, 57, 32, 0, 144,
			145, 42, 21, 84, 61, 128, 0, 128, 129, 140,
			173, 160, 129, 140, 0, 0, 44, 12, 0, 1,
			64, 130, 0, 48, 61, 128, 0, 128, 129, 140,
			173, 160, 129, 140, 0, 4, 61, 96, 0, 128,
			57, 107, 166, 108, 61, 64, 0, 128, 129, 74,
			173, 164, 85, 74, 40, 52, 125, 107, 80, 46,
			124, 12, 88, 64, 65, 130, 0, 28, 61, 128,
			0, 128, 129, 140, 173, 160, 57, 96, 0, 240,
			145, 108, 0, 0, 56, 96, 0, 32, 72, 0,
			1, 24, 61, 128, 0, 128, 129, 140, 173, 160,
			57, 96, 0, 240, 145, 108, 0, 0, 56, 96,
			0, 0, 72, 0, 1, 0, 61, 128, 0, 128,
			129, 140, 173, 160, 57, 96, 0, 144, 145, 108,
			0, 0, 61, 64, 0, 128, 129, 74, 173, 160,
			129, 74, 0, 0, 44, 10, 0, 32, 64, 130,
			0, 48, 61, 128, 0, 128, 129, 140, 173, 160,
			129, 140, 0, 4, 61, 96, 0, 128, 57, 107,
			166, 108, 61, 64, 0, 128, 129, 74, 173, 164,
			85, 74, 40, 52, 125, 107, 80, 46, 124, 12,
			88, 64, 65, 130, 0, 28, 61, 128, 0, 128,
			129, 140, 173, 160, 57, 96, 0, 255, 145, 108,
			0, 0, 56, 96, 0, 32, 72, 0, 0, 152,
			61, 128, 0, 128, 129, 140, 173, 160, 57, 96,
			0, 255, 145, 108, 0, 0, 56, 96, 0, 0,
			72, 0, 0, 128, 61, 128, 0, 112, 129, 140,
			200, 4, 85, 140, 5, 254, 61, 96, 0, 128,
			57, 107, 166, 108, 61, 64, 0, 128, 129, 74,
			173, 164, 85, 74, 40, 52, 125, 107, 80, 46,
			124, 12, 88, 64, 65, 130, 0, 12, 56, 96,
			0, 32, 72, 0, 0, 76, 61, 128, 0, 112,
			61, 96, 0, 112, 129, 107, 200, 4, 101, 107,
			192, 0, 145, 108, 200, 4, 61, 128, 0, 112,
			61, 64, 0, 112, 129, 74, 200, 0, 85, 74,
			0, 46, 145, 76, 200, 0, 61, 96, 0, 112,
			61, 128, 0, 112, 129, 140, 200, 4, 85, 140,
			2, 10, 145, 139, 200, 4, 56, 96, 0, 0,
			72, 0, 0, 8, 56, 96, 0, 32, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 78, 128, 0, 32, 148, 33,
			255, 240, 124, 8, 2, 166, 147, 225, 0, 12,
			144, 1, 0, 20, 61, 128, 0, 128, 129, 140,
			173, 140, 61, 96, 0, 128, 129, 107, 173, 144,
			124, 12, 88, 64, 64, 128, 1, 76, 61, 128,
			0, 128, 129, 140, 173, 148, 44, 12, 0, 0,
			64, 130, 0, 120, 60, 128, 0, 128, 56, 132,
			173, 168, 60, 96, 0, 128, 128, 99, 173, 140,
			72, 0, 1, 73, 124, 127, 27, 120, 87, 234,
			4, 62, 40, 10, 128, 0, 64, 130, 0, 56,
			59, 224, 1, 0, 61, 96, 0, 128, 57, 64,
			0, 0, 145, 75, 173, 148, 61, 32, 0, 128,
			61, 128, 0, 128, 129, 140, 173, 140, 61, 96,
			0, 128, 129, 107, 173, 168, 125, 140, 90, 20,
			145, 137, 173, 140, 87, 227, 4, 62, 72, 0,
			0, 240, 87, 236, 4, 62, 44, 12, 1, 0,
			64, 130, 0, 224, 61, 128, 0, 128, 57, 96,
			0, 1, 145, 108, 173, 148, 72, 0, 0, 208,
			72, 0, 3, 77, 124, 127, 27, 120, 87, 236,
			4, 62, 44, 12, 0, 0, 64, 130, 0, 188,
			59, 224, 1, 0, 61, 96, 0, 128, 57, 64,
			0, 0, 145, 75, 173, 148, 61, 32, 0, 128,
			61, 128, 0, 128, 129, 140, 173, 140, 61, 96,
			0, 128, 129, 107, 173, 168, 125, 140, 90, 20,
			145, 137, 173, 140, 61, 64, 0, 128, 57, 32,
			0, 122, 153, 42, 173, 83, 61, 96, 0, 128,
			57, 128, 0, 249, 153, 139, 173, 84, 61, 64,
			0, 128, 57, 32, 0, 1, 153, 42, 173, 85,
			61, 96, 0, 128, 57, 128, 0, 0, 153, 139,
			173, 86, 61, 64, 0, 128, 57, 32, 0, 0,
			153, 42, 173, 87, 61, 96, 0, 128, 57, 128,
			0, 0, 153, 139, 173, 88, 61, 64, 0, 128,
			57, 32, 0, 0, 153, 42, 173, 89, 61, 96,
			0, 128, 57, 128, 0, 0, 153, 139, 173, 90,
			60, 96, 0, 128, 56, 99, 173, 83, 75, 255,
			248, 125, 61, 32, 0, 128, 129, 41, 173, 136,
			44, 9, 0, 3, 65, 130, 0, 20, 72, 0,
			5, 1, 72, 0, 0, 12, 72, 0, 4, 249,
			59, 224, 0, 0, 87, 227, 4, 62, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 78, 128, 0, 32, 148, 33,
			255, 216, 124, 8, 2, 166, 191, 33, 0, 12,
			144, 1, 0, 44, 124, 127, 27, 120, 124, 158,
			35, 120, 59, 96, 0, 0, 59, 64, 0, 0,
			63, 32, 0, 128, 131, 57, 173, 156, 59, 160,
			0, 0, 44, 29, 0, 5, 64, 128, 0, 228,
			59, 128, 0, 0, 61, 128, 0, 128, 57, 140,
			166, 112, 125, 140, 234, 20, 61, 96, 0, 128,
			129, 107, 173, 164, 85, 107, 40, 52, 125, 140,
			88, 174, 124, 12, 224, 0, 64, 129, 0, 172,
			124, 31, 200, 64, 64, 130, 0, 116, 61, 128,
			0, 128, 57, 140, 166, 120, 87, 171, 16, 58,
			125, 140, 90, 20, 61, 64, 0, 128, 129, 74,
			173, 164, 85, 74, 40, 52, 125, 140, 80, 46,
			145, 158, 0, 0, 129, 126, 0, 0, 125, 127,
			90, 20, 57, 107, 255, 252, 145, 97, 0, 8,
			129, 153, 0, 0, 44, 12, 255, 255, 65, 130,
			0, 12, 59, 64, 0, 1, 72, 0, 0, 32,
			129, 129, 0, 8, 124, 25, 96, 64, 64, 130,
			0, 16, 63, 64, 0, 0, 99, 90, 128, 0,
			72, 0, 0, 8, 59, 57, 0, 4, 44, 26,
			0, 0, 65, 130, 255, 204, 72, 0, 0, 52,
			61, 128, 0, 128, 57, 140, 166, 120, 87, 171,
			16, 58, 125, 140, 90, 20, 61, 64, 0, 128,
			129, 74, 173, 164, 85, 74, 40, 52, 125, 140,
			80, 46, 127, 57, 98, 20, 59, 123, 0, 1,
			59, 156, 0, 1, 75, 255, 255, 56, 44, 26,
			0, 0, 64, 130, 0, 12, 59, 189, 0, 1,
			75, 255, 255, 28, 40, 26, 128, 0, 64, 130,
			0, 12, 127, 67, 211, 120, 72, 0, 1, 52,
			44, 26, 0, 0, 64, 130, 0, 12, 56, 96,
			0, 64, 72, 0, 1, 36, 61, 96, 0, 128,
			129, 107, 173, 136, 44, 11, 0, 0, 65, 130,
			0, 32, 44, 11, 0, 1, 65, 130, 0, 60,
			44, 11, 0, 2, 65, 130, 0, 144, 44, 11,
			0, 3, 65, 130, 0, 164, 72, 0, 0, 244,
			61, 128, 0, 128, 129, 140, 173, 160, 61, 96,
			0, 32, 97, 107, 0, 32, 145, 108, 0, 0,
			61, 64, 0, 208, 97, 74, 0, 208, 145, 89,
			0, 0, 72, 0, 0, 208, 61, 128, 0, 128,
			129, 140, 173, 160, 57, 96, 0, 170, 145, 108,
			21, 84, 61, 64, 0, 128, 129, 74, 173, 160,
			57, 32, 0, 85, 145, 42, 10, 168, 61, 128,
			0, 128, 129, 140, 173, 160, 57, 96, 0, 128,
			145, 108, 21, 84, 61, 64, 0, 128, 129, 74,
			173, 160, 57, 32, 0, 170, 145, 42, 21, 84,
			61, 128, 0, 128, 129, 140, 173, 160, 57, 96,
			0, 85, 145, 108, 10, 168, 57, 64, 0, 48,
			145, 89, 0, 0, 72, 0, 0, 116, 61, 128,
			0, 128, 129, 140, 173, 160, 57, 96, 0, 32,
			145, 108, 0, 0, 57, 64, 0, 208, 145, 89,
			0, 0, 72, 0, 0, 88, 61, 128, 0, 112,
			61, 96, 0, 112, 129, 107, 200, 8, 85, 107,
			6, 26, 61, 64, 0, 128, 57, 74, 166, 88,
			125, 59, 218, 20, 125, 74, 74, 46, 85, 74,
			66, 46, 125, 107, 83, 120, 97, 107, 0, 6,
			145, 108, 200, 8, 61, 128, 0, 128, 129, 140,
			173, 156, 57, 64, 0, 0, 145, 76, 0, 0,
			61, 32, 0, 112, 61, 96, 0, 112, 129, 107,
			200, 8, 97, 107, 0, 1, 145, 105, 200, 8,
			56, 96, 1, 0, 187, 33, 0, 12, 128, 1,
			0, 44, 124, 8, 3, 166, 56, 33, 0, 40,
			78, 128, 0, 32, 148, 33, 255, 248, 124, 8,
			2, 166, 144, 1, 0, 12, 61, 96, 0, 128,
			129, 107, 173, 164, 44, 11, 0, 0, 65, 130,
			0, 32, 44, 11, 0, 1, 65, 130, 0, 36,
			44, 11, 0, 2, 65, 130, 0, 40, 44, 11,
			0, 3, 65, 130, 0, 44, 72, 0, 0, 52,
			56, 96, 0, 0, 72, 0, 3, 29, 72, 0,
			0, 44, 56, 96, 0, 0, 72, 0, 0, 53,
			72, 0, 0, 32, 56, 96, 0, 0, 72, 0,
			0, 233, 72, 0, 0, 20, 56, 96, 0, 0,
			72, 0, 1, 105, 72, 0, 0, 8, 56, 96,
			0, 32, 128, 1, 0, 12, 124, 8, 3, 166,
			56, 33, 0, 8, 78, 128, 0, 32, 148, 33,
			255, 224, 124, 8, 2, 166, 191, 97, 0, 12,
			144, 1, 0, 36, 124, 127, 27, 120, 59, 128,
			0, 0, 61, 128, 0, 128, 129, 140, 173, 156,
			131, 204, 0, 0, 61, 96, 0, 128, 129, 107,
			173, 156, 131, 171, 0, 0, 87, 202, 6, 114,
			87, 172, 6, 114, 124, 10, 96, 64, 64, 130,
			0, 12, 59, 128, 0, 1, 72, 0, 0, 80,
			87, 172, 6, 180, 44, 12, 0, 0, 65, 130,
			0, 60, 61, 128, 0, 128, 129, 140, 173, 156,
			131, 204, 0, 0, 61, 96, 0, 128, 129, 107,
			173, 156, 131, 171, 0, 0, 87, 202, 6, 114,
			87, 172, 6, 114, 124, 10, 96, 64, 64, 130,
			0, 12, 59, 128, 0, 1, 72, 0, 0, 20,
			56, 96, 0, 32, 72, 0, 0, 36, 44, 31,
			0, 0, 64, 130, 255, 136, 44, 28, 0, 0,
			65, 130, 0, 12, 59, 96, 0, 0, 72, 0,
			0, 8, 59, 96, 1, 0, 127, 99, 219, 120,
			187, 97, 0, 12, 128, 1, 0, 36, 124, 8,
			3, 166, 56, 33, 0, 32, 78, 128, 0, 32,
			148, 33, 255, 232, 124, 8, 2, 166, 191, 129,
			0, 8, 144, 1, 0, 28, 124, 127, 27, 120,
			59, 160, 0, 0, 61, 128, 0, 128, 129, 140,
			173, 156, 131, 204, 0, 0, 87, 203, 6, 48,
			44, 11, 0, 0, 65, 130, 0, 12, 59, 160,
			0, 1, 72, 0, 0, 12, 44, 31, 0, 0,
			64, 130, 255, 220, 61, 128, 0, 128, 129, 140,
			173, 156, 131, 204, 0, 0, 115, 203, 0, 58,
			44, 11, 0, 0, 65, 130, 0, 12, 56, 96,
			0, 32, 72, 0, 0, 28, 44, 29, 0, 0,
			65, 130, 0, 12, 59, 128, 0, 0, 72, 0,
			0, 8, 59, 128, 1, 0, 127, 131, 227, 120,
			187, 129, 0, 8, 128, 1, 0, 28, 124, 8,
			3, 166, 56, 33, 0, 24, 78, 128, 0, 32,
			148, 33, 255, 232, 124, 8, 2, 166, 191, 129,
			0, 8, 144, 1, 0, 28, 124, 127, 27, 120,
			59, 160, 0, 0, 61, 128, 0, 112, 131, 204,
			200, 8, 87, 203, 0, 0, 44, 11, 0, 0,
			64, 130, 0, 76, 59, 160, 0, 1, 61, 96,
			0, 112, 131, 203, 200, 8, 61, 64, 0, 112,
			61, 128, 0, 112, 129, 140, 200, 8, 85, 140,
			0, 60, 145, 138, 200, 8, 61, 96, 0, 112,
			61, 64, 0, 112, 129, 74, 200, 8, 85, 74,
			7, 250, 145, 75, 200, 8, 87, 204, 0, 66,
			44, 12, 0, 0, 64, 130, 0, 20, 56, 96,
			0, 32, 72, 0, 0, 36, 44, 31, 0, 0,
			64, 130, 255, 160, 44, 29, 0, 0, 65, 130,
			0, 12, 59, 128, 0, 0, 72, 0, 0, 8,
			59, 128, 1, 0, 127, 131, 227, 120, 187, 129,
			0, 8, 128, 1, 0, 28, 124, 8, 3, 166,
			56, 33, 0, 24, 78, 128, 0, 32, 148, 33,
			255, 248, 124, 8, 2, 166, 144, 1, 0, 12,
			61, 96, 0, 128, 129, 107, 173, 136, 44, 11,
			0, 0, 65, 130, 0, 32, 44, 11, 0, 1,
			65, 130, 0, 68, 44, 11, 0, 2, 65, 130,
			0, 80, 44, 11, 0, 3, 65, 130, 0, 108,
			72, 0, 0, 164, 61, 128, 0, 128, 129, 140,
			173, 160, 61, 96, 0, 255, 97, 107, 0, 255,
			145, 108, 0, 0, 61, 64, 0, 128, 129, 74,
			173, 160, 61, 32, 0, 80, 97, 41, 0, 80,
			145, 42, 0, 0, 72, 0, 0, 120, 61, 128,
			0, 128, 129, 140, 173, 160, 57, 96, 0, 240,
			145, 108, 0, 0, 72, 0, 0, 100, 61, 128,
			0, 128, 129, 140, 173, 160, 57, 96, 0, 255,
			145, 108, 0, 0, 61, 64, 0, 128, 129, 74,
			173, 160, 57, 32, 0, 80, 145, 42, 0, 0,
			72, 0, 0, 64, 61, 128, 0, 112, 61, 96,
			0, 112, 129, 107, 200, 8, 85, 107, 6, 26,
			145, 108, 200, 8, 61, 128, 0, 112, 61, 64,
			0, 112, 129, 74, 200, 0, 97, 74, 0, 255,
			145, 76, 200, 0, 61, 96, 0, 112, 61, 128,
			0, 112, 129, 140, 200, 4, 101, 140, 3, 0,
			145, 139, 200, 4, 128, 1, 0, 12, 124, 8,
			3, 166, 56, 33, 0, 8, 78, 128, 0, 32,
			148, 33, 255, 232, 124, 8, 2, 166, 191, 129,
			0, 8, 144, 1, 0, 28, 124, 127, 27, 120,
			59, 160, 0, 0, 61, 128, 0, 128, 129, 140,
			173, 156, 131, 204, 0, 0, 61, 96, 0, 128,
			97, 107, 0, 128, 127, 203, 88, 56, 61, 64,
			0, 128, 97, 74, 0, 128, 124, 11, 80, 64,
			64, 130, 0, 12, 59, 160, 0, 1, 72, 0,
			0, 40, 61, 128, 0, 26, 97, 140, 0, 26,
			127, 204, 96, 56, 44, 12, 0, 0, 65, 130,
			0, 12, 56, 96, 0, 32, 72, 0, 0, 36,
			44, 31, 0, 0, 64, 130, 255, 176, 44, 29,
			0, 0, 65, 130, 0, 12, 59, 128, 0, 0,
			72, 0, 0, 8, 59, 128, 1, 0, 127, 131,
			227, 120, 187, 129, 0, 8, 128, 1, 0, 28,
			124, 8, 3, 166, 56, 33, 0, 24, 78, 128,
			0, 32, 2, 0, 0, 128, 0, 64, 1, 0,
			0, 32, 0, 16, 0, 8, 0, 4, 0, 2,
			0, 1, 136, 243, 136, 243, 31, 8, 0, 0,
			0, 0, 0, 0, 0, 2, 0, 0, 0, 0,
			64, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 120, 8, 30,
			8, 0, 0, 0, 0, 0, 0, 0, 32, 0,
			0, 1, 0, 0, 0, 0, 32, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 136, 53,
			8, 31, 0, 0, 0, 0, 0, 0, 0, 0,
			32, 0, 0, 1, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 1, 2, 1, 6, 0, 0, 0, 0,
			0, 0, 64, 0, 0, 0, 192, 0, 0, 0,
			64, 0, 0, 1, 0, 0, 0, 0, 0, 0,
			0, 0, 34, 3, 1, 2, 1, 7, 0, 0,
			0, 0, 0, 0, 64, 0, 0, 0, 32, 0,
			0, 3, 128, 0, 0, 4, 0, 0, 0, 0,
			0, 0, 148, 33, 255, 240, 124, 8, 2, 166,
			147, 193, 0, 8, 147, 225, 0, 12, 144, 1,
			0, 20, 124, 127, 27, 120, 61, 128, 0, 128,
			147, 236, 173, 172, 127, 227, 251, 120, 75, 255,
			243, 209, 124, 126, 27, 120, 72, 0, 0, 33,
			87, 195, 4, 62, 131, 193, 0, 8, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 78, 128, 0, 32, 148, 33,
			255, 248, 124, 8, 2, 166, 144, 1, 0, 12,
			61, 128, 0, 128, 129, 140, 173, 136, 44, 12,
			0, 3, 64, 130, 0, 36, 61, 128, 0, 112,
			61, 96, 0, 112, 129, 107, 200, 8, 97, 107,
			255, 0, 101, 107, 0, 3, 85, 107, 7, 184,
			145, 108, 200, 8, 72, 0, 0, 8, 75, 255,
			253, 69, 128, 1, 0, 12, 124, 8, 3, 166,
			56, 33, 0, 8, 78, 128, 0, 32, 148, 33,
			255, 232, 124, 8, 2, 166, 191, 161, 0, 12,
			144, 1, 0, 28, 124, 127, 27, 120, 124, 158,
			35, 120, 87, 204, 4, 62, 44, 12, 0, 0,
			64, 129, 0, 56, 87, 197, 252, 126, 127, 227,
			251, 120, 60, 128, 0, 128, 128, 132, 173, 172,
			72, 0, 0, 69, 124, 125, 27, 120, 61, 64,
			0, 128, 61, 32, 0, 128, 129, 41, 173, 172,
			87, 204, 4, 62, 125, 41, 98, 20, 145, 42,
			173, 172, 72, 0, 0, 12, 75, 255, 252, 217,
			59, 160, 0, 0, 87, 163, 4, 62, 187, 161,
			0, 12, 128, 1, 0, 28, 124, 8, 3, 166,
			56, 33, 0, 24, 78, 128, 0, 32, 148, 33,
			255, 216, 124, 8, 2, 166, 191, 1, 0, 8,
			144, 1, 0, 44, 124, 127, 27, 120, 124, 158,
			35, 120, 124, 189, 43, 120, 61, 128, 0, 128,
			147, 204, 173, 156, 87, 189, 248, 126, 61, 96,
			0, 128, 129, 107, 173, 136, 44, 11, 0, 0,
			65, 130, 0, 32, 44, 11, 0, 1, 65, 130,
			0, 128, 44, 11, 0, 2, 65, 130, 0, 252,
			44, 11, 0, 3, 65, 130, 1, 136, 72, 0,
			1, 252, 61, 128, 0, 128, 129, 140, 173, 160,
			61, 96, 0, 64, 97, 107, 0, 64, 145, 108,
			0, 0, 61, 64, 0, 128, 129, 74, 173, 156,
			129, 63, 0, 0, 145, 42, 0, 0, 59, 255,
			0, 4, 56, 96, 0, 1, 75, 255, 253, 33,
			44, 3, 0, 32, 64, 130, 0, 12, 56, 96,
			16, 0, 72, 0, 1, 192, 63, 128, 0, 128,
			131, 156, 173, 156, 129, 124, 0, 0, 61, 64,
			0, 128, 57, 60, 0, 4, 145, 42, 173, 156,
			59, 189, 255, 255, 44, 29, 0, 0, 64, 130,
			255, 160, 72, 0, 1, 148, 61, 128, 0, 128,
			129, 140, 173, 160, 57, 96, 0, 170, 145, 108,
			21, 84, 61, 64, 0, 128, 129, 74, 173, 160,
			57, 32, 0, 85, 145, 42, 10, 168, 61, 128,
			0, 128, 129, 140, 173, 160, 57, 96, 0, 160,
			145, 108, 21, 84, 61, 64, 0, 128, 129, 74,
			173, 156, 129, 63, 0, 0, 145, 42, 0, 0,
			59, 255, 0, 4, 56, 96, 0, 1, 75, 255,
			249, 193, 44, 3, 0, 32, 64, 130, 0, 12,
			56, 96, 16, 0, 72, 0, 1, 60, 63, 96,
			0, 128, 131, 123, 173, 156, 129, 123, 0, 0,
			61, 64, 0, 128, 57, 59, 0, 4, 145, 42,
			173, 156, 59, 189, 255, 255, 44, 29, 0, 0,
			64, 130, 255, 132, 72, 0, 1, 16, 59, 0,
			0, 0, 61, 128, 0, 128, 129, 140, 173, 160,
			57, 96, 0, 80, 145, 108, 0, 0, 59, 24,
			0, 1, 61, 32, 0, 128, 129, 41, 173, 160,
			57, 128, 0, 64, 145, 137, 0, 0, 61, 96,
			0, 128, 129, 107, 173, 156, 129, 95, 0, 0,
			145, 75, 0, 0, 56, 96, 0, 1, 75, 255,
			250, 9, 44, 3, 0, 32, 64, 130, 0, 12,
			40, 24, 0, 100, 64, 129, 255, 184, 56, 96,
			0, 1, 75, 255, 249, 241, 44, 3, 0, 32,
			64, 130, 0, 12, 56, 96, 16, 0, 72, 0,
			0, 172, 63, 64, 0, 128, 131, 90, 173, 156,
			129, 122, 0, 0, 61, 64, 0, 128, 57, 58,
			0, 4, 145, 42, 173, 156, 59, 255, 0, 4,
			59, 189, 255, 255, 44, 29, 0, 0, 64, 130,
			255, 116, 72, 0, 0, 124, 61, 128, 0, 112,
			61, 96, 0, 112, 129, 107, 200, 8, 97, 107,
			0, 2, 145, 108, 200, 8, 61, 128, 0, 128,
			129, 140, 173, 156, 129, 95, 0, 0, 145, 76,
			0, 0, 59, 255, 0, 4, 61, 32, 0, 112,
			61, 96, 0, 112, 129, 107, 200, 8, 97, 107,
			0, 1, 145, 105, 200, 8, 56, 96, 0, 1,
			75, 255, 249, 253, 44, 3, 0, 32, 64, 130,
			0, 12, 56, 96, 16, 0, 72, 0, 0, 44,
			63, 32, 0, 128, 131, 57, 173, 156, 129, 121,
			0, 0, 61, 64, 0, 128, 57, 57, 0, 4,
			145, 42, 173, 156, 59, 189, 255, 255, 44, 29,
			0, 0, 64, 130, 255, 140, 56, 96, 0, 0,
			187, 1, 0, 8, 128, 1, 0, 44, 124, 8,
			3, 166, 56, 33, 0, 40, 78, 128, 0, 32,
			148, 33, 255, 240, 124, 8, 2, 166, 147, 193,
			0, 8, 147, 225, 0, 12, 144, 1, 0, 20,
			124, 159, 35, 120, 124, 190, 43, 120, 127, 227,
			251, 120, 127, 196, 243, 120, 56, 160, 0, 0,
			75, 255, 252, 97, 75, 255, 222, 61, 131, 193,
			0, 8, 131, 225, 0, 12, 128, 1, 0, 20,
			124, 8, 3, 166, 56, 33, 0, 16, 75, 255,
			250, 16, 148, 33, 255, 240, 124, 8, 2, 166,
			147, 193, 0, 8, 147, 225, 0, 12, 144, 1,
			0, 20, 124, 127, 27, 120, 124, 158, 35, 120,
			61, 128, 0, 128, 129, 127, 0, 0, 145, 108,
			173, 176, 59, 255, 0, 4, 75, 255, 230, 149,
			60, 96, 0, 128, 56, 99, 173, 176, 56, 128,
			0, 4, 75, 255, 252, 161, 75, 255, 230, 197,
			59, 222, 0, 4, 131, 193, 0, 8, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 78, 128, 0, 32, 0, 0,
			0, 0, 148, 33, 255, 224, 124, 8, 2, 166,
			191, 161, 0, 20, 144, 1, 0, 36, 124, 112,
			138, 166, 84, 125, 4, 226, 96, 0, 0, 0,
			96, 0, 0, 0, 96, 0, 0, 0, 96, 0,
			0, 0, 127, 176, 139, 166, 76, 0, 1, 44,
			61, 128, 0, 112, 61, 96, 0, 112, 129, 107,
			192, 0, 85, 107, 7, 118, 145, 108, 192, 0,
			61, 64, 0, 112, 61, 128, 0, 112, 129, 140,
			193, 0, 97, 140, 0, 2, 145, 138, 193, 0,
			61, 96, 0, 112, 129, 107, 192, 0, 145, 97,
			0, 12, 61, 64, 0, 112, 61, 32, 0, 112,
			129, 41, 192, 0, 85, 41, 5, 166, 97, 41,
			8, 0, 145, 42, 192, 0, 61, 128, 0, 112,
			61, 96, 0, 112, 129, 107, 193, 0, 85, 107,
			6, 44, 145, 108, 193, 0, 61, 128, 0, 128,
			137, 140, 128, 12, 85, 139, 7, 62, 44, 11,
			0, 1, 65, 130, 0, 240, 44, 11, 0, 2,
			65, 130, 0, 76, 44, 11, 0, 4, 65, 130,
			0, 16, 44, 11, 0, 8, 65, 130, 0, 140,
			72, 0, 1, 8, 63, 192, 0, 2, 59, 222,
			0, 0, 57, 96, 0, 96, 145, 126, 0, 0,
			57, 64, 0, 3, 145, 94, 0, 0, 63, 192,
			0, 0, 59, 222, 0, 0, 57, 128, 0, 144,
			145, 158, 0, 0, 57, 96, 0, 255, 145, 126,
			0, 0, 72, 0, 0, 212, 63, 192, 0, 0,
			59, 222, 21, 84, 57, 96, 0, 170, 145, 126,
			0, 0, 63, 192, 0, 0, 59, 222, 10, 168,
			57, 32, 0, 85, 145, 62, 0, 0, 63, 192,
			0, 0, 59, 222, 21, 84, 57, 96, 0, 208,
			145, 126, 0, 0, 61, 64, 0, 0, 97, 74,
			156, 196, 145, 94, 0, 0, 63, 192, 0, 0,
			59, 222, 0, 0, 57, 128, 0, 240, 145, 158,
			0, 0, 72, 0, 0, 132, 63, 224, 0, 0,
			59, 255, 10, 170, 57, 96, 0, 170, 177, 127,
			0, 0, 63, 224, 0, 0, 59, 255, 5, 84,
			57, 32, 0, 85, 177, 63, 0, 0, 63, 224,
			0, 0, 59, 255, 10, 170, 57, 96, 0, 192,
			177, 127, 0, 0, 57, 64, 0, 0, 177, 95,
			0, 0, 63, 224, 0, 0, 59, 255, 0, 0,
			57, 128, 0, 240, 177, 159, 0, 0, 72, 0,
			0, 56, 63, 192, 0, 3, 59, 222, 239, 28,
			61, 96, 0, 96, 97, 107, 0, 96, 145, 126,
			0, 0, 61, 64, 0, 3, 97, 74, 0, 3,
			145, 94, 0, 0, 63, 192, 0, 0, 59, 222,
			0, 0, 61, 128, 0, 255, 97, 140, 0, 255,
			145, 158, 0, 0, 61, 128, 0, 112, 61, 96,
			0, 112, 129, 107, 193, 0, 97, 107, 1, 0,
			145, 108, 193, 0, 57, 128, 0, 0, 145, 129,
			0, 8, 129, 129, 0, 8, 40, 12, 1, 244,
			64, 128, 0, 20, 129, 129, 0, 8, 57, 140,
			0, 1, 145, 129, 0, 8, 75, 255, 255, 232,
			61, 128, 0, 112, 129, 97, 0, 12, 145, 108,
			192, 0, 187, 161, 0, 20, 128, 1, 0, 36,
			124, 8, 3, 166, 56, 33, 0, 32, 78, 128,
			0, 32, 0, 0, 0, 0, 0, 0, 0, 0,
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
			0, 0, 44, 11, 0, 188, 64, 130, 0, 168,
			148, 33, 255, 240, 124, 8, 2, 166, 147, 193,
			0, 8, 147, 225, 0, 12, 144, 1, 0, 20,
			124, 127, 27, 120, 137, 159, 255, 255, 44, 12,
			0, 122, 64, 130, 0, 112, 61, 128, 0, 128,
			129, 127, 0, 1, 145, 108, 173, 96, 137, 95,
			0, 6, 61, 128, 0, 128, 57, 140, 173, 83,
			129, 43, 0, 0, 145, 44, 0, 2, 161, 43,
			0, 4, 177, 44, 0, 6, 59, 192, 0, 0,
			87, 204, 6, 62, 44, 12, 0, 2, 64, 128,
			0, 44, 61, 128, 0, 128, 57, 140, 173, 83,
			87, 203, 6, 62, 125, 140, 90, 20, 87, 202,
			6, 62, 125, 95, 82, 20, 137, 74, 255, 255,
			153, 76, 0, 0, 59, 222, 0, 1, 75, 255,
			255, 208, 60, 96, 0, 128, 56, 99, 173, 83,
			75, 255, 233, 233, 131, 193, 0, 8, 131, 225,
			0, 12, 128, 1, 0, 20, 124, 8, 3, 166,
			56, 33, 0, 16, 75, 255, 232, 172, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0
		};
	}

	[CompilerGenerated]
	private void method_5(DiagnosticTroubleCode diagnosticTroubleCode_0)
	{
		AddMessage(diagnosticTroubleCode_0.Message);
	}
}
