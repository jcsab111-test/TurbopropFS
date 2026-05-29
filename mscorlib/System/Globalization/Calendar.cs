using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Globalization
{
	[Serializable]
	[ComVisible(true)]
	public abstract class Calendar : ICloneable
	{
		internal int m_currentEraValue;

		[OptionalField(VersionAdded = 2)]
		private bool m_isReadOnly;

		internal int twoDigitYearMax;

		[ComVisible(false)]
		public virtual DateTime MinSupportedDateTime => default(DateTime);

		[ComVisible(false)]
		public virtual DateTime MaxSupportedDateTime => default(DateTime);

		internal virtual int ID => 0;

		internal virtual int BaseCalendarID => 0;

		internal virtual int CurrentEraValue => 0;

		public abstract int[] Eras { get; }

		public virtual int TwoDigitYearMax
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[ComVisible(false)]
		public virtual object Clone()
		{
			return null;
		}

		internal void VerifyWritable()
		{
		}

		internal void SetReadOnlyState(bool readOnly)
		{
		}

		public abstract int GetDayOfMonth(DateTime time);

		public abstract DayOfWeek GetDayOfWeek(DateTime time);

		public abstract int GetDaysInMonth(int year, int month, int era);

		public abstract int GetDaysInYear(int year, int era);

		public abstract int GetEra(DateTime time);

		public abstract int GetMonth(DateTime time);

		public abstract int GetMonthsInYear(int year, int era);

		public abstract int GetYear(DateTime time);

		public virtual bool IsLeapYear(int year)
		{
			return false;
		}

		public abstract bool IsLeapYear(int year, int era);

		public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			return default(DateTime);
		}

		public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era);

		internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result)
		{
			result = default(DateTime);
			return false;
		}

		internal virtual bool IsValidYear(int year, int era)
		{
			return false;
		}

		internal virtual bool IsValidMonth(int year, int month, int era)
		{
			return false;
		}

		internal virtual bool IsValidDay(int year, int month, int day, int era)
		{
			return false;
		}

		public virtual int ToFourDigitYear(int year)
		{
			return 0;
		}

		internal static long TimeToTicks(int hour, int minute, int second, int millisecond)
		{
			return 0L;
		}

		internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue)
		{
			return 0;
		}
	}
}
