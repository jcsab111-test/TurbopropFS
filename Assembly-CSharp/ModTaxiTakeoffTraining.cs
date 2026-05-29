using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ModTaxiTakeoffTraining : ModTraining
{
	[CompilerGenerated]
	private sealed class _003CMoveWithMiscItemsBar_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModTaxiTakeoffTraining _003C_003E4__this;

		private GameObject _003Cbar_003E5__2;

		private Transform _003CboxTrans_003E5__3;

		private Transform _003CbarTrans_003E5__4;

		private float _003CyBar_003E5__5;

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
		public _003CMoveWithMiscItemsBar_003Ed__6(int _003C_003E1__state)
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

	public float CamTrackAngle;

	public float WarningMessagesYOffset;

	private CheckpointTrigger[] triggerCheckpoints;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	protected override void OnDestroy()
	{
	}

	public override void ExecuteButtonEvent(int idxBttnEvent)
	{
	}

	[IteratorStateMachine(typeof(_003CMoveWithMiscItemsBar_003Ed__6))]
	private IEnumerator MoveWithMiscItemsBar()
	{
		return null;
	}

	private void OnCheckpoints(Checkpoint cp, ArrayR<Checkpoint> nextCps)
	{
	}

	private void OnGoToRouteCheckpoints()
	{
	}

	private void OnAlignedWithRunway()
	{
	}

	private void OnStartTakeoff()
	{
	}

	private void OnLiftOff()
	{
	}

	private void OnGearUp()
	{
	}
}
