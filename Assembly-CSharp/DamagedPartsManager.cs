using UnityEngine;

public class DamagedPartsManager : MonoBehaviour
{
	private sealed class GarbageDamagedParts
	{
		public int ParentMsObjUniqueId;

		public Mission.MsObj ParentMsObj;

		public Transform Repository;

		public GarbageDamagedParts(DamagedPart firstGarbagePart, Transform wrecksParent)
		{
		}

		public void AddGarbage(DamagedPart garbagePart)
		{
		}

		public void TryDump()
		{
		}
	}

	public Transform WrecksParent;

	public float PartsDefaultTimeAlive;

	public float PartsRandomAddedTimeAlive;

	public float UpdateInterval;

	[Space(5f)]
	public GameObject PrefabWreckHitCollider;

	[Space(6f)]
	public DamagedEffect[] DamagedEffects;

	private ArrayR<DamagedPart> parts;

	private float dtPile;

	private ArrayR<GarbageDamagedParts> garbages;

	private float timeRefreshGarbage;

	public float YBelowTheMap => 0f;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void Clear()
	{
	}

	private void Update()
	{
	}

	public void FixedUpdateCallback()
	{
	}

	public DamagedPart AddDamagedPart(GameObject objPart, int initialParentMsObjUniqueId)
	{
		return null;
	}

	public void AddDamagedPart(DamagedPart part, int initialParentMsObjUniqueId)
	{
	}

	public void CreateWreckHitCollider(Vector3 position, Vector3 forward)
	{
	}

	private void CreateWrecksParent()
	{
	}
}
