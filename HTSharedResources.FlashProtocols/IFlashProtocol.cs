using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HT.CC;
using HT.CC.FlashProtocols;
using HT.CC.Logging;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;

namespace HTSharedResources.FlashProtocols;

public abstract class IFlashProtocol
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public IFlashProtocol iflashProtocol_0;

		public ECUParameters ecuparameters_0;

		public CancellationToken cancellationToken_0;

		public string string_0;

		public Func<bool> func_0;

		internal async Task<bool> method_0()
		{
			_003C_003Ec__DisplayClass44_1 _003C_003Ec__DisplayClass44_ = new _003C_003Ec__DisplayClass44_1
			{
				_003C_003Ec__DisplayClass44_0_0 = this,
				list_0 = new List<ECUVariables>()
			};
			iflashProtocol_0.initLogging(ecuparameters_0);
			Stopwatch stopwatch_ = Stopwatch.StartNew();
			DiCEJ2534 instance = DiCEJ2534.GetInstance();
			while (!cancellationToken_0.IsCancellationRequested)
			{
				_003C_003Ec__DisplayClass44_.list_0.Add(iflashProtocol_0.logData(instance, ecuparameters_0, stopwatch_));
			}
			Task<bool> task = Task.Run((Func<bool>)_003C_003Ec__DisplayClass44_.method_0);
			Task<bool> task2 = Task.Run(delegate
			{
				iflashProtocol_0.completeLogging();
				return true;
			});
			bool[] array = await Task.WhenAll<bool>(task, task2);
			if (array.Length != 0)
			{
				return array != null && array[0];
			}
			return false;
		}

		internal bool method_1()
		{
			iflashProtocol_0.completeLogging();
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_1
	{
		public List<ECUVariables> list_0;

		public _003C_003Ec__DisplayClass44_0 _003C_003Ec__DisplayClass44_0_0;

		internal bool method_0()
		{
			list_0.RemoveAll((ECUVariables x) => x == null);
			if ((list_0?.Count ?? 0) > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(list_0[0].GetHeadersCSV());
				stringBuilder.Append(string.Join("", list_0));
				File.WriteAllText(_003C_003Ec__DisplayClass44_0_0.string_0, stringBuilder.ToString());
				return true;
			}
			return false;
		}
	}

	protected UserLicense userLicense;

	protected BackgroundWorker mCommThread;

	[CompilerGenerated]
	private bool bool_0;

	public static readonly string SLOW_TRANSMIT_REGNAME;

	private CancellationTokenSource cancellationTokenSource_0 = new CancellationTokenSource();

	private bool bool_1 = true;

	private List<string> list_0 = new List<string>();

	private object object_0 = new object();

	public int ClearMessageRequest;

	private int int_0;

	public bool SlowTransmitMode
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		private set
		{
			bool_0 = value;
		}
	}

	public bool IsDoneWithOperation
	{
		get
		{
			return bool_1;
		}
		protected set
		{
			bool_1 = value;
		}
	}

	public int OperationProgress
	{
		get
		{
			return int_0;
		}
		protected set
		{
			int_0 = value;
		}
	}

	public IFlashProtocol(UserLicense userLicense_0)
	{
		userLicense = userLicense_0;
	}

	public abstract bool Connect(bool slowTransmitMode = false);

	public void Disconnect()
	{
		DiCEJ2534.GetInstance().Disconnect();
	}

	public abstract ModuleType GetModule();

	public virtual string GetSystemType()
	{
		return "";
	}

	public abstract PROTOCOL_TYPE GetProtocolType();

	public abstract CAN_FLAGS GetMsgFlags();

	public abstract BAUD_RATE vmethod_0();

	public abstract void EditParameters();

	public abstract J2534Device GetMinimumDeviceRequirements();

	public abstract bool IsEditParametersEnabled();

	public abstract bool IsRecoveryFlashSupported();

	protected abstract void internalClearDTCsECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalClearDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void internalReadDTCsECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalReadDTCsECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void internalIdentifyECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalIdentifyECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void internalFlashECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void internalRecoveryFlashECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalRecoveryFlashECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void internalReadECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalReadECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void internalResetECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalResetECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	public abstract bool IsBruteForceSupported();

	protected abstract void internalBruteForceECU_Worker(object sender, DoWorkEventArgs e);

	protected abstract void internalBruteForceECU_Completed(object sender, RunWorkerCompletedEventArgs e);

	protected abstract void initLogging(ECUParameters ecuparameters_0);

	protected abstract ECUVariables logData(DiCEJ2534 diCEJ2534_0, ECUParameters ecuparameters_0, Stopwatch stopwatch_0);

	protected abstract void completeLogging();

	protected virtual bool ignitionCheck()
	{
		if (MessageBox.Show("Please place the car in ignition mode (position 2, key turned all the way towards start with the engine NOT running). Once this has been completed, click OK.", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return false;
		}
		return true;
	}

	protected virtual bool ignitionLogCheck()
	{
		if (MessageBox.Show("Please start the car and have the engine running. Once this has been completed, click OK to begin logging. Please make sure to stop logging prior to tuning the engine off.", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return false;
		}
		return true;
	}

	public virtual bool IsSecurityValid()
	{
		bool num = ReadVIN().Equals(userLicense.VIN);
		if (!num)
		{
			AddMessage("Vehicle is not licensed!");
		}
		return num;
	}

	public abstract string ReadVIN();

	public bool SetSlowTransmitMode(bool bool_2)
	{
		SlowTransmitMode = bool_2;
		return RegUtil.SetValue(SLOW_TRANSMIT_REGNAME, bool_2);
	}

	private Task<bool> method_0(ECUParameters ecuparameters_0, string string_0, CancellationToken cancellationToken_0)
	{
		object _003C_003Ec__DisplayClass44_0_;
		return Task.Run(async delegate
		{
			_003C_003Ec__DisplayClass44_1 _003C_003Ec__DisplayClass44_ = new _003C_003Ec__DisplayClass44_1();
			_003C_003Ec__DisplayClass44_._003C_003Ec__DisplayClass44_0_0 = (_003C_003Ec__DisplayClass44_0)_003C_003Ec__DisplayClass44_0_;
			_003C_003Ec__DisplayClass44_.list_0 = new List<ECUVariables>();
			initLogging(ecuparameters_0);
			Stopwatch stopwatch_ = Stopwatch.StartNew();
			DiCEJ2534 instance = DiCEJ2534.GetInstance();
			while (!cancellationToken_0.IsCancellationRequested)
			{
				_003C_003Ec__DisplayClass44_.list_0.Add(logData(instance, ecuparameters_0, stopwatch_));
			}
			Task<bool> task = Task.Run((Func<bool>)_003C_003Ec__DisplayClass44_.method_0);
			Task<bool> task2 = Task.Run(delegate
			{
				completeLogging();
				return true;
			});
			bool[] array = await Task.WhenAll<bool>(task, task2);
			return array.Length != 0 && array != null && array[0];
		});
	}

	public async Task<bool> StartLogging(ECUParameters ecuparameters_0, string string_0)
	{
		ClearMessages();
		AddMessage("Initializing logging...");
		IsDoneWithOperation = false;
		if (ignitionLogCheck() && IsSecurityValid())
		{
			cancellationTokenSource_0 = new CancellationTokenSource();
			bool result = await method_0(ecuparameters_0, string_0, cancellationTokenSource_0.Token);
			AddMessage("Done logging!");
			IsDoneWithOperation = true;
			return result;
		}
		IsDoneWithOperation = true;
		AddMessage("Operation cancelled!");
		return false;
	}

	public void StopLogging()
	{
		cancellationTokenSource_0.Cancel();
		AddMessage("Stopping Logging... Please wait...");
		LifecycleLogger.Instance.WriteMessage("Stopping logging...");
	}

	public void BruteForceECU()
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (ignitionCheck() && IsSecurityValid())
			{
				mCommThread = new BackgroundWorker();
				mCommThread.DoWork += internalBruteForceECU_Worker;
				mCommThread.ProgressChanged += mCommThread_ProgressChanged;
				mCommThread.RunWorkerCompleted += internalBruteForceECU_Completed;
				mCommThread.WorkerReportsProgress = true;
				mCommThread.WorkerSupportsCancellation = false;
				mCommThread.RunWorkerAsync();
			}
			else
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
			}
		}
	}

	public void FlashECU(byte[] byte_0)
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (ignitionCheck() && IsSecurityValid())
			{
				mCommThread = new BackgroundWorker();
				mCommThread.DoWork += internalFlashECU_Worker;
				mCommThread.ProgressChanged += mCommThread_ProgressChanged;
				mCommThread.RunWorkerCompleted += internalFlashECU_Completed;
				mCommThread.WorkerReportsProgress = true;
				mCommThread.WorkerSupportsCancellation = false;
				mCommThread.RunWorkerAsync(byte_0);
			}
			else
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
			}
		}
	}

	public void RecoveryFlashECU(byte[] byte_0)
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (ignitionCheck() && IsSecurityValid())
			{
				mCommThread = new BackgroundWorker();
				mCommThread.DoWork += internalRecoveryFlashECU_Worker;
				mCommThread.ProgressChanged += mCommThread_ProgressChanged;
				mCommThread.RunWorkerCompleted += internalRecoveryFlashECU_Completed;
				mCommThread.WorkerReportsProgress = true;
				mCommThread.WorkerSupportsCancellation = false;
				mCommThread.RunWorkerAsync(byte_0);
			}
			else
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
			}
		}
	}

	public void ReadECU()
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (ignitionCheck() && IsSecurityValid())
			{
				mCommThread = new BackgroundWorker();
				mCommThread.DoWork += internalReadECU_Worker;
				mCommThread.ProgressChanged += mCommThread_ProgressChanged;
				mCommThread.RunWorkerCompleted += internalReadECU_Completed;
				mCommThread.WorkerReportsProgress = true;
				mCommThread.WorkerSupportsCancellation = false;
				mCommThread.RunWorkerAsync();
			}
			else
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
			}
		}
	}

	public void method_1()
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (!ignitionCheck())
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
				return;
			}
			mCommThread = new BackgroundWorker();
			mCommThread.DoWork += internalIdentifyECU_Worker;
			mCommThread.ProgressChanged += mCommThread_ProgressChanged;
			mCommThread.RunWorkerCompleted += internalIdentifyECU_Completed;
			mCommThread.WorkerReportsProgress = true;
			mCommThread.WorkerSupportsCancellation = false;
			mCommThread.RunWorkerAsync();
		}
	}

	public void ReadDTCs()
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (ignitionCheck() && IsSecurityValid())
			{
				mCommThread = new BackgroundWorker();
				mCommThread.DoWork += internalReadDTCsECU_Worker;
				mCommThread.ProgressChanged += mCommThread_ProgressChanged;
				mCommThread.RunWorkerCompleted += internalReadDTCsECU_Completed;
				mCommThread.WorkerReportsProgress = true;
				mCommThread.WorkerSupportsCancellation = false;
				mCommThread.RunWorkerAsync();
			}
			else
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
			}
		}
	}

	public void method_2()
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (ignitionCheck() && IsSecurityValid())
			{
				mCommThread = new BackgroundWorker();
				mCommThread.DoWork += internalClearDTCsECU_Worker;
				mCommThread.ProgressChanged += mCommThread_ProgressChanged;
				mCommThread.RunWorkerCompleted += internalClearDTCsECU_Completed;
				mCommThread.WorkerReportsProgress = true;
				mCommThread.WorkerSupportsCancellation = false;
				mCommThread.RunWorkerAsync();
			}
			else
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
			}
		}
	}

	public void ResetECU()
	{
		if (mCommThread == null || !mCommThread.IsBusy)
		{
			IsDoneWithOperation = false;
			if (!ignitionCheck())
			{
				IsDoneWithOperation = true;
				AddMessage("Operation cancelled!");
				return;
			}
			mCommThread = new BackgroundWorker();
			mCommThread.DoWork += internalResetECU_Worker;
			mCommThread.ProgressChanged += mCommThread_ProgressChanged;
			mCommThread.RunWorkerCompleted += internalResetECU_Completed;
			mCommThread.WorkerReportsProgress = true;
			mCommThread.WorkerSupportsCancellation = false;
			mCommThread.RunWorkerAsync();
		}
	}

	private void mCommThread_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		OperationProgress = e.ProgressPercentage;
	}

	public void ClearMessages()
	{
		Interlocked.Increment(ref ClearMessageRequest);
		Monitor.Enter(object_0);
		try
		{
			list_0.Clear();
		}
		catch (Exception)
		{
		}
		finally
		{
			Monitor.Exit(object_0);
		}
	}

	public List<string> GetMessages()
	{
		List<string> result = new List<string>();
		Monitor.Enter(object_0);
		try
		{
			result = list_0;
			list_0 = new List<string>();
		}
		catch (Exception)
		{
		}
		finally
		{
			Monitor.Exit(object_0);
		}
		return result;
	}

	public void AddMessage(string string_0)
	{
		Monitor.Enter(object_0);
		try
		{
			list_0.Add(string_0);
		}
		catch (Exception)
		{
		}
		finally
		{
			Monitor.Exit(object_0);
		}
	}

	public static SupportedFlashProtocol ParseFlashProtocol(string string_0)
	{
		try
		{
			return (SupportedFlashProtocol)Enum.Parse(typeof(SupportedFlashProtocol), string_0);
		}
		catch (Exception)
		{
			return SupportedFlashProtocol.UNSUPPORTED;
		}
	}

	public static ModuleType ParseModuleType(string string_0)
	{
		try
		{
			return (ModuleType)Enum.Parse(typeof(ModuleType), string_0);
		}
		catch (Exception)
		{
			return ModuleType.UNSUPPORTED;
		}
	}

	static IFlashProtocol()
	{
		SLOW_TRANSMIT_REGNAME = "SlowTransmitMode";
	}
}
