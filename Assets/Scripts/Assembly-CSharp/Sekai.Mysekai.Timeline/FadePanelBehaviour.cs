using System;
using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FadePanelBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private FadePanelTrack _fadePanelTrack;

		private double _startTime;

		public void Initialize(FadePanelTrack fadePanelTrack)
		{
			_fadePanelTrack = fadePanelTrack;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (_fadePanelTrack == null)
			{
				return;
			}
			_fadePanelTrack.RefreshBindings();
			if (_screenLayerMysekaiCutScene == null)
			{
				bool flag = TryCacheScreenLayer();
			}
			double currentTime = playable.GetGraph().GetRootPlayable(0).GetTime();
			_currentClip = _fadePanelTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.start <= currentTime && clip.end >= currentTime);
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			if (currentClip == null)
			{
				_currentClip = _fadePanelTrack.GetClips().LastOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.end <= currentTime);
				currentClip = _currentClip;
				if (currentClip != null)
				{
					_startTime = currentClip.start;
					UpdateAlpha(playable);
				}
			}
			else
			{
				_startTime = currentClip.start;
				UpdateAlpha(playable);
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			UpdateAlpha(playable);
		}

		private void UpdateAlpha(global::UnityEngine.Playables.Playable playable)
		{
			if (_currentClip == null || _screenLayerMysekaiCutScene == null)
			{
				return;
			}
			double time = playable.GetGraph().GetRootPlayable(0).GetTime();
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			UnityEngine.Object asset = currentClip.asset;
			if (asset is null)
			{
				return;
			}
			if (asset is FadeInClip)
			{
				FadeInClip fadeInClip = asset as FadeInClip;
				double startTime = _startTime;
				double duration = currentClip.duration;
				global::UnityEngine.Color color = fadeInClip.Color;
				global::Sekai.Mysekai.IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
				if ((float)((time - startTime) / duration) > 0.95f)
				{
					screenLayerMysekaiCutScene?.SetAlpha(1f, color);
				}
				else
				{
					screenLayerMysekaiCutScene?.SetAlpha((float)((time - startTime) / duration), color);
				}
			}
			else if (asset is FadeOutClip && asset is FadeOutClip fadeOutClip)
			{
				double startTime2 = _startTime;
				double duration2 = currentClip.duration;
				global::UnityEngine.Color color2 = fadeOutClip.Color;
				global::Sekai.Mysekai.IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene2 = _screenLayerMysekaiCutScene;
				if ((float)((time - startTime2) / duration2) > 0.95f)
				{
					screenLayerMysekaiCutScene2?.SetAlpha(0f, color2);
				}
				else
				{
					screenLayerMysekaiCutScene2?.SetAlpha(1f - (float)((time - startTime2) / duration2), color2);
				}
			}
		}

		private bool TryCacheScreenLayer()
		{
			try
			{
				_screenLayerMysekaiCutScene = _fadePanelTrack.GetScreenLayer();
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
