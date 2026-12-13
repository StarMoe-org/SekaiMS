using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.FixtureIdleAnimation))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChangeFixtureCharacterMouthTextureClip))]
	public class ChangeFixtureCharacterMouthTextureTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeFixtureCharacterMouthTextureBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeFixtureCharacterMouthTextureBehaviour>.Create(graph);
			global::UnityEngine.Object asset = clip.asset;
			ChangeFixtureCharacterMouthTextureClip changeFixtureCharacterMouthTextureClip = ((asset is null) ? null : (asset as ChangeFixtureCharacterMouthTextureClip));
			if (changeFixtureCharacterMouthTextureClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(changeFixtureCharacterMouthTextureClip, this);
			}
			return scriptPlayable;
		}

		public global::Sekai.Mysekai.FixtureIdleAnimation GetBindingObject()
		{
			if (_playableDirector == null)
			{
				global::CP.LogUtility.LogError("Timeline再生用のPlayableDirectorがnullです。");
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
