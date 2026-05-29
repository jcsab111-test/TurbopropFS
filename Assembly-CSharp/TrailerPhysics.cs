using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TrailerPhysics : BaseVehPhysics, IDamageReceiver
{
	[CompilerGenerated]
	private sealed class _003CFoldUnfoldLegs_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrailerPhysics _003C_003E4__this;

		private float _003CcrtAng_003E5__2;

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
		public _003CFoldUnfoldLegs_003Ed__28(int _003C_003E1__state)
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

	[Space(8f)]
	public Transform PivotCoupling;

	public Collider[] SupportColliders;

	[Space(8f)]
	public Transform Legs;

	public float LegsFoldingAngSpeed;

	[Space(8f)]
	public ParticleSystem BulbsParticles;

	public ObjectLights.BulbLight[] Bulbs;

	private TrailerCoupling couplingToTractor;

	private ConfigurableJoint jointCoupling;

	private float legsDestAng;

	private float bulbsRefreshTimer;

	private bool bulbsOn;

	private ObjectLights tractorLights;

	private const float MaxDeceleration = 10f;

	private static ParticleSystem.Particle[] bufferParticles;

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public VehiclePhysics TractorVehicle => null;

	public bool IsAttachedToTractor => false;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	protected override void Start()
	{
	}

	public void AttachDetach(TrailerCoupling coupling)
	{
	}

	private void FixedUpdate()
	{
	}

	private void CalculateForwardSpeed()
	{
	}

	protected override void UpdateWheels(float dt, bool applyTorques = true)
	{
	}

	private void RefreshLightBulbs(float dt)
	{
	}

	[IteratorStateMachine(typeof(_003CFoldUnfoldLegs_003Ed__28))]
	private IEnumerator FoldUnfoldLegs()
	{
		return null;
	}

	public void ApplyDamage(Damageable.DamageData dmgData)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
