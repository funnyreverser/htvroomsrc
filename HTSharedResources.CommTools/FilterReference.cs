using System.Runtime.CompilerServices;

namespace HTSharedResources.CommTools;

public class FilterReference
{
	public uint RawReference;

	[CompilerGenerated]
	private FilterParameters filterParameters_0;

	public FilterParameters FilterParameters
	{
		[CompilerGenerated]
		get
		{
			return filterParameters_0;
		}
		[CompilerGenerated]
		set
		{
			filterParameters_0 = value;
		}
	}
}
