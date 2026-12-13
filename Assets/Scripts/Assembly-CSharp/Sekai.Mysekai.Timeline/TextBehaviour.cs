using System;
using System.Linq;
using CP;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class TextBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private readonly float _showingTextIntervalTime = 0.05f;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private TextTrack _textTrack;

		public global::UnityEngine.Timeline.TimelineClip CurrentClip => _currentClip;

		public void Initialize(TextTrack textTrack)
		{
			_textTrack = textTrack;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(_textTrack == null))
			{
				_textTrack.RefreshBindings();
				bool flag = TryCacheScreenLayer();
				float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
				_currentClip = _textTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
				{
					float num = time;
					return clip.start < (double)num && clip.end > (double)time;
				});
				_screenLayerMysekaiCutScene?.SetIsShowAllText(show: false);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			_screenLayerMysekaiCutScene?.ResetText();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (_currentClip != null)
			{
				double time = playable.GetTime();
				TextClip textClip = _currentClip.asset as TextClip;
				global::Sekai.Mysekai.IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
				string text = textClip.Text;
				int showCount;
				if (screenLayerMysekaiCutScene.GetIsShowAllText())
				{
					showCount = text.Length;
				}
				else
				{
					float showingTextIntervalTime = _showingTextIntervalTime;
					int length = text.Length;
					int num;
					if (time / (double)showingTextIntervalTime == double.PositiveInfinity)
					{
						num = int.MinValue;
					}
					else
					{
						double num2 = time / (double)showingTextIntervalTime;
						num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
					}
					int num3;
					if (num < length)
					{
						if (time / (double)showingTextIntervalTime == double.PositiveInfinity)
						{
							num3 = int.MinValue;
						}
						else
						{
							double num4 = time / (double)showingTextIntervalTime;
							num3 = ((num4 == num4) ? ((!(num4 < 2147483648.0)) ? int.MaxValue : ((num4 > -2147483648.0) ? ((int)num4) : int.MinValue)) : 0);
						}
					}
					else
					{
						num3 = length;
					}
					showCount = num3;
				}
				textClip.ShowCount = showCount;
				_screenLayerMysekaiCutScene.ShowText(text, showCount);
				_screenLayerMysekaiCutScene.SetIsShowAllText(textClip.ShowCount >= text.Length);
			}
			base.ProcessFrame(playable, info, playerData);
		}

		private bool TryCacheScreenLayer()
		{
			try
			{
				_screenLayerMysekaiCutScene = _textTrack.GetScreenLayer();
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
