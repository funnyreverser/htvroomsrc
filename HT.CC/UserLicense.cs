using System;
using HT.CC.FlashProtocols;

namespace HT.CC;

public class UserLicense
{
	public string Name { get; set; }

	public string VIN { get; set; }

	public string Make { get; set; }

	public string Model { get; set; }

	public string Year { get; set; }

	public string Transmission { get; set; }

	public string Protocol { get; set; }

	public string RSAKey { get; set; }

	public override string ToString()
	{
		SupportedFlashProtocol supportedFlashProtocol_ = (SupportedFlashProtocol)Enum.Parse(typeof(SupportedFlashProtocol), Protocol, ignoreCase: true);
		return $"{VIN} ({Year} {Make} {Model} {Transmission}) ({ProtocolNameLUT.GetMoniker(supportedFlashProtocol_)})";
	}
}
