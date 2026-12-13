using UnityEngine;

namespace FUnit
{
	public class PlaySoundAction : GameAction
	{
		private readonly global::UnityEngine.AudioClip clip;

		private readonly global::UnityEngine.AudioSource audioSource;

		private readonly global::UnityEngine.Vector3 position;

		private readonly float volume;

		private readonly bool waitUntilComplete;

		private readonly bool loop;

		private float timeRemaining;

		public PlaySoundAction(global::UnityEngine.AudioClip inClip, global::UnityEngine.Vector3 inPosition, float inVolume, bool inWaitUntilComplete = false)
		{
			clip = inClip;
			audioSource = null;
			position = inPosition;
			volume = inVolume;
			waitUntilComplete = inWaitUntilComplete;
			timeRemaining = 0f;
			loop = false;
		}

		public PlaySoundAction(global::UnityEngine.AudioClip inClip, global::UnityEngine.AudioSource inSource, float inVolume, bool inLoop, bool inWaitUntilComplete = false)
		{
			clip = inClip;
			audioSource = inSource;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			waitUntilComplete = inWaitUntilComplete;
			timeRemaining = 0f;
			position = zero;
			volume = inVolume;
			loop = inLoop;
		}

		public override void Activate()
		{
			timeRemaining = 0f;
			if (!(null == clip))
			{
				if (null != audioSource)
				{
					audioSource.clip = clip;
					audioSource.volume = volume;
					audioSource.loop = loop;
					audioSource.Play();
				}
				else
				{
					global::UnityEngine.AudioSource.PlayClipAtPoint(clip, position, volume);
				}
				timeRemaining = ((!waitUntilComplete) ? 0f : clip.length);
			}
		}

		public override bool Update()
		{
			float num = timeRemaining;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			timeRemaining = num - deltaTime;
			return num - deltaTime > 0f;
		}
	}
}
