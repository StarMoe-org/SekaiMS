using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class TextClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.TextAreaAttribute]
		[global::UnityEngine.SerializeField]
		private string _text;

		public int ShowCount;

		public string Text => _text;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.TextMixerBehaviour>.Create(graph);
		}
	}
}
