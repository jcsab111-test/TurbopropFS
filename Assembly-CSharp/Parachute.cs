using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Parachute : ExplicitInitBehaviour
{
	public enum State
	{
		Idle = 0,
		Active = 1,
		PrepDeploy = 2,
		Deploying = 3,
		Gliding = 4,
		Deflating = 5,
		Finished = 6
	}

	[CompilerGenerated]
	private sealed class _003CDeflate_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Parachute _003C_003E4__this;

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
		public _003CDeflate_003Ed__32(int _003C_003E1__state)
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

	public Transform ParaContainer;

	public float HeightApplyForce;

	public float TerminalVelocity;

	public float VelocityMaxDecel;

	public float MaxDeceleration;

	public float MaxLinearDrag;

	public float AngularDrag;

	public float MinFallSpeedForDeploy;

	public float MinUpYForDeploy;

	[Space(5f)]
	public Animation Anim;

	public string DeployClipName;

	public string DeflateClipName;

	public string SfxParams;

	[Space(5f)]
	public Vector3 DebugSpeed;

	private Rigidbody ownRigid;

	private RigidbodyConstraints rigidConstraints;

	private State crtState;

	private float timerSpeedZero;

	private float originalDrag;

	private float originalAngularDrag;

	private Vector3 defaultLocalPosParaContainer;

	private const float TurnSpeedRad = 1.2217305f;

	public State CrtState => default(State);

	private bool IsPerson => false;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	public bool UpdateState(float dt, float pitchInput = 0f, float rollInput = 0f, float turnInput = 0f)
	{
		return false;
	}

	public void Deploy()
	{
	}

	public void DeflateCleanup(bool forced = false)
	{
	}

	[IteratorStateMachine(typeof(_003CDeflate_003Ed__32))]
	private IEnumerator Deflate()
	{
		return null;
	}

	private bool Glide(float dt, float deploymentFactor = 1f, float pitchInput = 0f, float rollInput = 0f, float turnInput = 0f)
	{
		return false;
	}

	private void OnCollisionEnter(Collision collision)
	{
	}
}
