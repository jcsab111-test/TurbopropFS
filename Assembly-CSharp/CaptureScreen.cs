using UnityEngine;

public class CaptureScreen : MonoBehaviour
{
	public string FileName;

	public int SizeMagnifier;

	[Space(5f)]
	public bool SuppressLights;

	public Light MainLight;

	public Light AuxLight;

	[Range(0f, 1f)]
	public float AmbientVal;

	private int idx;

	private float timer;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
