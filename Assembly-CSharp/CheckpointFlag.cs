using UnityEngine;

public class CheckpointFlag : Checkpoint
{
	[Space(5f)]
	public Transform Flag;

	public Transform Ring1;

	public Transform Ring2;

	public Transform[] Sectors;

	private float anim;

	private Vector3 speedEffect;

	private const float RingsRotateSpeed = 90f;

	private const float AnimDissociateTimeInv = 0.5f;

	private const float AnimDissociateSpeed = 250f;

	private const float AnimDissociateSpeedAux = 800f;

	private const float AnimDissociateSpeedAuxMax = 2000f;

	private static float AngleRotation;

	private static Quaternion Rotation;

	public const float RadiusForScaleOne = 3.5f;

	public override float Scale => 0f;

	protected override void Start()
	{
	}

	protected override void CalculateExtents()
	{
	}

	protected override void Update()
	{
	}

	public override bool IsUsableBy(PhysTypeSystem physSystemType)
	{
		return false;
	}

	public override Collected CheckCollected(PhysSystem[] physSystems, int layerMask = 0)
	{
		return default(Collected);
	}

	public override void SetCollectedData(PhysSystem physSystem)
	{
	}

	public void ResetSectorsPos()
	{
	}

	private void RotateElements(float ang)
	{
	}

	private void DissociateSectors(float dist, Vector3 vec)
	{
	}

	public override void SetNextState(bool reset)
	{
	}

	public override void ChangeVisibility(bool trySetVisible)
	{
	}

	public virtual void SetScale(float scale, bool atRuntime = false)
	{
	}
}
