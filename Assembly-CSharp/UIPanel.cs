using UnityEngine;

[AddComponentMenu("NGUI/UI/Panel")]
[ExecuteInEditMode]
public class UIPanel : MonoBehaviour
{
	public enum DebugInfo
	{
		None = 0,
		Gizmos = 1,
		Geometry = 2
	}

	public delegate void OnChangeDelegate();

	public OnChangeDelegate onChange;

	public bool sortByDepth;

	public bool showInPanelTool;

	public bool generateNormals;

	public bool depthPass;

	public bool widgetsAreStatic;

	public bool cullWhileDragging;

	[HideInInspector]
	public Matrix4x4 worldToLocal;

	[SerializeField]
	[HideInInspector]
	private float mAlpha;

	[SerializeField]
	[HideInInspector]
	private DebugInfo mDebugInfo;

	[SerializeField]
	[HideInInspector]
	private UIDrawCall.Clipping mClipping;

	[SerializeField]
	[HideInInspector]
	private Vector4 mClipRange;

	[SerializeField]
	[HideInInspector]
	private Vector2 mClipSoftness;

	private BetterList<UIWidget> mWidgets;

	private BetterList<Material> mChanged;

	private BetterList<UIDrawCall> mDrawCalls;

	private BetterList<Vector3> mVerts;

	private BetterList<Vector3> mNorms;

	private BetterList<Vector4> mTans;

	private BetterList<Vector2> mUvs;

	private BetterList<Color32> mCols;

	private GameObject mGo;

	private Transform mTrans;

	private Camera mCam;

	private int mLayer;

	private bool mDepthChanged;

	private float mCullTime;

	private float mUpdateTime;

	private float mMatrixTime;

	private static float[] mTemp;

	private Vector2 mMin;

	private Vector2 mMax;

	private UIPanel[] mChildPanels;

	public GameObject cachedGameObject => null;

	public Transform cachedTransform => null;

	public float alpha
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public DebugInfo debugInfo
	{
		get
		{
			return default(DebugInfo);
		}
		set
		{
		}
	}

	public UIDrawCall.Clipping clipping
	{
		get
		{
			return default(UIDrawCall.Clipping);
		}
		set
		{
		}
	}

	public Vector4 clipRange
	{
		get
		{
			return default(Vector4);
		}
		set
		{
		}
	}

	public Vector2 clipSoftness
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public BetterList<UIWidget> widgets => null;

	public BetterList<UIDrawCall> drawCalls => null;

	public void SetAlphaRecursive(float val, bool rebuildList)
	{
	}

	private bool IsVisible(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		return false;
	}

	public bool IsVisible(Vector3 worldPos)
	{
		return false;
	}

	public bool IsVisible(UIWidget w)
	{
		return false;
	}

	public void MarkMaterialAsChanged(Material mat, bool sort)
	{
	}

	public void AddWidget(UIWidget w)
	{
	}

	public void RemoveWidget(UIWidget w)
	{
	}

	private UIDrawCall GetDrawCall(Material mat, bool createIfMissing)
	{
		return null;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void UpdateTransformMatrix()
	{
	}

	public void UpdateDrawcalls()
	{
	}

	private void Fill(Material mat)
	{
	}

	private void LateUpdate()
	{
	}

	public void Refresh()
	{
	}

	public Vector3 CalculateConstrainOffset(Vector2 min, Vector2 max)
	{
		return default(Vector3);
	}

	public bool ConstrainTargetToBounds(Transform target, ref Bounds targetBounds, bool immediate)
	{
		return false;
	}

	public bool ConstrainTargetToBounds(Transform target, bool immediate)
	{
		return false;
	}

	private static void SetChildLayer(Transform t, int layer)
	{
	}

	public static UIPanel Find(Transform trans, bool createIfMissing)
	{
		return null;
	}

	public static UIPanel Find(Transform trans)
	{
		return null;
	}
}
