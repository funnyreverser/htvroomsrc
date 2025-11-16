using System;

namespace HT.CC;

public class HTVBFExt
{
	public string VIN { get; set; }

	public string TuneName { get; set; }

	public string HardwareNumber { get; set; }

	public string BootNumber { get; set; }

	public string SIGCFGNumber { get; set; }

	public string EXENumber { get; set; }

	public string DATANumber { get; set; }

	public string SBLNumber { get; set; }

	public string ModuleType { get; set; }

	public byte[] EncZPin { get; set; }

	public byte[] EncZSBL { get; set; }

	public byte[] EncZSIGCFG { get; set; }

	public byte[] EncZEXE { get; set; }

	public byte[] EncZDATA { get; set; }

	public string FlashMethod { get; set; }

	public byte[] CRPTK { get; set; }

	public byte[] CRPTIV { get; set; }

	public string BHSH { get; set; }

	public override string ToString()
	{
		return string.Format("VIN: {0}\nPIN: {1}\nTune: {2}\nModule: {3}\nHardwareNumber: {4}\nBootNumber: {5}\nSIGCFGNumber: {6}\nEXENumber: {7}\nDATANumber: {8}\nSBLNumber: {9}\n", VIN, BitConverter.ToString(EncZPin).Replace("-", ""), TuneName, ModuleType, HardwareNumber, BootNumber, SIGCFGNumber, EXENumber, DATANumber, SBLNumber);
	}
}
