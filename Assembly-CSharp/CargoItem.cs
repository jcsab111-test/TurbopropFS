using UnityEngine;

public class CargoItem : MonoBehaviour
{
	public float HalfLength;

	public float HalfWidth;

	[Space(5f)]
	public bool CanBeAirdropped;

	public bool CanBeJettisoned;

	public float TensorInertia;

	public float TiltingAngDropOut;

	[Space(5f)]
	public MatIllumOcc MatIllumOcclusion;

	[Space(5f)]
	public Transform HookLocator;

	public Transform[] RopeLocators;

	protected CargoBay insideCargoBay;

	protected Vector3? transferDest;

	protected Vector3 transferDir;

	protected bool droppedOut;

	protected Rigidbody tempRigidBody;

	public const float SpeedDropStartMin = 2.777778f;

	public const float SpeedDropOut = 8.333334f;

	public const int InsideTriggerFlag = 1;

	public const int BoxesNumDefault = 10;

	public const float BoxesLatitudeTwoRows = 0.75f;

	public const float BoxesLongitudeStride = 2f;

	public const float BoxesLongitudeHalfStride = 1f;

	public virtual Rigidbody OwnRigid => null;

	public float Length => 0f;

	public bool InTransfer => false;

	public bool InDropOut => false;

	public float CrtLongitude { get; set; }

	public float CrtLatitude { get; set; }

	public float CrtRow => 0f;

	public virtual CargoBay InsideCargoBay
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int DroppableFromCargoBay => 0;

	public virtual bool DroppedOut
	{
		set
		{
		}
	}

	protected float TiltingAngSpeedDropOut => 0f;

	public virtual bool IsFullyDestroyed => false;

	public virtual bool NeedsSpecialLocInCargoBay => false;

	public int Flag { get; set; }

	public virtual float GetSpecialLocInCargoBay(CargoBay cargoBay, out float rotation)
	{
		rotation = default(float);
		return 0f;
	}

	public static float BoxesStartLongitudeTwoRows(int numBoxes = 10)
	{
		return 0f;
	}

	public void StartTransferLocal(Vector3 transferDest, Vector3 transferDir)
	{
	}

	public bool UpdateTransferLocal(float maxDistDelta, Transform cargoBayPivot)
	{
		return false;
	}

	public void StartTransfer(Vector3 transferDest, Vector3 transferDir)
	{
	}

	public bool UpdateTransfer(float maxDistDelta)
	{
		return false;
	}

	public virtual void StartDropOut(float delay)
	{
	}

	public virtual bool UpdateDropOut(float dt, Vector3 dirNormal)
	{
		return false;
	}

	protected float GetDropOutDistDelta(float dt)
	{
		return 0f;
	}

	public void SetParentAsCargoBayPivot(CargoBay cargoBay, bool setParent)
	{
	}

	public Rigidbody SetRigid(bool setKinematic = false, bool forceInterpolate = false)
	{
		return null;
	}

	public void SetStandaloneRigidAtStart()
	{
	}

	public Rigidbody SetRigidOnCutLoose()
	{
		return null;
	}

	private void SetRigidOutOfCargoBay(CargoBay cargoBay, bool whenDroppingOut)
	{
	}

	public void SetOcclusionInside(MatIllumOcc cargoBayMatIllumOcc)
	{
	}

	protected void TryRemoveOcclusionOnOut()
	{
	}

	public virtual bool NotifiedCargoBayMostlyDestroyed(CargoBay cargoBay)
	{
		return false;
	}
}
