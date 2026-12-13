using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class BGMClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private string _cueName;

		[global::UnityEngine.SerializeField]
		private string _assetBundleName;

		public string CueName => _cueName;

		public string AssetBundleName => _assetBundleName;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BGMMixerBehaviour>.Create(graph);
		}
	}
}
