using System;

namespace AutoUpdaterHT;

public class ParseUpdateInfoEventArgs : EventArgs
{
	public string RemoteData { get; }

	public UpdateInfoEventArgs UpdateInfo { get; set; }

	public ParseUpdateInfoEventArgs(string remoteData)
	{
		RemoteData = remoteData;
	}
}
