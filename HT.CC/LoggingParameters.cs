using System;

namespace HT.CC;

public class LoggingParameters
{
	public string VIN { get; set; }

	public string ModuleType { get; set; }

	public byte[] EncZParam { get; set; }

	public string BHSH { get; set; }

	public byte[] CRPTK { get; set; }

	public byte[] CRPTIV { get; set; }

	public DateTime ExpDate { get; set; }
}
