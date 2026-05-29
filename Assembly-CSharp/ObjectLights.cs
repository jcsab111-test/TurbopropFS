using System;
using UnityEngine;

public class ObjectLights : ExplicitInitBehaviour, IDamageReceiver
{
	[Serializable]
	public sealed class BulbLight
	{
		public Vector3 Location;

		public Color Color;

		public float Size;

		public int IdxFlashSequence;

		public Damageable.DamageType Placement;

		public bool IsBroken
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsOnWing => false;

		public Color CurrentColor(bool isOn, FlashSequence[] flashes)
		{
			return default(Color);
		}

		public Vector3 GetLocation(Transform compTransform, Transform[] wingParents)
		{
			return default(Vector3);
		}
	}

	[Serializable]
	public sealed class FlashSequence
	{
		public float[] Intervals;

		private int crtIdx;

		private float crtTime;

		public bool IsOn { get; private set; }

		public bool UpdateChanged(float dt)
		{
			return false;
		}
	}

	[Space(5f)]
	public Light LightSource;

	public float LightSourceDynamicYDisplace;

	[Range(0f, 1f)]
	public float LightMinAlpha;

	[Range(0f, 1f)]
	public float LightMaxAlpha;

	public LayerMask CheckDistanceMask;

	public Vector2[] DistToIntensity;

	public float UpdateIntensityTime;

	public bool StartEnabledAtNight;

	[Space(5f)]
	public ParticleSystem BulbsParticles;

	public float BulbsDefaultSize;

	[Space(3f)]
	public int NumBulbsLightSource;

	public int IdxFirstAltBulbLightSource;

	[Space(3f)]
	public BulbLight[] Bulbs;

	[Space(2f)]
	public FlashSequence[] FlashSequences;

	[Space(5f)]
	public Transform[] WingParents;

	private PhysSystem physSystem;

	private float lightSourceDefaultYPos;

	private float minIntens;

	private float maxDist;

	private float maxIntens;

	private float timerUpdate;

	private float desiredIntens;

	private bool lightOn;

	private float markLightAltCond;

	private bool bulbsOn;

	private bool bulbsRefreshCol;

	private bool bulbsRefreshPos;

	private ButtonGeneric bttnLightAttached;

	private ButtonGeneric bttnBulbsAttached;

	private static ParticleSystem.Particle[] bufferParticles;

	private const float MarkCountdownSwitchToDefaultFromAlt = 100f;

	private const float MarkSwitchNowToDefaultFromAlt = 96f;

	private const float MarkUsingAlt = 1f;

	private const float MarkDecideAltAfterStart = 1000f;

	private const float GroundDistStartDisplace = 1f;

	private const float GroundDistEndDisplace = 9f;

	private const float GroundDistInvDifDisplace = 0.125f;

	public bool AreBulbsOn => false;

	public bool IsLightOn
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool HasLightAlternateConditions => false;

	public bool HasSignalLights => false;

	public override void ExplicitInit()
	{
	}

	public void AssignButtons(ButtonGeneric[] buttons, ref int idxStart, ref float x, float y, float xDist)
	{
	}

	public void AssignButton(ButtonGeneric button, bool mainLight, string nameOverride = null)
	{
	}

	public void SetBulbsOffBeforeStart()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void UpdateLight(float dt)
	{
	}

	private void UpdateBulbs(float dt)
	{
	}

	private void EnableDisableButtonSprites(int light1Bulbs2, bool enable)
	{
	}

	private bool ShouldLightSourceBulbBeOn(int idxLightSrcBulb)
	{
		return false;
	}

	private bool AreLightSourceBulbsBroken()
	{
		return false;
	}

	private void SwitchFromToAlternateLightSourceBulbs(float dt)
	{
	}

	public void TurnLightOff()
	{
	}

	public bool OnToggleLight(GameObject sender)
	{
		return false;
	}

	public void OnToggleBulbs(GameObject sender)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}

	private void OnLandingGearToggleForLights()
	{
	}

	private void OnWingsPositionChanged()
	{
	}
}
