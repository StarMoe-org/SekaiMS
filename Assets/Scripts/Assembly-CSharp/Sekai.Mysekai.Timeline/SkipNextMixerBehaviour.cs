using System;
using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class SkipNextMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private float _prevTapTime;

		private const float TAP_INTERVAL = 0.5f;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private SkipNextTrack _track;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		public void Initialize(global::UnityEngine.Playables.PlayableDirector playableDirector, SkipNextTrack track)
		{
			_playableDirector = playableDirector;
			_track = track;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.CutSceneNextSituation, OnReceiveNextSituationEvent);
			base.OnBehaviourPlay(playable, info);
			_track.SetupReferences();
			bool flag = TryCacheScreenLayer();
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.CutSceneNextSituation, OnReceiveNextSituationEvent);
		}

		private void OnReceiveNextSituationEvent(global::Sekai.Mysekai.MysekaiEventDataBase data)
		{
			if (data != null && data is global::Sekai.Mysekai.CutSceneNextSituationEventData)
			{
				OnReceiveTapEventData(data as global::Sekai.Mysekai.CutSceneNextSituationEventData);
			}
		}

		private void OnReceiveTapEventData(global::Sekai.Mysekai.CutSceneNextSituationEventData data)
		{
			if (global::UnityEngine.Time.time < _prevTapTime + 0.5f)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip currentClip = _track.GetCurrentClip();
			if (currentClip == null)
			{
				return;
			}
			global::Sekai.Mysekai.IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
			if (screenLayerMysekaiCutScene != null)
			{
				if (screenLayerMysekaiCutScene.GetIsShowAllText())
				{
					ToNextSituation(currentClip.end);
					_screenLayerMysekaiCutScene?.SetIsShowAllText(show: false);
				}
				else
				{
					_screenLayerMysekaiCutScene?.SetIsShowAllText(show: true);
				}
			}
			else
			{
				ToNextSituation(currentClip.end);
			}
		}

		private void ToNextSituation(double end)
		{
			SeekWithoutRootMotion(end);
			_prevTapTime = global::UnityEngine.Time.time;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMagicaClothManager>.Instance.RequestSuspend();
		}

		private void SeekWithoutRootMotion(double end)
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Animator> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Animator>();
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			if (playableAsset is not null && playableAsset is global::UnityEngine.Timeline.TimelineAsset)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in (playableAsset as global::UnityEngine.Timeline.TimelineAsset).GetOutputTracks())
				{
					if (outputTrack is not null && outputTrack is global::UnityEngine.Timeline.AnimationTrack)
					{
						UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(outputTrack as global::UnityEngine.Timeline.AnimationTrack);
						global::UnityEngine.Animator animator = ((genericBinding is null || !(genericBinding is global::UnityEngine.Animator)) ? null : (genericBinding as global::UnityEngine.Animator));
						if (!(animator == null) && animator.applyRootMotion && hashSet.Add(animator))
						{
							animator.applyRootMotion = false;
						}
					}
				}
			}
			_playableDirector.time = end;
			if (hashSet.Count == 0)
			{
				return;
			}
			_playableDirector.Evaluate();
			foreach (global::UnityEngine.Animator item in hashSet)
			{
				item.applyRootMotion = true;
			}
		}

		private bool TryCacheScreenLayer()
		{
			try
			{
				_screenLayerMysekaiCutScene = _track.GetScreenLayer();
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
