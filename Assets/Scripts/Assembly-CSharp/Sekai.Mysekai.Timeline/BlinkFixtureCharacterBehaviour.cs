using CP;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class BlinkFixtureCharacterBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private BlinkFixtureCharacterClip _clip;

		private BlinkFixtureCharacterTrack _track;

		public void Initialize(BlinkFixtureCharacterClip clip, BlinkFixtureCharacterTrack track)
		{
			_track = track;
			_clip = clip;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			global::Sekai.Mysekai.FixtureIdleAnimation bindingObject = _track.GetBindingObject();
			if (bindingObject == null)
			{
				global::CP.LogUtility.LogError("バインドしてる家具キャラが見つかりませんでした");
			}
			else
			{
				bindingObject.ChangeEyeOffset(_clip.CloseTextureId);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			global::Sekai.Mysekai.FixtureIdleAnimation bindingObject = _track.GetBindingObject();
			if (bindingObject == null)
			{
				global::CP.LogUtility.LogError("バインドしてる家具キャラが見つかりませんでした");
			}
			else
			{
				bindingObject.ChangeEyeOffset(_clip.OpenTextureId);
			}
		}
	}
}
