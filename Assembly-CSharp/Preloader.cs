using UnityEngine;

public class Preloader : MonoBehaviour
{
	public Transform Thumb;

	public float ThumbMinX;

	public float ThumbMaxX;

	public bool AllowSceneActivation;

	private int loading;

	private float timer;

	private AsyncOperation asyncOP;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}
}
