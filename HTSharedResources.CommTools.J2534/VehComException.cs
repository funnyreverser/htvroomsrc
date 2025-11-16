using System;

namespace HTSharedResources.CommTools.J2534;

public class VehComException : ApplicationException
{
	public VehComException(string string_0, Exception exception_0)
		: base(string_0, exception_0)
	{
	}

	public VehComException(string string_0)
		: base(string_0)
	{
	}

	public VehComException()
	{
	}
}
