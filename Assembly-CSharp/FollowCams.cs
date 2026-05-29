using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FollowCams : MonoBehaviour
{
	public delegate void CamPosMoveDelegate(FollowCams followCams);

	private sealed class CamPosMoveReceiver
	{
		public GameObject Receiver;

		public CamPosMoveDelegate Function;

		public int CallOrder;

		public CamPosMoveReceiver(GameObject receiver, CamPosMoveDelegate func, int callOrder)
		{
		}
	}

	public delegate void WorldReposDelegate(Vector3 deltaVector);

	private sealed class WorldReposReceiver
	{
		public GameObject Receiver;

		public WorldReposDelegate Function;

		public int CallOrder;

		public WorldReposReceiver(GameObject receiver, WorldReposDelegate func, int callOrder)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CSetReducedDistHeightFactor_003Ed__209 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FollowCams _003C_003E4__this;

		public float time;

		public float newDistFactor;

		public float newHeightFactor;

		private float _003CinitialDistFactor_003E5__2;

		private float _003CinitialHeightFactor_003E5__3;

		private float _003CinitialTime_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSetReducedDistHeightFactor_003Ed__209(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public Camera NearCamera;

	public Camera FarCamera;

	public GameObject[] FarObjectsToEnable;

	[Space(4f)]
	public CamPivot.Flavour[] CamFlavours;

	[Space(8f)]
	public int DebugNumCamPosMoveReceivers;

	public int DebugNumWorldReposReceivers;

	[Space(4f)]
	public float RepositionThreshold;

	public List<Transform> RepositionObjects;

	[Space(8f)]
	public AudioListener AudioListener;

	public AudioClip WindClip;

	[Range(0f, 1f)]
	public float WindVolume;

	public float WindMinPitch;

	public float WindMaxPitch;

	public float WindMaxSpeed;

	public float WindMaxSpeedPerson;

	[Space(8f)]
	public float ShakeSpringCoefInterior;

	public float ShakeSpringCoefExterior;

	public float ShakeDamperCoef;

	[Space(8f)]
	public float PersonNearPlaneMin;

	public float PersonNearPlaneMed;

	public LayerMask PersonNearCheckLayers;

	[Space(8f)]
	public float SeatedNearPlaneMin;

	[Space(8f)]
	[Range(0.5f, 4f)]
	public float PanSensitivity;

	public float LimitViewAngleSideMin;

	public float LimitViewAngleSide;

	public float LimitViewAngleUp;

	public float LimitViewAngleDn;

	public float InsideZoomRateMouse;

	public float InsideZoomRatePinch;

	public GameObject[] HUDItemsUI;

	[Space(8f)]
	[Range(0f, 0.1f)]
	public float HeightLerp;

	[Range(0.01f, 0.1f)]
	public float RotationLerp;

	[Space(5f)]
	public bool LookAtPivot;

	public int SmoothVersion;

	[Space(5f)]
	public float AutoRotateAngularSpeed;

	public float ChangeTrackingSpeed;

	[Range(0.4f, 1f)]
	public float ReducedDistFactor;

	[Range(0.4f, 1f)]
	public float ReducedHeightFactor;

	public float FloatPanSensitivity;

	public float FloatPanHeightMultip;

	public float FloatPanLimitDeltaAng;

	public float OutsideZoomRateMouse;

	public float OutsideZoomRatePinch;

	[Space(8f)]
	public float MaxDistance;

	public float MinDistance;

	public float XSpeed;

	public float YSpeed;

	public int YMinLimit;

	public int YMaxLimit;

	public bool ZoomCloseIn;

	public float ZoomRateMouse;

	public float ZoomRatePinch;

	public float ZoomDampening;

	public float ZoomMinDistFOV;

	public float InertiaLerpFactor;

	[Space(8f)]
	public Transform CalibrateHUDGyro;

	private CamViews views;

	private CamPivot crtPivot;

	private CamPivot.Grouping groupPivots;

	private int crtFlavourIdx;

	private float crtLimViewAngSide;

	private bool farCameraEnabled;

	private float defaultNearPlane;

	private float defaultFarPlane;

	private int personNearCheckMask;

	private float personNearX;

	private float personNearZ;

	private float personNearRad;

	private float variableClipPlanesTimer;

	private AudioSource windSoundSource;

	private Vector3 shakeSpeed;

	private Vector3 shakeOffset;

	private float eulerAngleXOffset;

	private float eulerAngleYOffset;

	private const float MinElastCoef = 0.1f;

	private const float MaxElastCoef = 5f;

	private ArrayR<CamPosMoveReceiver> camPosMoveReceivers;

	private ArrayR<WorldReposReceiver> worldReposReceivers;

	private float repositionThresholdSq;

	private float reposTimer;

	private float reposCameraHeightDiff;

	private float reposCameraHeightDelta;

	private int numDefaultReposObjects;

	private const float ReposDuration = 0.2f;

	private Vector3 viewEulerDefault;

	private Vector3 viewEulerNow;

	private Vector3 viewEulerPrev;

	private float lateralTurnDeviation;

	private float elastCoef;

	private float insideCurrentFOV;

	private float insideLimitFOV;

	private const float InsideLowLimitFOV = 20f;

	private float height;

	private float distance;

	private Transform trackOther;

	private float trackTransitionAnim;

	private float trackVerticalAngleOffset;

	private Vector3 pinnedDirection;

	private bool delayedTracking;

	private bool autoRotate;

	private float outsideCurrentFOV;

	private float outsideLimitFOV;

	private const float OutsideLowLimitFOV = 20f;

	private float mouseX;

	private float mouseY;

	private float xDeg;

	private float yDeg;

	private float currentDistance;

	private float desiredDistance;

	public Camera MainCamera { get; private set; }

	public bool AutoRotateAroundTarget
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CamPivot CrtCamPivot => null;

	public CamPivot.Category CrtCamGategory => default(CamPivot.Category);

	public CamPivot.Grouping CrtCamGroup => default(CamPivot.Grouping);

	private float CrtCamPivotFOV => 0f;

	public bool IsCrtPivotSpecial => false;

	public bool IsCrtPivotInside => false;

	public bool IsCrtPivotPerson => false;

	public bool IsCrtPivotHorizontal => false;

	public bool IsCrtPivotSoundAttenuating => false;

	public string CrtCamString => null;

	public string CrtCamName => null;

	public float CrtRelativeFOVPerson => 0f;

	public PhysSystem CrtCamPhysSystem => null;

	public int NumActiveFlavours { get; private set; }

	public float MaxViewingDistance => 0f;

	public float DistCoefLOD { get; private set; }

	public float DistCoefSqLOD { get; private set; }

	private float HeightReduced => 0f;

	private float DistanceReduced => 0f;

	private event Useful.SimpleEventHandler fixedUpdates
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnPreCull()
	{
	}

	private void ComputeAttached()
	{
	}

	private void ComputePerson()
	{
	}

	private void ComputeInterior()
	{
	}

	private void ComputeFollow()
	{
	}

	private bool ComputeTracking(bool skipIfDelayed)
	{
		return false;
	}

	private bool ComputeAutoRotate()
	{
		return false;
	}

	private void ComputeOrbit()
	{
	}

	private void SetOrbitPosRot(Vector3 pivotPos, bool setRotation)
	{
	}

	private void ResetOrbitPos(Vector3 pivotPos)
	{
	}

	private void ComputeHorizontal()
	{
	}

	private void ComputeRepositionFirstUpdate()
	{
	}

	private void ComputeRepositionRegular()
	{
	}

	private bool ComputeReposition()
	{
		return false;
	}

	public int[] GetFlavours()
	{
		return null;
	}

	public void SetFlavours(int[] vals, bool atStart = false)
	{
	}

	public void ResetCamViews(CamViews views, CamPivot.Flavour resetToFlavour = CamPivot.Flavour.Invalid, CamPivot.Grouping group = CamPivot.Grouping.Any)
	{
	}

	public bool SelectCamPivot(CamPivot.Flavour flavour, bool setDefaultPos = false, CamPivot.Grouping useGroup = CamPivot.Grouping.Any)
	{
		return false;
	}

	public CamPivot.Flavour SelectNextCamPivot(bool setDefaultFollowPos = false)
	{
		return default(CamPivot.Flavour);
	}

	private void SetCamPivot(CamPivot nextPivot, bool setDefaultPos = false)
	{
	}

	public void ResetOutsideFOVParam()
	{
	}

	public bool CanCustomizeCrtView(out CamPivot.Customize cstm1, out CamPivot.Customize cstm2)
	{
		cstm1 = default(CamPivot.Customize);
		cstm2 = default(CamPivot.Customize);
		return false;
	}

	public void SetDefaultView()
	{
	}

	private void SetDefaultInteriorView()
	{
	}

	private void SetDefaultFloatingView(bool setAllDefaults = false)
	{
	}

	private void SetDefaultAttachedView()
	{
	}

	private void SetDefaultOrbitView()
	{
	}

	private void SetDefaultHorizontalView()
	{
	}

	public void SetTrackOther(Transform trackOther, float trackVerticalAngleOffset = 0f, bool transition = true)
	{
	}

	public void SetTrackOtherIfCloser(Transform trackOther, float trackVerticalAngleOffset = 0f, bool transition = true)
	{
	}

	public bool IsTrackOtherThis(Transform checkTrackOther)
	{
		return false;
	}

	public void SetCamerasFOV(float fov)
	{
	}

	private void SetCamerasFOVChanged(float newFov)
	{
	}

	public void EnableDisableNearCamera(bool enable)
	{
	}

	public void SetClipPlanes(float nearPlane, float farPlane = 0f)
	{
	}

	public void SetClipPlanes(int off0Person1Other2, bool intersectCloseEnv)
	{
	}

	private bool CheckEnvSpheresForClipPlane(float radius)
	{
		return false;
	}

	private bool CheckNearSpheresForClipPlane()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CSetReducedDistHeightFactor_003Ed__209))]
	public IEnumerator SetReducedDistHeightFactor(float newDistFactor, float newHeightFactor, float time = 1f)
	{
		return null;
	}

	public void SetOrbit(float dist, float xDeg, float yDeg)
	{
	}

	public void FOVSliderPersonZoom(float sliderVal)
	{
	}

	private void FOVPinchZoom(AxSimpleDrag.DragData dragData, float zoomRate, ref float crtFOV, float lowLimitFOV, float maxLimitFOV)
	{
	}

	private void FOVKeyboardZoom(float zoomRate, ref float crtFOV, float lowLimitFOV, float maxLimitFOV)
	{
	}

	private Vector3 ApplyShaking(Vector3 unshakenPos, bool interior)
	{
		return default(Vector3);
	}

	public void AddReposObject(Transform objTransform)
	{
	}

	public void RemReposObject(Transform objTransform)
	{
	}

	public void ClearAndDestroyReposObjects()
	{
	}

	public void AddCamPosMoveReceiver(GameObject receiver, CamPosMoveDelegate func, int callOrder = 100)
	{
	}

	public void RemCamPosMoveReceiver(CamPosMoveDelegate func)
	{
	}

	public void AddWorldReposReceiver(GameObject receiver, WorldReposDelegate func, int callOrder = 100)
	{
	}

	public void RemWorldReposReceiver(WorldReposDelegate func)
	{
	}

	public void AddFixedUpdateCallback(Useful.SimpleEventHandler eventHandler)
	{
	}

	public void RemFixedUpdateCallback(Useful.SimpleEventHandler eventHandler)
	{
	}

	private void OnPaning(AxSimpleDrag.DragData dragData)
	{
	}
}
