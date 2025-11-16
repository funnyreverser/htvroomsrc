using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using HT.CC;
using HT.CC.Logging;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.FlashProtocols.Saab;

public class SaabME96FlashProtocol : IFlashProtocol
{
	public SaabME96FlashProtocol(UserLicense userLicense_0)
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
		return CAN_FLAGS.CAN_NOT_EXTENDED;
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
		return true;
	}

	public override string ReadVIN()
	{
		return "";
	}

	protected override void internalFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		AddMessage("Flash completed!");
		base.IsDoneWithOperation = true;
	}

	protected override void internalFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		_ = e.Argument;
		AddMessage("Beginning flash...");
	}

	protected override void internalReadECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		if (e.Result is ReadoutContainer readoutContainer_ && userLicense != null)
		{
			WebInt.SendTune(WebInt.GetOriTune(userLicense, readoutContainer_));
			AddMessage("Read successful!");
		}
		AddMessage("Read completed!");
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadECU_Worker(object sender, DoWorkEventArgs e)
	{
		byte[] result = null;
		AddMessage("Beginning read...");
		e.Result = result;
	}

	protected override void completeLogging()
	{
		AddMessage("Done logging!");
	}

	protected override ECUVariables logData(DiCEJ2534 diCEJ2534_0, ECUParameters ecuparameters_0, Stopwatch stopwatch_0)
	{
		return new ECUVariables();
	}

	protected override void initLogging(ECUParameters ecuparameters_0)
	{
		AddMessage("Logging...");
	}

	protected override void internalIdentifyECU_Worker(object sender, DoWorkEventArgs e)
	{
		AddMessage("Getting ECU Info...");
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		CANPacket canpacket_ = new CANPacket(new byte[8] { 2, 26, 193, 0, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		instance.SendMessage(canpacket_, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: true, 1000u);
		uint uint_ = 3u;
		List<CANPacket> list = instance.ReadResponse(instance.GetChannelReference(0), ref uint_, 2000u);
		if (uint_ == 0 || list.Count <= 0)
		{
			return;
		}
		foreach (CANPacket item in list)
		{
			Console.WriteLine(item);
		}
	}

	protected override void internalIdentifyECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalClearDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		AddMessage("Clearing DTCs...");
	}

	protected override void internalClearDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	protected override void internalReadDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		AddMessage("Reading DTCs...");
	}

	protected override void internalReadDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		base.IsDoneWithOperation = true;
	}

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			CANChannels = 1,
			ISO15765Channels = 1
		};
	}

	public override bool Connect(bool slowTransmitMode = false)
	{
		SetSlowTransmitMode(slowTransmitMode);
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters item = new BusConnectionParameters
		{
			ConnectionSpeed = BAUD_RATE.CAN_500000,
			Flags = CAN_FLAGS.CAN_NOT_EXTENDED,
			Protocol = PROTOCOL_TYPE.CAN
		};
		list.Add(item);
		if (instance.Connect(list))
		{
			List<FilterParameters> list2 = new List<FilterParameters>();
			FilterParameters filterParameters = new FilterParameters
			{
				FilterType = J2534Proxy.FILTER_TYPE.PASS_FILTER
			};
			byte[] array = new byte[4] { 0, 0, 5, 15 };
			byte[] array2 = new byte[4] { 0, 0, 7, 232 };
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = PROTOCOL_TYPE.CAN,
				RxStatus = 0u,
				TxFlags = 0u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = PROTOCOL_TYPE.CAN,
				RxStatus = 0u,
				TxFlags = 0u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array2.CopyTo(pASSTHRU_MSG2.Data, 0);
			pASSTHRU_MSG2.DataSize = (uint)array2.Length;
			filterParameters.MaskMessage = pASSTHRU_MSG;
			filterParameters.PatternMessage = pASSTHRU_MSG2;
			list2.Add(filterParameters);
			try
			{
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
			}
			catch (Exception)
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	protected override void internalResetECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalResetECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	public override bool IsRecoveryFlashSupported()
	{
		throw new NotImplementedException();
	}

	protected override void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalRecoveryFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override bool ignitionCheck()
	{
		throw new NotImplementedException();
	}

	protected override bool ignitionLogCheck()
	{
		throw new NotImplementedException();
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
}
