using UnityEngine;

public class Thunder : MonoBehaviour
{
	private AudioSource audioSource;

	private float delay;

	private const float ArcadeSpeedOfSoundInv = 0.00025f;

	public void InitThunder(TimeWeatherManager.ThunderSound thunderSound, int distFactor, int sideFactor, float range)
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}
}
