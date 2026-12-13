using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeFixtureCharacterMouthTextureClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private int _textureIndex;

		public int TextureIndex => _textureIndex;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeFixtureCharacterMouthTextureBehaviour>.Create(graph);
		}
	}
}
