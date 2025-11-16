using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HT.CC.Logging;

[CollectionDataContract(Namespace = "http://www.volvotuners.com")]
public class ECUVariables : List<ECUVariable>
{
	public override string ToString()
	{
		return string.Join(",", this) + Environment.NewLine;
	}

	public string GetHeadersCSV()
	{
		StringBuilder stringBuilder_0 = new StringBuilder();
		ForEach(delegate(ECUVariable x)
		{
			stringBuilder_0.Append(x.desc);
			stringBuilder_0.Append(",");
		});
		stringBuilder_0.Append(Environment.NewLine);
		return stringBuilder_0.ToString();
	}
}
