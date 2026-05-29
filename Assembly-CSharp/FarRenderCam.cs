using UnityEngine;

public class FarRenderCam : MonoBehaviour
{
	public LayerMask CullingMask;

	public CameraClearFlags ClearFlag;

	public FilterMode TexFilterMode;

	public float ThisCamClipPlaneNear;

	public float ThisCamClipPlaneFar;

	public float EnableWhenBelowDist;

	[Space(5f)]
	public GameObject[] FarObjectsToEnable;

	private Camera mainCamera;

	private Camera farCamera;

	private RenderTexture farRenderTex;

	private Renderer destPlane;

	private int status;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnRenderObject()
	{
	}

	private void OnCamPosCalculated(FollowCams followCams)
	{
	}
}
