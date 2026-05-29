using UnityEngine;

[ExecuteInEditMode]
public class EasySuspension : MonoBehaviour
{
	[Range(0f, 20f)]
	public float naturalFrequency;

	[Range(0f, 3f)]
	public float dampingRatio;

	[Range(-1f, 1f)]
	public float forceShift;

	public bool setSuspensionAppPoint;

	public bool setSuspensionDistance;

	private void Update()
	{
	}
}
