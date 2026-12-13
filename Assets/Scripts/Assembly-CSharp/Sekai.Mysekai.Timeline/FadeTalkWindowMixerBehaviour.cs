using System;
using CP;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FadeTalkWindowMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private double _startTime;

		private FadeTalkWindowTrack _fadeTalkWindowTrack;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		public void Initialize(FadeTalkWindowTrack track)
		{
			_fadeTalkWindowTrack = track;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			_startTime = playable.GetGraph().GetRootPlayable(0).GetTime();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			_currentClip = _fadeTalkWindowTrack.GetCurrentClip();
			if (_currentClip == null)
			{
				bool flag = TryCacheScreenLayer();
				_screenLayerMysekaiCutScene?.SetTalkWindowAlpha(0f);
			}
		}

		private bool TryCacheScreenLayer()
		{
			try
			{
				_screenLayerMysekaiCutScene = _fadeTalkWindowTrack.GetScreenLayer();
			}
			catch (global::System.Exception)
			{
				global::CP.LogUtility.LogError("ScreenLayerの取得に失敗しました。");
				return false;
			}
			return true;
		}
	}
}
