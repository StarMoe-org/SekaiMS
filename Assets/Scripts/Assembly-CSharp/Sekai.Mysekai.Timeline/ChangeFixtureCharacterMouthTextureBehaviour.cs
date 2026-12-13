using CP;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeFixtureCharacterMouthTextureBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private ChangeFixtureCharacterMouthTextureClip _clip;

		private ChangeFixtureCharacterMouthTextureTrack _track;

		public void Initialize(ChangeFixtureCharacterMouthTextureClip clip, ChangeFixtureCharacterMouthTextureTrack track)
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
				bindingObject.ChangeMouthOffset(_clip.TextureIndex);
			}
		}
	}
}
