using UnityEngine;

public class VTOLPhysics : AircraftPhysics
{
	[Space(5f)]
	public float ThrustHoverRealAngle;

	public float ThrustHoverItemsAngle;

	public float ThrustDirChangeAngSpeed;

	[Space(5f)]
	public float ResponsiveAboveThrustAcc;

	public float FullyResponsiveAboveThrustAcc;

	public float PitchResponsiveness;

	public float RollResponsiveness;

	public float YawResponsiveness;

	[Space(5f)]
	public float BendVelocityVectorSpeed;

	[Space(5f)]
	public float AutoThrustLimitVerticalSpeed;

	public float AutoThrustMinCorrection;

	public float AutoThrustMaxCorrection;

	public float AutoThrustLowThrustBelowStall;

	public float AutoThrustLowThrustAboveStall;

	public float AutoThrustLowestThrust;

	[Space(5f)]
	public float BrakesThrustDeflectionAng;

	public float BrakesThrustLateralDeflAng;

	[Space(5f)]
	public AudioClip ThrustDirChangeAudioClip;

	public float ThrustDirChangeAudioVolume;

	public float ThrustDirChangeAudioPitch;

	protected float crtThrustAngle;

	protected float targetThrustAngle;

	protected float thrustHoverRealAngleInv;

	protected float vtolFactor;

	protected float lerpThrustDir;

	protected float lerpThrustFull;

	protected bool vtolAutoThrust;

	protected float brakesThrustDeflAngInv;

	private AudioSource thrustDirChangeAudioSrc;

	public const float VTOLModeNormalizedThrustAng = 0.4f;

	public const float HoverModeNormalizedThrustAng = 0.94f;

	public override bool ThrustAngMostlyForward => false;

	public override float LandingSpeedRequiredNow => 0f;

	public override bool IsAirborne => false;

	public override bool IsStalling => false;

	public override bool IsVectorVisible => false;

	public override float AutoBrakesThrottleLimit => 0f;

	public override ModeAutoBrakes AutoBrakesMode => default(ModeAutoBrakes);

	public int VTOLAutoThrustState => 0;

	public bool VTOLAutoThrust
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float BiasVerticalVelocity { get; set; }

	public float NormalizedCrtThrustAng { get; private set; }

	public float NormalizedTgtThrustAng { get; private set; }

	public float NormalizedThrustDeflAng { get; private set; }

	public override void ExplicitInit()
	{
	}

	protected override void OnDestroy()
	{
	}

	public virtual void SetInitialVTOLElements(float normalizedState)
	{
	}

	protected override void CalculateTargetSpeed()
	{
	}

	protected override void CalculateGeneralValues(float dt)
	{
	}

	protected virtual bool ChangeThrustAngle(float dt)
	{
		return false;
	}

	protected virtual void ComputeThrustLerpFactors()
	{
	}

	protected override void CalculateForwardSpeed()
	{
	}

	protected override void CalculateThrust(float dt, bool throttleAbsolute, bool throttleNewInput)
	{
	}

	protected override float GetYawInputInAbsoluteElevationMode(float pitch, float yaw)
	{
		return 0f;
	}

	protected override float GetFactorBendVelocityVector()
	{
		return 0f;
	}

	protected override bool CalculateWind(float dt)
	{
		return false;
	}

	protected override float GetTorqueFactor(float aeroFactor)
	{
		return 0f;
	}

	protected override float GetPitchTorqueFactor(float baseTorqueFactor)
	{
		return 0f;
	}

	protected override float GetRollTorqueFactor(float baseTorqueFactor)
	{
		return 0f;
	}

	protected override float GetYawTorqueFactor(float baseTorqueFactor)
	{
		return 0f;
	}

	private void PlayThrustDirChangeAudio()
	{
	}

	private void StopThrustDirChangeAudio()
	{
	}

	private void ReceiveVTOLThrustInput()
	{
	}

	public void ReceiveThrustAngleInput(Vector2 input)
	{
	}
}
