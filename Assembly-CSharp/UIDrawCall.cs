using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class UIDrawCall : MonoBehaviour
{
	public enum Clipping
	{
		None = 0,
		HardClip = 1,
		AlphaClip = 2,
		SoftClip = 3
	}

	private Transform mTrans;

	private Material mSharedMat;

	private Mesh mMesh0;

	private Mesh mMesh1;

	private MeshFilter mFilter;

	private MeshRenderer mRen;

	private Clipping mClipping;

	private Vector4 mClipRange;

	private Vector2 mClipSoft;

	private Material mMat;

	private Material mDepthMat;

	private int[] mIndices;

	private bool mUseDepth;

	private bool mReset;

	private bool mEven;

	private int mDepth;

	public bool depthPass
	{
		get
		{
			return false;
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

	public Transform cachedTransform => null;

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Texture mainTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int triangles => 0;

	public bool isClipped => false;

	public Clipping clipping
	{
		get
		{
			return default(Clipping);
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

	private Mesh GetMesh(ref bool rebuildIndices, int vertexCount)
	{
		return null;
	}

	private void UpdateMaterials()
	{
	}

	public void Set(BetterList<Vector3> verts, BetterList<Vector3> norms, BetterList<Vector4> tans, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
	}

	private void OnWillRenderObject()
	{
	}

	private void OnDestroy()
	{
	}
}
