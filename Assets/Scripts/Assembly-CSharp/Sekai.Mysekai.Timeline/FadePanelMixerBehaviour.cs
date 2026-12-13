using System;
using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FadePanelMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		private FadePanelTrack _fadePanelTrack;

		private int _lastIndex = -1;

		public void Initialize(FadePanelTrack fadePanelTrack)
		{
			_fadePanelTrack = fadePanelTrack;
			_clips = (from clip in _fadePanelTrack.GetClips()
				orderby clip.end
				select clip).ToArray();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (_screenLayerMysekaiCutScene == null)
			{
				bool flag = TryCacheScreenLayer();
			}
			double time = playable.GetGraph().GetRootPlayable(0).GetTime();
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			int num = _lastIndex;
			if (clips.Count() >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (_clips[(nint)num2].end < time)
					{
						num = num3;
					}
					else if (num3 == 0)
					{
						return;
					}
					if (num3 + 1 >= _clips.Count())
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			if (_lastIndex != num)
			{
				_lastIndex = num;
				ClipSetup(0.0);
			}
		}

		private void ClipSetup(double currentTime)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			if (_lastIndex >= clips.Count())
			{
				return;
			}
			UnityEngine.Object asset = _clips[_lastIndex].asset;
			if (asset is not null)
			{
				if (asset is FadeInClip)
				{
					_screenLayerMysekaiCutScene?.SetAlpha(1f, (asset as FadeInClip).Color);
				}
				else if (asset is FadeOutClip && asset is FadeOutClip fadeOutClip)
				{
					_screenLayerMysekaiCutScene?.SetAlpha(0f, fadeOutClip.Color);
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
