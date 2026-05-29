using UnityEngine;

public class CheckpointNormal : Checkpoint
{
	[Space(5f)]
	public Transform[] Pieces;

	protected float anim;

	protected Vector3 speedEffect;

	protected const float Indent = 0.2f;

	protected const float AnimRotateTimeInv = 1.25f;

	protected const float AnimRotateSpeed = 225f;

	protected const float AnimDissociateTimeInv = 0.5f;

	protected const float AnimDissociateSpeed = 150f;

	protected const float AnimDissociateSpeedAux = 800f;

	protected const float AnimDissociateSpeedAuxMax = 2000f;

	public const float SizeForScaleOne = 12f;

	public const float HalfHeightScaleOne = 4f;

	public override float Scale => 0f;

	protected override void Start()
	{
	}

	protected override void CalculateExtents()
	{
	}

	private void OnDestroy()
	{
	}

	protected override void Update()
	{
	}

	public override bool IsUsableBy(PhysTypeSystem physSystemType)
	{
		return false;
	}

	public override void SetCollectedData(PhysSystem physSystem)
	{
	}

	public void ResetPiecesPos(bool activePos = false)
	{
	}

	private void RotatePieces(float ang)
	{
	}

	private void DissociatePieces(float dist, Vector3 vec)
	{
	}

	public override void SetNextState(bool reset)
	{
	}

	public override void ChangeVisibility(bool trySetVisible)
	{
	}

	public static CheckpointNormal Create(int id, Vector3 position, Quaternion rotation, Checkpoint prevCheckpoint, Mission mission, float scale, MissionsManager manager = null)
	{
		return null;
	}

	public virtual void SetScale(float scale, bool atRuntime = false)
	{
	}
}
