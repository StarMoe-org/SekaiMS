using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::UnityEngine.ExecuteInEditMode]
	public class NPCFixtureTimelineView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _targetNPCPresenters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineEffectData> _effectDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineEffectData>();

		private global::UnityEngine.Animator _fixtureAnimator;

		private float _elapseTime;

		private bool _skipTrackOffsetSanitize;

		private bool _skipEaseOutInject;

		private const float EXIT_POSE_BLEND_DURATION_SECONDS = 0.5f;

		private const float ENTER_POSE_BLEND_DURATION_SECONDS = 0.25f;

		public bool IsPlaying => _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing;

		private void Awake()
		{
			_playableDirector.enabled = false;
		}

		public void Setup()
		{
			gameObject.SetActive(value: false);
		}

		public void SkipTrackOffsetSanitize()
		{
			_skipTrackOffsetSanitize = true;
		}

		public void SkipEaseOutInject()
		{
			_skipEaseOutInject = true;
		}

		private void BindEffects()
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.ControlPlayableAsset> enumerable = (from c in ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks()
				where c.name == "Control Track"
				select c).SelectMany((global::UnityEngine.Timeline.TrackAsset track) => track.GetClips().Select((global::UnityEngine.Timeline.TimelineClip timelineClip) =>
			{
				UnityEngine.Object asset = timelineClip.asset;
				if (asset is not null)
				{
					bool flag = asset is global::UnityEngine.Timeline.ControlPlayableAsset;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Timeline.ControlPlayableAsset controlPlayableAsset = asset as global::UnityEngine.Timeline.ControlPlayableAsset;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return asset as global::UnityEngine.Timeline.ControlPlayableAsset;
			}));
			global::UnityEngine.ParticleSystem[] source = transform.parent.GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true).ToArray();
			foreach (global::UnityEngine.Timeline.ControlPlayableAsset clip in enumerable)
			{
				TimelineEffectData timelineEffectData = _effectDataList.FirstOrDefault((TimelineEffectData effectData) => effectData.ControlPlayableAsset == clip);
				if (timelineEffectData != null)
				{
					string effectName = timelineEffectData.BindName;
					global::UnityEngine.ParticleSystem particleSystem = source.FirstOrDefault((global::UnityEngine.ParticleSystem component) => component.name == effectName);
					if (!(particleSystem == null))
					{
						_playableDirector.SetReferenceValue(timelineEffectData.ExposedName, particleSystem.gameObject);
					}
				}
			}
		}

		private void Start()
		{
			BindEffects();
			if (!_skipTrackOffsetSanitize)
			{
				FixtureTimelineTrackOffsetSanitizer.Sanitize(_playableDirector);
				FixtureTimelineEaseInjector.Inject(_playableDirector, !_skipEaseOutInject);
			}
			StartPoseBlendForTargets(0.25f, blendHipsPosition: false);
			_playableDirector.enabled = true;
			RepinTargetNPCIdleMotion();
		}

		private void RepinTargetNPCIdleMotion()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> targetNPCPresenters = _targetNPCPresenters;
			if (targetNPCPresenters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter item in targetNPCPresenters)
			{
				item.RepinIdleMotion();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsyncForNPC(float timeoutTime, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcs, global::System.Threading.CancellationToken token, bool startedFixtureTimelineOccured = false)
		{
			_targetNPCPresenters = npcs;
			SetCharacterMeshRendererUpdateWhenOffScreen(isEnable: true);
			float startTime = global::UnityEngine.Time.time;
			float endTime = startTime + timeoutTime;
			gameObject.SetActive(value: true);
			_playableDirector.extrapolationMode = global::UnityEngine.Playables.DirectorWrapMode.Hold;
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => CanExitFixtureTimeline(startTime, endTime) || _playableDirector.time >= _playableDirector.duration, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				ChangeLoopFlag(state: false);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.OperationCanceledException))
				{
					throw ex;
				}
				SetCharacterMeshRendererUpdateWhenOffScreen(isEnable: false);
				Stop();
				ChangeLoopFlag(state: false);
			}
			token.ThrowIfCancellationRequested();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _playableDirector.time >= _playableDirector.duration, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			SetCharacterMeshRendererUpdateWhenOffScreen(isEnable: false);
			CaptureActionCharactersEndFacing();
			if (_skipEaseOutInject)
			{
				StartPoseBlendForTargets(0.5f, blendHipsPosition: true);
			}
			_playableDirector.Stop();
		}

		private void StartEnterPoseBlend()
		{
			StartPoseBlendForTargets(0.25f, blendHipsPosition: false);
		}

		private void CaptureActionCharactersEndFacing()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> targetNPCPresenters = _targetNPCPresenters;
			if (targetNPCPresenters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter item in targetNPCPresenters)
			{
				item.CaptureFixtureActionEndFacing();
			}
		}

		private void StartExitPoseBlendIfNeeded()
		{
			if (_skipEaseOutInject)
			{
				StartPoseBlendForTargets(0.5f, blendHipsPosition: true);
			}
		}

		private void StartPoseBlendForTargets(float durationSeconds, bool blendHipsPosition)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> targetNPCPresenters = _targetNPCPresenters;
			if (targetNPCPresenters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter item in targetNPCPresenters)
			{
				item.StartPoseContinuityBlend(durationSeconds, blendHipsPosition);
			}
		}

		private bool CanExitFixtureTimeline(float startTime, float endTime)
		{
			if (!global::CP.GameObjectUtility.IsNull(_playableDirector))
			{
				global::UnityEngine.Playables.PlayState state = _playableDirector.state;
				if (state == global::UnityEngine.Playables.PlayState.Paused)
				{
					return (byte)(state & (global::UnityEngine.Playables.PlayState)0xFF) != 0;
				}
				if (_elapseTime + startTime > endTime)
				{
					return true;
				}
				return false;
			}
			return true;
		}

		private void Update()
		{
			if (_targetNPCPresenters.IsNullOrEmpty() || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == global::Sekai.Mysekai.GameStateType.Talk)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.ExistsInstance && !global::Sekai.Mysekai.SceneMysekai.BootData.IsOfflineMode)
			{
				foreach (global::Sekai.Mysekai.NPCAvatarPresenter targetNPCPresenter in _targetNPCPresenters)
				{
					if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.IsPlayerTalkingToNpc(targetNPCPresenter.CharacterUnitId))
					{
						continue;
					}
					return;
				}
			}
			_elapseTime += global::UnityEngine.Time.deltaTime;
		}

		public void Stop()
		{
			if (!global::CP.GameObjectUtility.IsNull(_playableDirector))
			{
				if (_fixtureAnimator != null)
				{
					_fixtureAnimator.Rebind();
				}
				_playableDirector.Stop();
			}
		}

		public void BindFixture(IFixtureTimelineView fixtureTimelineView)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "Fixture1"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.FirstOrDefault((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "Fixture1");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, fixtureTimelineView.Animator);
				_fixtureAnimator = fixtureTimelineView.Animator;
			}
		}

		public void BindCharacterByCharacterUnitId<T>(ITimelineNPCView timelineNpcView, int characterUnitId)
		{
			if (_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != characterUnitId.ToString()))
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding c) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = c;
				return !(playableBinding.outputTargetType == typeof(global::UnityEngine.Animator)) && !(playableBinding.streamName != characterUnitId.ToString());
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, timelineNpcView.NpcAvatarView);
			}
		}

		public void BindAnimatorByUnitID(ITimelineNPCView view, int characterUnitId)
		{
			if (_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != characterUnitId.ToString()))
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding c) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = c;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && !(playableBinding.streamName != characterUnitId.ToString());
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, view.Animator);
			}
		}

		public void BindCharacter(ITimelineNPCView timelineNpcView)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding c) => !(((global::UnityEngine.Playables.PlayableBinding)c).outputTargetType != typeof(global::Sekai.Mysekai.NPCAvatarView))))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, timelineNpcView.NpcAvatarView);
			}
		}

		public void BindCharacterAnimator(ITimelineNPCView timelineNpcView)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding c) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = c;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && !playableBinding.streamName.Contains("Fixture1");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, timelineNpcView.NpcAvatarView.gameObject);
			}
		}

		private void BindNPCAnimator(global::UnityEngine.Animator animator)
		{
			if (_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "CharacterAnimator"))
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "CharacterAnimator"))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, animator);
			}
		}

		public void ChangeLoopFlag(bool state)
		{
			if (_playableDirector == null)
			{
				return;
			}
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (timelineAsset == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TrackAsset trackAsset = timelineAsset.GetOutputTracks().FirstOrDefault((global::UnityEngine.Timeline.TrackAsset c) =>
			{
				if (c is not null)
				{
					bool flag = c is LoopFlagTrack;
					if (!flag)
					{
						return false;
					}
					LoopFlagTrack loopFlagTrack = c as LoopFlagTrack;
					return flag;
				}
				return false;
			});
			if (trackAsset == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip timelineClip = trackAsset.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip c) =>
			{
				UnityEngine.Object asset2 = c.asset;
				if (asset2 is not null)
				{
					bool flag = asset2 is LoopFlagClip;
					if (!flag)
					{
						return false;
					}
					LoopFlagClip loopFlagClip2 = asset2 as LoopFlagClip;
					return flag;
				}
				return false;
			});
			LoopFlagClip loopFlagClip;
			int num;
			if (timelineClip != null)
			{
				UnityEngine.Object asset = timelineClip.asset;
				if (asset is null)
				{
					loopFlagClip = null;
					num = 1;
				}
				else
				{
					if (!(asset is LoopFlagClip))
					{
						throw new global::System.InvalidCastException();
					}
					loopFlagClip = asset as LoopFlagClip;
					num = 0;
				}
			}
			else
			{
				loopFlagClip = null;
				num = 1;
			}
			if (!(loopFlagClip == null))
			{
				global::UnityEngine.GameObject owner = gameObject;
				if (num != 0)
				{
					throw new global::System.NullReferenceException();
				}
				loopFlagClip.ChangeLoopFlagState(state, owner);
			}
		}

		public void Dispose()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		public void BindComponent(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
		}

		public void SetOnEnterLoopProcess(global::System.Action onPlay, global::System.Action onEnd)
		{
			if (_playableDirector == null)
			{
				return;
			}
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (timelineAsset == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TrackAsset trackAsset = timelineAsset.GetOutputTracks().FirstOrDefault((global::UnityEngine.Timeline.TrackAsset c) =>
			{
				if (c is not null)
				{
					bool flag = c is LoopFlagTrack;
					if (!flag)
					{
						return false;
					}
					LoopFlagTrack loopFlagTrack = c as LoopFlagTrack;
					return flag;
				}
				return false;
			});
			if (trackAsset == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip timelineClip = trackAsset.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				UnityEngine.Object asset2 = clip.asset;
				return ((asset2 is null) ? null : (asset2 as LoopFlagClip)) != null;
			});
			LoopFlagClip loopFlagClip;
			int num;
			if (timelineClip != null)
			{
				UnityEngine.Object asset = timelineClip.asset;
				if (asset is null)
				{
					loopFlagClip = null;
					num = 1;
				}
				else
				{
					if (!(asset is LoopFlagClip))
					{
						throw new global::System.InvalidCastException();
					}
					loopFlagClip = asset as LoopFlagClip;
					num = 0;
				}
			}
			else
			{
				loopFlagClip = null;
				num = 1;
			}
			if (!(loopFlagClip == null))
			{
				if (num != 0)
				{
					throw new global::System.NullReferenceException();
				}
				loopFlagClip.OnBehaviourPlayAction = onPlay;
				loopFlagClip.OnBehaviourEndAction = onEnd;
			}
		}

		public global::System.Collections.Generic.List<string> CollectSeBundle()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (timelineAsset == null)
			{
				global::CP.LogUtility.LogError("TimelineAssetではありません");
				return list;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				foreach (global::UnityEngine.Timeline.TimelineClip clip in outputTrack.GetClips())
				{
					UnityEngine.Object asset = clip.asset;
					SEClip sEClip = ((asset is null || !(asset is SEClip)) ? null : (asset as SEClip));
					if (!(sEClip == null) && !sEClip.AssetBundleName.IsNullOrEmpty())
					{
						list.Add(sEClip.AssetBundleName);
					}
				}
			}
			return list;
		}

		private void OnDestroy()
		{
			SetCharacterMeshRendererUpdateWhenOffScreen(isEnable: false);
		}

		public void UpdateEffectDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineEffectData> dataList)
		{
			_effectDataList = dataList;
		}

		public void UpdateEffectData()
		{
		}

		private void SetCharacterMeshRendererUpdateWhenOffScreen(bool isEnable)
		{
			if (_targetNPCPresenters.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter targetNPCPresenter in _targetNPCPresenters)
			{
				if (targetNPCPresenter != null && !targetNPCPresenter.IsDisposed())
				{
					targetNPCPresenter.SetMeshRendererUpdateWhenOffScreen(isEnable);
				}
			}
		}
	}
}
