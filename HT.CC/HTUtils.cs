using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace HT.CC;

public class HTUtils
{
	public enum RSAKeyValues
	{
		KEY1024 = 0x400,
		KEY2048 = 0x800,
		KEY4096 = 0x1000
	}

	public static string smethod_0()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		return DateTime.UtcNow.ToString("M\\/d\\/yyyy");
	}

	public static string smethod_1(string string_0)
	{
		byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(string_0));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static string smethod_2(byte[] byte_0)
	{
		byte[] array = MD5.Create().ComputeHash(byte_0);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static bool VerifyMd5Hash(string string_0, string string_1)
	{
		string x = smethod_1(string_0);
		StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
		if (ordinalIgnoreCase.Compare(x, string_1) == 0)
		{
			return true;
		}
		return false;
	}

	public static bool VerifyMd5Hash(byte[] byte_0, string string_0)
	{
		string x = smethod_2(byte_0);
		StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
		if (ordinalIgnoreCase.Compare(x, string_0) == 0)
		{
			return true;
		}
		return false;
	}

	public static byte[] Compress(byte[] byte_0)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		gZipStream.Write(byte_0, 0, byte_0.Length);
		gZipStream.Close();
		return memoryStream.ToArray();
	}

	public static byte[] Decompress(byte[] byte_0)
	{
		using MemoryStream stream = new MemoryStream(byte_0);
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		gZipStream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	public static Tuple<string, string> CreateKeyPair(RSAKeyValues rsakeyValues_0)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider((int)rsakeyValues_0);
		string item = Convert.ToBase64String(rSACryptoServiceProvider.ExportCspBlob(includePrivateParameters: true));
		string item2 = Convert.ToBase64String(rSACryptoServiceProvider.ExportCspBlob(includePrivateParameters: false));
		return new Tuple<string, string>(item, item2);
	}

	public static byte[] EncryptKey(string string_0, byte[] byte_0)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.ImportCspBlob(Convert.FromBase64String(string_0));
		return rSACryptoServiceProvider.PrivateEncryption(byte_0);
	}

	public static byte[] DecryptKey(string string_0, byte[] byte_0)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.ImportCspBlob(Convert.FromBase64String(string_0));
		return rSACryptoServiceProvider.PublicDecryption(byte_0);
	}

	public static byte[] EncryptKeyPublic(string string_0, byte[] byte_0)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.ImportCspBlob(Convert.FromBase64String(string_0));
		return rSACryptoServiceProvider.Encrypt(byte_0, fOAEP: false);
	}

	public static byte[] DecryptKeyPrivate(string string_0, byte[] byte_0)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.ImportCspBlob(Convert.FromBase64String(string_0));
		return rSACryptoServiceProvider.Decrypt(byte_0, fOAEP: false);
	}

	public static byte[] smethod_3(byte[] byte_0, byte[] byte_1, byte[] byte_2)
	{
		if (byte_0 != null)
		{
			ICryptoTransform transform = new AesCryptoServiceProvider
			{
				Padding = PaddingMode.ANSIX923
			}.CreateEncryptor(byte_1, byte_2);
			using MemoryStream memoryStream = new MemoryStream();
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				cryptoStream.Write(byte_0, 0, byte_0.Length);
			}
			return memoryStream.ToArray();
		}
		return null;
	}

	public static byte[] smethod_4(byte[] byte_0, byte[] byte_1, byte[] byte_2)
	{
		if (byte_0 != null)
		{
			ICryptoTransform transform = new AesCryptoServiceProvider
			{
				Padding = PaddingMode.ANSIX923
			}.CreateDecryptor(byte_1, byte_2);
			List<byte> list = new List<byte>();
			using (MemoryStream stream = new MemoryStream(byte_0))
			{
				using CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
				for (int num = cryptoStream.ReadByte(); num != -1; num = cryptoStream.ReadByte())
				{
					list.Add((byte)num);
				}
			}
			return list.ToArray();
		}
		return null;
	}

	private static string smethod_5(UserLicense userLicense_0)
	{
		string text = "";
		for (int i = 0; i < userLicense_0.VIN.Length; i++)
		{
			if (i % 3 == 0 || i % 4 == 0 || i % 2 == 0)
			{
				text += userLicense_0.VIN[i];
			}
			for (int j = i; j < userLicense_0.Name.Length / ((i == 0) ? 1 : i); j++)
			{
				if (j % 3 == 0 || j % 5 == 0 || j % 6 == 0)
				{
					text += userLicense_0.Name[j];
				}
			}
			for (int k = i; k < userLicense_0.Make.Length / ((i == 0) ? 1 : i); k++)
			{
				if (k % 2 == 0 || k % 3 == 0)
				{
					text += userLicense_0.Make[k];
				}
			}
		}
		text = text.Replace(' ', '.');
		text += Convert.ToBase64String(Encoding.UTF8.GetBytes(userLicense_0.Year.ToString()));
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
	}

	private static string smethod_6(UserLicense userLicense_0)
	{
		string text = "";
		for (int i = 0; i < userLicense_0.VIN.Length; i++)
		{
			if (i % 3 == 0 || i % 5 == 0 || i % 7 == 0)
			{
				text += userLicense_0.VIN[i];
			}
			for (int j = i; j < userLicense_0.Name.Length / ((i == 0) ? 1 : i); j++)
			{
				if (j % 4 == 0 || j % 6 == 0 || j % 9 == 0)
				{
					text += userLicense_0.Name[j];
				}
			}
			for (int k = i; k < userLicense_0.Model.Length / ((i == 0) ? 1 : i); k++)
			{
				if (k % 2 == 0 || k % 3 == 0)
				{
					text += userLicense_0.Model[k];
				}
			}
		}
		text = text.Replace(' ', '.');
		text += Convert.ToBase64String(Encoding.UTF8.GetBytes(userLicense_0.Year.ToString()));
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
	}

	public static IEnumerable<int> PatternAt(byte[] byte_0, byte[] byte_1)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < byte_0.Length - byte_1.Length; i++)
		{
			if (IsMatch(byte_0, i, byte_1))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public static bool IsMatch(byte[] byte_0, int int_0, byte[] byte_1)
	{
		if (byte_1.Length > byte_0.Length - int_0)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < byte_1.Length)
			{
				if (byte_0[int_0 + num] != byte_1[num])
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static byte[] StringToByteArray(string string_0)
	{
		return (from x in Enumerable.Range(0, string_0.Length)
			where x % 2 == 0
			select Convert.ToByte(string_0.Substring(x, 2), 16)).ToArray();
	}

	public static bool CheckEqual(byte[] byte_0, byte[] byte_1)
	{
		if (byte_0.Length != byte_1.Length)
		{
			return false;
		}
		bool flag = true;
		for (int i = 0; i < byte_0.Length; i++)
		{
			flag &= byte_0[i] == byte_1[i];
		}
		return flag;
	}

	public static string smethod_7(string string_0)
	{
		if (string_0.Length % 2 != 0)
		{
			throw new ArgumentException("input has incorrect length!");
		}
		byte[] array = new byte[string_0.Length / 2];
		for (int i = 0; i < string_0.Length; i += 2)
		{
			array[i / 2] = Convert.ToByte(string_0.Substring(i, 2), 16);
		}
		return Encoding.ASCII.GetString(array);
	}

	public static string GetValidStringWithSpaces(string string_0)
	{
		return new string(string_0.Where((char c) => char.IsLetterOrDigit(c) || c == ' ').ToArray());
	}
}
