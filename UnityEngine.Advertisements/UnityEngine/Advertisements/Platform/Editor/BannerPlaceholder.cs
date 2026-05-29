namespace UnityEngine.Advertisements.Platform.Editor
{
	public class BannerPlaceholder : MonoBehaviour
	{
		public Texture2D aTexture;

		public BannerPosition BannerPosition;

		public BannerOptions BannerOptions;

		public bool IsShowing;

		private void Awake()
		{
		}

		private void OnGUI()
		{
		}

		public void ShowBanner(BannerPosition bannerPosition, BannerOptions bannerOptions)
		{
		}

		public void HideBanner()
		{
		}

		private static Texture2D BackgroundTexture(int width, int height, Color color)
		{
			return null;
		}

		private static Rect GetBannerRect(BannerPosition position)
		{
			return default(Rect);
		}
	}
}
