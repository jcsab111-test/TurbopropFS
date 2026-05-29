using System;
using System.Collections.Generic;
using UnityEngine;

public class MatIllumOcc : MonoBehaviour
{
	[Serializable]
	public sealed class ShadowSlice
	{
		public Transform Trans;

		public Transform TransAux;

		public float DotMinLimit;

		public Transform ChooseSliceTransform(Vector3 lightDir, Vector3 lightPos)
		{
			return null;
		}
	}

	[Serializable]
	public sealed class Occluded
	{
		[HideInInspector]
		public Material OccMaterial;

		public Material SharedMaterial;

		public bool CanCreateCommonMaterial;

		public Renderer[] AffectedRenderers;

		public void SetOcclusion(bool tryUseCommonMat, float lightOcc, float ambientOcc)
		{
		}

		public void RemoveOccMaterial(Material resetToMaterial = null)
		{
		}

		public void ReplaceSharedMaterial(Material newSharedMaterial)
		{
		}

		public bool FindAndReplaceRenderer(Renderer oldRenderer, Renderer newRenderer)
		{
			return false;
		}
	}

	public ShadowSlice[] ShadowSlices;

	[Space(5f)]
	public GameObject PrefabShadowSurf;

	[Space(5f)]
	public float MaxDistProj;

	public float RadiusProj;

	public float YOffsetMin;

	public float YOffsetMax;

	[Space(5f)]
	public float HalfLengthOcc;

	public float MaxRadiusOcc;

	public float FullOccLightStrength;

	public float FullOccAmbientStrength;

	public int OwnLevelOcclusion;

	public int OwnLevelBoostAmbient;

	public CargoBay OwnOpenCargoBay;

	[Space(5f)]
	public List<Occluded> OccludedParts;

	[Space(5f)]
	public Material InteriorSharedMaterial;

	public Renderer[] InteriorAffectedRenderers;

	private MeshFilter shadowMesh;

	private Renderer shadowRenderer;

	private Damageable damageable;

	private PhysSystem physSystem;

	private BoxCollider[] ownTriggerOcc;

	private float crtOcclusion;

	private int levelOcclusion;

	private int levelBoostAmbient;

	private BoxCollider triggerOcc;

	private int lightModificationCount;

	private static ArrayR<Vector3> verts;

	private static ArrayR<Vector2>[] uvs;

	private static ArrayR<Color> colors;

	private static ArrayR<int> indices;

	private static ArrayR<Vector2> vec2D;

	private static readonly Bounds StandardBounds;

	private static readonly string OcclusionTag;

	private const int IdxCharOccLevel = 4;

	private const int IdxCharBoostAmbLevel = 6;

	private const int IdxFirstCharCode = 7;

	public bool HideShadowDueToLOD { get; set; }

	public float CrtOcclusion => 0f;

	public bool OwnOcclusionOnChildren => false;

	public int LevelOcclusionOnChildren => 0;

	public int LevelBoostAmbientOnChildren => 0;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void UpdateShadowMesh()
	{
	}

	private void ComputeShadowSliceUVs(ArrayR<Vector2> uvArr, Vector2 uAxis, Vector2 vAxis, Vector2 center)
	{
	}

	public void FindAndReplaceOccludedPartRenderer(Renderer oldRenderer, Renderer newRenderer)
	{
	}

	public Material GetLiveryMaterial()
	{
		return null;
	}

	public void SetNewLiveryMaterial(string nameLivery)
	{
	}

	public void SetNewColoredMaterial(float[] hsbg)
	{
	}

	public void SetNewInteriorMaterial(string nameInteriorMat)
	{
	}

	public void SetOccluded(int levelOcclusion, int levelBoostAmbient = 0)
	{
	}

	public void SetOccluded(MatIllumOcc source, bool tryUseCommonMat)
	{
	}

	private void OnOutOfProxyParent()
	{
	}

	private void OnTriggerEnter(Collider collider)
	{
	}

	private bool CheckUsableOccluder(Collider collider)
	{
		return false;
	}

	private void ApplyOcclusion(bool tryUseCommonMat = false)
	{
	}

	private void UpdateOcclusion()
	{
	}
}
