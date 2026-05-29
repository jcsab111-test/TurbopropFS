using UnityEngine;

public class CubeCamCapture : MonoBehaviour
{
	public LayerMask CullingMask;

	public FilterMode TexFilter;

	public float NearClipPlane;

	public float FarClipPlane;

	[Space(5f)]
	public string FileName;

	public int Dim;

	[Space(5f)]
	public bool CaptureNow;

	private Camera cubeCam;

	private RenderTexture cubeFaceTex;

	private Texture2D saveTex;

	private int captureDir;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
