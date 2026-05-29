namespace UnityEngine.Advertisements
{
	public interface IUnityAdsInitializationListener
	{
		void OnInitializationComplete();

		void OnInitializationFailed(UnityAdsInitializationError error, string message);
	}
}
