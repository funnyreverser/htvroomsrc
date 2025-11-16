using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HTSharedResources;

public class MovingAverage
{
	private readonly Queue<double> queue_0 = new Queue<double>();

	private readonly int int_0 = 8;

	private decimal decimal_0;

	[CompilerGenerated]
	private double double_0;

	public double Average
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		private set
		{
			double_0 = value;
		}
	}

	public MovingAverage(int int_1)
	{
		int_0 = int_1;
	}

	public void AddEntry(double double_1)
	{
		decimal_0 += (decimal)double_1;
		queue_0.Enqueue(double_1);
		if (queue_0.Count > int_0)
		{
			decimal_0 -= (decimal)queue_0.Dequeue();
		}
		Average = (double)(decimal_0 / (decimal)queue_0.Count);
	}

	public void Reset()
	{
		decimal_0 = default(decimal);
		queue_0.Clear();
	}
}
