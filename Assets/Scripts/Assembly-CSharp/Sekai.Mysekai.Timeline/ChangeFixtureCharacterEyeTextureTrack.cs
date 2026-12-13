using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChangeFixtureCharacterEyeTextureClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.FixtureIdleAnimation))]
	public class ChangeFixtureCharacterEyeTextureTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeFixtureCharacterEyeTextureBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeFixtureCharacterEyeTextureBehaviour>.Create(graph);
			global::UnityEngine.Object asset = clip.asset;
			ChangeFixtureCharacterEyeTextureClip changeFixtureCharacterEyeTextureClip = ((asset is null) ? null : (asset as ChangeFixtureCharacterEyeTextureClip));
			if (changeFixtureCharacterEyeTextureClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(changeFixtureCharacterEyeTextureClip, this);
			}
			return scriptPlayable;
		}

		public global::Sekai.Mysekai.FixtureIdleAnimation GetBindingObject()
		{
			if (_playableDirector == null)
			{
				global::CP.LogUtility.LogError("Timeline再生用のPlayableDirectorが見つかりませんでした。");
				return null;
			}
			global::UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(this);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Mysekai.FixtureIdleAnimation))
			{
				return null;
			}
			return genericBinding as global::Sekai.Mysekai.FixtureIdleAnimation;
		}
	}
}
