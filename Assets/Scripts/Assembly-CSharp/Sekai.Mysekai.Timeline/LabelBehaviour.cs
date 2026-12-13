using System;
using System.Linq;
using CP;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class LabelBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private LabelTrack _labelTrack;

		public global::UnityEngine.Timeline.TimelineClip CurrentClip => _currentClip;

		public void Initialize(LabelTrack textTrack)
		{
			_labelTrack = textTrack;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(_labelTrack == null))
			{
				_labelTrack.RefreshBindings();
				float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
				_currentClip = _labelTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
				{
					float num = time;
					return clip.start < (double)num && clip.end > (double)time;
				});
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			_screenLayerMysekaiCutScene?.ShowLabel(string.Empty);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			if (currentClip != null)
			{
				string text = (currentClip.asset as LabelClip).Text;
				bool flag = TryCacheScreenLayer();
				global::Sekai.Mysekai.IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
				if (screenLayerMysekaiCutScene == null)
				{
					base.ProcessFrame(playable, info, playerData);
					return;
				}
				screenLayerMysekaiCutScene.ShowLabel(text);
			}
			base.ProcessFrame(playable, info, playerData);
		}

		private bool TryCacheScreenLayer()
		{
			try
			{
				_screenLayerMysekaiCutScene = _labelTrack.GetScreenLayer();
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
