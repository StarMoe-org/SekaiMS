using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeIKTargetClip : global::UnityEngine.Playables.PlayableAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		public ChangeIKTargetType ChangeIKTargetType = ChangeIKTargetType.GameObject;

		public global::UnityEngine.ExposedReference<global::UnityEngine.GameObject> TargetGameObject;

		public int TargetCharacterUnitId { get; private set; }

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeIKTargetMixerBehaviour>.Create(graph);
		}

		public void Initialize(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
		}
	}
}
