#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace HTSharedResources.CommTools.J2534;

public class J2534Proxy : IDisposable
{
	public enum FILTER_TYPE : uint
	{
		PASS_FILTER = 1u,
		BLOCK_FILTER,
		FLOW_CONTROL_FILTER
	}

	public enum IOCTL_TYPE : uint
	{
		GET_CONFIG = 1u,
		SET_CONFIG = 2u,
		READ_VBATT = 3u,
		FIVE_BAUD_INIT = 4u,
		FAST_INIT = 5u,
		CLEAR_TX_BUFFER = 7u,
		CLEAR_RX_BUFFER = 8u,
		CLEAR_PERIODIC_MSGS = 9u,
		CLEAR_MSG_FILTERS = 10u,
		CLEAR_FUNCT_MSG_LOOKUP_TABLE = 11u,
		ADD_TO_FUNCT_MSG_LOOKUP_TABLE = 12u,
		DELETE_FROM_FUNCT_MSG_LOOKUP_TABLE = 13u,
		READ_PROG_VOLTAGE = 14u,
		GET_DEVICE_INFO = 32780u,
		GET_PROTOCOL_INFO = 32781u,
		TEST_CARB_PLUG_CONNECTED = 268435457u,
		TEST_EEPROM = 268435458u,
		TEST_FLASH_INTERNAL = 268435459u,
		TEST_FLASH_EXTERNAL = 268435460u,
		TEST_RAM_INTERNAL = 268435461u,
		TEST_RAM_EXTERNAL = 268435462u,
		TEST_LED = 268435463u,
		TEST_PC_BT_LOOPBACK = 268435464u,
		TEST_K_PIN7_TO_L_LOOPBACK = 268435465u,
		TEST_K_PIN11_TO_L_LOOPBACK = 268435466u,
		TEST_L_TO_K_PIN7_LOOPBACK = 268435467u,
		TEST_L_TO_K_PIN11_LOOPBACK = 268435468u,
		TEST_CAN_MS_CAN_HS_LOOPBACK = 268435469u,
		TEST_CAN_HS_CAN_MS_LOOPBACK = 268435470u,
		CAN_XON_FILTER = 536870913u,
		CAN_XON_FILTER_ACTIVE = 536870914u,
		CLEAR_LOG_FILE = 268439555u,
		LOGGING_ACTIVE = 268439556u,
		WARRANTY_CLOCK_GET = 268439553u,
		GET_HW_VERSION = 268439554u
	}

	public class IOCTL_CONFIG_TYPE
	{
		public const uint DATA_RATE = 1u;

		public const uint LOOPBACK = 3u;

		public const uint PARITY = 22u;

		public const uint BIT_SAMPLE_POINT = 23u;

		public const uint ISO15765_BS = 30u;

		public const uint ISO15765_STMIN = 31u;

		public const uint ISO15765_SWDL_FABRICATE = 268435458u;

		public const uint P1_MIN = 6u;

		public const uint P1_MAX = 7u;

		public const uint P2_MIN = 8u;

		public const uint P2_MAX = 9u;

		public const uint P3_MIN = 10u;

		public const uint P3_MAX = 11u;

		public const uint P4_MIN = 12u;

		public const uint P4_MAX = 13u;

		public const uint W0 = 25u;

		public const uint W1 = 14u;

		public const uint W2 = 15u;

		public const uint W3 = 16u;

		public const uint W4 = 17u;

		public const uint W5 = 18u;

		public const uint J1962_PINS = 32769u;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class S_TEST_RESULT
	{
		public uint testOk;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class S_TEST_BAUDRATE
	{
		public TEST_BAUDRATE baudRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class S_XON_XOFF_FILTER
	{
		public PASSTHRU_MSG xonMask;

		public PASSTHRU_MSG xonPattern;

		public PASSTHRU_MSG xoffMask;

		public PASSTHRU_MSG xoffPattern;

		public PASSTHRU_MSG errorMask;

		public PASSTHRU_MSG errorPattern;

		public S_XON_XOFF_FILTER(PASSTHRU_MSG passthru_MSG_0, PASSTHRU_MSG passthru_MSG_1, PASSTHRU_MSG passthru_MSG_2, PASSTHRU_MSG passthru_MSG_3, PASSTHRU_MSG passthru_MSG_4, PASSTHRU_MSG passthru_MSG_5)
		{
			xonMask = passthru_MSG_0;
			xonPattern = passthru_MSG_1;
			xoffMask = passthru_MSG_2;
			xoffPattern = passthru_MSG_3;
			errorMask = passthru_MSG_4;
			errorPattern = passthru_MSG_5;
		}
	}

	private class Class2
	{
		public J2534Delegates.PassThruOpen passThruOpen_0;

		public J2534Delegates.PassThruClose passThruClose_0;

		public J2534Delegates.PassThruConnect passThruConnect_0;

		public J2534Delegates.PassThruDisconnect passThruDisconnect_0;

		public J2534Delegates.PassThruReadVersion passThruReadVersion_0;

		public J2534Delegates.PassThruGetLastError passThruGetLastError_0;

		public J2534Delegates.PassThruReadMsgs passThruReadMsgs_0;

		public J2534Delegates.PassThruWriteMsgs passThruWriteMsgs_0;

		public J2534Delegates.PassThruStartPeriodicMsg passThruStartPeriodicMsg_0;

		public J2534Delegates.PassThruStopPeriodicMsg passThruStopPeriodicMsg_0;

		public J2534Delegates.PassThruStartMsgFilter passThruStartMsgFilter_0;

		public J2534Delegates.PassThruStartMsgFilterFlowControl passThruStartMsgFilterFlowControl_0;

		public J2534Delegates.PassThruStopMsgFilter passThruStopMsgFilter_0;

		public J2534Delegates.PassThruIoctl_1 passThruIoctl_1_0;

		public J2534Delegates.PassThruIoctl_2 passThruIoctl_2_0;

		public J2534Delegates.PassThruIoctl_3 passThruIoctl_3_0;

		public J2534Delegates.PassThruIoctl_4 passThruIoctl_4_0;

		public J2534Delegates.PassThruIoctl_5 passThruIoctl_5_0;

		public J2534Delegates.PassThruIoctl_ControlLed passThruIoctl_ControlLed_0;

		public J2534Delegates.PassThruIoctl_CreateXonXoffFilter passThruIoctl_CreateXonXoffFilter_0;
	}

	private interface Interface0
	{
		[SpecialName]
		int imethod_0();

		IntPtr imethod_1(IntPtr intptr_0);

		IntPtr imethod_2(IntPtr intptr_0);
	}

	private abstract class Class3
	{
		protected List<Interface0> list_0 = new List<Interface0>();

		private readonly int int_0 = 4 + IntPtr.Size;

		public virtual IntPtr vmethod_0()
		{
			IntPtr intPtr = method_0();
			IntPtr intPtr2 = new IntPtr(intPtr.ToInt32() + int_0);
			Marshal.WriteInt32(intPtr, 0, list_0.Count);
			Marshal.WriteIntPtr(intPtr, 4, intPtr2);
			for (int i = 0; i < list_0.Count; i++)
			{
				intPtr2 = list_0[i].imethod_1(intPtr2);
			}
			return intPtr;
		}

		private IntPtr method_0()
		{
			int num = int_0;
			for (int i = 0; i < list_0.Count; i++)
			{
				num += list_0[i].imethod_0();
			}
			return Marshal.AllocCoTaskMem(num);
		}

		public virtual void vmethod_1(IntPtr intptr_0)
		{
			IntPtr intptr_1 = new IntPtr(intptr_0.ToInt32() + int_0);
			for (int i = 0; i < list_0.Count; i++)
			{
				intptr_1 = list_0[i].imethod_2(intptr_1);
			}
		}
	}

	private class Class5 : Interface0
	{
		public uint uint_0;

		public uint uint_1;

		[SpecialName]
		public int imethod_0()
		{
			return 8;
		}

		public Class5(uint uint_2, uint uint_3)
		{
			uint_0 = uint_2;
			uint_1 = uint_3;
		}

		public IntPtr imethod_1(IntPtr intptr_0)
		{
			Marshal.WriteInt32(intptr_0, 0, (int)uint_0);
			Marshal.WriteInt32(intptr_0, 4, (int)uint_1);
			return new IntPtr(intptr_0.ToInt32() + imethod_0());
		}

		public IntPtr imethod_2(IntPtr intptr_0)
		{
			uint_0 = (uint)Marshal.ReadInt32(intptr_0, 0);
			uint_1 = (uint)Marshal.ReadInt32(intptr_0, 4);
			return new IntPtr(intptr_0.ToInt32() + imethod_0());
		}
	}

	private class Class4 : Class3
	{
		private readonly uint[,] uint_0;

		public Class4(uint[,] uint_1)
		{
			uint_0 = uint_1;
			for (int i = 0; i < uint_0.GetLength(0); i++)
			{
				uint uint_2 = uint_0[i, 0];
				uint uint_3 = uint_0[i, 1];
				list_0.Add(new Class5(uint_2, uint_3));
			}
		}

		public override void vmethod_1(IntPtr intptr_0)
		{
			base.vmethod_1(intptr_0);
			for (int i = 0; i < list_0.Count; i++)
			{
				Class5 @class = list_0[i] as Class5;
				uint_0[i, 0] = @class.uint_0;
				uint_0[i, 1] = @class.uint_1;
			}
		}
	}

	[DefaultMember("Item")]
	private class Class6
	{
		private readonly byte[] byte_0;

		private readonly int int_0 = 4 + IntPtr.Size;

		[SpecialName]
		public byte method_0(int int_1)
		{
			return byte_0[int_1];
		}

		[SpecialName]
		public void method_1(int int_1, byte byte_1)
		{
			byte_0[int_1] = byte_1;
		}

		public Class6(int int_1)
		{
			byte_0 = new byte[int_1];
		}

		public IntPtr method_2()
		{
			IntPtr intPtr = Marshal.AllocCoTaskMem(int_0 + byte_0.Length);
			IntPtr intPtr2 = new IntPtr(intPtr.ToInt32() + int_0);
			Marshal.WriteInt32(intPtr, 0, byte_0.Length);
			Marshal.WriteIntPtr(intPtr, 4, intPtr2);
			for (int i = 0; i < byte_0.Length; i++)
			{
				Marshal.WriteByte(intPtr2, i, byte_0[i]);
			}
			return intPtr;
		}

		public void method_3(IntPtr intptr_0)
		{
			IntPtr ptr = new IntPtr(intptr_0.ToInt32() + int_0);
			for (int i = 0; i < byte_0.Length; i++)
			{
				byte_0[i] = Marshal.ReadByte(ptr, i);
			}
		}
	}

	public const int PASSTHRU_STRING_SIZE = 80;

	private IntPtr intptr_0 = IntPtr.Zero;

	private string string_0;

	private bool bool_0;

	private Class2 class2_0;

	private readonly object object_0 = new object();

	public string LibraryName
	{
		get
		{
			lock (object_0)
			{
				return string_0;
			}
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr LoadLibrary(string string_1);

	[DllImport("kernel32.dll", SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool FreeLibrary(IntPtr intptr_1);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetProcAddress(IntPtr intptr_1, string string_1);

	public J2534Proxy(string string_1)
	{
		try
		{
			method_0(string_1);
		}
		catch (DllNotFoundException)
		{
			throw;
		}
		catch (Exception)
		{
			UnloadDll();
			throw;
		}
	}

	public J2534Proxy(J2534Device j2534Device_0)
	{
		string functionLibrary = j2534Device_0.FunctionLibrary;
		try
		{
			method_0(functionLibrary);
		}
		catch (DllNotFoundException)
		{
			throw;
		}
		catch (Exception)
		{
			UnloadDll();
			throw;
		}
	}

	public void Dispose()
	{
		UnloadDll();
	}

	private void method_0(string string_1)
	{
		if (!(intptr_0 != IntPtr.Zero))
		{
			intptr_0 = LoadLibrary(string_1);
			if (intptr_0 == IntPtr.Zero)
			{
				throw new DllNotFoundException("J2534 driver '" + string_1 + "' could not be loaded");
			}
			string_0 = string_1;
			class2_0 = new Class2();
			IntPtr procAddress = GetProcAddress(intptr_0, "PassThruOpen");
			class2_0.passThruOpen_0 = (J2534Delegates.PassThruOpen)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruOpen));
			procAddress = GetProcAddress(intptr_0, "PassThruClose");
			class2_0.passThruClose_0 = (J2534Delegates.PassThruClose)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruClose));
			procAddress = GetProcAddress(intptr_0, "PassThruReadVersion");
			class2_0.passThruReadVersion_0 = (J2534Delegates.PassThruReadVersion)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruReadVersion));
			procAddress = GetProcAddress(intptr_0, "PassThruGetLastError");
			class2_0.passThruGetLastError_0 = (J2534Delegates.PassThruGetLastError)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruGetLastError));
			procAddress = GetProcAddress(intptr_0, "PassThruConnect");
			class2_0.passThruConnect_0 = (J2534Delegates.PassThruConnect)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruConnect));
			procAddress = GetProcAddress(intptr_0, "PassThruDisconnect");
			class2_0.passThruDisconnect_0 = (J2534Delegates.PassThruDisconnect)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruDisconnect));
			procAddress = GetProcAddress(intptr_0, "PassThruIoctl");
			class2_0.passThruIoctl_1_0 = (J2534Delegates.PassThruIoctl_1)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_1));
			class2_0.passThruIoctl_2_0 = (J2534Delegates.PassThruIoctl_2)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_2));
			class2_0.passThruIoctl_3_0 = (J2534Delegates.PassThruIoctl_3)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_3));
			class2_0.passThruIoctl_4_0 = (J2534Delegates.PassThruIoctl_4)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_4));
			class2_0.passThruIoctl_5_0 = (J2534Delegates.PassThruIoctl_5)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_5));
			class2_0.passThruIoctl_ControlLed_0 = (J2534Delegates.PassThruIoctl_ControlLed)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_ControlLed));
			class2_0.passThruIoctl_CreateXonXoffFilter_0 = (J2534Delegates.PassThruIoctl_CreateXonXoffFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruIoctl_CreateXonXoffFilter));
			procAddress = GetProcAddress(intptr_0, "PassThruReadMsgs");
			class2_0.passThruReadMsgs_0 = (J2534Delegates.PassThruReadMsgs)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruReadMsgs));
			procAddress = GetProcAddress(intptr_0, "PassThruWriteMsgs");
			class2_0.passThruWriteMsgs_0 = (J2534Delegates.PassThruWriteMsgs)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruWriteMsgs));
			procAddress = GetProcAddress(intptr_0, "PassThruStartMsgFilter");
			class2_0.passThruStartMsgFilter_0 = (J2534Delegates.PassThruStartMsgFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruStartMsgFilter));
			class2_0.passThruStartMsgFilterFlowControl_0 = (J2534Delegates.PassThruStartMsgFilterFlowControl)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruStartMsgFilterFlowControl));
			procAddress = GetProcAddress(intptr_0, "PassThruStopMsgFilter");
			class2_0.passThruStopMsgFilter_0 = (J2534Delegates.PassThruStopMsgFilter)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruStopMsgFilter));
			procAddress = GetProcAddress(intptr_0, "PassThruStartPeriodicMsg");
			class2_0.passThruStartPeriodicMsg_0 = (J2534Delegates.PassThruStartPeriodicMsg)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruStartPeriodicMsg));
			procAddress = GetProcAddress(intptr_0, "PassThruStopPeriodicMsg");
			class2_0.passThruStopPeriodicMsg_0 = (J2534Delegates.PassThruStopPeriodicMsg)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(J2534Delegates.PassThruStopPeriodicMsg));
		}
	}

	public void UnloadDll()
	{
		if (intptr_0 != IntPtr.Zero)
		{
			FreeLibrary(intptr_0);
			intptr_0 = IntPtr.Zero;
			string_0 = string.Empty;
			class2_0 = null;
		}
	}

	public ERROR_CODES PassThruOpen(ref string pName, ref uint pDeviceId, bool deviceIsDiCECompatible)
	{
		lock (object_0)
		{
			bool_0 = deviceIsDiCECompatible;
			J2534Utility.DisableLogging();
			ERROR_CODES eRROR_CODES = class2_0.passThruOpen_0(pName, ref pDeviceId);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				pName = "";
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruOpen", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruClose(uint deviceId)
	{
		lock (object_0)
		{
			ERROR_CODES eRROR_CODES = class2_0.passThruClose_0(deviceId);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruClose", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruConnect(uint deviceId, PROTOCOL_TYPE protocolID, uint flags, uint baudRate, ref uint channelID)
	{
		lock (object_0)
		{
			ERROR_CODES eRROR_CODES = class2_0.passThruConnect_0(deviceId, (uint)protocolID, flags, baudRate, ref channelID);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruConnect", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruDisconnect(uint channelID)
	{
		lock (object_0)
		{
			ERROR_CODES eRROR_CODES = class2_0.passThruDisconnect_0(channelID);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruDisconnect", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruReadMsgs(uint deviceId, uint channelID, IntPtr pMsg, ref uint pNumMsgs, uint Timeout)
	{
		Trace.Assert(pMsg != IntPtr.Zero);
		ERROR_CODES eRROR_CODES = class2_0.passThruReadMsgs_0(channelID, pMsg, ref pNumMsgs, Timeout);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruReadMsgs", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public void LoggingState(uint uint_0, bool bool_1)
	{
		lock (object_0)
		{
			if (bool_0)
			{
				uint valueIn = (bool_1 ? 1u : 0u);
				class2_0.passThruIoctl_3_0(uint_0, 268439556u, ref valueIn, IntPtr.Zero);
			}
		}
	}

	public ERROR_CODES PassThruWriteMsgs(uint deviceId, uint channelID, IntPtr pMsg, uint pNumMsgs, uint Timeout, bool ClearRXBuffer)
	{
		ERROR_CODES eRROR_CODES;
		if (ClearRXBuffer)
		{
			eRROR_CODES = PassThruIoctl_CLEAR_RX_BUFFER(channelID);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruIoctl_CLEAR_RX_BUFFER", eRROR_CODES, ErrorDescription);
				return eRROR_CODES;
			}
		}
		eRROR_CODES = class2_0.passThruWriteMsgs_0(channelID, pMsg, ref pNumMsgs, Timeout);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription2);
			method_3("PassThruWriteMsgs", eRROR_CODES, ErrorDescription2);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruIoctl_CreateXonXoffFilter(uint uint_0, PASSTHRU_MSG passthru_MSG_0, PASSTHRU_MSG passthru_MSG_1, PASSTHRU_MSG passthru_MSG_2, PASSTHRU_MSG passthru_MSG_3, PASSTHRU_MSG passthru_MSG_4, PASSTHRU_MSG passthru_MSG_5)
	{
		S_XON_XOFF_FILTER filter = new S_XON_XOFF_FILTER(passthru_MSG_0, passthru_MSG_1, passthru_MSG_2, passthru_MSG_3, passthru_MSG_4, passthru_MSG_5);
		ERROR_CODES eRROR_CODES = class2_0.passThruIoctl_CreateXonXoffFilter_0(uint_0, 536870913u, filter, IntPtr.Zero);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			return eRROR_CODES;
		}
		uint valueIn = 1u;
		return class2_0.passThruIoctl_3_0(uint_0, 536870914u, ref valueIn, IntPtr.Zero);
	}

	public ERROR_CODES PassThruStartPeriodicMsg(uint channelID, PASSTHRU_MSG pMsg, ref uint pMsgID, uint TimeInterval)
	{
		ERROR_CODES eRROR_CODES = class2_0.passThruStartPeriodicMsg_0(channelID, pMsg, ref pMsgID, TimeInterval);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruStartPeriodicMsg", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruStopPeriodicMsg(uint channelID, uint MsgID)
	{
		try
		{
			ERROR_CODES eRROR_CODES = class2_0.passThruStopPeriodicMsg_0(channelID, MsgID);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruStopPeriodicMsg", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
		catch (Exception)
		{
			return ERROR_CODES.STATUS_NOERROR;
		}
	}

	public ERROR_CODES PassThruStartMsgFilter(uint channelID, FILTER_TYPE FilterType, PASSTHRU_MSG pMaskMsg, PASSTHRU_MSG pPatternMsg, PASSTHRU_MSG pFlowControlMsg, ref uint pMsgID)
	{
		ERROR_CODES eRROR_CODES = class2_0.passThruStartMsgFilterFlowControl_0(channelID, (uint)FilterType, pMaskMsg, pPatternMsg, pFlowControlMsg, ref pMsgID);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruStartMsgFilter", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruStartMsgFilter(uint channelID, FILTER_TYPE FilterType, PASSTHRU_MSG pMaskMsg, PASSTHRU_MSG pPatternMsg, ref uint pMsgID)
	{
		ERROR_CODES eRROR_CODES = class2_0.passThruStartMsgFilter_0(channelID, (uint)FilterType, pMaskMsg, pPatternMsg, IntPtr.Zero, ref pMsgID);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruStartMsgFilter", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruStopMsgFilter(uint channelID, uint MsgID)
	{
		ERROR_CODES eRROR_CODES = class2_0.passThruStopMsgFilter_0(channelID, MsgID);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruStopMsgFilter", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruReadVersion(uint DeviceID, out string FirmwareVersion, out string DllVersion, out string ApiVersion)
	{
		lock (object_0)
		{
			string FirmwareVersion2 = new string(' ', 80);
			string DllVersion2 = new string(' ', 80);
			string ApiVersion2 = new string(' ', 80);
			ERROR_CODES eRROR_CODES = class2_0.passThruReadVersion_0(DeviceID, ref FirmwareVersion2, ref DllVersion2, ref ApiVersion2);
			if (eRROR_CODES == ERROR_CODES.STATUS_NOERROR)
			{
				string text = FirmwareVersion2.TrimEnd(' ');
				char[] trimChars = new char[1];
				FirmwareVersion = text.TrimEnd(trimChars);
				string text2 = DllVersion2.TrimEnd(' ');
				char[] trimChars2 = new char[1];
				DllVersion = text2.TrimEnd(trimChars2);
				string text3 = ApiVersion2.TrimEnd(' ');
				char[] trimChars3 = new char[1];
				ApiVersion = text3.TrimEnd(trimChars3);
			}
			else
			{
				FirmwareVersion = string.Empty;
				DllVersion = string.Empty;
				ApiVersion = string.Empty;
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruReadVersion", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruGetLastError(out string ErrorDescription)
	{
		lock (object_0)
		{
			ErrorDescription = string.Empty;
			string ErrorDescription2 = new string(' ', 80);
			ERROR_CODES eRROR_CODES = class2_0.passThruGetLastError_0(ref ErrorDescription2);
			if (eRROR_CODES == ERROR_CODES.STATUS_NOERROR)
			{
				string text = ErrorDescription2.TrimEnd(' ');
				char[] trimChars = new char[1];
				ErrorDescription = text.TrimEnd(trimChars);
			}
			else
			{
				ErrorDescription = "PassThruGetLastError returned " + eRROR_CODES;
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruIoctl_SET_CONFIG(uint uint_0, uint[,] uint_1)
	{
		lock (object_0)
		{
			Class4 class4_ = new Class4(uint_1);
			return method_1(uint_0, class4_);
		}
	}

	private ERROR_CODES method_1(uint uint_0, Class4 class4_0)
	{
		lock (object_0)
		{
			IntPtr intPtr = class4_0.vmethod_0();
			try
			{
				return class2_0.passThruIoctl_1_0(uint_0, 2u, intPtr, IntPtr.Zero);
			}
			finally
			{
				Marshal.FreeCoTaskMem(intPtr);
			}
		}
	}

	private ERROR_CODES method_2(uint uint_0, Class4 class4_0)
	{
		lock (object_0)
		{
			IntPtr intPtr = class4_0.vmethod_0();
			try
			{
				ERROR_CODES num = class2_0.passThruIoctl_1_0(uint_0, 1u, intPtr, IntPtr.Zero);
				if (num == ERROR_CODES.STATUS_NOERROR)
				{
					class4_0.vmethod_1(intPtr);
				}
				return num;
			}
			finally
			{
				Marshal.FreeCoTaskMem(intPtr);
			}
		}
	}

	public ERROR_CODES PassThruIoctl_GET_CONFIG(uint uint_0, uint[,] uint_1)
	{
		lock (object_0)
		{
			Class4 class4_ = new Class4(uint_1);
			return method_2(uint_0, class4_);
		}
	}

	public ERROR_CODES PassThruIoctl_CLEAR_RX_BUFFER(uint ChannelID)
	{
		lock (object_0)
		{
			ERROR_CODES eRROR_CODES = class2_0.passThruIoctl_1_0(ChannelID, 8u, IntPtr.Zero, IntPtr.Zero);
			if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
			{
				PassThruGetLastError(out var ErrorDescription);
				method_3("PassThruStopMsgFilter", eRROR_CODES, ErrorDescription);
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruIoctl_FIVE_BAUD_INIT(uint uint_0, byte byte_0, ref byte byte_1, ref byte byte_2)
	{
		lock (object_0)
		{
			Class6 @class = new Class6(1);
			Class6 class2 = new Class6(2);
			@class.method_1(0, byte_0);
			IntPtr intPtr = @class.method_2();
			IntPtr intPtr2 = class2.method_2();
			try
			{
				ERROR_CODES num = class2_0.passThruIoctl_1_0(uint_0, 4u, intPtr, intPtr2);
				if (num == ERROR_CODES.STATUS_NOERROR)
				{
					class2.method_3(intPtr2);
					byte_1 = class2.method_0(0);
					byte_2 = class2.method_0(1);
				}
				return num;
			}
			finally
			{
				Marshal.FreeCoTaskMem(intPtr);
				Marshal.FreeCoTaskMem(intPtr2);
			}
		}
	}

	public ERROR_CODES PassThruIoctl_DiceControlLed(uint uint_0, S_LED_CONTROL s_LED_CONTROL_0)
	{
		lock (object_0)
		{
			return class2_0.passThruIoctl_ControlLed_0(uint_0, 268435463u, s_LED_CONTROL_0, IntPtr.Zero);
		}
	}

	public ERROR_CODES PassThruIoctl_DiceGetHardwareVersion(uint uint_0, ref string string_1)
	{
		lock (object_0)
		{
			string valueOut = new string(' ', 80);
			ERROR_CODES eRROR_CODES = class2_0.passThruIoctl_5_0(uint_0, 268439554u, IntPtr.Zero, ref valueOut);
			if (eRROR_CODES == ERROR_CODES.STATUS_NOERROR)
			{
				string text = valueOut.TrimEnd(' ');
				char[] trimChars = new char[1];
				string_1 = text.TrimEnd(trimChars);
			}
			else
			{
				string_1 = string.Empty;
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruIoctl_DiceGetWarrantyDate(uint uint_0, ref string string_1)
	{
		lock (object_0)
		{
			string valueOut = new string(' ', 80);
			ERROR_CODES eRROR_CODES = class2_0.passThruIoctl_5_0(uint_0, 268439553u, IntPtr.Zero, ref valueOut);
			if (eRROR_CODES == ERROR_CODES.STATUS_NOERROR)
			{
				string text = valueOut.TrimEnd(' ');
				char[] trimChars = new char[1];
				string_1 = text.TrimEnd(trimChars);
			}
			else
			{
				string_1 = string.Empty;
			}
			return eRROR_CODES;
		}
	}

	public ERROR_CODES PassThruIoctl_ReadVBatt(uint DeviceID, ref uint batteryVoltage)
	{
		ERROR_CODES eRROR_CODES = class2_0.passThruIoctl_2_0(DeviceID, 3u, IntPtr.Zero, ref batteryVoltage);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			batteryVoltage = 0u;
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruIoctl_ReadVBatt", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruIoctl_ConnectionStrength(uint DeviceID, ref uint uint_0)
	{
		ERROR_CODES eRROR_CODES = class2_0.passThruIoctl_2_0(DeviceID, 268435464u, IntPtr.Zero, ref uint_0);
		if (eRROR_CODES != ERROR_CODES.STATUS_NOERROR)
		{
			PassThruGetLastError(out var ErrorDescription);
			method_3("PassThruIoctl_ConnectionStrength", eRROR_CODES, ErrorDescription);
		}
		return eRROR_CODES;
	}

	public ERROR_CODES PassThruIoctl_DiceTest(uint uint_0, uint uint_1, ref uint uint_2)
	{
		lock (object_0)
		{
			return class2_0.passThruIoctl_2_0(uint_0, uint_1, IntPtr.Zero, ref uint_2);
		}
	}

	public ERROR_CODES PassThruIoctl_DiceTest(uint uint_0, uint uint_1, ref uint uint_2, ref uint uint_3)
	{
		lock (object_0)
		{
			return class2_0.passThruIoctl_4_0(uint_0, uint_1, ref uint_2, ref uint_3);
		}
	}

	private void method_3(string string_1, ERROR_CODES error_CODES_0, string string_2)
	{
	}
}
