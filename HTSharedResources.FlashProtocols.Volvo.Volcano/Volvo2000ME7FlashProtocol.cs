using System;
using System.Collections.Generic;
using System.ComponentModel;
using HT.CC;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.DTCs;

namespace HTSharedResources.FlashProtocols.Volvo.Volcano;

public class Volvo2000ME7FlashProtocol : Volvo2004ME7FlashProtocol
{
	private readonly List<ModuleContainer> list_2 = new List<ModuleContainer>
	{
		new ModuleContainer
		{
			ModuleID = 18u,
			ModuleName = "Electronic Throttle Module",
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
			ModuleID = 122u,
			ModuleName = "Engine Control Module",
			ModuleIsOnHighSpeedBus = true
		}
	};

	public Volvo2000ME7FlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_250000;
	}

	public override BAUD_RATE GetCANMSBaud()
	{
		return BAUD_RATE.NULL;
	}

	protected override double FlashTime()
	{
		return 124.0;
	}

	protected override void internalResetECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		internalClearDTCsECU_Worker(null, null);
		base.IsDoneWithOperation = true;
	}

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			CANChannels = 1,
			ISO9141Channels = 1,
			RequireDiCEFunctionality = true
		};
	}

	public override bool Connect(bool slowTransmitMode = false)
	{
		SetSlowTransmitMode(slowTransmitMode);
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters busConnectionParameters = new BusConnectionParameters
		{
			ConnectionSpeed = vmethod_0(),
			Flags = GetMsgFlags(),
			Protocol = GetProtocolType()
		};
		BusConnectionParameters item = new BusConnectionParameters
		{
			ConnectionSpeed = BAUD_RATE.ISO9141_10400,
			Flags = CAN_FLAGS.ISO9141_K_LINE_ONLY,
			Protocol = PROTOCOL_TYPE.ISO9141
		};
		list.Add(busConnectionParameters);
		list.Add(item);
		if (instance.Connect(list))
		{
			List<FilterParameters> list2 = new List<FilterParameters>();
			FilterParameters filterParameters = new FilterParameters
			{
				FilterType = J2534Proxy.FILTER_TYPE.PASS_FILTER
			};
			byte[] array = new byte[4] { 0, 0, 0, 1 };
			byte[] array2 = new byte[4] { 0, 0, 0, 1 };
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)GetMsgFlags(),
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)GetMsgFlags(),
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
				uint[,] obj = new uint[3, 2]
				{
					{ 1u, 0u },
					{ 3u, 0u },
					{ 23u, 0u }
				};
				obj[0, 1] = (uint)busConnectionParameters.ConnectionSpeed;
				obj[2, 1] = 68u;
				uint[,] uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				uint_ = new uint[4, 2]
				{
					{ 22u, 0u },
					{ 25u, 60u },
					{ 14u, 600u },
					{ 12u, 0u }
				};
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				byte[] array3 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array4 = new byte[8] { 0, 0, 0, 1, 0, 169, 0, 0 };
				byte[] array5 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array6 = new byte[8] { 0, 0, 0, 1, 0, 169, 1, 0 };
				byte[] array7 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array8 = new byte[8] { 0, 0, 0, 1, 0, 169, 2, 0 };
				PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
				{
					ProtocolID = GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array3.CopyTo(pASSTHRU_MSG3.Data, 0);
				pASSTHRU_MSG3.DataSize = (uint)array3.Length;
				PASSTHRU_MSG pASSTHRU_MSG4 = new PASSTHRU_MSG
				{
					ProtocolID = GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array4.CopyTo(pASSTHRU_MSG4.Data, 0);
				pASSTHRU_MSG4.DataSize = (uint)array4.Length;
				PASSTHRU_MSG pASSTHRU_MSG5 = new PASSTHRU_MSG
				{
					ProtocolID = GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array5.CopyTo(pASSTHRU_MSG5.Data, 0);
				pASSTHRU_MSG5.DataSize = (uint)array5.Length;
				PASSTHRU_MSG pASSTHRU_MSG6 = new PASSTHRU_MSG
				{
					ProtocolID = GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array6.CopyTo(pASSTHRU_MSG6.Data, 0);
				pASSTHRU_MSG6.DataSize = (uint)array6.Length;
				PASSTHRU_MSG pASSTHRU_MSG7 = new PASSTHRU_MSG
				{
					ProtocolID = GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array7.CopyTo(pASSTHRU_MSG7.Data, 0);
				pASSTHRU_MSG7.DataSize = (uint)array7.Length;
				PASSTHRU_MSG pASSTHRU_MSG8 = new PASSTHRU_MSG
				{
					ProtocolID = GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array8.CopyTo(pASSTHRU_MSG8.Data, 0);
				pASSTHRU_MSG8.DataSize = (uint)array8.Length;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(0), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				uint_ = new uint[1, 2] { { 268435457u, 0u } };
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				byte[] array9 = new byte[6] { 132, 64, 19, 178, 240, 3 };
				PASSTHRU_MSG pASSTHRU_MSG9 = new PASSTHRU_MSG
				{
					RxStatus = 0u,
					Timestamp = 0u,
					ExtraDataIndex = 0u,
					ProtocolID = PROTOCOL_TYPE.ISO9141,
					TxFlags = 4096u
				};
				array9.CopyTo(pASSTHRU_MSG9.Data, 0);
				pASSTHRU_MSG9.DataSize = (uint)array9.Length;
				PeriodicMessageParameters periodicMessageParameters = new PeriodicMessageParameters
				{
					PeriodicMessage = pASSTHRU_MSG9,
					ChannelReference = instance.GetChannelReference(1),
					Interval = 2000u
				};
				instance.StartPeriodicMessage(periodicMessageParameters);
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

	protected override List<ModuleContainer> ModuleList()
	{
		return list_2;
	}
}
