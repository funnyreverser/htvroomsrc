using HT.CC.FlashProtocols;

namespace HT.CC;

public static class ProtocolNameLUT
{
	public static string GetMoniker(SupportedFlashProtocol supportedFlashProtocol_0)
	{
		return supportedFlashProtocol_0 switch
		{
			SupportedFlashProtocol.SAABME96 => "SAABME96", 
			SupportedFlashProtocol.VOLVO1999ME7 => "ME7", 
			SupportedFlashProtocol.VOLVO2000ME7 => "ME7", 
			SupportedFlashProtocol.VOLVO2004ME7 => "ME7", 
			SupportedFlashProtocol.VOLVO2005ME7 => "ME7", 
			SupportedFlashProtocol.VOLVO2006ME9 => "ME9", 
			SupportedFlashProtocol.VOLVO2010T6DENSO => "DENSO", 
			SupportedFlashProtocol.VOLVO2015VEADENSO => "DENSOVEA", 
			SupportedFlashProtocol.VOLVO2004DEMGEN2 => "DEMGEN2", 
			SupportedFlashProtocol.VOLVO2005DEMGEN2 => "DEMGEN2", 
			SupportedFlashProtocol.VOLVO2007DEMGEN3 => "DEMGEN3", 
			SupportedFlashProtocol.const_11 => "TF80SCUDS", 
			SupportedFlashProtocol.VOLVO2004MB079700 => "DENSO", 
			SupportedFlashProtocol.VOLVO2005MB079700 => "DENSO", 
			SupportedFlashProtocol.UNSUPPORTED => "UNSUPPORTED", 
			_ => "NOTFOUND", 
		};
	}
}
