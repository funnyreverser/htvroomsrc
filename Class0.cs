using System;
using System.Threading;
using System.Windows.Forms;
using HTSharedResources;
using HTVroom;
using HTVroom.Utils;

internal static class Class0
{
	[STAThread]
	internal static void Main()
	{
		AppDomain.CurrentDomain.UnhandledException += smethod_0;
		Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
		Application.ThreadException += smethod_1;
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Console.SetOut(new NulTextWriter());
		Console.SetError(new NulTextWriter());
		Application.Run(new frmMain());
	}

	private static void smethod_0(object sender, UnhandledExceptionEventArgs e)
	{
		smethod_2(e.ExceptionObject.GetType().FullName);
	}

	private static void smethod_1(object sender, ThreadExceptionEventArgs e)
	{
		smethod_2(e.Exception.GetType().FullName);
	}

	private static void smethod_2(string string_0)
	{
		LifecycleLogger.Instance.WriteMessage("An unhandled exception occurred: " + string_0);
		HTFormsUtils.ShowMsgBox("An unknown error occurred. Please send the log file located at " + smethod_3() + "\\HTVroom\\HTVroomLog_*.txt to info@hiltontuning.com");
		Environment.Exit(1);
	}

	private static string smethod_3()
	{
		if (8 != IntPtr.Size && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432")))
		{
			return Environment.GetEnvironmentVariable("ProgramFiles");
		}
		return Environment.GetEnvironmentVariable("ProgramFiles(x86)");
	}
}
