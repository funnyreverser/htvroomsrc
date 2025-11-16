using System;
using System.ComponentModel;
using System.Diagnostics;
using HT.CC;
using HT.CC.Logging;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.FlashProtocols.Volvo.UDS;

public class Volvo2013TF80SCTCUFlashProtocol : VolvoUDSFlashProtocol
{
	public Volvo2013TF80SCTCUFlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	protected override int ModuleAddress()
	{
		return 2017;
	}

	public override string GetSystemType()
	{
		return "TF80SCUDS";
	}

	public override void EditParameters()
	{
		throw new NotImplementedException();
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_500000;
	}

	public override ModuleType GetModule()
	{
		return ModuleType.TCM;
	}

	public override CAN_FLAGS GetMsgFlags()
	{
		return CAN_FLAGS.CAN_ISO15765;
	}

	public override PROTOCOL_TYPE GetProtocolType()
	{
		return PROTOCOL_TYPE.ISO15765;
	}

	public override bool IsBruteForceSupported()
	{
		return true;
	}

	public override bool IsEditParametersEnabled()
	{
		return false;
	}

	public override bool IsRecoveryFlashSupported()
	{
		return false;
	}

	public override string ReadVIN()
	{
		throw new NotImplementedException();
	}

	protected override void completeLogging()
	{
		throw new NotImplementedException();
	}

	protected override void initLogging(ECUParameters ecuparameters_0)
	{
		throw new NotImplementedException();
	}

	protected override void internalClearDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalClearDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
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

	protected override void internalReadDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalReadDTCsECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalReadECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalReadECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalRecoveryFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalResetECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override void internalResetECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected override ECUVariables logData(DiCEJ2534 diCEJ2534_0, ECUParameters ecuparameters_0, Stopwatch stopwatch_0)
	{
		throw new NotImplementedException();
	}
}
