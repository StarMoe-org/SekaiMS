using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai
{
	public class CutSceneView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _characterRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _startFadeColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _endFadeColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> _whiteListFixtureNames = new global::System.Collections.Generic.List<string>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> _blackListFixtureNames = new global::System.Collections.Generic.List<string>();

		[global::UnityEngine.SerializeField]
		private int _hideFixtureDistance = 5;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineIKData> _IKDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineIKData>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.HiddenEffectData> _setHiddenEffectDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HiddenEffectData>();

		private global::UnityEngine.GameObject _focusGameObject;

		private global::UnityEngine.GameObject _prefab;

		private global::System.Action _onSkip;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.HiddenEffectData, bool> _restoreHiddenFixtureDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.HiddenEffectData, bool>();

		public global::UnityEngine.GameObject CharacterRoot => _characterRoot;

		public int HideFixtureDistance => _hideFixtureDistance;

		public global::UnityEngine.Color StartFadeColor => _startFadeColor;

		public global::UnityEngine.Color EndFadeColor => _endFadeColor;

		public double Duration => _playableDirector.duration;

		public double CurrentTime => _playableDirector.time;

		public global::System.Collections.Generic.List<string> WhiteListFixtureNames => _whiteListFixtureNames;

		public global::System.Collections.Generic.List<string> BlackListFixtureNames => _blackListFixtureNames;

		public void Setup(global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.GameObject prefab)
		{
			_prefab = prefab;
			gameObject.SetActive(value: false);
			if (parent != startTransform)
			{
				_focusGameObject = startTransform.gameObject;
				transform.SetPositionAndRotation(startTransform.position, startTransform.rotation);
			}
			transform.SetParent(parent, worldPositionStays: false);
			_playableDirector.extrapolationMode = global::UnityEngine.Playables.DirectorWrapMode.Hold;
		}

		public void HideEffects()
		{
			if (_setHiddenEffectDataList == null || global::CP.GameObjectUtility.IsNull(_focusGameObject))
			{
				return;
			}
			foreach (global::UnityEngine.ParticleSystem particle in from particleSystem in _focusGameObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>()
				where _setHiddenEffectDataList.Any((HiddenEffectData data) =>
				{
					global::UnityEngine.ParticleSystem particleSystem2 = particleSystem;
					return data.Name == particleSystem2.name;
				})
				select particleSystem)
			{
				bool activeSelf = particle.gameObject.activeSelf;
				particle.gameObject.SetActive(value: false);
				HiddenEffectData hiddenEffectData = _setHiddenEffectDataList.FirstOrDefault((HiddenEffectData data) =>
				{
					global::UnityEngine.ParticleSystem particleSystem = particle;
					return data.Name == particleSystem.name;
				});
				if (hiddenEffectData != null && hiddenEffectData.Restore)
				{
					_restoreHiddenFixtureDictionary.Add(hiddenEffectData, activeSelf);
				}
			}
		}

		public void RestoreEffects()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.HiddenEffectData, bool> item in _restoreHiddenFixtureDictionary)
			{
				global::UnityEngine.ParticleSystem componentInChildren = _focusGameObject.GetComponentInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
				if (componentInChildren != null && componentInChildren.name == item.Key.Name)
				{
					componentInChildren.gameObject.SetActive(item.Value);
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::System.Threading.CancellationToken ct, global::System.Action onSkip = null)
		{
			_onSkip = onSkip;
			gameObject.SetActive(value: true);
			_playableDirector.extrapolationMode = global::UnityEngine.Playables.DirectorWrapMode.Hold;
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _playableDirector.time >= _playableDirector.duration, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public void Skip()
		{
			global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
			playableDirector.time = playableDirector.duration;
			_onSkip?.Invoke();
		}

		public void BindCharacter<T>(NPCAvatarView view, int characterUnitId)
		{
			if (_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding output) => ((global::UnityEngine.Playables.PlayableBinding)output).streamName != characterUnitId.ToString()))
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(T)) && !(playableBinding.streamName != characterUnitId.ToString());
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, view);
			}
		}

		public void BindAnimator(global::UnityEngine.Animator animator, int characterUnitId)
		{
			if (_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding output) => ((global::UnityEngine.Playables.PlayableBinding)output).streamName != characterUnitId.ToString()))
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && !(playableBinding.streamName != characterUnitId.ToString());
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, animator);
			}
		}

		public void BindPlayerEmoticon(global::Sekai.Mysekai.Timeline.ITimelinePlayerView playerAvatarView)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) => !(((global::UnityEngine.Playables.PlayableBinding)output).outputTargetType != typeof(global::Sekai.Mysekai.Timeline.PlayerEmoticonTrack))))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, playerAvatarView.ViewObject);
			}
		}

		public void BindScreenLayer(IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) => !(((global::UnityEngine.Playables.PlayableBinding)output).outputTargetType != typeof(global::Sekai.ScreenLayerMysekaiMysekaiCutScene))))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, screenLayerMysekaiCutScene.GameObject);
			}
		}

		public void BindCinemaChineBrain(global::UnityEngine.GameObject instanceFieldCamera)
		{
			global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.FirstOrDefault((global::UnityEngine.Playables.PlayableBinding output) => ((global::UnityEngine.Playables.PlayableBinding)output).streamName == "Cinemachine Track");
			global::Cinemachine.CinemachineBrain component = instanceFieldCamera.GetComponent<global::Cinemachine.CinemachineBrain>();
			_playableDirector.SetGenericBinding(playableBinding.sourceObject, component);
		}

		private bool CanExitFixtureTimeline()
		{
			return _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing;
		}

		public void Dispose()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		public void BindShaderToEffect()
		{
			global::UnityEngine.Timeline.TrackAsset trackAsset = ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().FirstOrDefault((global::UnityEngine.Timeline.TrackAsset output) => output.name.Equals("Control Track"));
			if (trackAsset == null)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TimelineClip clip in trackAsset.GetClips())
			{
				UnityEngine.Object asset = clip.asset;
				if (asset is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(asset is global::UnityEngine.Timeline.ControlPlayableAsset))
				{
					throw new global::System.InvalidCastException();
				}
				global::UnityEngine.Timeline.ControlPlayableAsset controlPlayableAsset = asset as global::UnityEngine.Timeline.ControlPlayableAsset;
				global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
				global::UnityEngine.GameObject gameObject = controlPlayableAsset.sourceGameObject.Resolve(playableDirector);
			}
		}

		public void BindComponent(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
		}

		public void BindCameraObject(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Animator animator = camera.GetComponent<global::UnityEngine.Animator>();
			if (animator == null)
			{
				animator = camera.gameObject.AddComponent<global::UnityEngine.Animator>();
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && playableBinding.streamName.Contains("Camera");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, animator);
			}
		}

		public void BindPlayerAnimator(global::UnityEngine.Animator animator)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && playableBinding.streamName.Contains("Player");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, animator);
			}
		}

		public void BindPlayerView<T>(PlayerAvatarView view)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(T)) && playableBinding.streamName.Contains("Player");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, view);
			}
		}

		public void BindPlayerGameObject<T>(global::UnityEngine.GameObject view)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(T)) && playableBinding.streamName.Contains("Player");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, view.gameObject);
			}
		}

		public void BindGameObject(NPCAvatarView npcAvatarView, int npcCharacterUnitId)
		{
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.GameObject)) && !(playableBinding.streamName != npcCharacterUnitId.ToString());
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, npcAvatarView.gameObject);
			}
		}

		public void BindGateAnimator(global::UnityEngine.Animator gate)
		{
			if (gate == null)
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && !(playableBinding.streamName != "Gate");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, gate);
			}
		}

		public global::System.Collections.Generic.List<string> CollectBgmBundle()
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
					global::Sekai.Mysekai.Timeline.BGMClip bGMClip = ((asset is null || !(asset is global::Sekai.Mysekai.Timeline.BGMClip)) ? null : (asset as global::Sekai.Mysekai.Timeline.BGMClip));
					if (!(bGMClip == null))
					{
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(bGMClip.AssetBundleName);
					}
				}
			}
			return list;
		}

		public void ResetTime()
		{
			_playableDirector.time = 0.0;
		}

		public void BindDoorAnimator(global::UnityEngine.GameObject doorObject)
		{
			if (doorObject == null)
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding item in _playableDirector.playableAsset.outputs.Where((global::UnityEngine.Playables.PlayableBinding output) =>
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = output;
				return !(playableBinding.outputTargetType != typeof(global::UnityEngine.Animator)) && !(playableBinding.streamName != "Door");
			}))
			{
				_playableDirector.SetGenericBinding(item.sourceObject, doorObject);
			}
		}

		public void BindIK(NPCAvatarView npcAvatarView)
		{
			foreach (global::Sekai.Mysekai.Timeline.ChangeIKTargetClip clip in (from asset in ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks()
				where asset.GetType() == typeof(global::Sekai.Mysekai.Timeline.ChangeIKTargetTrack)
				select asset).SelectMany((global::UnityEngine.Timeline.TrackAsset track) => track.GetClips().Select((global::UnityEngine.Timeline.TimelineClip timelineClip) =>
			{
				UnityEngine.Object assetLocal2 = timelineClip.asset;
				if (assetLocal2 is not null)
				{
					bool flag = assetLocal2 is global::Sekai.Mysekai.Timeline.ChangeIKTargetClip;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.Timeline.ChangeIKTargetClip changeIKTargetClip = assetLocal2 as global::Sekai.Mysekai.Timeline.ChangeIKTargetClip;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return assetLocal2 as global::Sekai.Mysekai.Timeline.ChangeIKTargetClip;
			})))
			{
				global::Sekai.Mysekai.Timeline.TimelineIKData timelineIKData = _IKDataList.FirstOrDefault((global::Sekai.Mysekai.Timeline.TimelineIKData effectData) =>
				{
					global::Sekai.Mysekai.Timeline.ChangeIKTargetClip changeIKTargetClip = clip;
					return effectData.TargetGameObject.exposedName == changeIKTargetClip.TargetGameObject.exposedName;
				});
				if (timelineIKData != null && timelineIKData.BindName.Contains("mdl_sd"))
				{
					int characterUnitId = GetCharacterUnitId(timelineIKData.BindName);
					if (npcAvatarView.CharacterUnitId == characterUnitId)
					{
						_playableDirector.SetReferenceValue(timelineIKData.ExposedName, npcAvatarView.gameObject);
					}
				}
			}
		}

		private static int GetCharacterUnitId(string name)
		{
			return int.Parse(new string(name.Split('_')[2].Skip(1).ToArray()));
		}

		public void UpdateIKData()
		{
		}

		public void UpdateIKDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.TimelineIKData> dataList)
		{
			_IKDataList = dataList;
		}

		private void OnDestroy()
		{
		}
	}
}
