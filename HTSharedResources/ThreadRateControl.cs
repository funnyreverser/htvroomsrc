using System;
using System.Diagnostics;
using System.Threading;

namespace HTSharedResources;

public class ThreadRateControl
{
	private double double_0;

	private double double_1;

	private int int_0;

	private double double_2;

	private double double_3;

	private readonly MovingAverage movingAverage_0 = new MovingAverage(20);

	private readonly Stopwatch stopwatch_0 = Stopwatch.StartNew();

	public double LoopTime => double_3;

	public double AverageLoopTime => movingAverage_0.Average;

	public void Start()
	{
		stopwatch_0.Reset();
		stopwatch_0.Start();
		double_0 = (double)stopwatch_0.ElapsedMilliseconds / 1000.0;
		double_2 = double_0;
	}

	public void Stop()
	{
		stopwatch_0.Reset();
		stopwatch_0.Stop();
		movingAverage_0.Reset();
	}

	public void DoRateControl(int int_1)
	{
		double_3 = (double_0 - double_2) * 1000.0;
		movingAverage_0.AddEntry(double_3);
		do
		{
			double_1 = (double)stopwatch_0.ElapsedMilliseconds / 1000.0;
			int_0 = (int)((double_1 - double_0) * 1000.0);
			if (int_0 < int_1)
			{
				try
				{
					Thread.Sleep(Math.Abs(int_1 - int_0));
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.ToString());
				}
			}
		}
		while (int_0 < int_1);
		double_2 = double_0;
		double_0 = (double)stopwatch_0.ElapsedMilliseconds / 1000.0;
	}
}
