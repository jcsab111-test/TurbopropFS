using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[StaticAccessor("GetAudioManager()", StaticAccessorType.Dot)]
	[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
	public sealed class AudioSettings
	{
		public delegate void AudioConfigurationChangeHandler(bool deviceWasChanged);

		public static class Mobile
		{
			private static bool _stopAudioOutputOnMute;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private static Action<bool> OnMuteStateChanged;

			public static bool muteState { get; private set; }

			public static bool stopAudioOutputOnMute => false;

			[RequiredByNativeCode]
			internal static void InvokeOnMuteStateChanged(bool mute)
			{
			}

			[RequiredByNativeCode]
			internal static bool InvokeIsStopAudioOutputOnMuteEnabled()
			{
				return false;
			}

			public static void StartAudioOutput()
			{
			}

			public static void StopAudioOutput()
			{
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static AudioConfigurationChangeHandler OnAudioConfigurationChanged;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action OnAudioSystemShuttingDown;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action OnAudioSystemStartedUp;

		public static double dspTime
		{
			[NativeMethod(Name = "GetDSPTime", IsThreadSafe = true)]
			get
			{
				return 0.0;
			}
		}

		[RequiredByNativeCode]
		internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged)
		{
		}

		[RequiredByNativeCode]
		internal static void InvokeOnAudioSystemShuttingDown()
		{
		}

		[RequiredByNativeCode]
		internal static void InvokeOnAudioSystemStartedUp()
		{
		}

		internal static bool StartAudioOutput()
		{
			return false;
		}

		internal static bool StopAudioOutput()
		{
			return false;
		}
	}
}
