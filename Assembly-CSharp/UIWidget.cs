using System;
using UnityEngine;

public abstract class UIWidget : MonoBehaviour
{
	public enum Pivot
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Center = 4,
		Right = 5,
		BottomLeft = 6,
		Bottom = 7,
		BottomRight = 8
	}

	public static BetterList<UIWidget> list;

	[HideInInspector]
	[SerializeField]
	private Color mColor;

	[HideInInspector]
	[SerializeField]
	private Pivot mPivot;

	[HideInInspector]
	[SerializeField]
	private int mDepth;

	protected GameObject mGo;

	protected Transform mTrans;

	protected UIPanel mPanel;

	protected bool mChanged;

	protected bool mPlayMode;

	private bool mStarted;

	private Vector3 mDiffPos;

	private Quaternion mDiffRot;

	private Vector3 mDiffScale;

	private Matrix4x4 mLocalToPanel;

	private bool mVisibleByPanel;

	private float mLastAlpha;

	private UIGeometry mGeom;

	private bool mForceVisible;

	private Vector3 mOldV0;

	private Vector3 mOldV1;

	public bool isVisible => false;

	public Color color
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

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

	public float finalAlpha => 0f;

	public Pivot pivot
	{
		get
		{
			return default(Pivot);
		}
		set
		{
		}
	}

	public int depth
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Vector2 pivotOffset => default(Vector2);

	public GameObject cachedGameObject => null;

	public Transform cachedTransform => null;

	public virtual Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual Texture mainTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public UIPanel panel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual Vector2 relativeSize => default(Vector2);

	public virtual Vector4 relativePadding => default(Vector4);

	public virtual Vector4 border => default(Vector4);

	public virtual bool pixelPerfectAfterResize => false;

	public static BetterList<UIWidget> Raycast(GameObject root, Vector2 mousePos)
	{
		return null;
	}

	public static int CompareFunc(UIWidget left, UIWidget right)
	{
		return 0;
	}

	protected void RemoveFromPanel()
	{
	}

	public void MarkAsChangedLite()
	{
	}

	public virtual void MarkAsChanged()
	{
	}

	public void MarkDepthChanged()
	{
	}

	public void CreatePanel()
	{
	}

	public void CheckLayer()
	{
	}

	[Obsolete("Use ParentHasChanged() instead")]
	public void CheckParent()
	{
	}

	public void ParentHasChanged()
	{
	}

	protected virtual void Awake()
	{
	}

	protected virtual void OnEnable()
	{
	}

	private void Start()
	{
	}

	public virtual void Update()
	{
	}

	protected virtual void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public bool UpdateGeometry(UIPanel p, bool forceVisible)
	{
		return false;
	}

	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
	}

	public virtual void MakePixelPerfect()
	{
	}

	protected virtual void OnStart()
	{
	}

	public virtual void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
	}
}
