using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace HTSharedResources.CommTools.J2534;

public class J2534Message : IList, ICollection, IEnumerable
{
	private class Class1 : IEnumerator
	{
		private int int_0 = -1;

		private readonly J2534Message j2534Message_0;

		public object Current => j2534Message_0[int_0];

		public Class1(J2534Message j2534Message_1)
		{
			j2534Message_0 = j2534Message_1;
		}

		public bool MoveNext()
		{
			if (int_0 < j2534Message_0.Length - 1)
			{
				int_0++;
				return true;
			}
			return false;
		}

		public void Reset()
		{
			int_0 = -1;
		}
	}

	private readonly IntPtr intptr_0 = IntPtr.Zero;

	private int int_0;

	private readonly int int_1;

	public IntPtr Pointer => intptr_0;

	public int Length
	{
		get
		{
			return int_0;
		}
		set
		{
			if (value > int_1)
			{
				throw new Exception("Size error");
			}
			int_0 = value;
		}
	}

	public int MaxLength => int_1;

	public virtual PASSTHRU_MSG this[int int_2]
	{
		get
		{
			if (int_2 > int_0)
			{
				throw new Exception("Index error");
			}
			int num = Marshal.SizeOf(typeof(PASSTHRU_MSG));
			PASSTHRU_MSG pASSTHRU_MSG = new PASSTHRU_MSG
			{
				ProtocolID = (PROTOCOL_TYPE)Marshal.ReadInt32(intptr_0, int_2 * num),
				RxStatus = (uint)Marshal.ReadInt32(intptr_0, int_2 * num + 4),
				TxFlags = (uint)Marshal.ReadInt32(intptr_0, int_2 * num + 8),
				Timestamp = (uint)Marshal.ReadInt32(intptr_0, int_2 * num + 12),
				DataSize = (uint)Marshal.ReadInt32(intptr_0, int_2 * num + 16),
				ExtraDataIndex = (uint)Marshal.ReadInt32(intptr_0, int_2 * num + 20)
			};
			int num2 = Math.Min((int)pASSTHRU_MSG.DataSize, 4128);
			for (int i = 0; i < num2; i++)
			{
				pASSTHRU_MSG.Data[i] = Marshal.ReadByte(intptr_0, int_2 * num + 24 + i);
			}
			return pASSTHRU_MSG;
		}
		set
		{
			if (int_2 > int_0)
			{
				throw new Exception("Index error");
			}
			int num = Marshal.SizeOf(typeof(PASSTHRU_MSG));
			Marshal.WriteInt32(intptr_0, int_2 * num, (int)value.ProtocolID);
			Marshal.WriteInt32(intptr_0, int_2 * num + 4, (int)value.RxStatus);
			Marshal.WriteInt32(intptr_0, int_2 * num + 8, (int)value.TxFlags);
			Marshal.WriteInt32(intptr_0, int_2 * num + 12, (int)value.Timestamp);
			Marshal.WriteInt32(intptr_0, int_2 * num + 16, (int)value.DataSize);
			Marshal.WriteInt32(intptr_0, int_2 * num + 20, (int)value.ExtraDataIndex);
			int num2 = Math.Min((int)value.DataSize, 4128);
			for (int i = 0; i < num2; i++)
			{
				Marshal.WriteByte(intptr_0, int_2 * num + 24 + i, value.Data[i]);
			}
		}
	}

	public bool IsReadOnly => false;

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			this[index] = (PASSTHRU_MSG)value;
		}
	}

	public bool IsFixedSize => false;

	public bool IsSynchronized => false;

	public int Count => Length;

	public object SyncRoot
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public J2534Message(IntPtr intptr_1, int int_2)
	{
		intptr_0 = intptr_1;
		int_0 = int_2;
		int_1 = int_2 + 1;
		if (int_0 > int_1)
		{
			throw new Exception("Size error");
		}
	}

	public J2534Message(IntPtr intptr_1, int int_2, int int_3)
	{
		intptr_0 = intptr_1;
		int_0 = int_2;
		int_1 = int_3;
		if (int_0 > int_1)
		{
			throw new Exception("Size error");
		}
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void Insert(int index, object value)
	{
		throw new NotSupportedException();
	}

	public void Remove(object value)
	{
		throw new NotSupportedException();
	}

	public bool Contains(object value)
	{
		return IndexOf(value) != -1;
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public int IndexOf(object value)
	{
		PASSTHRU_MSG pASSTHRU_MSG = (PASSTHRU_MSG)value;
		int num = Marshal.SizeOf(typeof(PASSTHRU_MSG));
		int num2 = 0;
		while (true)
		{
			if (num2 < Length)
			{
				if (pASSTHRU_MSG.ProtocolID == (PROTOCOL_TYPE)Marshal.ReadInt32(intptr_0, num2 * num) && pASSTHRU_MSG.RxStatus == (uint)Marshal.ReadInt32(intptr_0, num2 * num + 4) && pASSTHRU_MSG.TxFlags == (uint)Marshal.ReadInt32(intptr_0, num2 * num + 8) && pASSTHRU_MSG.Timestamp == (uint)Marshal.ReadInt32(intptr_0, num2 * num + 12) && pASSTHRU_MSG.DataSize == (uint)Marshal.ReadInt32(intptr_0, num2 * num + 16) && pASSTHRU_MSG.ExtraDataIndex == (uint)Marshal.ReadInt32(intptr_0, num2 * num + 20))
				{
					int num3 = Math.Min((int)pASSTHRU_MSG.DataSize, 4128);
					for (int i = 0; i < num3; i++)
					{
						pASSTHRU_MSG.Data[i] = Marshal.ReadByte(intptr_0, num2 * num + 24 + i);
					}
					bool flag = true;
					for (int j = 0; j < Length; j++)
					{
						if (pASSTHRU_MSG.Data[j] != Marshal.ReadByte(intptr_0, num2 * num + 24 + j))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				num2++;
				continue;
			}
			return -1;
		}
		return num2;
	}

	public int Add(object value)
	{
		throw new NotSupportedException();
	}

	public void CopyTo(Array array, int index)
	{
		throw new NotSupportedException();
	}

	public IEnumerator GetEnumerator()
	{
		return new Class1(this);
	}
}
