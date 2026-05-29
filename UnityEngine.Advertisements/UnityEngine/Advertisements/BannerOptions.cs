namespace UnityEngine.Advertisements
{
	public class BannerOptions
	{
		public delegate void BannerCallback();

		public BannerCallback showCallback { get; set; }

		public BannerCallback hideCallback { get; set; }

		public BannerCallback clickCallback { get; set; }
	}
}
