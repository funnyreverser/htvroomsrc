using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Text;
using System.Windows.Forms;
using HT.CC;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.Exceptions;

namespace HTSharedResources.FlashProtocols.Volvo.UDS;

public abstract class VolvoUDSFlashProtocol : IFlashProtocol
{
	private PeriodicMessageParameters periodicMessageParameters_0;

	private PeriodicMessageParameters periodicMessageParameters_1;

	private byte[] byte_0;

	private static readonly CANPacket canpacket_0;

	private static readonly CANPacket canpacket_1;

	private static readonly CANPacket canpacket_2;

	public static readonly CANPacket msgResetDiagnosticSessionControlECMRaw;

	public static readonly CANPacket canpacket_3;

	public static readonly CANPacket msgGetECMSIGCFGNumber;

	public static readonly CANPacket canpacket_4;

	public static readonly CANPacket msgGetECMHardwareNumber;

	public static readonly CANPacket msgStartDiagSessionConfig;

	public static readonly CANPacket msgResetECUISO;

	public static readonly CANPacket msgStartProgSession;

	public static readonly CANPacket msgResetProgSession;

	public static readonly CANPacket msgECMRequestSeed;

	public static readonly CANPacket msgECMSendSeedTemplate;

	public static readonly CANPacket canpacket_5;

	public static readonly CANPacket canpacket_6;

	public static readonly CANPacket canpacket_7;

	protected virtual int ModuleAddress()
	{
		return 2016;
	}

	protected int ModuleResponseAddress()
	{
		return ModuleAddress() | 8;
	}

	public VolvoUDSFlashProtocol(UserLicense userLicense_0)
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

	public override bool Connect(bool slowTransmitMode = false)
	{
		SetSlowTransmitMode(slowTransmitMode);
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
			ConnectionSpeed = vmethod_0(),
			Flags = CAN_FLAGS.CAN_ISO15765,
			Protocol = PROTOCOL_TYPE.ISO15765
		};
		list.Add(busConnectionParameters);
		BusConnectionParameters item = new BusConnectionParameters
		{
			ConnectionSpeed = BAUD_RATE.CAN_125000,
			Flags = (CAN_FLAGS)536870976u,
			Protocol = PROTOCOL_TYPE.ISO15765
		};
		list.Add(item);
		if (instance.Connect(list))
		{
			byte[] array = new byte[4] { 31, 255, 255, 0 };
			byte[] array2 = new byte[4] { 0, 0, 7, 0 };
			byte[] array3 = new byte[4];
			Array.Copy(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(ModuleAddress())), array3, array3.Length);
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = busConnectionParameters.Protocol,
				RxStatus = 0u,
				TxFlags = 64u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = busConnectionParameters.Protocol,
				RxStatus = 0u,
				TxFlags = 64u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array2.CopyTo(pASSTHRU_MSG2.Data, 0);
			pASSTHRU_MSG2.DataSize = (uint)array2.Length;
			PASSTHRU_MSG pASSTHRU_MSG3 = new PASSTHRU_MSG
			{
				ProtocolID = busConnectionParameters.Protocol,
				RxStatus = 0u,
				TxFlags = 64u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array3.CopyTo(pASSTHRU_MSG3.Data, 0);
			pASSTHRU_MSG3.DataSize = (uint)array3.Length;
			List<FilterParameters> list2 = new List<FilterParameters>();
			FilterParameters item2 = new FilterParameters
			{
				FilterType = J2534Proxy.FILTER_TYPE.FLOW_CONTROL_FILTER,
				MaskMessage = pASSTHRU_MSG,
				PatternMessage = pASSTHRU_MSG2,
				FlowMessage = pASSTHRU_MSG3
			};
			list2.Add(item2);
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

	protected bool ConnectSWDLRead()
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
			ConnectionSpeed = vmethod_0(),
			Flags = GetMsgFlags(),
			Protocol = GetProtocolType()
		};
		list.Add(busConnectionParameters);
		BusConnectionParameters busConnectionParameters2 = new BusConnectionParameters
		{
			ConnectionSpeed = BAUD_RATE.CAN_125000,
			Flags = (GetMsgFlags() | CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN),
			Protocol = GetProtocolType()
		};
		list.Add(busConnectionParameters2);
		if (instance.Connect(list))
		{
			byte[] array = new byte[4] { 31, 255, 30, 30 };
			byte[] array2 = new byte[4] { 31, 234, 16, 16 };
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = GetProtocolType(),
				RxStatus = 0u,
				TxFlags = 320u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array.CopyTo(pASSTHRU_MSG.Data, 0);
			pASSTHRU_MSG.DataSize = (uint)array.Length;
			PASSTHRU_MSG pASSTHRU_MSG2 = new PASSTHRU_MSG
			{
				ProtocolID = GetProtocolType(),
				RxStatus = 0u,
				TxFlags = 320u,
				Timestamp = 0u,
				ExtraDataIndex = 0u
			};
			array2.CopyTo(pASSTHRU_MSG2.Data, 0);
			pASSTHRU_MSG2.DataSize = (uint)array2.Length;
			List<FilterParameters> list2 = new List<FilterParameters>();
			FilterParameters item = new FilterParameters
			{
				FilterType = J2534Proxy.FILTER_TYPE.PASS_FILTER,
				MaskMessage = pASSTHRU_MSG,
				PatternMessage = pASSTHRU_MSG2
			};
			list2.Add(item);
			try
			{
				instance.ConfigFilter(instance.GetChannelReference(0), list2);
				uint[,] obj = new uint[2, 2]
				{
					{ 23u, 68u },
					{
						1u,
						(uint)busConnectionParameters.ConnectionSpeed
					}
				};
				uint[,] uint_ = obj;
				instance.PassThruIoctl_SET_CONFIG(instance.GetChannelReference(0), uint_);
				obj[0, 0] = 23u;
				obj[0, 1] = 68u;
				obj[1, 0] = 1u;
				obj[1, 1] = (uint)busConnectionParameters2.ConnectionSpeed;
				uint_ = obj;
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

	protected void SilenceVehicleRaw()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (!instance.IsConnected())
		{
			ConnectSWDLRead();
		}
		for (int i = 0; i < 5000; i++)
		{
			instance.SendMessage(canpacket_1, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: false, 10u);
			instance.SendMessage(canpacket_1, instance.GetChannelReference(1), CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN, bool_1: false, 10u);
		}
	}

	protected void WakeVehicleRaw()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (!instance.IsConnected())
		{
			ConnectSWDLRead();
		}
		instance.SendMessage(canpacket_2, instance.GetChannelReference(0), CAN_FLAGS.CAN_NOT_EXTENDED, bool_1: true, 100u);
		instance.SendMessage(canpacket_2, instance.GetChannelReference(1), CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN, bool_1: true, 100u);
	}

	protected void SilenceVehicle()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (!instance.IsConnected())
		{
			Connect();
		}
		for (int i = 0; i < 5000; i++)
		{
			instance.SendMessage(msgStartProgSession, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, bool_1: false, 10u);
			instance.SendMessage(msgStartProgSession, instance.GetChannelReference(1), (CAN_FLAGS)536870976u, bool_1: false, 10u);
		}
	}

	protected void WakeVehicle()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (!instance.IsConnected())
		{
			Connect();
		}
		instance.SendMessage(msgResetProgSession, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, bool_1: true, 100u);
		instance.SendMessage(msgResetProgSession, instance.GetChannelReference(1), (CAN_FLAGS)536870976u, bool_1: true, 100u);
	}

	protected void StartPeriodicTesterMessageRaw(bool bool_2 = true)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (!instance.IsConnected())
		{
			ConnectSWDLRead();
		}
		if (periodicMessageParameters_0 == null)
		{
			periodicMessageParameters_0 = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 2000u,
				PeriodicMessage = canpacket_0.getPassThruMsg(CAN_FLAGS.CAN_NOT_EXTENDED)
			};
			instance.StartPeriodicMessage(periodicMessageParameters_0);
		}
		if (!bool_2 && periodicMessageParameters_1 == null)
		{
			periodicMessageParameters_1 = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 2000u,
				PeriodicMessage = canpacket_0.getPassThruMsg(CAN_FLAGS.PHYSICAL_CHANNEL_CAN_MS_PIN)
			};
			instance.StartPeriodicMessage(periodicMessageParameters_1);
		}
	}

	protected void StartPeriodicTesterMessageISO(bool bool_2 = true)
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (!instance.IsConnected())
		{
			Connect();
		}
		if (periodicMessageParameters_0 == null)
		{
			periodicMessageParameters_0 = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(0),
				Interval = 2000u,
				PeriodicMessage = canpacket_7.getPassThruMsg(CAN_FLAGS.CAN_ISO15765)
			};
			instance.StartPeriodicMessage(periodicMessageParameters_0);
		}
		if (!bool_2 && periodicMessageParameters_1 == null)
		{
			periodicMessageParameters_1 = new PeriodicMessageParameters
			{
				ChannelReference = instance.GetChannelReference(1),
				Interval = 2000u,
				PeriodicMessage = canpacket_7.getPassThruMsg((CAN_FLAGS)536870976u)
			};
			instance.StartPeriodicMessage(periodicMessageParameters_1);
		}
	}

	protected void StopPeriodicTesterMessage()
	{
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		if (periodicMessageParameters_0 != null)
		{
			try
			{
				instance.StopPeriodicMessage(periodicMessageParameters_0);
			}
			catch (Exception)
			{
			}
		}
		if (periodicMessageParameters_1 != null)
		{
			try
			{
				instance.StopPeriodicMessage(periodicMessageParameters_1);
			}
			catch (Exception)
			{
			}
		}
		periodicMessageParameters_0 = null;
		periodicMessageParameters_1 = null;
	}

	protected VolvoUDSECUInfo ReadUDSECUInfo()
	{
		VolvoUDSECUInfo volvoUDSECUInfo = new VolvoUDSECUInfo();
		DiCEJ2534 instance = DiCEJ2534.GetInstance();
		StartPeriodicTesterMessageISO();
		List<CANPacket> list = instance.SendMessageReadAddressResponse(canpacket_5, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, 2024u, 2, 1000u);
		if (list != null && list.Count > 1)
		{
			byte[] array = new byte[list[1].data.Length - 7];
			Array.Copy(list[1].data, 7, array, 0, array.Length);
			volvoUDSECUInfo.VIN = VolvoVINFormat.FindVINInString(Encoding.ASCII.GetString(array));
		}
		CANPacket cANPacket = new CANPacket(msgGetECMHardwareNumber);
		cANPacket.SetEID(ModuleAddress());
		CANPacket cANPacket2 = new CANPacket(canpacket_4);
		cANPacket2.SetEID(ModuleAddress());
		CANPacket cANPacket3 = new CANPacket(msgGetECMSIGCFGNumber);
		cANPacket3.SetEID(ModuleAddress());
		CANPacket cANPacket4 = new CANPacket(canpacket_3);
		cANPacket4.SetEID(ModuleAddress());
		list = instance.SendMessageReadAddressResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, (uint)ModuleResponseAddress(), 2, 1000u);
		if (list != null && list.Count > 1)
		{
			byte[] array2 = new byte[list[1].data.Length - 7];
			Array.Copy(list[1].data, 7, array2, 0, array2.Length);
			volvoUDSECUInfo.HardwareNumber = HTUtils.GetValidStringWithSpaces(Encoding.ASCII.GetString(array2));
		}
		list = instance.SendMessageReadAddressResponse(cANPacket2, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, (uint)ModuleResponseAddress(), 2, 1000u);
		if (list != null && list.Count > 1)
		{
			byte[] array3 = new byte[list[1].data.Length - 7];
			Array.Copy(list[1].data, 7, array3, 0, array3.Length);
			volvoUDSECUInfo.BootNumber = HTUtils.GetValidStringWithSpaces(Encoding.ASCII.GetString(array3));
		}
		list = instance.SendMessageReadAddressResponse(cANPacket3, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, (uint)ModuleResponseAddress(), 2, 1000u);
		if (list != null && list.Count > 1)
		{
			byte[] array4 = new byte[list[1].data.Length - 7];
			Array.Copy(list[1].data, 7, array4, 0, array4.Length);
			volvoUDSECUInfo.SIGCFGNumber = HTUtils.GetValidStringWithSpaces(Encoding.ASCII.GetString(array4));
		}
		list = instance.SendMessageReadAddressResponse(cANPacket4, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, (uint)ModuleResponseAddress(), 2, 1000u);
		if (list != null && list.Count > 1)
		{
			byte[] array5 = new byte[list[1].data.Length - 7];
			Array.Copy(list[1].data, 7, array5, 0, array5.Length);
			volvoUDSECUInfo.EXENumber = HTUtils.GetValidStringWithSpaces(Encoding.ASCII.GetString(array5));
		}
		StopPeriodicTesterMessage();
		return volvoUDSECUInfo;
	}

	protected override void internalBruteForceECU_Worker(object sender, DoWorkEventArgs e)
	{
		ClearMessages();
		AddMessage("Beginning read...");
		VolvoUDSECUInfo volvoUDSECUInfo = ReadUDSECUInfo();
		Connect();
		try
		{
			if (MessageBox.Show("This process will take several hours. Please make sure there is a strong enough battery charger connected to the battery that will keep the voltage on the car high enough during the operation. This can take up to 24 hours, but the operation usually completes in 8 hours or fewer.", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
			{
				throw new UserOperationAbortedException();
			}
			AddMessage("Connecting to ECU...");
			AddMessage("The vehicle will appear to turn off. Please do NOT touch the start button or remove the key.");
			StartPeriodicTesterMessageISO();
			SilenceVehicle();
			if (processSeedKeyInternal(0))
			{
				throw new MessageNotReceivedException();
			}
			int num = 8388608;
			for (int i = 0; i < num; i++)
			{
				if (processSeedKeyInternal(num + i, i) || processSeedKeyInternal(num - i))
				{
					if (byte_0 != null)
					{
						volvoUDSECUInfo.Pin = byte_0;
						break;
					}
					throw new Exception("Unable to determine pin code.");
				}
			}
			StopPeriodicTesterMessage();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			volvoUDSECUInfo = null;
		}
		finally
		{
			WakeVehicle();
		}
		e.Result = volvoUDSECUInfo;
	}

	protected bool processSeedKeyInternal(int int_1, int int_2 = 0)
	{
		try
		{
			DiCEJ2534 instance = DiCEJ2534.GetInstance();
			List<CANPacket> list = new List<CANPacket>();
			int num = 0;
			do
			{
				CANPacket cANPacket = new CANPacket(msgECMRequestSeed);
				cANPacket.SetEID(ModuleAddress());
				if (num++ > 0)
				{
					Console.Write(".");
				}
				list = instance.SendMessageReadResponse(cANPacket, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, 1, 500u);
			}
			while (list.Count >= 1 && list[0].data.Length < 8);
			byte[] array = new byte[3];
			Array.Copy(list[0].data, 6, array, 0, 3);
			byte[] array2 = new byte[5]
			{
				85,
				71,
				(byte)((int_1 >> 16) & 0xFF),
				(byte)((int_1 >> 8) & 0xFF),
				(byte)(int_1 & 0xFF)
			};
			byte[] array3 = Eese.Calculate(array2, array);
			CANPacket cANPacket2 = new CANPacket(msgECMSendSeedTemplate);
			cANPacket2.SetEID(ModuleAddress());
			cANPacket2.data[6] = array3[0];
			cANPacket2.data[7] = array3[1];
			cANPacket2.data[8] = array3[2];
			CANPacket cANPacket3 = instance.SendMessageReadResponse(cANPacket2, instance.GetChannelReference(0), CAN_FLAGS.CAN_ISO15765, 1, 500u)[0];
			if (int_1 % 256 == 0)
			{
				Console.WriteLine("{0:X}", int_1);
				if (int_2 != 0)
				{
					ClearMessages();
					AddMessage("Percent Complete: " + ((double)int_2 / 8388608.0).ToString("P", CultureInfo.InvariantCulture));
				}
			}
			if (cANPacket3.data[4] == 103 && cANPacket3.data[5] == 2)
			{
				byte_0 = array2;
				Console.WriteLine("Pin code: " + BitConverter.ToString(array2).Replace("-", ""));
				return true;
			}
		}
		catch
		{
			AddMessage("Error occurred.");
		}
		return false;
	}

	protected override void internalBruteForceECU_Completed(object sender, RunWorkerCompletedEventArgs e)
	{
		if (e.Result is VolvoUDSECUInfo volvoUDSECUInfo && userLicense != null)
		{
			AddMessage("Uploading Info...");
			LifecycleLogger.Instance.WriteMessage(Convert.ToBase64String(volvoUDSECUInfo.Pin));
			WebInt.smethod_1(WebInt.GetOriVBFExt(userLicense, new Tune
			{
				TuneName = "Ori",
				ModuleType = "ECM"
			}, volvoUDSECUInfo));
			AddMessage("PIN retrieval completed!");
		}
		else
		{
			AddMessage("PIN read failed! Please turn the car off, disconnect the negative terminal to the battery.");
			AddMessage("Let it sit for 30 seconds, reconnect it, reset the key, and try again.");
		}
		base.IsDoneWithOperation = true;
	}

	static VolvoUDSFlashProtocol()
	{
		canpacket_0 = new CANPacket(new byte[8] { 2, 62, 128, 0, 0, 0, 0, 0 }, 2015, PROTOCOL_TYPE.CAN);
		canpacket_1 = new CANPacket(new byte[8] { 2, 16, 130, 0, 0, 0, 0, 0 }, 2015, PROTOCOL_TYPE.CAN);
		canpacket_2 = new CANPacket(new byte[8] { 2, 17, 129, 0, 0, 0, 0, 0 }, 2015, PROTOCOL_TYPE.CAN);
		msgResetDiagnosticSessionControlECMRaw = new CANPacket(new byte[8] { 2, 17, 129, 0, 0, 0, 0, 0 }, 2016, PROTOCOL_TYPE.CAN);
		canpacket_3 = new CANPacket(new byte[3] { 34, 241, 165 }, 2016, PROTOCOL_TYPE.ISO15765);
		msgGetECMSIGCFGNumber = new CANPacket(new byte[3] { 34, 241, 161 }, 2016, PROTOCOL_TYPE.ISO15765);
		canpacket_4 = new CANPacket(new byte[3] { 34, 241, 175 }, 2016, PROTOCOL_TYPE.ISO15765);
		msgGetECMHardwareNumber = new CANPacket(new byte[3] { 34, 241, 163 }, 2017, PROTOCOL_TYPE.ISO15765);
		msgStartDiagSessionConfig = new CANPacket(new byte[2] { 16, 1 }, 2016, PROTOCOL_TYPE.ISO15765);
		msgResetECUISO = new CANPacket(new byte[2] { 17, 2 }, 2016, PROTOCOL_TYPE.ISO15765);
		msgStartProgSession = new CANPacket(new byte[2] { 16, 130 }, 2015, PROTOCOL_TYPE.ISO15765);
		msgResetProgSession = new CANPacket(new byte[2] { 17, 129 }, 2015, PROTOCOL_TYPE.ISO15765);
		msgECMRequestSeed = new CANPacket(new byte[2] { 39, 1 }, 2016, PROTOCOL_TYPE.ISO15765);
		msgECMSendSeedTemplate = new CANPacket(new byte[5] { 39, 2, 0, 0, 0 }, 2016, PROTOCOL_TYPE.ISO15765);
		canpacket_5 = new CANPacket(new byte[3] { 34, 248, 2 }, 2016, PROTOCOL_TYPE.ISO15765);
		canpacket_6 = new CANPacket(new byte[3] { 34, 241, 144 }, 1830, PROTOCOL_TYPE.ISO15765);
		canpacket_7 = new CANPacket(new byte[2] { 62, 128 }, 2015, PROTOCOL_TYPE.ISO15765);
	}
}
