using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Timeline;
using Sekai.Timeline;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai
{
	public class BulkHarvestToolTimelineView : global::UnityEngine.MonoBehaviour, global::Sekai.Timeline.ISectionStopReceiver
	{
		private const string TOOL_EFFECT_TRACK_NAME = "HammerBlurEffectControl";

		private const string TOOL_EFFECT_OBJECT_NAME = "fx_hit_HammerBlur";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private bool _isSectionStopRequested;

		public bool IsPlaying => _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing;

		public bool HasFieldCameraWork => ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().Any(IsCameraWorkTrack);

		public void Setup(PlayerAvatarView playerAvatarView, global::System.Action onStop = null)
		{
			_playableDirector.Stop();
			_playableDirector.stopped += (global::UnityEngine.Playables.PlayableDirector director) =>
			{
				onStop?.Invoke();
			};
			BindPlayer(playerAvatarView);
		}

		public void Play()
		{
			_playableDirector.enabled = true;
			_playableDirector.Play();
		}

		public void Pause()
		{
			_playableDirector.Pause();
		}

		public void Stop()
		{
			_playableDirector.Stop();
		}

		public void RequestSectionStop()
		{
			_isSectionStopRequested = true;
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitForTimelineEnd(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public void ResetForPlay()
		{
			_playableDirector.time = 0.0;
			_isSectionStopRequested = false;
			global::Sekai.Mysekai.Timeline.LoopFlagClip loopFlagClip = FindLoopFlagClip();
			if (!(loopFlagClip == null))
			{
				loopFlagClip.ChangeLoopFlagState(state: true, gameObject);
				loopFlagClip.ResetSkipLoopFlag(gameObject);
			}
		}

		public void JumpTo(string jumpName)
		{
			FindLoopFlagClip()?.SetSkipLoopFlag(gameObject);
			int num;
			using (global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().GetEnumerator())
			{
				do
				{
					IL_0089:
					global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator2;
					global::System.Exception ex2;
					if (enumerator.MoveNext())
					{
						global::UnityEngine.Timeline.TrackAsset current = enumerator.Current;
						if (current is null || !(current is global::Sekai.Timeline.SectionControlTrack))
						{
							goto IL_0089;
						}
						enumerator2 = (current as global::Sekai.Timeline.SectionControlTrack).GetClips().GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								global::UnityEngine.Timeline.TimelineClip current2 = enumerator2.Current;
								UnityEngine.Object asset = current2.asset;
								if (asset is null || !(asset is global::Sekai.Timeline.SectionJumpTargetClip) || !((asset as global::Sekai.Timeline.SectionJumpTargetClip).JumpName == jumpName))
								{
									continue;
								}
								_playableDirector.time = current2.start;
								goto IL_026c;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							if (enumerator2 != null)
							{
								num = 0;
								goto IL_02dd;
							}
							num = 0;
							goto IL_02ec;
						}
						if (enumerator2 != null)
						{
							ex2 = null;
							num = 4;
							goto IL_02dd;
						}
						ex2 = null;
						num = 4;
					}
					else
					{
						num = 9;
						goto end_IL_0083;
					}
					IL_02ec:
					if (ex2 != null)
					{
						throw ex2;
					}
					continue;
					IL_02dd:
					enumerator2.Dispose();
					goto IL_02ec;
					IL_026c:
					if (enumerator2 != null)
					{
						ex2 = null;
						num = 8;
						goto IL_02dd;
					}
					ex2 = null;
					num = 8;
					goto IL_02ec;
				}
				while ((num | 4) == 4);
				goto IL_035b;
				end_IL_0083:;
			}
			IL_0379:
			global::CP.LogUtility.LogError("ジャンプ先のクリップが見つからないためタイムラインを停止します : jumpName=" + jumpName + ", asset=" + _playableDirector.playableAsset?.name);
			_playableDirector.Stop();
			return;
			IL_035b:
			if (num != 9)
			{
				return;
			}
			goto IL_0379;
		}

		public void BindSignalReceiver(global::UnityEngine.Timeline.SignalReceiver signalReceiver)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "Signal Track"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.First((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "Signal Track");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, signalReceiver);
			}
		}

		public bool RegisterSignalReaction(global::UnityEngine.Events.UnityAction reaction)
		{
			global::UnityEngine.Timeline.SignalAsset signalAsset = FindFirstSignalAsset();
			bool flag = signalAsset == null;
			if (!flag)
			{
				global::UnityEngine.Timeline.SignalReceiver signalReceiver = gameObject.GetComponent<global::UnityEngine.Timeline.SignalReceiver>();
				if (signalReceiver == null)
				{
					signalReceiver = gameObject.AddComponent<global::UnityEngine.Timeline.SignalReceiver>();
				}
				global::UnityEngine.Events.UnityEvent reaction2 = signalReceiver.GetReaction(signalAsset);
				if (reaction2 != null)
				{
					reaction2.AddListener(reaction);
				}
				else
				{
					global::UnityEngine.Events.UnityEvent unityEvent = new global::UnityEngine.Events.UnityEvent();
					unityEvent.AddListener(reaction);
					signalReceiver.AddReaction(signalAsset, unityEvent);
				}
				BindSignalReceiver(signalReceiver);
			}
			return !flag;
		}

		public void BindFixtureAnimator(global::UnityEngine.GameObject toolObject)
		{
			global::UnityEngine.Animator animator = toolObject.GetComponent<global::UnityEngine.Animator>();
			if (animator == null)
			{
				animator = toolObject.AddComponent<global::UnityEngine.Animator>();
			}
			foreach (global::UnityEngine.Playables.PlayableBinding output in _playableDirector.playableAsset.outputs)
			{
				if (!(output.outputTargetType != typeof(global::UnityEngine.Animator)) && !(output.streamName != "Fixture1"))
				{
					_playableDirector.SetGenericBinding(output.sourceObject, animator);
				}
			}
		}

		public void BindToolEffect(global::UnityEngine.GameObject toolObject)
		{
			global::UnityEngine.Transform transform = toolObject.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true).FirstOrDefault((global::UnityEngine.Transform child) => child.name == "fx_hit_HammerBlur");
			if (transform == null)
			{
				global::CP.LogUtility.LogError("ツールエフェクトのオブジェクトが見つからないためバインドできません : objectName=fx_hit_HammerBlur, tool=" + toolObject.name);
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks())
			{
				if (outputTrack is null || !(outputTrack is global::UnityEngine.Timeline.ControlTrack))
				{
					continue;
				}
				global::UnityEngine.Timeline.ControlTrack controlTrack = outputTrack as global::UnityEngine.Timeline.ControlTrack;
				if (controlTrack.name != "HammerBlurEffectControl")
				{
					continue;
				}
				foreach (global::UnityEngine.Timeline.TimelineClip clip in controlTrack.GetClips())
				{
					UnityEngine.Object asset = clip.asset;
					if (asset is not null && asset is global::UnityEngine.Timeline.ControlPlayableAsset)
					{
						_playableDirector.SetReferenceValue((asset as global::UnityEngine.Timeline.ControlPlayableAsset).sourceGameObject.exposedName, transform.gameObject);
					}
				}
			}
		}

		public void BindFieldCamera(global::UnityEngine.Camera camera, out bool isAnimatorAdded)
		{
			isAnimatorAdded = false;
			global::UnityEngine.Animator animator = camera.GetComponent<global::UnityEngine.Animator>();
			if (animator == null)
			{
				animator = camera.gameObject.AddComponent<global::UnityEngine.Animator>();
				isAnimatorAdded = true;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding output in _playableDirector.playableAsset.outputs)
			{
				if (!(output.outputTargetType != typeof(global::UnityEngine.Animator)) && (uint)output.streamName.IndexOf("Camera", global::System.StringComparison.OrdinalIgnoreCase) >> 31 << 31 == 0)
				{
					_playableDirector.SetGenericBinding(output.sourceObject, animator);
				}
			}
		}

		public void UnbindFieldCamera()
		{
			foreach (global::UnityEngine.Playables.PlayableBinding output in _playableDirector.playableAsset.outputs)
			{
				if (!(output.outputTargetType != typeof(global::UnityEngine.Animator)) && (uint)output.streamName.IndexOf("Camera", global::System.StringComparison.OrdinalIgnoreCase) >> 31 << 31 == 0)
				{
					_playableDirector.SetGenericBinding(output.sourceObject, null);
				}
			}
		}

		private static bool IsCameraWorkTrack(global::UnityEngine.Timeline.TrackAsset track)
		{
			if (track is not null)
			{
				if (!(track is global::UnityEngine.Timeline.AnimationTrack))
				{
					return false;
				}
				global::UnityEngine.Timeline.AnimationTrack animationTrack = track as global::UnityEngine.Timeline.AnimationTrack;
				if ((uint)animationTrack.name.IndexOf("Camera", global::System.StringComparison.OrdinalIgnoreCase) >> 31 << 31 != 0)
				{
					return false;
				}
				if (animationTrack.hasCurves)
				{
					return true;
				}
				return animationTrack.GetClips().Any();
			}
			return false;
		}

		private global::UnityEngine.Timeline.SignalAsset FindFirstSignalAsset()
		{
			global::UnityEngine.Timeline.SignalAsset signalAsset;
			int num;
			using (global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().GetEnumerator())
			{
				signalAsset = null;
				signalAsset = null;
				do
				{
					IL_0067:
					if (!enumerator.MoveNext())
					{
						num = 7;
						break;
					}
					global::UnityEngine.Timeline.TrackAsset current = enumerator.Current;
					if (current is null || !(current is global::UnityEngine.Timeline.SignalTrack))
					{
						goto IL_0067;
					}
					global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.IMarker> enumerator2 = (current as global::UnityEngine.Timeline.SignalTrack).GetMarkers().GetEnumerator();
					global::UnityEngine.Timeline.SignalEmitter signalEmitter;
					global::System.Exception ex2;
					try
					{
						while (enumerator2.MoveNext())
						{
							global::UnityEngine.Timeline.IMarker current2 = enumerator2.Current;
							if (current2 == null || !(current2 is global::UnityEngine.Timeline.SignalEmitter))
							{
								continue;
							}
							signalEmitter = current2 as global::UnityEngine.Timeline.SignalEmitter;
							if (signalEmitter.asset != null)
							{
								goto IL_0210;
							}
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (enumerator2 != null)
						{
							num = 0;
							goto IL_028e;
						}
						num = 0;
						goto IL_029d;
					}
					if (enumerator2 != null)
					{
						ex2 = null;
						num = 2;
						goto IL_028e;
					}
					ex2 = null;
					num = 2;
					IL_029d:
					if (ex2 != null)
					{
						throw ex2;
					}
					continue;
					IL_028e:
					enumerator2.Dispose();
					goto IL_029d;
					IL_0210:
					signalAsset = signalEmitter.asset;
					if (enumerator2 != null)
					{
						ex2 = null;
						num = 6;
						goto IL_028e;
					}
					ex2 = null;
					num = 6;
					goto IL_029d;
				}
				while ((num | 2) == 2);
			}
			return (num != 6) ? null : signalAsset;
		}

		private void BindPlayer(global::Sekai.Mysekai.Timeline.ITimelinePlayerView playerAvatarView)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "CharacterAnimator"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.First((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "CharacterAnimator");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, playerAvatarView.Animator);
			}
		}

		private global::Sekai.Mysekai.Timeline.LoopFlagClip FindLoopFlagClip()
		{
			global::UnityEngine.Timeline.TrackAsset trackAsset = ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().FirstOrDefault((global::UnityEngine.Timeline.TrackAsset c) =>
			{
				if (c is not null)
				{
					bool flag = c is global::Sekai.Mysekai.Timeline.LoopFlagTrack;
					if (!flag)
					{
						return false;
					}
					global::Sekai.Mysekai.Timeline.LoopFlagTrack loopFlagTrack = c as global::Sekai.Mysekai.Timeline.LoopFlagTrack;
					return flag;
				}
				return false;
			});
			if (trackAsset == null)
			{
				return null;
			}
			return trackAsset.GetClips().Select((global::UnityEngine.Timeline.TimelineClip c) =>
			{
				UnityEngine.Object assetLocal2 = c.asset;
				return (assetLocal2 is not null) ? ((!(assetLocal2 is global::Sekai.Mysekai.Timeline.LoopFlagClip)) ? null : (assetLocal2 as global::Sekai.Mysekai.Timeline.LoopFlagClip)) : null;
			}).FirstOrDefault((global::Sekai.Mysekai.Timeline.LoopFlagClip asset) => asset != null);
		}

		private void Awake()
		{
			_playableDirector.enabled = false;
		}

		private void LateUpdate()
		{
			if (_isSectionStopRequested)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
				_isSectionStopRequested = false;
				playableDirector.Stop();
			}
			else if (_playableDirector.state == global::UnityEngine.Playables.PlayState.Paused && _playableDirector.playableGraph.IsValid())
			{
				_playableDirector.Evaluate();
			}
		}
	}
}
