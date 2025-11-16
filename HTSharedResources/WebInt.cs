using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Windows.Forms;
using HT.CC;
using HTSharedResources.Exceptions;
using HTSharedResources.FlashProtocols;
using HTSharedResources.FlashProtocols.Volvo.UDS;
using HTSharedResources.Properties;
using Newtonsoft.Json;

namespace HTSharedResources;

public class WebInt
{
	private static readonly string string_0;

	private static bool bool_0;

	public static List<UserLicense> GetVINs(string string_1)
	{
		string text = HTUtils.smethod_1(string_1 + HTUtils.smethod_0());
		string requestUriString = string_0 + "appkey=" + HttpUtility.UrlEncode(string_1);
		string s = "req=" + text;
		try
		{
			HTFormsUtils.ConfigureValidationCallback();
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
			string value = Encoding.ASCII.GetString(HTUtils.Decompress(Convert.FromBase64String(streamReader.ReadToEnd())));
			streamReader.Close();
			return JsonConvert.DeserializeObject<List<UserLicense>>(value);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Could not connect to server!");
			Console.WriteLine(ex.Message);
			Environment.Exit(1);
			return null;
		}
	}

	public static List<Tune> GetAvailableTunes(string string_1, int int_0 = -1)
	{
		string text = HTUtils.smethod_1(string_1 + HTUtils.smethod_0());
		string requestUriString = string_0 + "vinreq=" + string_1;
		string s = "req=" + text;
		try
		{
			HTFormsUtils.ConfigureValidationCallback();
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = bytes.Length;
			if (int_0 > 0)
			{
				httpWebRequest.Timeout = int_0;
			}
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
			string value = Encoding.ASCII.GetString(HTUtils.Decompress(Convert.FromBase64String(streamReader.ReadToEnd())));
			streamReader.Close();
			return (from i in JsonConvert.DeserializeObject<List<Tune>>(value)
				orderby !i.TuneName.Contains("Original"), i.TuneName
				select i).ToList();
		}
		catch (Exception ex)
		{
			smethod_0();
			Console.WriteLine(ex.Message);
			throw new ProgramOfflineException();
		}
	}

	private static void smethod_0()
	{
		if (!bool_0)
		{
			MessageBox.Show("Could not connect to server! Entering offline logging mode...");
			bool_0 = true;
		}
	}

	public static LoggingParameters GetParams(string string_1, string string_2)
	{
		string text = HTUtils.smethod_1(string_1 + HTUtils.smethod_0());
		string requestUriString = string_0 + "vin=" + string_1 + "&paramsdownload=" + string_1 + "&moduletype=" + string_2;
		string s = "req=" + text;
		try
		{
			HTFormsUtils.ConfigureValidationCallback();
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = bytes.Length;
			httpWebRequest.Timeout = 2000;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
			string value = Encoding.ASCII.GetString(HTUtils.Decompress(Convert.FromBase64String(streamReader.ReadToEnd())));
			streamReader.Close();
			return JsonConvert.DeserializeObject<LoggingParameters>(value);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			throw;
		}
	}

	public static Tune GetTune(string string_1, string string_2, ModuleType moduleType_0)
	{
		string text = HTUtils.smethod_1(string_1 + HTUtils.smethod_0());
		string requestUriString = $"{string_0}vin={string_1}&tune={string_2}&moduletype={moduleType_0}";
		string s = "req=" + text;
		try
		{
			HTFormsUtils.ConfigureValidationCallback();
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
			string value = Encoding.ASCII.GetString(HTUtils.Decompress(Convert.FromBase64String(streamReader.ReadToEnd())));
			streamReader.Close();
			return JsonConvert.DeserializeObject<Tune>(value);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Could not connect to server!");
			Console.WriteLine(ex.Message);
			Environment.Exit(1);
			return null;
		}
	}

	public static void SendTune(Tune tune_0)
	{
		string text = HTUtils.smethod_1(tune_0.VIN + HTUtils.smethod_0());
		string requestUriString = string_0 + "vin=" + tune_0.VIN + "&tuneupload=" + tune_0.TuneName + "&req=" + text;
		HTFormsUtils.ConfigureValidationCallback();
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.Method = "POST";
		using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
		{
			string s = JsonConvert.SerializeObject(tune_0);
			streamWriter.Write(Convert.ToBase64String(HTUtils.Compress(Encoding.ASCII.GetBytes(s))));
		}
		using StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
		Encoding.ASCII.GetString(HTUtils.Decompress(Convert.FromBase64String(streamReader.ReadToEnd())));
	}

	public static void smethod_1(HTVBFExt htvbfext_0)
	{
		string text = HTUtils.smethod_1(htvbfext_0.VIN + HTUtils.smethod_0());
		string requestUriString = string_0 + "vin=" + htvbfext_0.VIN + "&vbfupload=" + htvbfext_0.TuneName + "&req=" + text;
		HTFormsUtils.ConfigureValidationCallback();
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.Method = "POST";
		using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
		{
			string s = JsonConvert.SerializeObject(htvbfext_0);
			streamWriter.Write(Convert.ToBase64String(HTUtils.Compress(Encoding.ASCII.GetBytes(s))));
		}
		using StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
		Encoding.ASCII.GetString(HTUtils.Decompress(Convert.FromBase64String(streamReader.ReadToEnd())));
	}

	public static Tune GetOriTune(UserLicense userLicense_0, ReadoutContainer readoutContainer_0)
	{
		Tune tune = new Tune();
		if (userLicense_0 != null && readoutContainer_0 != null)
		{
			tune.TuneName = "Original";
			tune.TuneDescription = "Original File Readout (" + userLicense_0.Name + ") " + DateTime.UtcNow.ToLongDateString();
			AesManaged aesManaged = new AesManaged();
			byte[] key = aesManaged.Key;
			byte[] iV = aesManaged.IV;
			tune.BHSH = HTUtils.smethod_2(readoutContainer_0.FlashData);
			byte[] encZBin = HTUtils.smethod_3(HTUtils.Compress(readoutContainer_0.FlashData), key, iV);
			byte[] encZRAM = HTUtils.smethod_3(HTUtils.Compress(readoutContainer_0.RamData), key, iV);
			key = HTUtils.EncryptKeyPublic(userLicense_0.RSAKey, key);
			iV = HTUtils.EncryptKeyPublic(userLicense_0.RSAKey, iV);
			tune.EncZBin = encZBin;
			tune.EncZRAM = encZRAM;
			tune.ModuleType = readoutContainer_0.ModuleType;
			tune.IsOriginal = true;
			tune.CRPTK = key;
			tune.CRPTIV = iV;
			tune.VIN = userLicense_0.VIN;
			return tune;
		}
		return null;
	}

	public static HTVBFExt GetOriVBFExt(UserLicense userLicense_0, Tune tune_0, VolvoUDSECUInfo volvoUDSECUInfo_0)
	{
		HTVBFExt hTVBFExt = new HTVBFExt();
		if (userLicense_0 != null && tune_0 != null)
		{
			hTVBFExt.TuneName = tune_0.TuneName;
			AesManaged aesManaged = new AesManaged();
			byte[] key = aesManaged.Key;
			byte[] iV = aesManaged.IV;
			byte[] encZPin = HTUtils.smethod_3(HTUtils.Compress(volvoUDSECUInfo_0.Pin), key, iV);
			key = HTUtils.EncryptKeyPublic(userLicense_0.RSAKey, key);
			iV = HTUtils.EncryptKeyPublic(userLicense_0.RSAKey, iV);
			hTVBFExt.HardwareNumber = volvoUDSECUInfo_0.HardwareNumber;
			hTVBFExt.BootNumber = volvoUDSECUInfo_0.BootNumber;
			hTVBFExt.DATANumber = volvoUDSECUInfo_0.DATANumber;
			hTVBFExt.SIGCFGNumber = volvoUDSECUInfo_0.SIGCFGNumber;
			hTVBFExt.EXENumber = volvoUDSECUInfo_0.EXENumber;
			hTVBFExt.EncZPin = encZPin;
			hTVBFExt.ModuleType = tune_0.ModuleType;
			hTVBFExt.CRPTK = key;
			hTVBFExt.CRPTIV = iV;
			hTVBFExt.VIN = userLicense_0.VIN;
			hTVBFExt.BHSH = HTUtils.smethod_2(volvoUDSECUInfo_0.Pin);
			return hTVBFExt;
		}
		return null;
	}

	static WebInt()
	{
		string_0 = Resources.ConnStr;
		bool_0 = false;
	}
}
