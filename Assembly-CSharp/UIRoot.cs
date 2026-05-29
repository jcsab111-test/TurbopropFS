using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Root")]
public class UIRoot : MonoBehaviour
{
	public enum Scaling
	{
		PixelPerfect = 0,
		FixedSize = 1,
		FixedSizeOnMobiles = 2
	}

	private static List<UIRoot> mRoots;

	public Scaling scalingStyle;

	[HideInInspector]
	public bool automatic;

	public int manualHeight;

	public int minimumHeight;

	public int maximumHeight;

	private Transform mTrans;

	public static List<UIRoot> list => null;

	public int activeHeight => 0;

	public float pixelSizeAdjustment => 0f;

	public static float GetPixelSizeAdjustment(GameObject go)
	{
		return 0f;
	}

	public float GetPixelSizeAdjustment(int height)
	{
		return 0f;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static void Broadcast(string funcName)
	{
	}

	public static void Broadcast(string funcName, object param)
	{
	}
}
