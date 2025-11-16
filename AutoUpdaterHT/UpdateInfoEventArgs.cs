using System;

namespace AutoUpdaterHT;

public class UpdateInfoEventArgs : EventArgs
{
	public bool IsUpdateAvailable { get; set; }

	public string DownloadURL { get; set; }

	public string ChangelogURL { get; set; }

	public Version CurrentVersion { get; set; }

	public Version InstalledVersion { get; set; }

	public bool Mandatory { get; set; }

	public string InstallerArgs { get; set; }

	public string Checksum { get; set; }

	public string HashingAlgorithm { get; set; }
}
