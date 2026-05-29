using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class ModInPersonTraining : ModTraining
{
	[CompilerGenerated]
	private sealed class _003CVerifyAircraftPreparations_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModInPersonTraining _003C_003E4__this;

		private Interior _003Cinterior_003E5__2;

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
		public _003CVerifyAircraftPreparations_003Ed__5(int _003C_003E1__state)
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

	private AircraftPhysics aircraftPhys;

	private PersonInteraction personInteract;

	private int modeInPerson;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void OnEnableInteraction()
	{
	}

	[IteratorStateMachine(typeof(_003CVerifyAircraftPreparations_003Ed__5))]
	private IEnumerator VerifyAircraftPreparations()
	{
		return null;
	}
}
