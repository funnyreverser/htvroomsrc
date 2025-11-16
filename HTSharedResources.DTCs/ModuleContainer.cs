using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HTSharedResources.DTCs;

public class ModuleContainer
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private List<DiagnosticTroubleCode> list_0 = new List<DiagnosticTroubleCode>();

	public uint ModuleID
	{
		[CompilerGenerated]
		get
		{
			return uint_0;
		}
		[CompilerGenerated]
		set
		{
			uint_0 = value;
		}
	}

	public string ModuleName
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public bool ModuleIsOnHighSpeedBus
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public List<DiagnosticTroubleCode> Codes
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}
}
