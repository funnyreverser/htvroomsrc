using System.Runtime.CompilerServices;

namespace HTSharedResources.CommTools;

public class PeriodicMessageReference
{
	public uint RawReference;

	[CompilerGenerated]
	private PeriodicMessageParameters periodicMessageParameters_0;

	public PeriodicMessageParameters MessageParameters
	{
		[CompilerGenerated]
		get
		{
			return periodicMessageParameters_0;
		}
		[CompilerGenerated]
		set
		{
			periodicMessageParameters_0 = value;
		}
	}
}
