using HT.CC;
using HT.CC.FlashProtocols;
using HTSharedResources.FlashProtocols.Saab;
using HTSharedResources.FlashProtocols.Volvo.UDS;
using HTSharedResources.FlashProtocols.Volvo.Volcano;

namespace HTSharedResources.FlashProtocols;

public static class FlashProtocolHelper
{
	public static IFlashProtocol GetFlashProtocol(UserLicense userLicense_0)
	{
		return IFlashProtocol.ParseFlashProtocol(userLicense_0.Protocol) switch
		{
			SupportedFlashProtocol.SAABME96 => new SaabME96FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO1999ME7 => new Volvo1999ME7FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2000ME7 => new Volvo2000ME7FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2004ME7 => new Volvo2004ME7FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2005ME7 => new Volvo2005ME7FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2006ME9 => new Volvo2006ME9FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2010T6DENSO => new Volvo2010T6DensoFlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2015VEADENSO => new Volvo2015VEADensoFlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2004DEMGEN2 => new Volvo2004DEMFlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2005DEMGEN2 => new Volvo2005DEMFlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2007DEMGEN3 => new Volvo2007DEMFlashProtocol(userLicense_0), 
			SupportedFlashProtocol.const_11 => new Volvo2013TF80SCTCUFlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2004MB079700 => new Volvo2004MB079700FlashProtocol(userLicense_0), 
			SupportedFlashProtocol.VOLVO2005MB079700 => new Volvo2005MB079700FlashProtocol(userLicense_0), 
			_ => null, 
		};
	}
}
