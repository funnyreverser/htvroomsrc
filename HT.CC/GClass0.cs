using System;
using System.Numerics;
using System.Security.Cryptography;

namespace HT.CC;

public static class GClass0
{
	public static byte[] PrivateEncryption(this RSACryptoServiceProvider rsacryptoServiceProvider_0, byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("data");
		}
		if (rsacryptoServiceProvider_0.PublicOnly)
		{
			throw new InvalidOperationException("Private key is not loaded");
		}
		int num = rsacryptoServiceProvider_0.KeySize / 8 - 6;
		if (byte_0.Length > num)
		{
			throw new ArgumentOutOfRangeException("data", $"Maximum data length for the current key size ({rsacryptoServiceProvider_0.KeySize} bits) is {num} bytes (current length: {byte_0.Length} bytes)");
		}
		BigInteger value = smethod_0(smethod_1(byte_0));
		RSAParameters rSAParameters = rsacryptoServiceProvider_0.ExportParameters(includePrivateParameters: true);
		BigInteger exponent = smethod_0(rSAParameters.D);
		BigInteger modulus = smethod_0(rSAParameters.Modulus);
		return BigInteger.ModPow(value, exponent, modulus).ToByteArray();
	}

	public static byte[] PublicDecryption(this RSACryptoServiceProvider rsacryptoServiceProvider_0, byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("cipherData");
		}
		BigInteger value = new BigInteger(byte_0);
		RSAParameters rSAParameters = rsacryptoServiceProvider_0.ExportParameters(includePrivateParameters: false);
		BigInteger exponent = smethod_0(rSAParameters.Exponent);
		BigInteger modulus = smethod_0(rSAParameters.Modulus);
		byte[] array = BigInteger.ModPow(value, exponent, modulus).ToByteArray();
		byte[] array2 = new byte[array.Length - 1];
		Array.Copy(array, array2, array2.Length);
		array2 = smethod_2(array2);
		Array.Reverse(array2);
		return array2;
	}

	private static BigInteger smethod_0(byte[] byte_0)
	{
		byte[] array = (byte[])byte_0.Clone();
		Array.Reverse(array);
		byte[] array2 = new byte[array.Length + 1];
		Array.Copy(array, array2, array.Length);
		return new BigInteger(array2);
	}

	private static byte[] smethod_1(byte[] byte_0)
	{
		Random random = new Random();
		byte[] array = new byte[4];
		random.NextBytes(array);
		array[0] = (byte)(array[0] | 0x80);
		byte[] array2 = new byte[byte_0.Length + 4];
		Array.Copy(array, array2, 4);
		Array.Copy(byte_0, 0, array2, 4, byte_0.Length);
		return array2;
	}

	private static byte[] smethod_2(byte[] byte_0)
	{
		byte[] array = new byte[byte_0.Length - 4];
		Array.Copy(byte_0, array, array.Length);
		return array;
	}
}
