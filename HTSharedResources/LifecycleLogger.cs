using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HTSharedResources;

public class LifecycleLogger
{
	[CompilerGenerated]
	private bool bool_0 = true;

	private readonly Thread thread_0;

	private readonly object object_0 = new object();

	private readonly List<string> list_0 = new List<string>();

	[CompilerGenerated]
	private static readonly LifecycleLogger lifecycleLogger_0;

	protected bool runLoggingFileIOThread
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public static LifecycleLogger Instance
	{
		[CompilerGenerated]
		get
		{
			return lifecycleLogger_0;
		}
	}

	private LifecycleLogger()
	{
		LifecycleLogger lifecycleLogger_0 = this;
		string directoryName = Path.GetDirectoryName(Application.ExecutablePath);
		if (directoryName.Contains(Application.ProductName))
		{
			string[] files = Directory.GetFiles(directoryName, Application.ProductName + "Log*.txt");
			for (int i = 0; i < files.Length; i++)
			{
				File.Delete(files[i]);
			}
		}
		string string_0 = directoryName + $"\\{Application.ProductName}Log_{DateTime.Now:yyyyMMddHHmmssffff}.txt";
		thread_0 = new Thread((ThreadStart)delegate
		{
			FileStream fileStream = File.Open(string_0, FileMode.Create, FileAccess.Write, FileShare.Read);
			ThreadRateControl threadRateControl = new ThreadRateControl();
			threadRateControl.Start();
			while (lifecycleLogger_0.runLoggingFileIOThread)
			{
				Monitor.Enter(lifecycleLogger_0.object_0);
				try
				{
					if (lifecycleLogger_0.list_0.Count > 0)
					{
						byte[] bytes = Encoding.UTF8.GetBytes(string.Join<string>(Environment.NewLine, (IEnumerable<string>)lifecycleLogger_0.list_0) + Environment.NewLine);
						fileStream.Write(bytes, 0, bytes.Length);
						lifecycleLogger_0.list_0.Clear();
					}
				}
				catch (Exception)
				{
					Console.WriteLine("Data write error while writing lifecycle log!");
				}
				finally
				{
					Monitor.Exit(lifecycleLogger_0.object_0);
				}
				fileStream.Flush();
				threadRateControl.DoRateControl(100);
			}
			threadRateControl.Stop();
			fileStream.Flush();
			fileStream.Close();
		});
		Application.ApplicationExit += Shutdown;
		thread_0.Start();
	}

	public void Shutdown(object sender, EventArgs e)
	{
		runLoggingFileIOThread = false;
		thread_0.Join(3000);
	}

	public void WriteMessage(string string_0)
	{
		Monitor.Enter(object_0);
		try
		{
			list_0.Add($"{DateTime.Now:yyyy/MM/dd/HH:mm:ss:ffff}: {string_0}");
		}
		catch (Exception)
		{
			Console.WriteLine("Error while adding data to lifecycle log list!");
		}
		finally
		{
			Monitor.Exit(object_0);
		}
	}

	static LifecycleLogger()
	{
		lifecycleLogger_0 = new LifecycleLogger();
	}
}
