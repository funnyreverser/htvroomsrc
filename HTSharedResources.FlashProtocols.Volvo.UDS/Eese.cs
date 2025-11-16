using System;

namespace HTSharedResources.FlashProtocols.Volvo.UDS;

public static class Eese
{
	public static byte[] Calculate(byte[] byte_0, byte[] byte_1)
	{
		if (byte_0.Length != 5)
		{
			throw new Exception("Wrong length of fix data");
		}
		if (byte_1.Length != 3)
		{
			throw new Exception("Wrong length of seed data");
		}
		ulong ulong_ = ((((((((((((((ulong)byte_0[4] << 8) | byte_0[3]) << 8) | byte_0[2]) << 8) | byte_0[1]) << 8) | byte_0[0]) << 8) | byte_1[2]) << 8) | byte_1[1]) << 8) | byte_1[0];
		uint num = 12927401u;
		for (byte b = 0; b < 64; b++)
		{
			uint num2 = (num >> 1) | ((smethod_1(num, 0) ^ smethod_0(ulong_, b)) << 23);
			num = (num2 & 0xEF6FD7) | ((smethod_1(num2, 20) ^ smethod_1(num2, 23)) << 20) | ((smethod_1(num2, 15) ^ smethod_1(num2, 23)) << 15) | ((smethod_1(num2, 12) ^ smethod_1(num2, 23)) << 12) | ((smethod_1(num2, 5) ^ smethod_1(num2, 23)) << 5) | ((smethod_1(num2, 3) ^ smethod_1(num2, 23)) << 3);
		}
		return new byte[3]
		{
			(byte)((num & 0xFF0) >> 4),
			(byte)(((num & 0xF000) >> 8) | ((num & 0xF00000) >> 20)),
			(byte)(((num & 0xF) << 4) | ((num & 0xF0000) >> 16))
		};
	}

	private static uint smethod_0(ulong ulong_0, byte byte_0)
	{
		return (uint)((int)(ulong_0 >> (int)byte_0) & 1);
	}

	private static uint smethod_1(uint uint_0, byte byte_0)
	{
		return (uint_0 >> (int)byte_0) & 1;
	}
}
