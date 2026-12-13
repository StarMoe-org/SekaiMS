using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.Timeline
{
	public class BlinkFixtureCharacterClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private int _closeTextureIndex;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_OpenTextureIndex")]
		private int _openTextureIndex;

		public int CloseTextureId => _closeTextureIndex;

		public int OpenTextureId => _openTextureIndex;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BlinkFixtureCharacterBehaviour>.Create(graph);
		}
	}
}
