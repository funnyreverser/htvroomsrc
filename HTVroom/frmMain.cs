using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoUpdaterHT;
using HT.CC;
using HT.CC.Logging;
using HTSharedResources;
using HTSharedResources.CommTools;
using HTSharedResources.Exceptions;
using HTSharedResources.FlashProtocols;
using HTSharedResources.Logging;

namespace HTVroom;

public class frmMain : Form
{
	public enum EXECUTION_STATE : uint
	{
		ES_AWAYMODE_REQUIRED = 64u,
		ES_CONTINUOUS = 2147483648u,
		ES_DISPLAY_REQUIRED = 2u,
		ES_SYSTEM_REQUIRED = 1u,
		ES_USER_PRESENT = 4u
	}

	private IFlashProtocol iflashProtocol_0;

	private UserLicense userLicense_0;

	private BindingList<string> bindingList_0 = new BindingList<string>();

	private object object_0 = new object();

	private bool bool_0;

	private bool bool_1;

	private int int_0;

	private bool bool_2 = true;

	private uint uint_0;

	private readonly uint uint_1 = 4959u;

	private IContainer icontainer_0;

	private ListBox lstTunes;

	private Button cmdFlash;

	private Button cmdRead;

	private MenuStrip menuStrip1;

	private ToolStripMenuItem fileToolStripMenuItem;

	private ToolStripMenuItem clearDTCsToolStripMenuItem;

	private ToolStripMenuItem readDTCsToolStripMenuItem;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem editSpecialParametersToolStripMenuItem;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem settingsToolStripMenuItem;

	private Button cmdIdentifyECU;

	private Button cmdLog;

	private ListBox lstMessages;

	private Label label1;

	private Label label2;

	private Button cmdConnect;

	private ToolStripMenuItem forceResetECUToolStripMenuItem;

	private ToolStripMenuItem recoverECUToolStripMenuItem;

	private TableLayoutPanel tableLayoutPanel1;

	private TableLayoutPanel tableLayoutPanel2;

	private System.Windows.Forms.Timer timer_0;

	private ProgressBar mainProgressIndicator;

	private ToolStripMenuItem bruteForceEcuToolStripMenuItem;

	private Button cmdStopLogging;

	public frmMain()
	{
		InitializeComponent();
		base.Width = (int)((double)Screen.PrimaryScreen.Bounds.Width / 2.0);
		base.Height = (int)((double)Screen.PrimaryScreen.Bounds.Height / 2.0);
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		CultureInfo.CurrentCulture = (CultureInfo.DefaultThreadCurrentUICulture = (CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture("en-US")));
		method_10();
		AutoUpdater.ShowSkipButton = false;
		AutoUpdater.RunUpdateAsAdmin = true;
		AutoUpdater.LetUserSelectRemindLater = false;
		AutoUpdater.ShowRemindLaterButton = false;
		AutoUpdater.Mandatory = true;
		AutoUpdater.RemindLaterTimeSpan = RemindLaterFormat.Days;
		AutoUpdater.RemindLaterAt = 1;
		AutoUpdater.CheckForUpdateEvent += method_0;
		try
		{
			HTFormsUtils.ConfigureValidationCallback();
			AutoUpdater.RunSynchronous("https://vroomupdates.hiltontuning.com/updates/AutoUpdater.xml");
		}
		catch (Exception)
		{
			HTFormsUtils.ShowMsgBox("Error accessing server. Most likely there is no internet connection or the clock date/time is incorrect. If the issue persists, please try downloading the latest version of HTVroom from the original download link. Otherwise, you can contact Hilton Tuning for assistance. Program will now close.");
			Environment.Exit(1);
		}
		WDPatcher.ValidatePatch();
		if (bool_2 && AutoUpdater.ShowUpdateForm() != DialogResult.OK)
		{
			Environment.Exit(1);
		}
		if (new frmLoader().ShowDialog() != DialogResult.OK || frmLoader.userLicense == null)
		{
			Environment.Exit(1);
		}
		userLicense_0 = frmLoader.userLicense;
		try
		{
			iflashProtocol_0 = FlashProtocolHelper.GetFlashProtocol(userLicense_0);
		}
		catch (Exception)
		{
			iflashProtocol_0 = null;
		}
		if (userLicense_0 != null && iflashProtocol_0 != null)
		{
			method_1();
			lstMessages.DataSource = bindingList_0;
			if (iflashProtocol_0.IsBruteForceSupported())
			{
				bruteForceEcuToolStripMenuItem.Visible = true;
			}
			if (iflashProtocol_0.IsEditParametersEnabled())
			{
				editSpecialParametersToolStripMenuItem.Visible = true;
			}
			if (iflashProtocol_0.IsRecoveryFlashSupported())
			{
				recoverECUToolStripMenuItem.Visible = true;
			}
			ToolTip toolTip = new ToolTip();
			toolTip.SetToolTip(cmdConnect, "Connect");
			toolTip.SetToolTip(cmdFlash, "Flash");
			toolTip.SetToolTip(cmdIdentifyECU, "Identify ECU");
			toolTip.SetToolTip(cmdLog, "Log");
			toolTip.SetToolTip(cmdRead, "Read");
		}
	}

	private void method_0(UpdateInfoEventArgs updateInfoEventArgs_0)
	{
		if (updateInfoEventArgs_0 != null)
		{
			if (updateInfoEventArgs_0.IsUpdateAvailable)
			{
				bool_2 = true;
				return;
			}
		}
		else if (AutoUpdater.ReportErrors)
		{
			HTFormsUtils.ShowMsgBox("There is a problem reaching update server. Please check your internet connection and try again later.");
		}
		bool_2 = false;
	}

	private void method_1()
	{
		try
		{
			if (bool_1)
			{
				return;
			}
			List<Tune> availableTunes = WebInt.GetAvailableTunes(userLicense_0.VIN, bool_0 ? 2000 : (-1));
			availableTunes.RemoveAll((Tune tune_0) => !IFlashProtocol.ParseModuleType(tune_0.ModuleType).Equals(iflashProtocol_0.GetModule()));
			if (availableTunes != null)
			{
				lstTunes.SelectedIndexChanged -= lstTunes_SelectedIndexChanged;
				lstTunes.DataSource = availableTunes;
				lstTunes.Refresh();
				if (lstTunes.Items.Count > int_0 && int_0 >= 0)
				{
					lstTunes.SelectedIndex = int_0;
				}
				lstTunes.SelectedIndexChanged += lstTunes_SelectedIndexChanged;
			}
			bool_1 = false;
			LoggingParameters loggingParameters = null;
			try
			{
				loggingParameters = WebInt.GetParams(userLicense_0.VIN, iflashProtocol_0.GetModule().ToString());
			}
			catch
			{
				loggingParameters = null;
			}
			if (loggingParameters != null)
			{
				bool_0 = true;
				loggingParameters.EncZParam = HTUtils.Decompress(HTUtils.smethod_4(loggingParameters.EncZParam, HTUtils.DecryptKey(userLicense_0.RSAKey, loggingParameters.CRPTK), HTUtils.DecryptKey(userLicense_0.RSAKey, loggingParameters.CRPTIV)));
				if (HTUtils.VerifyMd5Hash(loggingParameters.EncZParam, loggingParameters.BHSH))
				{
					HTCache.CacheParameters(ECUParameters.ReadStream(new MemoryStream(loggingParameters.EncZParam)), loggingParameters);
				}
			}
		}
		catch (ProgramOfflineException)
		{
			bool_1 = true;
			method_2();
		}
		catch
		{
			method_2();
		}
	}

	private void method_2()
	{
		lstTunes.DataSource = new List<Tune>();
		lstTunes.Refresh();
		LifecycleLogger.Instance.WriteMessage("Error refreshing tunes! Most likely lost internet.");
	}

	private bool method_3()
	{
		foreach (object item in lstTunes.Items)
		{
			if (item is Tune { IsOriginal: not false })
			{
				return true;
			}
		}
		return false;
	}

	private void cmdFlash_Click(object sender, EventArgs e)
	{
		if (!method_3())
		{
			HTFormsUtils.ShowMsgBox("An original file has not been read out! You must perform a readout first, before you can flash a tune file.");
			return;
		}
		Tune tune = (Tune)lstTunes.SelectedItem;
		if (userLicense_0 != null && tune != null)
		{
			Tune tune2 = WebInt.GetTune(userLicense_0.VIN, tune.TuneName, iflashProtocol_0.GetModule());
			if (tune2 != null)
			{
				tune2.EncZBin = HTUtils.Decompress(HTUtils.smethod_4(tune2.EncZBin, HTUtils.DecryptKey(userLicense_0.RSAKey, tune2.CRPTK), HTUtils.DecryptKey(userLicense_0.RSAKey, tune2.CRPTIV)));
			}
			if (tune2 != null && HTUtils.VerifyMd5Hash(tune2.EncZBin, tune2.BHSH) && iflashProtocol_0 != null)
			{
				method_7();
				method_8();
				method_4(bool_3: false);
				timer_0.Start();
				iflashProtocol_0.FlashECU(tune2.EncZBin);
				mainProgressIndicator.Style = ProgressBarStyle.Marquee;
				mainProgressIndicator.Enabled = true;
			}
			if (tune2 == null)
			{
				HTFormsUtils.ShowMsgBox("Error reading tune from server.");
			}
		}
	}

	private void cmdRead_Click(object sender, EventArgs e)
	{
		if (method_3())
		{
			HTFormsUtils.ShowMsgBox("An original file has already been read out! You may only perform one readout per car.");
		}
		else if (iflashProtocol_0 != null)
		{
			method_7();
			method_8();
			method_4(bool_3: false);
			timer_0.Start();
			iflashProtocol_0.ReadECU();
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
		}
	}

	private void method_4(bool bool_3)
	{
		if (bool_1)
		{
			cmdFlash.Enabled = false;
			cmdLog.Enabled = bool_3;
			cmdIdentifyECU.Enabled = false;
			cmdRead.Enabled = false;
			clearDTCsToolStripMenuItem.Enabled = false;
			readDTCsToolStripMenuItem.Enabled = false;
			forceResetECUToolStripMenuItem.Enabled = false;
			editSpecialParametersToolStripMenuItem.Enabled = false;
			recoverECUToolStripMenuItem.Enabled = false;
			bruteForceEcuToolStripMenuItem.Enabled = false;
			lstTunes.Enabled = false;
		}
		else
		{
			cmdFlash.Enabled = bool_3;
			cmdLog.Enabled = bool_3;
			cmdIdentifyECU.Enabled = bool_3;
			cmdRead.Enabled = bool_3;
			clearDTCsToolStripMenuItem.Enabled = bool_3;
			readDTCsToolStripMenuItem.Enabled = bool_3;
			forceResetECUToolStripMenuItem.Enabled = bool_3;
			bruteForceEcuToolStripMenuItem.Enabled = bool_3 && (iflashProtocol_0?.IsBruteForceSupported() ?? false);
			editSpecialParametersToolStripMenuItem.Enabled = bool_3 && (iflashProtocol_0?.IsEditParametersEnabled() ?? false);
			recoverECUToolStripMenuItem.Enabled = bool_3 && (iflashProtocol_0?.IsRecoveryFlashSupported() ?? false);
			lstTunes.Enabled = bool_3;
		}
	}

	private void clearDTCsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (iflashProtocol_0 != null)
		{
			method_7();
			method_8();
			method_4(bool_3: false);
			timer_0.Start();
			iflashProtocol_0.method_2();
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
		}
	}

	private void readDTCsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (iflashProtocol_0 != null)
		{
			method_7();
			method_8();
			method_4(bool_3: false);
			timer_0.Start();
			iflashProtocol_0.ReadDTCs();
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
		}
	}

	private void editSpecialParametersToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		frmSettings instace = frmSettings.GetInstace(iflashProtocol_0);
		if (instace.ShowDialog() == DialogResult.OK)
		{
			DiCEJ2534.GetInstance().SetJ2534Device(instace.SelectedDevice);
		}
	}

	private void cmdIdentifyECU_Click(object sender, EventArgs e)
	{
		if (iflashProtocol_0 != null)
		{
			method_7();
			method_8();
			method_4(bool_3: false);
			timer_0.Start();
			iflashProtocol_0.method_1();
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
		}
	}

	private async void cmdLog_Click(object sender, EventArgs e)
	{
		if (iflashProtocol_0 == null || userLicense_0 == null)
		{
			return;
		}
		LoggingParameters loggingParameters = null;
		ECUParameters eCUParameters = null;
		try
		{
			loggingParameters = WebInt.GetParams(userLicense_0.VIN, iflashProtocol_0.GetModule().ToString());
		}
		catch
		{
			try
			{
				eCUParameters = HTCache.GetCachedParameters();
				if (eCUParameters == null)
				{
					throw new CachedParametersExpiredException();
				}
				bool_1 = true;
				method_4(bool_3: true);
				method_2();
			}
			catch (CachedParametersExpiredException)
			{
				HTFormsUtils.ShowMsgBox("No cached parameters available! Try logging first when connected to the internet. Then you should be able to disconnect from the internet and logged with cached parameters.");
			}
			catch
			{
				HTFormsUtils.ShowMsgBox("An unknown error occurred attempting to retreive cached parameters.");
			}
		}
		ECUParameters eCUParameters2 = null;
		if (loggingParameters != null)
		{
			bool_0 = true;
			loggingParameters.EncZParam = HTUtils.Decompress(HTUtils.smethod_4(loggingParameters.EncZParam, HTUtils.DecryptKey(userLicense_0.RSAKey, loggingParameters.CRPTK), HTUtils.DecryptKey(userLicense_0.RSAKey, loggingParameters.CRPTIV)));
			if (HTUtils.VerifyMd5Hash(loggingParameters.EncZParam, loggingParameters.BHSH))
			{
				eCUParameters2 = ECUParameters.ReadStream(new MemoryStream(loggingParameters.EncZParam));
			}
		}
		else if (eCUParameters != null)
		{
			bool_0 = true;
			eCUParameters2 = eCUParameters;
		}
		else
		{
			HTFormsUtils.ShowMsgBox("No parameters available! It is either not required for you to have parameters for your vehicle, or your logging access may be expired.");
		}
		if (eCUParameters2 != null)
		{
			await method_5(eCUParameters2);
		}
	}

	private void cmdStopLogging_Click(object sender, EventArgs e)
	{
		iflashProtocol_0.StopLogging();
	}

	private async Task<bool> method_5(ECUParameters ecuparameters_0)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Please choose a place to save the log file from this datalogging session...",
			Filter = "CSV File (*.csv)|*.csv",
			FileName = "LogFile_" + userLicense_0.VIN + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff"),
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
		};
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			method_7();
			method_8();
			method_4(bool_3: false);
			timer_0.Start();
			cmdStopLogging.Enabled = true;
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
			bool flag;
			try
			{
				flag = await iflashProtocol_0.StartLogging(ecuparameters_0, saveFileDialog.FileName);
			}
			catch (Exception)
			{
				flag = false;
			}
			cmdStopLogging.Enabled = false;
			if (!flag)
			{
				iflashProtocol_0.StopLogging();
				return false;
			}
			return true;
		}
		return false;
	}

	private void method_6(string string_0)
	{
		Monitor.Enter(object_0);
		try
		{
			bindingList_0.Add(string_0);
		}
		catch (Exception)
		{
		}
		finally
		{
			Monitor.Exit(object_0);
		}
	}

	public void ClearMessages()
	{
		Monitor.Enter(object_0);
		try
		{
			bindingList_0.Clear();
		}
		catch (Exception)
		{
		}
		finally
		{
			Monitor.Exit(object_0);
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (iflashProtocol_0 == null)
		{
			return;
		}
		mainProgressIndicator.Value = iflashProtocol_0.OperationProgress;
		if (iflashProtocol_0.ClearMessageRequest > 0)
		{
			Interlocked.Decrement(ref iflashProtocol_0.ClearMessageRequest);
			method_7();
		}
		foreach (string message in iflashProtocol_0.GetMessages())
		{
			method_6(message);
		}
		if (iflashProtocol_0.IsDoneWithOperation)
		{
			timer_0.Stop();
			method_1();
			method_4(bool_3: true);
			mainProgressIndicator.Enabled = false;
			mainProgressIndicator.Value = 0;
			mainProgressIndicator.Style = ProgressBarStyle.Continuous;
			method_9();
		}
	}

	private void cmdConnect_Click(object sender, EventArgs e)
	{
		try
		{
			ClearMessages();
			if (iflashProtocol_0 != null)
			{
				DiCEJ2534.GetInstance().SetJ2534Device(frmSettings.GetInstace(iflashProtocol_0).SelectedDevice);
				if (iflashProtocol_0.Connect(frmSettings.GetInstace(iflashProtocol_0).SlowTransmitMode))
				{
					method_6(frmSettings.GetInstace(iflashProtocol_0).SelectedDevice.ToString() + " connected!");
					cmdConnect.Enabled = false;
					settingsToolStripMenuItem.Enabled = false;
					method_4(bool_3: true);
				}
				else
				{
					method_6(frmSettings.GetInstace(iflashProtocol_0).SelectedDevice.ToString() + " was unable to be connected. You can try resetting the device by disconnecting the OBDII connector and reconnecting it.");
				}
			}
		}
		catch (Exception)
		{
			method_6("An unknown error occurred. Please make sure you have a valid flash tool chosen in the Settings window.");
		}
	}

	private void method_7()
	{
		ClearMessages();
	}

	private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (iflashProtocol_0 != null)
		{
			if (!iflashProtocol_0.IsDoneWithOperation)
			{
				e.Cancel = true;
				return;
			}
			iflashProtocol_0.Disconnect();
		}
		method_9();
		method_11();
		DiCEJ2534.GetInstance().Disconnect();
		DiCEJ2534.GetInstance().method_4();
	}

	private void forceResetECUToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (iflashProtocol_0 != null)
		{
			method_7();
			method_4(bool_3: false);
			method_8();
			timer_0.Start();
			iflashProtocol_0.ResetECU();
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
		}
	}

	private void recoverECUToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (!method_3())
		{
			MessageBox.Show("An original file has not been read out! You must perform a readout first, before you can perform this function.", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		Tune tune = (Tune)lstTunes.SelectedItem;
		if (userLicense_0 != null && tune != null)
		{
			Tune tune2 = WebInt.GetTune(userLicense_0.VIN, tune.TuneName, iflashProtocol_0.GetModule());
			tune2.EncZBin = HTUtils.Decompress(HTUtils.smethod_4(tune2.EncZBin, HTUtils.DecryptKey(userLicense_0.RSAKey, tune2.CRPTK), HTUtils.DecryptKey(userLicense_0.RSAKey, tune2.CRPTIV)));
			if (tune2 != null && HTUtils.VerifyMd5Hash(tune2.EncZBin, tune2.BHSH) && iflashProtocol_0 != null)
			{
				method_7();
				method_4(bool_3: false);
				method_8();
				timer_0.Start();
				iflashProtocol_0.RecoveryFlashECU(tune2.EncZBin);
				mainProgressIndicator.Style = ProgressBarStyle.Marquee;
				mainProgressIndicator.Enabled = true;
			}
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE execution_STATE_0);

	private void method_8()
	{
		SetThreadExecutionState((EXECUTION_STATE)2147483713u);
	}

	private void method_9()
	{
		SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS);
	}

	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern int NtSetTimerResolution(uint uint_2, bool bool_3, out uint uint_3);

	private void method_10()
	{
		NtSetTimerResolution(uint_1, bool_3: false, out uint_0);
		if (uint_0 > uint_1)
		{
			NtSetTimerResolution(uint_1, bool_3: true, out uint_0);
		}
	}

	private void method_11()
	{
		NtSetTimerResolution(uint_0, bool_3: true, out var _);
	}

	private void bruteForceEcuToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (userLicense_0 != null && iflashProtocol_0 != null)
		{
			method_7();
			method_8();
			method_4(bool_3: false);
			timer_0.Start();
			iflashProtocol_0.BruteForceECU();
			mainProgressIndicator.Style = ProgressBarStyle.Marquee;
			mainProgressIndicator.Enabled = true;
		}
	}

	private void lstTunes_SelectedIndexChanged(object sender, EventArgs e)
	{
		int_0 = lstTunes.SelectedIndex;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HTVroom.frmMain));
		this.lstTunes = new System.Windows.Forms.ListBox();
		this.cmdFlash = new System.Windows.Forms.Button();
		this.cmdRead = new System.Windows.Forms.Button();
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.clearDTCsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.readDTCsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.bruteForceEcuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.editSpecialParametersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.forceResetECUToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.recoverECUToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.cmdIdentifyECU = new System.Windows.Forms.Button();
		this.cmdLog = new System.Windows.Forms.Button();
		this.lstMessages = new System.Windows.Forms.ListBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.cmdConnect = new System.Windows.Forms.Button();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.cmdStopLogging = new System.Windows.Forms.Button();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.mainProgressIndicator = new System.Windows.Forms.ProgressBar();
		this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
		this.menuStrip1.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		base.SuspendLayout();
		this.lstTunes.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lstTunes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstTunes.FormattingEnabled = true;
		this.lstTunes.ItemHeight = 16;
		this.lstTunes.Location = new System.Drawing.Point(4, 21);
		this.lstTunes.Margin = new System.Windows.Forms.Padding(4);
		this.lstTunes.Name = "lstTunes";
		this.lstTunes.Size = new System.Drawing.Size(750, 132);
		this.lstTunes.TabIndex = 1;
		this.lstTunes.SelectedIndexChanged += new System.EventHandler(lstTunes_SelectedIndexChanged);
		this.cmdFlash.AutoSize = true;
		this.cmdFlash.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdFlash.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdFlash.Enabled = false;
		this.cmdFlash.Location = new System.Drawing.Point(129, 4);
		this.cmdFlash.Margin = new System.Windows.Forms.Padding(4);
		this.cmdFlash.Name = "cmdFlash";
		this.cmdFlash.Size = new System.Drawing.Size(117, 27);
		this.cmdFlash.TabIndex = 1;
		this.cmdFlash.Text = "Flash";
		this.cmdFlash.UseVisualStyleBackColor = true;
		this.cmdFlash.Click += new System.EventHandler(cmdFlash_Click);
		this.cmdRead.AutoSize = true;
		this.cmdRead.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdRead.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdRead.Enabled = false;
		this.cmdRead.Location = new System.Drawing.Point(629, 4);
		this.cmdRead.Margin = new System.Windows.Forms.Padding(4);
		this.cmdRead.Name = "cmdRead";
		this.cmdRead.Size = new System.Drawing.Size(119, 27);
		this.cmdRead.TabIndex = 4;
		this.cmdRead.Text = "Read";
		this.cmdRead.UseVisualStyleBackColor = true;
		this.cmdRead.Click += new System.EventHandler(cmdRead_Click);
		this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.fileToolStripMenuItem });
		this.menuStrip1.Location = new System.Drawing.Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Size = new System.Drawing.Size(750, 24);
		this.menuStrip1.TabIndex = 4;
		this.menuStrip1.Text = "menuStrip1";
		this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.clearDTCsToolStripMenuItem, this.readDTCsToolStripMenuItem, this.toolStripSeparator1, this.bruteForceEcuToolStripMenuItem, this.editSpecialParametersToolStripMenuItem, this.forceResetECUToolStripMenuItem, this.recoverECUToolStripMenuItem, this.toolStripSeparator2, this.settingsToolStripMenuItem });
		this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
		this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
		this.fileToolStripMenuItem.Text = "&File";
		this.clearDTCsToolStripMenuItem.Enabled = false;
		this.clearDTCsToolStripMenuItem.Name = "clearDTCsToolStripMenuItem";
		this.clearDTCsToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.clearDTCsToolStripMenuItem.Text = "&Clear DTCs...";
		this.clearDTCsToolStripMenuItem.Click += new System.EventHandler(clearDTCsToolStripMenuItem_Click);
		this.readDTCsToolStripMenuItem.Enabled = false;
		this.readDTCsToolStripMenuItem.Name = "readDTCsToolStripMenuItem";
		this.readDTCsToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.readDTCsToolStripMenuItem.Text = "&Read DTCs...";
		this.readDTCsToolStripMenuItem.Click += new System.EventHandler(readDTCsToolStripMenuItem_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(202, 6);
		this.bruteForceEcuToolStripMenuItem.Enabled = false;
		this.bruteForceEcuToolStripMenuItem.Name = "bruteForceEcuToolStripMenuItem";
		this.bruteForceEcuToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.bruteForceEcuToolStripMenuItem.Text = "&Brute Force ECU...";
		this.bruteForceEcuToolStripMenuItem.Visible = false;
		this.bruteForceEcuToolStripMenuItem.Click += new System.EventHandler(bruteForceEcuToolStripMenuItem_Click);
		this.editSpecialParametersToolStripMenuItem.Enabled = false;
		this.editSpecialParametersToolStripMenuItem.Name = "editSpecialParametersToolStripMenuItem";
		this.editSpecialParametersToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.editSpecialParametersToolStripMenuItem.Text = "&Edit Special Parameters...";
		this.editSpecialParametersToolStripMenuItem.Visible = false;
		this.editSpecialParametersToolStripMenuItem.Click += new System.EventHandler(editSpecialParametersToolStripMenuItem_Click);
		this.forceResetECUToolStripMenuItem.Enabled = false;
		this.forceResetECUToolStripMenuItem.Name = "forceResetECUToolStripMenuItem";
		this.forceResetECUToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.forceResetECUToolStripMenuItem.Text = "Force Reset ECU...";
		this.forceResetECUToolStripMenuItem.Click += new System.EventHandler(forceResetECUToolStripMenuItem_Click);
		this.recoverECUToolStripMenuItem.Enabled = false;
		this.recoverECUToolStripMenuItem.Name = "recoverECUToolStripMenuItem";
		this.recoverECUToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.recoverECUToolStripMenuItem.Text = "Recover ECU...";
		this.recoverECUToolStripMenuItem.Visible = false;
		this.recoverECUToolStripMenuItem.Click += new System.EventHandler(recoverECUToolStripMenuItem_Click);
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(202, 6);
		this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
		this.settingsToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
		this.settingsToolStripMenuItem.Text = "&Settings...";
		this.settingsToolStripMenuItem.Click += new System.EventHandler(settingsToolStripMenuItem_Click);
		this.cmdIdentifyECU.AutoSize = true;
		this.cmdIdentifyECU.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdIdentifyECU.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdIdentifyECU.Enabled = false;
		this.cmdIdentifyECU.Location = new System.Drawing.Point(254, 4);
		this.cmdIdentifyECU.Margin = new System.Windows.Forms.Padding(4);
		this.cmdIdentifyECU.Name = "cmdIdentifyECU";
		this.cmdIdentifyECU.Size = new System.Drawing.Size(117, 27);
		this.cmdIdentifyECU.TabIndex = 2;
		this.cmdIdentifyECU.Text = "Identify ECU";
		this.cmdIdentifyECU.UseVisualStyleBackColor = true;
		this.cmdIdentifyECU.Click += new System.EventHandler(cmdIdentifyECU_Click);
		this.cmdLog.AutoSize = true;
		this.cmdLog.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdLog.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdLog.Enabled = false;
		this.cmdLog.Location = new System.Drawing.Point(379, 4);
		this.cmdLog.Margin = new System.Windows.Forms.Padding(4);
		this.cmdLog.Name = "cmdLog";
		this.cmdLog.Size = new System.Drawing.Size(117, 27);
		this.cmdLog.TabIndex = 3;
		this.cmdLog.Text = "Log Data";
		this.cmdLog.UseVisualStyleBackColor = true;
		this.cmdLog.Click += new System.EventHandler(cmdLog_Click);
		this.lstMessages.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lstMessages.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstMessages.FormattingEnabled = true;
		this.lstMessages.HorizontalScrollbar = true;
		this.lstMessages.ItemHeight = 16;
		this.lstMessages.Location = new System.Drawing.Point(4, 178);
		this.lstMessages.Margin = new System.Windows.Forms.Padding(4);
		this.lstMessages.Name = "lstMessages";
		this.lstMessages.SelectionMode = System.Windows.Forms.SelectionMode.None;
		this.lstMessages.Size = new System.Drawing.Size(750, 252);
		this.lstMessages.TabIndex = 8;
		this.label1.AutoSize = true;
		this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.label1.Location = new System.Drawing.Point(4, 0);
		this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(750, 17);
		this.label1.TabIndex = 1;
		this.label1.Text = "Select a Tune:";
		this.label2.AutoSize = true;
		this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.label2.Location = new System.Drawing.Point(4, 157);
		this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(750, 17);
		this.label2.TabIndex = 9;
		this.label2.Text = "Messages:";
		this.cmdConnect.AutoSize = true;
		this.cmdConnect.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdConnect.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdConnect.Location = new System.Drawing.Point(4, 4);
		this.cmdConnect.Margin = new System.Windows.Forms.Padding(4);
		this.cmdConnect.Name = "cmdConnect";
		this.cmdConnect.Size = new System.Drawing.Size(117, 27);
		this.cmdConnect.TabIndex = 0;
		this.cmdConnect.Text = "Connect";
		this.cmdConnect.UseVisualStyleBackColor = true;
		this.cmdConnect.Click += new System.EventHandler(cmdConnect_Click);
		this.tableLayoutPanel1.AutoSize = true;
		this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
		this.tableLayoutPanel1.ColumnCount = 6;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667f));
		this.tableLayoutPanel1.Controls.Add(this.cmdStopLogging, 4, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdRead, 5, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdConnect, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdLog, 3, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdIdentifyECU, 2, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdFlash, 1, 0);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 437);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 1;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(752, 35);
		this.tableLayoutPanel1.TabIndex = 12;
		this.cmdStopLogging.AutoSize = true;
		this.cmdStopLogging.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdStopLogging.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdStopLogging.Enabled = false;
		this.cmdStopLogging.Location = new System.Drawing.Point(504, 4);
		this.cmdStopLogging.Margin = new System.Windows.Forms.Padding(4);
		this.cmdStopLogging.Name = "cmdStopLogging";
		this.cmdStopLogging.Size = new System.Drawing.Size(117, 27);
		this.cmdStopLogging.TabIndex = 5;
		this.cmdStopLogging.Text = "Stop Logging";
		this.cmdStopLogging.UseVisualStyleBackColor = true;
		this.cmdStopLogging.Click += new System.EventHandler(cmdStopLogging_Click);
		this.tableLayoutPanel2.AutoSize = true;
		this.tableLayoutPanel2.ColumnCount = 1;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 4);
		this.tableLayoutPanel2.Controls.Add(this.mainProgressIndicator, 0, 5);
		this.tableLayoutPanel2.Controls.Add(this.lstMessages, 0, 3);
		this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
		this.tableLayoutPanel2.Controls.Add(this.lstTunes, 0, 1);
		this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
		this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 24);
		this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 6;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35f));
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65f));
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.Size = new System.Drawing.Size(750, 506);
		this.tableLayoutPanel2.TabIndex = 10;
		this.mainProgressIndicator.Dock = System.Windows.Forms.DockStyle.Fill;
		this.mainProgressIndicator.Location = new System.Drawing.Point(3, 478);
		this.mainProgressIndicator.MaximumSize = new System.Drawing.Size(0, 25);
		this.mainProgressIndicator.Name = "mainProgressIndicator";
		this.mainProgressIndicator.Size = new System.Drawing.Size(752, 25);
		this.mainProgressIndicator.TabIndex = 16;
		this.timer_0.Interval = 500;
		this.timer_0.Tick += new System.EventHandler(timer_0_Tick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.AutoSize = true;
		base.ClientSize = new System.Drawing.Size(750, 530);
		base.Controls.Add(this.tableLayoutPanel2);
		base.Controls.Add(this.menuStrip1);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip1;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		this.MinimumSize = new System.Drawing.Size(21, 169);
		base.Name = "frmMain";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "HTVroom";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frmMain_FormClosing);
		base.Load += new System.EventHandler(frmMain_Load);
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	[CompilerGenerated]
	private bool method_12(Tune tune_0)
	{
		return !IFlashProtocol.ParseModuleType(tune_0.ModuleType).Equals(iflashProtocol_0.GetModule());
	}
}
