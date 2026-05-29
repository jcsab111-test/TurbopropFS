using UnityEngine;

public class CaptureImage : MonoBehaviour
{
	public string FileName;

	public int Dim;

	public int Antialiasing;

	private Camera renderCam;

	private RenderTexture renderTex;

	private Texture2D saveTex;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
