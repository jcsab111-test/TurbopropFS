namespace UnityEngine.Advertisements
{
	public class BannerLoadOptions
	{
		public delegate void LoadCallback();

		public delegate void ErrorCallback(string message);

		public LoadCallback loadCallback { get; set; }

		public ErrorCallback errorCallback { get; set; }
	}
}
