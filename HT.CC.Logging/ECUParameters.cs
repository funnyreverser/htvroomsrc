using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace HT.CC.Logging;

[DataContract(Namespace = "http://www.volvotuners.com")]
public class ECUParameters
{
	[DataMember]
	public string swNumber;

	[DataMember]
	public bool displayTime;

	[DataMember]
	public DateTime expDate;

	[DataMember(Name = "ECUVariables")]
	public ECUVariables ecuVars { get; set; }

	public ECUParameters()
	{
		ecuVars = new ECUVariables();
	}

	public static ECUParameters ReadObject(string fileName)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Open);
		XmlDictionaryReader xmlDictionaryReader = XmlDictionaryReader.CreateTextReader(fileStream, new XmlDictionaryReaderQuotas());
		ECUParameters result = (ECUParameters)new DataContractSerializer(typeof(ECUParameters)).ReadObject(xmlDictionaryReader, verifyObjectName: true);
		xmlDictionaryReader.Close();
		fileStream.Close();
		return result;
	}

	public static ECUParameters ReadStream(Stream xmlStream)
	{
		XmlDictionaryReader xmlDictionaryReader = XmlDictionaryReader.CreateTextReader(xmlStream, new XmlDictionaryReaderQuotas());
		ECUParameters result = (ECUParameters)new DataContractSerializer(typeof(ECUParameters)).ReadObject(xmlDictionaryReader, verifyObjectName: true);
		xmlDictionaryReader.Close();
		xmlStream.Close();
		return result;
	}

	public byte[] GetByteArr()
	{
		MemoryStream memoryStream = new MemoryStream();
		XmlDictionaryWriter xmlDictionaryWriter = XmlDictionaryWriter.CreateTextWriter(memoryStream);
		new DataContractSerializer(typeof(ECUParameters)).WriteObject(xmlDictionaryWriter, this);
		xmlDictionaryWriter.Flush();
		return memoryStream.ToArray();
	}

	public int getTotalDataLength()
	{
		int num = 0;
		int num2 = 0;
		foreach (ECUVariable ecuVar in ecuVars)
		{
			if (ecuVar.word)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		return num * 2 + num2;
	}
}
