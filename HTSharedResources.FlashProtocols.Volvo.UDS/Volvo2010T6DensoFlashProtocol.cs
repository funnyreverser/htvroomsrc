using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using HT.CC;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.FlashProtocols.Volvo.UDS;

public class Volvo2010T6DensoFlashProtocol : Volvo2015VEADensoFlashProtocol
{
	public Volvo2010T6DensoFlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			ISO15765Channels = 2,
			RequireDiCEFunctionality = true
		};
	}

	public override string GetSystemType()
	{
		return "DENSO";
	}

	public override string ReadVIN()
	{
		return ReadUDSECUInfo().VIN;
	}

	protected override void internalReadECU_Worker(object sender, DoWorkEventArgs e)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		ClearMessages();
		AddMessage("Beginning read...");
		LifecycleLogger.Instance.WriteMessage("Beginning read...");
		VolvoUDSECUInfo volvoUDSECUInfo = ReadUDSECUInfo();
		LifecycleLogger.Instance.WriteMessage("Read ECU info!");
		ConnectSWDLRead();
		ReadoutContainer readoutContainer = new ReadoutContainer
		{
			ModuleType = "ECM"
		};
		try
		{
			LifecycleLogger.Instance.WriteMessage("Connecting to ECU...");
			AddMessage("Connecting to ECU...");
			AddMessage("The vehicle will appear to turn off. Please do NOT touch the start button or remove the key.");
			List<CANPacket> list = new List<CANPacket>();
			StartPeriodicTesterMessageRaw(bool_2: false);
			LifecycleLogger.Instance.WriteMessage("Raw Tester...");
			SilenceVehicleRaw();
			LifecycleLogger.Instance.WriteMessage("Vehicle sleep...");
			PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 10u,
				PeriodicMessage = Volvo2015VEADensoFlashProtocol.msgStartBootDiagnosticSession.getPassThruMsg(CAN_FLAGS.CAN_EXTENDED)
			};
			instance.StartPeriodicMessage(periodicMessageParameters);
			for (int i = 0; i < 10000; i++)
			{
				instance.SendMessage(VolvoUDSFlashProtocol.msgResetDiagnosticSessionControlECMRaw, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: true, 100u);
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
			LifecycleLogger.Instance.WriteMessage("EL...");
			FlashBlockContainer item = new FlashBlockContainer
			{
				Size = 2097152u,
				StartAddress = 0u
			};
			List<FlashBlockContainer> list2 = new List<FlashBlockContainer> { item };
			LifecycleLogger.Instance.WriteMessage("R154...");
			internalReadECU_Helper(list2);
			byte[] array = new byte[5];
			if (list2[0].Data.Length != 2097152)
			{
				throw new Exception("Readout failed! Incorrect flash size received.");
			}
			Array.Copy(list2[0].Data, 32512, array, 0, array.Length);
			volvoUDSECUInfo.Pin = array;
			AddMessage("Readout Successful!");
			LifecycleLogger.Instance.WriteMessage("R155...");
			readoutContainer.FlashData = list2[0].Data;
			readoutContainer.RamData = new byte[4];
			readoutContainer.EcuInfo = volvoUDSECUInfo;
			WakeVehicleRaw();
			StopPeriodicTesterMessage();
			LifecycleLogger.Instance.WriteMessage("Completed...");
		}
		catch (Exception ex)
		{
			LifecycleLogger.Instance.WriteMessage(ex.Message);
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
		throw new Exception("Unguided flash not currently supported. Please contact Hilton Tuning.");
	}

	protected override bool ignitionCheck()
	{
		if (MessageBox.Show("Please place the car in ignition mode (key in the slot, long hold the start button with foot OFF brake. ALL lights on dash should illuminate including Check Engine Light). Once this has been completed, click OK.", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return false;
		}
		return true;
	}

	public override bool IsBruteForceSupported()
	{
		return true;
	}

	protected override void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e)
	{
		throw new Exception("Unguided flash not currently supported. Please contact Hilton Tuning.");
	}
}
