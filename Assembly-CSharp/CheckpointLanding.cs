using UnityEngine;

public sealed class CheckpointLanding : Checkpoint
{
	[Space(5f)]
	public Transform[] Corners;

	[Space(5f)]
	public float MaxSpeedToCollect;

	public bool GroundOnly;

	public PhysTypeSystem RestrictedTo;

	[Space(5f)]
	public Transform FocalTransform;

	[TextArea(1, 3)]
	[Space(5f)]
	public string MessageBefore;

	[TextArea(1, 3)]
	public string MessageAfter;

	public const float HeightFromGroundScaleOne = 0.35f;

	private const float DissociateHeight = 200f;

	private const float DissociateMinSpeed = 1f;

	private const float DissociateMaxSpeed = 1000f;

	private const float CargoTriggerMinHeight = 20f;

	private const float CustomMessageTime = 40f;

	public override float Scale => 0f;

	public override Transform FocalTrans => null;

	public bool StopToCollect => false;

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

	public override Collected CheckCollected(PhysSystem[] physSystems, int layerMask)
	{
		return default(Collected);
	}

	public override void SetNextState(bool reset)
	{
	}

	public override void ChangeVisibility(bool trySetVisible)
	{
	}

	public override float GetMessageText(bool after, out string title, out string msg)
	{
		title = null;
		msg = null;
		return 0f;
	}

	private void ResetCorners()
	{
	}

	private void OnTriggerEnter(Collider collider)
	{
	}

	private void OnTriggerExit(Collider collider)
	{
	}

	public static CheckpointLanding Create(int id, Vector3 position, Quaternion rotation, Checkpoint prevCheckpoint, Mission mission, float scale, MissionsManager manager = null)
	{
		return null;
	}

	public float GetWidth()
	{
		return 0f;
	}

	public void SetWidth(float width)
	{
	}

	public float GetLength()
	{
		return 0f;
	}

	public void SetLength(float length)
	{
	}

	public void SetScale(float scale, bool newOne = false)
	{
	}
}
