namespace HT.CC;

public class Tune
{
	public string VIN { get; set; }

	public string TuneName { get; set; }

	public string TuneDescription { get; set; }

	public bool IsOriginal { get; set; }

	public string ModuleType { get; set; }

	public byte[] EncZBin { get; set; }

	public byte[] EncZRAM { get; set; }

	public string BHSH { get; set; }

	public byte[] CRPTK { get; set; }

	public byte[] CRPTIV { get; set; }

	public override string ToString()
	{
		return $"{TuneName} ({TuneDescription})";
	}
}
