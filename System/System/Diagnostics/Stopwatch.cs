namespace System.Diagnostics
{
	public class Stopwatch
	{
		public static readonly long Frequency;

		public static readonly bool IsHighResolution;

		private long elapsed;

		private long started;

		private bool is_running;

		public TimeSpan Elapsed => default(TimeSpan);

		public long ElapsedMilliseconds => 0L;

		public long ElapsedTicks => 0L;

		public static long GetTimestamp()
		{
			return 0L;
		}

		public void Start()
		{
		}

		public void Stop()
		{
		}

		public void Restart()
		{
		}
	}
}
