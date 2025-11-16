using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Timers;
using System.Windows.Forms;
using HT.CC;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.FlashProtocols.Volvo.Volcano;

public class Volvo1999ME7FlashProtocol : Volvo2000ME7FlashProtocol
{
	public Volvo1999ME7FlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override bool IsSecurityValid()
	{
		return true;
	}

	protected override double FlashTime()
	{
		return 60.0;
	}

	protected override void internalReadECU_Worker(object sender, DoWorkEventArgs e)
	{
		ReadoutContainer readoutContainer = new ReadoutContainer
		{
			ModuleType = "ECM"
		};
		ClearMessages();
		AddMessage("Beginning read...");
		try
		{
			method_4();
			FlashBlockContainer item = new FlashBlockContainer
			{
				StartAddress = 0u,
				Size = 524288u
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
		}
		finally
		{
			internalResetECU_Worker(null, null);
		}
		e.Result = readoutContainer;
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
			Data = new byte[458752]
		};
		List<CANPacket> list2 = VolvoVolcanoFlashProtocol.smethod_0(obj, flashBlockContainer2);
		CANPacket cANPacket2 = new CANPacket(list2);
		System.Timers.Timer timer = new System.Timers.Timer();
		Stopwatch stopwatch_0 = Stopwatch.StartNew();
		bool flag = true;
		try
		{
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
			sendJumpToSegment(flashBlockContainer.StartAddress);
			sendEraseSegment();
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
		}
		finally
		{
			timer.Stop();
			stopwatch_0.Stop();
			ClearMessages();
			AddMessage("Percent Complete: " + 1.ToString("P", CultureInfo.InvariantCulture));
			internalResetECU_Worker(null, null);
			if (sender != null)
			{
				internalClearDTCsECU_Worker(null, null);
			}
			e.Result = flag;
		}
	}
}
