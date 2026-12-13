using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FadeTalkWindowClip : global::UnityEngine.Playables.PlayableAsset
	{
		private FadeTalkWindowTrack _fadeTalkWindowTrack;

		public void Initialize(FadeTalkWindowTrack track)
		{
			_fadeTalkWindowTrack = track;
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeTalkWindowBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeTalkWindowBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Initialize(_fadeTalkWindowTrack);
			return scriptPlayable;
		}
	}
}
