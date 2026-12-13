using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class SEClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private string _cueName;

		[global::UnityEngine.SerializeField]
		private string _assetBundleName;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("区間離脱・クリップ終端・Directorの停止/一時停止・Playable破棄で、このクリップが鳴らしたSEを停止します。\n有効にする場合、クリップの尺は鳴らすSEの尺以上にしてください(尺が足りないとSEが途中で切れます)。")]
		private bool _stopOnClipExit;

		public string CueName => _cueName;

		public string AssetBundleName => _assetBundleName;

		public bool StopOnClipExit => _stopOnClipExit;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SEMixerBehaviour>.Create(graph);
		}
	}
}
