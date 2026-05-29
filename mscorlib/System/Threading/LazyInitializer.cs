namespace System.Threading
{
	public static class LazyInitializer
	{
		public static T EnsureInitialized<T>(ref T target) where T : class
		{
			return null;
		}

		private static T EnsureInitializedCore<T>(ref T target) where T : class
		{
			return null;
		}

		public static T EnsureInitialized<T>(ref T target, Func<T> valueFactory) where T : class
		{
			return null;
		}

		private static T EnsureInitializedCore<T>(ref T target, Func<T> valueFactory) where T : class
		{
			return null;
		}

		public static T EnsureInitialized<T>(ref T target, ref bool initialized, ref object syncLock, Func<T> valueFactory)
		{
			return default(T);
		}

		private static T EnsureInitializedCore<T>(ref T target, ref bool initialized, ref object syncLock, Func<T> valueFactory)
		{
			return default(T);
		}

		public static T EnsureInitialized<T>(ref T target, ref object syncLock, Func<T> valueFactory) where T : class
		{
			return null;
		}

		private static T EnsureInitializedCore<T>(ref T target, ref object syncLock, Func<T> valueFactory) where T : class
		{
			return null;
		}

		private static object EnsureLockInitialized(ref object syncLock)
		{
			return null;
		}
	}
}
