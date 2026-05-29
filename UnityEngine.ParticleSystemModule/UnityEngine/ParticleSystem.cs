using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeHeader("Modules/ParticleSystem/ParticleSystemGeometryJob.h")]
	[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
	[UsedByNativeCode]
	[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
	[NativeHeader("ParticleSystemScriptingClasses.h")]
	[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
	[NativeHeader("ParticleSystemScriptingClasses.h")]
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemModulesScriptBindings.h")]
	[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
	public sealed class ParticleSystem : Component
	{
		public struct MainModule
		{
			internal ParticleSystem m_ParticleSystem;

			public float duration
			{
				get
				{
					return 0f;
				}
				[NativeThrows]
				set
				{
				}
			}

			public MinMaxCurve startDelay
			{
				get
				{
					return default(MinMaxCurve);
				}
				[NativeThrows]
				set
				{
				}
			}

			public MinMaxCurve startLifetime => default(MinMaxCurve);

			public float startLifetimeMultiplier => 0f;

			public MinMaxCurve startSpeed => default(MinMaxCurve);

			public float startSpeedMultiplier => 0f;

			[NativeName("StartSizeXMultiplier")]
			public float startSizeMultiplier => 0f;

			public MinMaxGradient startColor
			{
				get
				{
					return default(MinMaxGradient);
				}
				[NativeThrows]
				set
				{
				}
			}

			public ParticleSystemSimulationSpace simulationSpace
			{
				get
				{
					return default(ParticleSystemSimulationSpace);
				}
				[NativeThrows]
				set
				{
				}
			}

			public Transform customSimulationSpace
			{
				[NativeThrows]
				set
				{
				}
			}

			internal MainModule(ParticleSystem particleSystem)
			{
				m_ParticleSystem = null;
			}

			[SpecialName]
			private static float get_duration_Injected(ref MainModule _unity_self)
			{
				return 0f;
			}

			[SpecialName]
			private static void set_duration_Injected(ref MainModule _unity_self, float value)
			{
			}

			[SpecialName]
			private static void get_startDelay_Injected(ref MainModule _unity_self, out MinMaxCurve ret)
			{
				ret = default(MinMaxCurve);
			}

			[SpecialName]
			private static void set_startDelay_Injected(ref MainModule _unity_self, ref MinMaxCurve value)
			{
			}

			[SpecialName]
			private static void get_startLifetime_Injected(ref MainModule _unity_self, out MinMaxCurve ret)
			{
				ret = default(MinMaxCurve);
			}

			[SpecialName]
			private static float get_startLifetimeMultiplier_Injected(ref MainModule _unity_self)
			{
				return 0f;
			}

			[SpecialName]
			private static void get_startSpeed_Injected(ref MainModule _unity_self, out MinMaxCurve ret)
			{
				ret = default(MinMaxCurve);
			}

			[SpecialName]
			private static float get_startSpeedMultiplier_Injected(ref MainModule _unity_self)
			{
				return 0f;
			}

			[SpecialName]
			private static float get_startSizeMultiplier_Injected(ref MainModule _unity_self)
			{
				return 0f;
			}

			[SpecialName]
			private static void get_startColor_Injected(ref MainModule _unity_self, out MinMaxGradient ret)
			{
				ret = default(MinMaxGradient);
			}

			[SpecialName]
			private static void set_startColor_Injected(ref MainModule _unity_self, ref MinMaxGradient value)
			{
			}

			[SpecialName]
			private static ParticleSystemSimulationSpace get_simulationSpace_Injected(ref MainModule _unity_self)
			{
				return default(ParticleSystemSimulationSpace);
			}

			[SpecialName]
			private static void set_simulationSpace_Injected(ref MainModule _unity_self, ParticleSystemSimulationSpace value)
			{
			}

			[SpecialName]
			private static void set_customSimulationSpace_Injected(ref MainModule _unity_self, Transform value)
			{
			}
		}

		[RequiredByNativeCode("particleSystemParticle", Optional = true)]
		public struct Particle
		{
			private Vector3 m_Position;

			private Vector3 m_Velocity;

			private Vector3 m_AnimatedVelocity;

			private Vector3 m_InitialVelocity;

			private Vector3 m_AxisOfRotation;

			private Vector3 m_Rotation;

			private Vector3 m_AngularVelocity;

			private Vector3 m_StartSize;

			private Color32 m_StartColor;

			private uint m_RandomSeed;

			private uint m_ParentRandomSeed;

			private float m_Lifetime;

			private float m_StartLifetime;

			private int m_MeshIndex;

			private float m_EmitAccumulator0;

			private float m_EmitAccumulator1;

			private uint m_Flags;

			[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", false)]
			public float lifetime
			{
				set
				{
				}
			}

			[Obsolete("color property is deprecated. Use startColor or GetCurrentColor() instead.", false)]
			public Color32 color
			{
				set
				{
				}
			}

			public Vector3 position
			{
				get
				{
					return default(Vector3);
				}
				set
				{
				}
			}

			public Vector3 velocity
			{
				get
				{
					return default(Vector3);
				}
				set
				{
				}
			}

			public float remainingLifetime
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public float startLifetime
			{
				set
				{
				}
			}

			public Color32 startColor
			{
				set
				{
				}
			}

			public uint randomSeed
			{
				get
				{
					return 0u;
				}
				set
				{
				}
			}

			public float startSize
			{
				set
				{
				}
			}

			public Vector3 rotation3D
			{
				set
				{
				}
			}

			public Vector3 angularVelocity3D
			{
				set
				{
				}
			}
		}

		[Serializable]
		[NativeType(CodegenOptions.Custom, "MonoMinMaxCurve", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
		public struct MinMaxCurve
		{
			[SerializeField]
			private ParticleSystemCurveMode m_Mode;

			[SerializeField]
			private float m_CurveMultiplier;

			[SerializeField]
			private AnimationCurve m_CurveMin;

			[SerializeField]
			private AnimationCurve m_CurveMax;

			[SerializeField]
			private float m_ConstantMin;

			[SerializeField]
			private float m_ConstantMax;

			public float constant
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}
		}

		[Serializable]
		[NativeType(CodegenOptions.Custom, "MonoMinMaxGradient", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
		public struct MinMaxGradient
		{
			[SerializeField]
			private ParticleSystemGradientMode m_Mode;

			[SerializeField]
			private Gradient m_GradientMin;

			[SerializeField]
			private Gradient m_GradientMax;

			[SerializeField]
			private Color m_ColorMin;

			[SerializeField]
			private Color m_ColorMax;

			public ParticleSystemGradientMode mode => default(ParticleSystemGradientMode);

			public Color colorMax
			{
				get
				{
					return default(Color);
				}
				set
				{
				}
			}

			public Color colorMin
			{
				get
				{
					return default(Color);
				}
				set
				{
				}
			}

			public Color color
			{
				get
				{
					return default(Color);
				}
				set
				{
				}
			}

			public Gradient gradient
			{
				get
				{
					return null;
				}
				set
				{
				}
			}
		}

		public struct EmitParams
		{
			[NativeName("particle")]
			private Particle m_Particle;

			[NativeName("positionSet")]
			private bool m_PositionSet;

			[NativeName("velocitySet")]
			private bool m_VelocitySet;

			[NativeName("axisOfRotationSet")]
			private bool m_AxisOfRotationSet;

			[NativeName("rotationSet")]
			private bool m_RotationSet;

			[NativeName("rotationalSpeedSet")]
			private bool m_AngularVelocitySet;

			[NativeName("startSizeSet")]
			private bool m_StartSizeSet;

			[NativeName("startColorSet")]
			private bool m_StartColorSet;

			[NativeName("randomSeedSet")]
			private bool m_RandomSeedSet;

			[NativeName("startLifetimeSet")]
			private bool m_StartLifetimeSet;

			[NativeName("meshIndexSet")]
			private bool m_MeshIndexSet;

			[NativeName("applyShapeToPosition")]
			private bool m_ApplyShapeToPosition;

			public Vector3 position
			{
				set
				{
				}
			}

			public Vector3 velocity
			{
				set
				{
				}
			}

			public float startLifetime
			{
				set
				{
				}
			}

			public float startSize
			{
				set
				{
				}
			}

			public Color32 startColor
			{
				set
				{
				}
			}
		}

		public struct ColorOverLifetimeModule
		{
			internal ParticleSystem m_ParticleSystem;

			public MinMaxGradient color
			{
				get
				{
					return default(MinMaxGradient);
				}
				[NativeThrows]
				set
				{
				}
			}

			internal ColorOverLifetimeModule(ParticleSystem particleSystem)
			{
				m_ParticleSystem = null;
			}

			[SpecialName]
			private static void get_color_Injected(ref ColorOverLifetimeModule _unity_self, out MinMaxGradient ret)
			{
				ret = default(MinMaxGradient);
			}

			[SpecialName]
			private static void set_color_Injected(ref ColorOverLifetimeModule _unity_self, ref MinMaxGradient value)
			{
			}
		}

		[Obsolete("duration property is deprecated. Use main.duration instead.", false)]
		public float duration => 0f;

		[Obsolete("startSpeed property is deprecated. Use main.startSpeed or main.startSpeedMultiplier instead.", false)]
		public float startSpeed => 0f;

		[Obsolete("startSize property is deprecated. Use main.startSize or main.startSizeMultiplier instead.", false)]
		public float startSize => 0f;

		[Obsolete("startColor property is deprecated. Use main.startColor instead.", false)]
		public Color startColor => default(Color);

		[Obsolete("startLifetime property is deprecated. Use main.startLifetime or main.startLifetimeMultiplier instead.", false)]
		public float startLifetime => 0f;

		public bool isPlaying
		{
			[NativeName("SyncJobs(false)->IsPlaying")]
			get
			{
				return false;
			}
		}

		public int particleCount
		{
			[NativeName("SyncJobs(false)->GetParticleCount")]
			get
			{
				return 0;
			}
		}

		public MainModule main => default(MainModule);

		public ColorOverLifetimeModule colorOverLifetime => default(ColorOverLifetimeModule);

		[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
		public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
		{
		}

		[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
		public void Emit(Particle particle)
		{
		}

		[FreeFunction(Name = "ParticleSystemScriptBindings::SetParticles", HasExplicitThis = true, ThrowsException = true)]
		public void SetParticles([Out] Particle[] particles, int size, int offset)
		{
		}

		public void SetParticles([Out] Particle[] particles, int size)
		{
		}

		[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticles", HasExplicitThis = true, ThrowsException = true)]
		public int GetParticles([Out][NotNull("ArgumentNullException")] Particle[] particles, int size, int offset)
		{
			return 0;
		}

		public int GetParticles([Out] Particle[] particles, int size)
		{
			return 0;
		}

		public int GetParticles([Out] Particle[] particles)
		{
			return 0;
		}

		[FreeFunction(Name = "ParticleSystemScriptBindings::Play", HasExplicitThis = true)]
		public void Play([DefaultValue("true")] bool withChildren)
		{
		}

		public void Play()
		{
		}

		[FreeFunction(Name = "ParticleSystemScriptBindings::Stop", HasExplicitThis = true)]
		public void Stop([DefaultValue("true")] bool withChildren, [DefaultValue("ParticleSystemStopBehavior.StopEmitting")] ParticleSystemStopBehavior stopBehavior)
		{
		}

		public void Stop([DefaultValue("true")] bool withChildren)
		{
		}

		public void Stop()
		{
		}

		[FreeFunction(Name = "ParticleSystemScriptBindings::Clear", HasExplicitThis = true)]
		public void Clear([DefaultValue("true")] bool withChildren)
		{
		}

		public void Clear()
		{
		}

		[RequiredByNativeCode]
		public void Emit(int count)
		{
		}

		[NativeName("SyncJobs()->Emit")]
		private void Emit_Internal(int count)
		{
		}

		[NativeName("SyncJobs()->EmitParticlesExternal")]
		public void Emit(EmitParams emitParams, int count)
		{
		}

		[NativeName("SyncJobs()->EmitParticleExternal")]
		private void EmitOld_Internal(ref Particle particle)
		{
		}

		private void Emit_Injected(ref EmitParams emitParams, int count)
		{
		}
	}
}
