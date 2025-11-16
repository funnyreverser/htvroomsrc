using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Reflection;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using System.Xml;

namespace AutoUpdaterHT;

public static class AutoUpdater
{
	public delegate void ApplicationExitEventHandler();

	public delegate void CheckForUpdateEventHandler(UpdateInfoEventArgs args);

	public delegate void ParseUpdateInfoHandler(ParseUpdateInfoEventArgs args);

	private static System.Timers.Timer _remindLaterTimer;

	internal static string ChangelogURL;

	internal static string string_0;

	internal static string InstallerArgs;

	internal static string RegistryLocation;

	internal static string Checksum;

	internal static string HashingAlgorithm;

	internal static Version CurrentVersion;

	internal static Version InstalledVersion;

	internal static bool Running;

	public static string DownloadPath;

	public static string AppTitle;

	public static string string_1;

	public static bool OpenDownloadPage;

	public static bool ShowSkipButton;

	public static bool ShowRemindLaterButton;

	public static bool LetUserSelectRemindLater;

	public static int RemindLaterAt;

	public static bool ReportErrors;

	public static bool RunUpdateAsAdmin;

	public static bool Mandatory;

	public static WebProxy Proxy;

	public static RemindLaterFormat RemindLaterTimeSpan;

	public static bool IsWinFormsApplication { get; private set; }

	public static event ApplicationExitEventHandler ApplicationExitEvent;

	public static event CheckForUpdateEventHandler CheckForUpdateEvent;

	public static event ParseUpdateInfoHandler ParseUpdateInfoEvent;

	public static void Start(Assembly myAssembly = null)
	{
		Start(string_1, myAssembly);
	}

	public static void Start(string appCast, Assembly myAssembly = null)
	{
		if (Mandatory && _remindLaterTimer != null)
		{
			_remindLaterTimer.Stop();
			_remindLaterTimer.Close();
			_remindLaterTimer = null;
		}
		if (!Running && _remindLaterTimer == null)
		{
			Running = true;
			string_1 = appCast;
			IsWinFormsApplication = Application.MessageLoop;
			BackgroundWorker backgroundWorker = new BackgroundWorker();
			backgroundWorker.DoWork += BackgroundWorkerDoWork;
			backgroundWorker.RunWorkerCompleted += BackgroundWorkerOnRunWorkerCompleted;
			backgroundWorker.RunWorkerAsync(myAssembly ?? Assembly.GetEntryAssembly());
		}
	}

	private static void BackgroundWorkerOnRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (!e.Cancelled)
		{
			if (e.Result is DateTime timer)
			{
				SetTimer(timer);
			}
			else
			{
				UpdateInfoEventArgs e2 = e.Result as UpdateInfoEventArgs;
				if (AutoUpdater.CheckForUpdateEvent != null)
				{
					AutoUpdater.CheckForUpdateEvent(e2);
				}
				else if (e2 != null)
				{
					if (e2.IsUpdateAvailable)
					{
						if (!IsWinFormsApplication)
						{
							Application.EnableVisualStyles();
						}
						if (Thread.CurrentThread.GetApartmentState().Equals(ApartmentState.STA))
						{
							ShowUpdateForm();
							return;
						}
						Thread thread = new Thread(ShowUpdateFormNoReturn);
						CultureInfo currentCulture = (thread.CurrentUICulture = CultureInfo.CurrentCulture);
						thread.CurrentCulture = currentCulture;
						thread.SetApartmentState(ApartmentState.STA);
						thread.Start();
						thread.Join();
						return;
					}
					if (ReportErrors)
					{
						MessageBox.Show("There is no update available. Please try again later.", "Update Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
				else if (ReportErrors)
				{
					MessageBox.Show("There is a problem reaching update server. Please check your internet connection and try again later.", "Update Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}
		Running = false;
	}

	private static void ShowUpdateFormNoReturn()
	{
		ShowUpdateForm();
	}

	public static DialogResult ShowUpdateForm()
	{
		DialogResult result = new UpdateForm().ShowDialog();
		if (result.Equals(DialogResult.OK))
		{
			Exit();
		}
		return result;
	}

	private static void BackgroundWorkerDoWork(object sender, DoWorkEventArgs e)
	{
		e.Cancel = true;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		if (executingAssembly == null)
		{
			return;
		}
		AssemblyCompanyAttribute assemblyCompanyAttribute = (AssemblyCompanyAttribute)GetAttribute(executingAssembly, typeof(AssemblyCompanyAttribute));
		if (string.IsNullOrEmpty(AppTitle))
		{
			AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)GetAttribute(executingAssembly, typeof(AssemblyTitleAttribute));
			AppTitle = ((assemblyTitleAttribute != null) ? assemblyTitleAttribute.Title : executingAssembly.GetName().Name);
		}
		string text = ((assemblyCompanyAttribute != null) ? assemblyCompanyAttribute.Company : "");
		RegistryLocation = ((!string.IsNullOrEmpty(text)) ? ("Software\\" + text + "\\" + AppTitle + "\\AutoUpdater") : ("Software\\" + AppTitle + "\\AutoUpdater"));
		InstalledVersion = executingAssembly.GetName().Version;
		WebRequest webRequest = WebRequest.Create(string_1);
		webRequest.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
		if (Proxy != null)
		{
			webRequest.Proxy = Proxy;
		}
		WebResponse response;
		try
		{
			response = webRequest.GetResponse();
		}
		catch (Exception)
		{
			e.Cancel = false;
			return;
		}
		UpdateInfoEventArgs e3;
		using (Stream stream = response.GetResponseStream())
		{
			if (stream == null)
			{
				e.Cancel = false;
				response.Close();
				return;
			}
			if (AutoUpdater.ParseUpdateInfoEvent != null)
			{
				using StreamReader streamReader = new StreamReader(stream);
				ParseUpdateInfoEventArgs e2 = new ParseUpdateInfoEventArgs(streamReader.ReadToEnd());
				AutoUpdater.ParseUpdateInfoEvent(e2);
				e3 = e2.UpdateInfo;
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument();
				try
				{
					xmlDocument.Load(stream);
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("item");
					e3 = new UpdateInfoEventArgs();
					if (xmlNodeList != null)
					{
						foreach (XmlNode item in xmlNodeList)
						{
							XmlNode xmlNode2 = item.SelectSingleNode("version");
							try
							{
								CurrentVersion = new Version(xmlNode2?.InnerText);
							}
							catch (Exception)
							{
								CurrentVersion = null;
							}
							e3.CurrentVersion = CurrentVersion;
							e3.ChangelogURL = item.SelectSingleNode("changelog")?.InnerText;
							e3.DownloadURL = item.SelectSingleNode("url")?.InnerText;
							if (Mandatory.Equals(obj: false))
							{
								bool.TryParse(item.SelectSingleNode("mandatory")?.InnerText, out Mandatory);
							}
							e3.Mandatory = Mandatory;
							e3.InstallerArgs = item.SelectSingleNode("args")?.InnerText;
							XmlNode xmlNode3 = item.SelectSingleNode("checksum");
							e3.HashingAlgorithm = xmlNode3?.Attributes["algorithm"]?.InnerText;
							e3.Checksum = xmlNode3?.InnerText;
						}
					}
				}
				catch (XmlException)
				{
					e.Cancel = false;
					response.Close();
					return;
				}
			}
		}
		if (!(e3.CurrentVersion == null) && !string.IsNullOrEmpty(e3.DownloadURL))
		{
			CurrentVersion = e3.CurrentVersion;
			string changelogURL = (e3.ChangelogURL = GetURL(response.ResponseUri, e3.ChangelogURL));
			ChangelogURL = changelogURL;
			changelogURL = (e3.DownloadURL = GetURL(response.ResponseUri, e3.DownloadURL));
			string_0 = changelogURL;
			Mandatory = e3.Mandatory;
			InstallerArgs = e3.InstallerArgs ?? string.Empty;
			HashingAlgorithm = e3.HashingAlgorithm ?? "MD5";
			Checksum = e3.Checksum ?? string.Empty;
			response.Close();
			if (Mandatory)
			{
				ShowRemindLaterButton = false;
				ShowSkipButton = false;
			}
			e3.IsUpdateAvailable = CurrentVersion > InstalledVersion;
			e3.InstalledVersion = InstalledVersion;
			e.Cancel = false;
			e.Result = e3;
		}
		else
		{
			response.Close();
			if (ReportErrors)
			{
				throw new InvalidDataException();
			}
		}
	}

	public static void RunSynchronous(string appCast)
	{
		if (Running || _remindLaterTimer != null)
		{
			return;
		}
		Running = true;
		string_1 = appCast;
		IsWinFormsApplication = Application.MessageLoop;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		if (executingAssembly == null)
		{
			return;
		}
		AssemblyCompanyAttribute assemblyCompanyAttribute = (AssemblyCompanyAttribute)GetAttribute(executingAssembly, typeof(AssemblyCompanyAttribute));
		if (string.IsNullOrEmpty(AppTitle))
		{
			AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)GetAttribute(executingAssembly, typeof(AssemblyTitleAttribute));
			AppTitle = ((assemblyTitleAttribute != null) ? assemblyTitleAttribute.Title : executingAssembly.GetName().Name);
		}
		string text = ((assemblyCompanyAttribute != null) ? assemblyCompanyAttribute.Company : "");
		RegistryLocation = ((!string.IsNullOrEmpty(text)) ? ("Software\\" + text + "\\" + AppTitle + "\\AutoUpdater") : ("Software\\" + AppTitle + "\\AutoUpdater"));
		InstalledVersion = executingAssembly.GetName().Version;
		WebRequest webRequest = WebRequest.Create(string_1);
		webRequest.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
		if (Proxy != null)
		{
			webRequest.Proxy = Proxy;
		}
		WebResponse response;
		try
		{
			response = webRequest.GetResponse();
		}
		catch (Exception)
		{
			Running = false;
			throw;
		}
		UpdateInfoEventArgs e2;
		using (Stream stream = response.GetResponseStream())
		{
			if (stream == null)
			{
				Running = false;
				response.Close();
				return;
			}
			if (AutoUpdater.ParseUpdateInfoEvent != null)
			{
				using StreamReader streamReader = new StreamReader(stream);
				ParseUpdateInfoEventArgs e = new ParseUpdateInfoEventArgs(streamReader.ReadToEnd());
				AutoUpdater.ParseUpdateInfoEvent(e);
				e2 = e.UpdateInfo;
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument();
				try
				{
					xmlDocument.Load(stream);
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("item");
					e2 = new UpdateInfoEventArgs();
					if (xmlNodeList != null)
					{
						foreach (XmlNode item in xmlNodeList)
						{
							XmlNode xmlNode2 = item.SelectSingleNode("version");
							try
							{
								CurrentVersion = new Version(xmlNode2?.InnerText);
							}
							catch (Exception)
							{
								CurrentVersion = null;
							}
							e2.CurrentVersion = CurrentVersion;
							e2.ChangelogURL = item.SelectSingleNode("changelog")?.InnerText;
							e2.DownloadURL = item.SelectSingleNode("url")?.InnerText;
							if (Mandatory.Equals(obj: false))
							{
								bool.TryParse(item.SelectSingleNode("mandatory")?.InnerText, out Mandatory);
							}
							e2.Mandatory = Mandatory;
							e2.InstallerArgs = item.SelectSingleNode("args")?.InnerText;
							XmlNode xmlNode3 = item.SelectSingleNode("checksum");
							e2.HashingAlgorithm = xmlNode3?.Attributes["algorithm"]?.InnerText;
							e2.Checksum = xmlNode3?.InnerText;
						}
					}
				}
				catch (XmlException)
				{
					Running = false;
					response.Close();
					return;
				}
			}
		}
		if (!(e2.CurrentVersion == null) && !string.IsNullOrEmpty(e2.DownloadURL))
		{
			CurrentVersion = e2.CurrentVersion;
			string changelogURL = (e2.ChangelogURL = GetURL(response.ResponseUri, e2.ChangelogURL));
			ChangelogURL = changelogURL;
			changelogURL = (e2.DownloadURL = GetURL(response.ResponseUri, e2.DownloadURL));
			string_0 = changelogURL;
			Mandatory = e2.Mandatory;
			InstallerArgs = e2.InstallerArgs ?? string.Empty;
			HashingAlgorithm = e2.HashingAlgorithm ?? "MD5";
			Checksum = e2.Checksum ?? string.Empty;
			response.Close();
			if (Mandatory)
			{
				ShowRemindLaterButton = false;
				ShowSkipButton = false;
			}
			e2.IsUpdateAvailable = CurrentVersion > InstalledVersion;
			e2.InstalledVersion = InstalledVersion;
			if (AutoUpdater.CheckForUpdateEvent != null)
			{
				AutoUpdater.CheckForUpdateEvent(e2);
				return;
			}
			if (e2 != null)
			{
				if (e2.IsUpdateAvailable)
				{
					if (!IsWinFormsApplication)
					{
						Application.EnableVisualStyles();
					}
					if (Thread.CurrentThread.GetApartmentState().Equals(ApartmentState.STA))
					{
						ShowUpdateForm();
					}
					else
					{
						Thread thread = new Thread(ShowUpdateFormNoReturn);
						CultureInfo currentCulture = (thread.CurrentUICulture = CultureInfo.CurrentCulture);
						thread.CurrentCulture = currentCulture;
						thread.SetApartmentState(ApartmentState.STA);
						thread.Start();
						thread.Join();
					}
					Running = false;
					return;
				}
				if (ReportErrors)
				{
					MessageBox.Show("There is no update available. Please try again later.", "Update Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			else if (ReportErrors)
			{
				MessageBox.Show("There is a problem reaching update server. Please check your internet connection and try again later.", "Update Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			Running = false;
		}
		else
		{
			response.Close();
			if (ReportErrors)
			{
				throw new InvalidDataException();
			}
		}
	}

	private static string GetURL(Uri baseUri, string url)
	{
		if (!string.IsNullOrEmpty(url) && Uri.IsWellFormedUriString(url, UriKind.Relative))
		{
			Uri uri = new Uri(baseUri, url);
			if (uri.IsAbsoluteUri)
			{
				url = uri.AbsoluteUri;
			}
		}
		return url;
	}

	private static void Exit()
	{
		if (AutoUpdater.ApplicationExitEvent != null)
		{
			AutoUpdater.ApplicationExitEvent();
			return;
		}
		Process currentProcess = Process.GetCurrentProcess();
		Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
		foreach (Process process in processesByName)
		{
			string fileName;
			try
			{
				fileName = process.MainModule.FileName;
			}
			catch (Win32Exception)
			{
				continue;
			}
			if (process.Id != currentProcess.Id && currentProcess.MainModule.FileName == fileName)
			{
				if (process.CloseMainWindow())
				{
					process.WaitForExit((int)TimeSpan.FromSeconds(10.0).TotalMilliseconds);
				}
				if (!process.HasExited)
				{
					process.Kill();
				}
			}
		}
		if (IsWinFormsApplication)
		{
			new MethodInvoker(Application.Exit)();
		}
		else
		{
			Environment.Exit(0);
		}
	}

	private static Attribute GetAttribute(Assembly assembly, Type attributeType)
	{
		object[] customAttributes = assembly.GetCustomAttributes(attributeType, inherit: false);
		if (customAttributes.Length == 0)
		{
			return null;
		}
		return (Attribute)customAttributes[0];
	}

	internal static void SetTimer(DateTime remindLater)
	{
		TimeSpan timeSpan = remindLater - DateTime.Now;
		SynchronizationContext synchronizationContext_0 = SynchronizationContext.Current;
		_remindLaterTimer = new System.Timers.Timer
		{
			Interval = (int)timeSpan.TotalMilliseconds,
			AutoReset = false
		};
		_remindLaterTimer.Elapsed += delegate
		{
			_remindLaterTimer = null;
			if (synchronizationContext_0 != null)
			{
				try
				{
					synchronizationContext_0.Send(delegate
					{
						Start();
					}, null);
					return;
				}
				catch (InvalidAsynchronousStateException)
				{
					Start();
					return;
				}
			}
			Start();
		};
		_remindLaterTimer.Start();
	}

	public static bool DownloadUpdate()
	{
		DownloadUpdateDialog downloadUpdateDialog = new DownloadUpdateDialog(string_0);
		try
		{
			return downloadUpdateDialog.ShowDialog().Equals(DialogResult.OK);
		}
		catch (TargetInvocationException)
		{
		}
		return false;
	}

	static AutoUpdater()
	{
		ShowSkipButton = true;
		ShowRemindLaterButton = true;
		LetUserSelectRemindLater = true;
		RemindLaterAt = 2;
		ReportErrors = false;
		RunUpdateAsAdmin = true;
		RemindLaterTimeSpan = RemindLaterFormat.Days;
	}
}
