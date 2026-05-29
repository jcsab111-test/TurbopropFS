using UnityEngine;

public class RealDTUpdate : MonoBehaviour
{
	private float lastTime;

	public float RealDT { get; private set; }

	public bool IsApplicationQuitting { get; private set; }

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnDestroy()
	{
	}
}
