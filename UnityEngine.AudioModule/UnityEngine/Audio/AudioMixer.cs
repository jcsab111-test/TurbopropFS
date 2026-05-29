using UnityEngine.Bindings;

namespace UnityEngine.Audio
{
	[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixer.bindings.h")]
	[NativeHeader("Modules/Audio/Public/AudioMixer.h")]
	[ExcludeFromPreset]
	[ExcludeFromObjectFactory]
	public class AudioMixer : Object
	{
		internal AudioMixer()
		{
		}

		[NativeMethod("AudioMixerBindings::FindMatchingGroups", IsFreeFunction = true, HasExplicitThis = true)]
		public AudioMixerGroup[] FindMatchingGroups(string subPath)
		{
			return null;
		}

		[NativeMethod]
		public bool SetFloat(string name, float value)
		{
			return false;
		}
	}
}
