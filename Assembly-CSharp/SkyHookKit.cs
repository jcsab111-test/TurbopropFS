using UnityEngine;

public class SkyHookKit : MonoBehaviour
{
	[Space(4f)]
	public MeshFilter ProceduralRope;

	public Transform[] ProcRopeSectionsLocators;

	[Space(4f)]
	public Transform Balloon;

	public Transform BalloonLODsParent;

	public GameObject BalloonLOD0;

	public GameObject BalloonLOD1;

	public GameObject BalloonLOD2;

	[Space(4f)]
	public MeshFilter ProcRopeBalloon;

	public Transform[] ProcRopeBllnSectionsLocators;

	[Space(4f)]
	public Vector2 ProceduralRopeUV;

	[Space(4f)]
	public ParticleSystem BulbsParticles;

	[HideInInspector]
	public Quaternion UprightRotation;

	private float timerDeploy;

	private float bezierRopeParam;

	private Vector3 vectorDeployNorm;

	private int idxFlashingBulb1;

	private int idxFlashingBulb2;

	private int idxFlashingBulb3;

	private float timeFlashBulbs;

	private int idxCaughtOrCutSection;

	private float lengthCaughtPortion;

	private float lengthMiscPortion;

	private float lengthFreeSections;

	private int idxBalloonLOD;

	private float paramBalloon;

	private GameObject ropeTriggersContainer;

	private Collider balloonTrigger;

	private const int DefaultRopesLayer = 0;

	private const int NumSegments = 18;

	private const int NumFreeSegments = 4;

	private const float NumSegmentsInv = 1f / 18f;

	private const float NumFreeSegmentsInv = 0.25f;

	private const int NumVertsPerSection = 6;

	private static Vector3[] VertsNormsSection;

	public const float LengthRope = 162f;

	public const float RadiusRope = 0.03f;

	private const float LengthSegment = 9f;

	private const float DurationDeployment = 4f;

	private const float DurationDeploymentInv = 0.25f;

	private const float BezierRopeDefaultParam = 0.3f;

	private const float LengthRopeReduced = 158.5f;

	private const float DurationBllnDeployment = 1.5f;

	private const float DurationBllnDeploymentInv = 2f / 3f;

	private const float ParamBalloonOnContour = 1f;

	private const float ParamBalloonWaitOnContour = 3f;

	private const float ParamBalloonAway = 6f;

	private const float ParamBalloonDeflated = 9f;

	private const float SpeedBalloonReleased = 8f;

	private const float LengthCutRopeRemoved = 6f;

	private const float SpeedCutRopeRetraction = 40.5f;

	private const float FreeRopeGravityDropFactor = 0.75f;

	public const byte ReelOngoingFlag = 0;

	public const byte ReelEndingFlag = 1;

	public const byte ReelEndedFlag = 2;

	private const float SpeedSettleItem = 0.5f;

	private const float BulbsDefaultSize = 0.7f;

	private static Color BulbsONColor;

	private static Color BulbsOFFColor;

	private static readonly int[] BulbsIdxSections;

	private static readonly int NumBulbs;

	private static readonly ParticleSystem.Particle[] bufferParticles;

	private const float BulbsFlashDuration = 0.2f;

	public bool IsBalloonGone => false;

	private float TimeNow => 0f;

	private void OnDestroy()
	{
	}

	public void StartDeploy(Transform parentItem, Vector3 localPos)
	{
	}

	public void StartRetract()
	{
	}

	public void SetUnavailable()
	{
	}

	public void SetCaught()
	{
	}

	public void SetReeling()
	{
	}

	public void SetSettling(SkyHook skyHookCaught)
	{
	}

	public void SetStoring(float distLowerItem)
	{
	}

	public void SetCut(Vector3 posCutter, bool balloonHit)
	{
	}

	public void SetDropped(Transform parentItem, Vector3 localPos)
	{
	}

	public void SetSettled(Transform parentItem, Vector3 localPos)
	{
	}

	private void SetThisToParent(Transform parentItem, Vector3 localPos)
	{
	}

	private void SetThisToMissionGlobalParent()
	{
	}

	private Vector3 SetThisToNewPosition(Vector3 pos)
	{
		return default(Vector3);
	}

	private void SetThisToNewLocation(Transform newLoc)
	{
	}

	public bool RefreshDeploy(float dt)
	{
		return false;
	}

	public bool RefreshRetract(float dt)
	{
		return false;
	}

	public void RefreshWhileReady()
	{
	}

	public int RefreshCatch(SkyHook skyHookCaught)
	{
		return 0;
	}

	public Transform RefreshTowed(SkyHook skyHookCaught, float dt, ref byte ropePrepForReel)
	{
		return null;
	}

	public Transform RefreshReeling(SkyHook skyHookCaught, float dt, out byte reelStatusFlag)
	{
		reelStatusFlag = default(byte);
		return null;
	}

	public Transform RefreshStoring(SkyHook skyHookCaught, float dt, out bool settleFinished)
	{
		settleFinished = default(bool);
		return null;
	}

	public bool RefreshCutOrDropped(float dt)
	{
		return false;
	}

	public void RefreshUprightAndLOD(int idxLOD)
	{
	}

	private void RefreshRopeFreeSections(float dt, int idxStartFreeSections, Vector3 deltaTransform)
	{
	}

	private void RefreshRopeReeled(SkyHook skyHookCaught, bool rodReelRope, bool excessRope, bool freeRope)
	{
	}

	private void ResetBeforeDeploy()
	{
	}

	private void ResetAfterRetract()
	{
	}

	private void BezierDeployRetract(float fractionDeploy)
	{
	}

	private void ResetAfterCaught(SkyHook skyHookCaught)
	{
	}

	private void ResetBeforeSettling(SkyHook skyHookCaught)
	{
	}

	private void ResetBeforeStoring(float distLowerItem)
	{
	}

	private void ResetAfterCut(Vector3 posCutter, bool detachBalloon)
	{
	}

	private void ResetAfterDropped(Vector3 deltaTransform)
	{
	}

	private void ResetAfterSettled()
	{
	}

	private void SetRopeLayer(int layerForNear)
	{
	}

	private void ResetBalloon(Transform posRot, bool show)
	{
	}

	private void RefreshBalloonLocation(Transform posRot)
	{
	}

	private void CreateBalloonRope(Vector3 tailPos, int layerForNear = -1)
	{
	}

	private void RefreshBalloonRope(Vector3 tailPos, SkyHook skyHookCaught, float dt)
	{
	}

	private void RefreshReleaseBalloonRope(float dt, int layerForNear = -1)
	{
	}

	private void SetBalloonRopeLayer(int layerForNear)
	{
	}

	private void SetBalloonLocalScale(float scaleFactor)
	{
	}

	private void SetBalloonLOD(int idxLOD)
	{
	}

	public void CreateRopeTriggers(int itemUniqueId)
	{
	}

	private void CreateRopeTrigger(int idx1, int idx2, float rad, Transform parent)
	{
	}

	private void CreateBalloonTrigger(float height, float rad, Transform parent)
	{
	}

	private void DestroyRopeTriggers()
	{
	}

	public bool VerifyBalloonTrigger(Collider trigger)
	{
		return false;
	}

	private void TurnOnOffAllBulbs(bool turnOn)
	{
	}

	private bool CreateBulbs()
	{
		return false;
	}

	private Vector3 GetBulbPosition(int idxBulb)
	{
		return default(Vector3);
	}

	private void RefreshBulbs()
	{
	}
}
