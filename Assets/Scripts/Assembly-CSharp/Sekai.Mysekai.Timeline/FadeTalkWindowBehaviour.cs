using System;
using System.Linq;
using CP;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FadeTalkWindowBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private FadeTalkWindowTrack _fadeTalkWindowTrack;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		private float _fadeInDuration = 0.3f;

		private float _fadeOutDuration = 0.5f;

		public void Initialize(FadeTalkWindowTrack track)
		{
			_fadeTalkWindowTrack = track;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(_fadeTalkWindowTrack == null))
			{
				_fadeTalkWindowTrack.RefreshBindings();
				double time = playable.GetGraph().GetRootPlayable(0).GetTime();
				_currentClip = _fadeTalkWindowTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.start < time && clip.end > time);
				_fadeTalkWindowTrack.SetCurrentClip(_currentClip);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			_fadeTalkWindowTrack.SetCurrentClip(null);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (_currentClip != null)
			{
				bool flag = TryCacheScreenLayer();
				double time = playable.GetGraph().GetRootPlayable(0).GetTime();
				double duration = playable.GetDuration();
				double start = _currentClip.start;
				float fadeInDuration = _fadeInDuration;
				if (!((float)time - (float)start <= fadeInDuration))
				{
					float fadeOutDuration = _fadeOutDuration;
					if (!((float)time - (float)start >= (float)duration - fadeOutDuration))
					{
						_screenLayerMysekaiCutScene?.SetTalkWindowAlpha(1f);
					}
					else
					{
						_screenLayerMysekaiCutScene?.SetTalkWindowAlpha(((float)duration - ((float)time - (float)start)) / fadeOutDuration);
					}
				}
				else
				{
					_screenLayerMysekaiCutScene?.SetTalkWindowAlpha(((float)time - (float)start) / fadeInDuration);
				}
			}
			base.ProcessFrame(playable, info, playerData);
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
