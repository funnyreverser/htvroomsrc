using System;

namespace HTSharedResources.CommTools.J2534;

public class CommToolException : VehComException
{
	public CommToolException(string string_0)
		: base(string_0)
	{
	}

	public static bool ContainsCommToolException(Exception exception_0)
	{
		while (true)
		{
			if (exception_0 != null)
			{
				if (exception_0 is CommToolException)
				{
					break;
				}
				exception_0 = exception_0.InnerException;
				continue;
			}
			return false;
		}
		return true;
	}
}
