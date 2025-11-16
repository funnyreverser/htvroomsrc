using System;
using System.Collections.Generic;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.FlashProtocols.Volvo.Volcano;

public static class VolvoVolcanoConnectionHelper
{
	public static bool Connect2004P2(this VolvoVolcanoFlashProtocol volvoVolcanoFlashProtocol_0)
	{
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		try
		{
			instance.Disconnect();
		}
		catch (Exception)
		{
		}
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters busConnectionParameters = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.vmethod_0(),
			Flags = volvoVolcanoFlashProtocol_0.GetMsgFlags(),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters busConnectionParameters2 = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.GetCANMSBaud(),
			Flags = (volvoVolcanoFlashProtocol_0.GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters item = new BusConnectionParameters
		{
			ConnectionSpeed = BAUD_RATE.ISO9141_10400,
			Flags = CAN_FLAGS.ISO9141_K_LINE_ONLY,
			Protocol = PROTOCOL_TYPE.ISO9141
		};
		list.Add(busConnectionParameters);
		list.Add(busConnectionParameters2);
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
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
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
				obj[0, 1] = (uint)busConnectionParameters2.ConnectionSpeed;
				obj[2, 1] = 68u;
				uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
				uint_ = new uint[4, 2]
				{
					{ 22u, 0u },
					{ 25u, 60u },
					{ 14u, 600u },
					{ 12u, 0u }
				};
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(2), uint_);
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				filterParameters.MaskMessage.TxFlags |= 536870912u;
				filterParameters.PatternMessage.TxFlags |= 536870912u;
				instance.ConfigFilter(instance.GetChannelReference(1), list2);
				byte[] array3 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array4 = new byte[8] { 0, 0, 0, 1, 0, 169, 0, 0 };
				byte[] array5 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array6 = new byte[8] { 0, 0, 0, 1, 0, 169, 1, 0 };
				byte[] array7 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array8 = new byte[8] { 0, 0, 0, 1, 0, 169, 2, 0 };
				PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array3.CopyTo(pASSTHRU_MSG3.Data, 0);
				pASSTHRU_MSG3.DataSize = (uint)array3.Length;
				PASSTHRU_MSG pASSTHRU_MSG4 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array4.CopyTo(pASSTHRU_MSG4.Data, 0);
				pASSTHRU_MSG4.DataSize = (uint)array4.Length;
				PASSTHRU_MSG pASSTHRU_MSG5 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array5.CopyTo(pASSTHRU_MSG5.Data, 0);
				pASSTHRU_MSG5.DataSize = (uint)array5.Length;
				PASSTHRU_MSG pASSTHRU_MSG6 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array6.CopyTo(pASSTHRU_MSG6.Data, 0);
				pASSTHRU_MSG6.DataSize = (uint)array6.Length;
				PASSTHRU_MSG pASSTHRU_MSG7 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array7.CopyTo(pASSTHRU_MSG7.Data, 0);
				pASSTHRU_MSG7.DataSize = (uint)array7.Length;
				PASSTHRU_MSG pASSTHRU_MSG8 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array8.CopyTo(pASSTHRU_MSG8.Data, 0);
				pASSTHRU_MSG8.DataSize = (uint)array8.Length;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(0), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				uint_ = new uint[1, 2] { { 268435457u, 0u } };
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				pASSTHRU_MSG3.TxFlags |= 536870912u;
				pASSTHRU_MSG4.TxFlags |= 536870912u;
				pASSTHRU_MSG5.TxFlags |= 536870912u;
				pASSTHRU_MSG6.TxFlags |= 536870912u;
				pASSTHRU_MSG7.TxFlags |= 536870912u;
				pASSTHRU_MSG8.TxFlags |= 536870912u;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(1), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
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
				PeriodicMessageParameters periodicMessageParameters_ = new PeriodicMessageParameters
				{
					PeriodicMessage = pASSTHRU_MSG9,
					ChannelReference = instance.GetChannelReference(2),
					Interval = 2000u
				};
				instance.StartPeriodicMessage(periodicMessageParameters_);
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

	public static bool Connect2004P2DENSOSWDL(this VolvoVolcanoFlashProtocol volvoVolcanoFlashProtocol_0)
	{
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		try
		{
			instance.Disconnect();
		}
		catch (Exception)
		{
		}
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters busConnectionParameters = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.vmethod_0(),
			Flags = volvoVolcanoFlashProtocol_0.GetMsgFlags(),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters busConnectionParameters2 = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.GetCANMSBaud(),
			Flags = (volvoVolcanoFlashProtocol_0.GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters item = new BusConnectionParameters
		{
			ConnectionSpeed = BAUD_RATE.ISO9141_10400,
			Flags = CAN_FLAGS.ISO9141_K_LINE_ONLY,
			Protocol = PROTOCOL_TYPE.ISO9141
		};
		list.Add(busConnectionParameters);
		list.Add(busConnectionParameters2);
		list.Add(item);
		if (instance.Connect(list))
		{
			List<FilterParameters> list2 = new List<FilterParameters>();
			FilterParameters filterParameters = new FilterParameters
			{
				FilterType = J2534Proxy.FILTER_TYPE.PASS_FILTER
			};
			byte[] array = new byte[4] { 0, 0, 0, 1 };
			byte[] array2 = new byte[4];
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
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
				obj[0, 1] = (uint)busConnectionParameters2.ConnectionSpeed;
				obj[2, 1] = 68u;
				uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
				uint_ = new uint[4, 2]
				{
					{ 22u, 0u },
					{ 25u, 60u },
					{ 14u, 600u },
					{ 12u, 0u }
				};
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(2), uint_);
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				filterParameters.MaskMessage.TxFlags |= 536870912u;
				filterParameters.PatternMessage.TxFlags |= 536870912u;
				instance.ConfigFilter(instance.GetChannelReference(1), list2);
				byte[] array3 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array4 = new byte[8] { 0, 0, 0, 1, 0, 169, 0, 0 };
				byte[] array5 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array6 = new byte[8] { 0, 0, 0, 1, 0, 169, 1, 0 };
				byte[] array7 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array8 = new byte[8] { 0, 0, 0, 1, 0, 169, 2, 0 };
				PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array3.CopyTo(pASSTHRU_MSG3.Data, 0);
				pASSTHRU_MSG3.DataSize = (uint)array3.Length;
				PASSTHRU_MSG pASSTHRU_MSG4 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array4.CopyTo(pASSTHRU_MSG4.Data, 0);
				pASSTHRU_MSG4.DataSize = (uint)array4.Length;
				PASSTHRU_MSG pASSTHRU_MSG5 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array5.CopyTo(pASSTHRU_MSG5.Data, 0);
				pASSTHRU_MSG5.DataSize = (uint)array5.Length;
				PASSTHRU_MSG pASSTHRU_MSG6 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array6.CopyTo(pASSTHRU_MSG6.Data, 0);
				pASSTHRU_MSG6.DataSize = (uint)array6.Length;
				PASSTHRU_MSG pASSTHRU_MSG7 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array7.CopyTo(pASSTHRU_MSG7.Data, 0);
				pASSTHRU_MSG7.DataSize = (uint)array7.Length;
				PASSTHRU_MSG pASSTHRU_MSG8 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array8.CopyTo(pASSTHRU_MSG8.Data, 0);
				pASSTHRU_MSG8.DataSize = (uint)array8.Length;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(0), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				uint_ = new uint[1, 2] { { 268435457u, 0u } };
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				pASSTHRU_MSG3.TxFlags |= 536870912u;
				pASSTHRU_MSG4.TxFlags |= 536870912u;
				pASSTHRU_MSG5.TxFlags |= 536870912u;
				pASSTHRU_MSG6.TxFlags |= 536870912u;
				pASSTHRU_MSG7.TxFlags |= 536870912u;
				pASSTHRU_MSG8.TxFlags |= 536870912u;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(1), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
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
				PeriodicMessageParameters periodicMessageParameters_ = new PeriodicMessageParameters
				{
					PeriodicMessage = pASSTHRU_MSG9,
					ChannelReference = instance.GetChannelReference(2),
					Interval = 2000u
				};
				instance.StartPeriodicMessage(periodicMessageParameters_);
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

	public static bool Connect2005P2(this VolvoVolcanoFlashProtocol volvoVolcanoFlashProtocol_0)
	{
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		try
		{
			instance.Disconnect();
		}
		catch (Exception)
		{
		}
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters busConnectionParameters = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.vmethod_0(),
			Flags = volvoVolcanoFlashProtocol_0.GetMsgFlags(),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters busConnectionParameters2 = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.GetCANMSBaud(),
			Flags = (volvoVolcanoFlashProtocol_0.GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		list.Add(busConnectionParameters);
		list.Add(busConnectionParameters2);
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
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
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
				obj[2, 1] = 80u;
				uint[,] uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				obj[0, 1] = (uint)busConnectionParameters2.ConnectionSpeed;
				obj[2, 1] = 68u;
				uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				filterParameters.MaskMessage.TxFlags |= 536870912u;
				filterParameters.PatternMessage.TxFlags |= 536870912u;
				instance.ConfigFilter(instance.GetChannelReference(1), list2);
				byte[] array3 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array4 = new byte[8] { 0, 0, 0, 1, 0, 169, 0, 0 };
				byte[] array5 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array6 = new byte[8] { 0, 0, 0, 1, 0, 169, 1, 0 };
				byte[] array7 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array8 = new byte[8] { 0, 0, 0, 1, 0, 169, 2, 0 };
				PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array3.CopyTo(pASSTHRU_MSG3.Data, 0);
				pASSTHRU_MSG3.DataSize = (uint)array3.Length;
				PASSTHRU_MSG pASSTHRU_MSG4 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array4.CopyTo(pASSTHRU_MSG4.Data, 0);
				pASSTHRU_MSG4.DataSize = (uint)array4.Length;
				PASSTHRU_MSG pASSTHRU_MSG5 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array5.CopyTo(pASSTHRU_MSG5.Data, 0);
				pASSTHRU_MSG5.DataSize = (uint)array5.Length;
				PASSTHRU_MSG pASSTHRU_MSG6 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array6.CopyTo(pASSTHRU_MSG6.Data, 0);
				pASSTHRU_MSG6.DataSize = (uint)array6.Length;
				PASSTHRU_MSG pASSTHRU_MSG7 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array7.CopyTo(pASSTHRU_MSG7.Data, 0);
				pASSTHRU_MSG7.DataSize = (uint)array7.Length;
				PASSTHRU_MSG pASSTHRU_MSG8 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array8.CopyTo(pASSTHRU_MSG8.Data, 0);
				pASSTHRU_MSG8.DataSize = (uint)array8.Length;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(0), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				uint_ = new uint[1, 2] { { 268435457u, 0u } };
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				pASSTHRU_MSG3.TxFlags |= 536870912u;
				pASSTHRU_MSG4.TxFlags |= 536870912u;
				pASSTHRU_MSG5.TxFlags |= 536870912u;
				pASSTHRU_MSG6.TxFlags |= 536870912u;
				pASSTHRU_MSG7.TxFlags |= 536870912u;
				pASSTHRU_MSG8.TxFlags |= 536870912u;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(1), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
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

	public static bool Connect2005P2DENSOSWDL(this VolvoVolcanoFlashProtocol volvoVolcanoFlashProtocol_0)
	{
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		try
		{
			instance.Disconnect();
		}
		catch (Exception)
		{
		}
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters busConnectionParameters = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.vmethod_0(),
			Flags = volvoVolcanoFlashProtocol_0.GetMsgFlags(),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters busConnectionParameters2 = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.GetCANMSBaud(),
			Flags = (volvoVolcanoFlashProtocol_0.GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		list.Add(busConnectionParameters);
		list.Add(busConnectionParameters2);
		if (instance.Connect(list))
		{
			List<FilterParameters> list2 = new List<FilterParameters>();
			FilterParameters filterParameters = new FilterParameters
			{
				FilterType = J2534Proxy.FILTER_TYPE.PASS_FILTER
			};
			byte[] array = new byte[4] { 0, 0, 0, 1 };
			byte[] array2 = new byte[4];
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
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
				obj[2, 1] = 80u;
				uint[,] uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				obj[0, 1] = (uint)busConnectionParameters2.ConnectionSpeed;
				obj[2, 1] = 68u;
				uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				filterParameters.MaskMessage.TxFlags |= 536870912u;
				filterParameters.PatternMessage.TxFlags |= 536870912u;
				instance.ConfigFilter(instance.GetChannelReference(1), list2);
				byte[] array3 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array4 = new byte[8] { 0, 0, 0, 1, 0, 169, 0, 0 };
				byte[] array5 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array6 = new byte[8] { 0, 0, 0, 1, 0, 169, 1, 0 };
				byte[] array7 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array8 = new byte[8] { 0, 0, 0, 1, 0, 169, 2, 0 };
				PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array3.CopyTo(pASSTHRU_MSG3.Data, 0);
				pASSTHRU_MSG3.DataSize = (uint)array3.Length;
				PASSTHRU_MSG pASSTHRU_MSG4 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array4.CopyTo(pASSTHRU_MSG4.Data, 0);
				pASSTHRU_MSG4.DataSize = (uint)array4.Length;
				PASSTHRU_MSG pASSTHRU_MSG5 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array5.CopyTo(pASSTHRU_MSG5.Data, 0);
				pASSTHRU_MSG5.DataSize = (uint)array5.Length;
				PASSTHRU_MSG pASSTHRU_MSG6 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array6.CopyTo(pASSTHRU_MSG6.Data, 0);
				pASSTHRU_MSG6.DataSize = (uint)array6.Length;
				PASSTHRU_MSG pASSTHRU_MSG7 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array7.CopyTo(pASSTHRU_MSG7.Data, 0);
				pASSTHRU_MSG7.DataSize = (uint)array7.Length;
				PASSTHRU_MSG pASSTHRU_MSG8 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array8.CopyTo(pASSTHRU_MSG8.Data, 0);
				pASSTHRU_MSG8.DataSize = (uint)array8.Length;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(0), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				uint_ = new uint[1, 2] { { 268435457u, 0u } };
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				pASSTHRU_MSG3.TxFlags |= 536870912u;
				pASSTHRU_MSG4.TxFlags |= 536870912u;
				pASSTHRU_MSG5.TxFlags |= 536870912u;
				pASSTHRU_MSG6.TxFlags |= 536870912u;
				pASSTHRU_MSG7.TxFlags |= 536870912u;
				pASSTHRU_MSG8.TxFlags |= 536870912u;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(1), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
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

	public static bool Connect2006P1(this VolvoVolcanoFlashProtocol volvoVolcanoFlashProtocol_0)
	{
		bool result = true;
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		try
		{
			instance.Disconnect();
		}
		catch (Exception)
		{
		}
		List<BusConnectionParameters> list = new List<BusConnectionParameters>();
		BusConnectionParameters busConnectionParameters = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.vmethod_0(),
			Flags = volvoVolcanoFlashProtocol_0.GetMsgFlags(),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		BusConnectionParameters busConnectionParameters2 = new BusConnectionParameters
		{
			ConnectionSpeed = volvoVolcanoFlashProtocol_0.GetCANMSBaud(),
			Flags = (volvoVolcanoFlashProtocol_0.GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN),
			Protocol = volvoVolcanoFlashProtocol_0.GetProtocolType()
		};
		list.Add(busConnectionParameters);
		list.Add(busConnectionParameters2);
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
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
				RxStatus = 0u,
				TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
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
				obj[2, 1] = 80u;
				uint[,] uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				obj[0, 1] = (uint)busConnectionParameters2.ConnectionSpeed;
				obj[2, 1] = 60u;
				uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				filterParameters.MaskMessage.TxFlags |= 536870912u;
				filterParameters.PatternMessage.TxFlags |= 536870912u;
				instance.ConfigFilter(instance.GetChannelReference(1), list2);
				byte[] array3 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array4 = new byte[8] { 0, 0, 0, 1, 0, 169, 0, 0 };
				byte[] array5 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array6 = new byte[8] { 0, 0, 0, 1, 0, 169, 1, 0 };
				byte[] array7 = new byte[8] { 0, 0, 0, 1, 0, 255, 255, 0 };
				byte[] array8 = new byte[8] { 0, 0, 0, 1, 0, 169, 2, 0 };
				PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array3.CopyTo(pASSTHRU_MSG3.Data, 0);
				pASSTHRU_MSG3.DataSize = (uint)array3.Length;
				PASSTHRU_MSG pASSTHRU_MSG4 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array4.CopyTo(pASSTHRU_MSG4.Data, 0);
				pASSTHRU_MSG4.DataSize = (uint)array4.Length;
				PASSTHRU_MSG pASSTHRU_MSG5 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array5.CopyTo(pASSTHRU_MSG5.Data, 0);
				pASSTHRU_MSG5.DataSize = (uint)array5.Length;
				PASSTHRU_MSG pASSTHRU_MSG6 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array6.CopyTo(pASSTHRU_MSG6.Data, 0);
				pASSTHRU_MSG6.DataSize = (uint)array6.Length;
				PASSTHRU_MSG pASSTHRU_MSG7 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array7.CopyTo(pASSTHRU_MSG7.Data, 0);
				pASSTHRU_MSG7.DataSize = (uint)array7.Length;
				PASSTHRU_MSG pASSTHRU_MSG8 = new PASSTHRU_MSG
				{
					ProtocolID = volvoVolcanoFlashProtocol_0.GetProtocolType(),
					RxStatus = 0u,
					TxFlags = (uint)volvoVolcanoFlashProtocol_0.GetMsgFlags(),
					Timestamp = 0u,
					ExtraDataIndex = 0u
				};
				array8.CopyTo(pASSTHRU_MSG8.Data, 0);
				pASSTHRU_MSG8.DataSize = (uint)array8.Length;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(0), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				uint_ = new uint[1, 2] { { 268435457u, 0u } };
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				pASSTHRU_MSG3.TxFlags |= 536870912u;
				pASSTHRU_MSG4.TxFlags |= 536870912u;
				pASSTHRU_MSG5.TxFlags |= 536870912u;
				pASSTHRU_MSG6.TxFlags |= 536870912u;
				pASSTHRU_MSG7.TxFlags |= 536870912u;
				pASSTHRU_MSG8.TxFlags |= 536870912u;
				instance.PassThruIoctl_CreateXonXoffFilter(instance.GetChannelReference(1), pASSTHRU_MSG3, pASSTHRU_MSG4, pASSTHRU_MSG5, pASSTHRU_MSG6, pASSTHRU_MSG7, pASSTHRU_MSG8);
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(1), uint_);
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
}
