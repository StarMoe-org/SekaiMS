using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class PlayerFixtureTimelineView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private float _elapseTime;

		private float _startTime;

		private float _endTime;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineEffectData> _effectDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineEffectData>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.LoopParticleTimelineEffectData> _particleEffectDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.LoopParticleTimelineEffectData>();

		public void Setup()
		{
			gameObject.SetActive(value: false);
		}

		private void Awake()
		{
			_playableDirector.enabled = false;
		}

		private void Start()
		{
			BindEffects();
			FixtureTimelineTrackOffsetSanitizer.Sanitize(_playableDirector);
			_playableDirector.enabled = true;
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
			global::UnityEngine.Transform parent = base.transform.parent;
			global::UnityEngine.ParticleSystem[] source = parent.GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true).ToArray();
			foreach (global::UnityEngine.Timeline.ControlPlayableAsset clip in enumerable)
			{
				TimelineEffectData timelineEffectData = _effectDataList.FirstOrDefault((TimelineEffectData effectData) => effectData.ControlPlayableAsset == clip);
				if (timelineEffectData != null)
				{
					string effectName = timelineEffectData.BindName;
					global::UnityEngine.ParticleSystem particleSystem = source.FirstOrDefault((global::UnityEngine.ParticleSystem component) => component.name == effectName);
					if (!(particleSystem == null))
					{
						global::UnityEngine.PropertyName exposedName = timelineEffectData.ExposedName;
						_playableDirector.SetReferenceValue(exposedName, particleSystem.gameObject);
					}
				}
			}
			foreach (LoopParticleControlPlayableAsset clip2 in ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().OfType<LoopParticleControlTrack>().SelectMany((LoopParticleControlTrack track) => track.GetClips().Select((global::UnityEngine.Timeline.TimelineClip timelineClip) =>
			{
				UnityEngine.Object asset = timelineClip.asset;
				if (asset is not null)
				{
					bool flag = asset is LoopParticleControlPlayableAsset;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					LoopParticleControlPlayableAsset loopParticleControlPlayableAsset = asset as LoopParticleControlPlayableAsset;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return asset as LoopParticleControlPlayableAsset;
			})))
			{
				LoopParticleTimelineEffectData loopParticleTimelineEffectData = _particleEffectDataList.FirstOrDefault((LoopParticleTimelineEffectData effectData) => effectData.ParticleControlPlayableAsset == clip2);
				if (loopParticleTimelineEffectData == null)
				{
					continue;
				}
				string effectName2 = loopParticleTimelineEffectData.BindName;
				global::UnityEngine.Transform[] array = (from t in parent.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true)
					where t.name == effectName2 || t.name.Contains(effectName2)
					select t).ToArray();
				int num = array.Length;
				if (num == 0)
				{
					continue;
				}
				global::UnityEngine.ParticleSystem particleSystem2;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::UnityEngine.Transform transform = array[(nint)num2];
						particleSystem2 = transform.GetComponent<global::UnityEngine.ParticleSystem>();
						if (particleSystem2 != null)
						{
							break;
						}
						global::UnityEngine.ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
						if (componentsInChildren.Length == 0)
						{
							if (num3 + 1 >= array.Length)
							{
								break;
							}
							num2++;
							num3++;
							continue;
						}
						particleSystem2 = componentsInChildren[0];
						break;
					}
				}
				else
				{
					particleSystem2 = null;
				}
				if (!(particleSystem2 == null))
				{
					global::UnityEngine.PropertyName exposedName2 = clip2.TargetGameObject.exposedName;
					_playableDirector.SetReferenceValue(exposedName2, particleSystem2.gameObject);
				}
			}
		}

		public void UpdateEffectDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineEffectData> dataList)
		{
			_effectDataList = dataList;
		}

		public void UpdateParticleEffectDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.LoopParticleTimelineEffectData> dataList)
		{
			_particleEffectDataList = dataList;
		}

		public void UpdateEffectData()
		{
		}

		private void OnDestroy()
		{
		}

		public void PlayForPlayer(float timeoutTime, bool startedFixtureTimelineOccured = false, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_endTime = (_startTime = global::UnityEngine.Time.time) + timeoutTime;
			gameObject.SetActive(value: true);
			_playableDirector.time = 0.0;
			_playableDirector.extrapolationMode = global::UnityEngine.Playables.DirectorWrapMode.Hold;
			_playableDirector.Resume();
			if (startedFixtureTimelineOccured)
			{
				MoveToLoopStart();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> WaitPlayEndForPlayer(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => CanExitFixtureTimeline(_startTime, _endTime) || _playableDirector.time >= _playableDirector.duration, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (!ct.IsCancellationRequested)
			{
				bool flag = this == null;
				if (flag)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "PlayerFixtureTimelineViewが破棄されました。");
				}
				else
				{
					_playableDirector.Pause();
				}
				return !flag;
			}
			throw new global::System.Exception("家具反応の再生がキャンセルされました。");
		}

		private bool CanExitFixtureTimeline(float startTime, float endTime)
		{
			if (!(this == null))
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
			_elapseTime += global::UnityEngine.Time.deltaTime;
		}

		public void Stop()
		{
			if (!(_playableDirector == null))
			{
				_playableDirector.Stop();
			}
		}

		public void BindFixture(IFixtureTimelineView fixtureTimelineView)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "Fixture1"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.FirstOrDefault((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "Fixture1");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, fixtureTimelineView.Animator);
			}
		}

		public void BindPlayer(ITimelinePlayerView playerAvatarPresenter)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "CharacterAnimator"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.First((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "CharacterAnimator");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, playerAvatarPresenter.Animator);
			}
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (!(timelineAsset != null))
			{
				return;
			}
			foreach (BodyLinkEffectTrack item in timelineAsset.GetOutputTracks().OfType<BodyLinkEffectTrack>())
			{
				_playableDirector.SetGenericBinding(item, playerAvatarPresenter.ViewObject);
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
					bool flag2 = c is LoopFlagTrack;
					if (!flag2)
					{
						return false;
					}
					LoopFlagTrack loopFlagTrack = c as LoopFlagTrack;
					return flag2;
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
				global::UnityEngine.GameObject owner = base.gameObject;
				if (num != 0)
				{
					throw new global::System.NullReferenceException();
				}
				bool flag = loopFlagClip.IsLoopStarted(owner);
				global::UnityEngine.GameObject gameObject = base.gameObject;
				if (flag)
				{
					loopFlagClip.SkipLoop(gameObject);
				}
				else
				{
					loopFlagClip.SetSkipLoopFlag(gameObject);
				}
			}
		}

		public bool IsLoopStarted()
		{
			if (!(_playableDirector == null))
			{
				global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
				global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
				if (timelineAsset == null)
				{
					return false;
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
					return false;
				}
				UnityEngine.Object obj = trackAsset.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
				{
					UnityEngine.Object asset = clip.asset;
					return ((asset is null) ? null : (asset as LoopFlagClip)) != null;
				})?.asset;
				global::UnityEngine.GameObject owner = gameObject;
				return ((LoopFlagClip)obj).IsLoopStarted(owner);
			}
			return false;
		}

		public void MoveToLoopStart()
		{
			global::UnityEngine.Timeline.TrackAsset trackAsset = ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().FirstOrDefault((global::UnityEngine.Timeline.TrackAsset c) =>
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
			foreach (global::UnityEngine.Timeline.TimelineClip clip in trackAsset.GetClips())
			{
				UnityEngine.Object asset = clip.asset;
				if (asset is not null && asset is LoopFlagClip)
				{
					LoopFlagClip loopFlagClip = asset as LoopFlagClip;
					_playableDirector.time = clip.end;
				}
			}
		}

		public void Dispose()
		{
			if (this != null && !global::CP.GameObjectUtility.IsNull(gameObject))
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		public void BindComponent(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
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
	}
}
