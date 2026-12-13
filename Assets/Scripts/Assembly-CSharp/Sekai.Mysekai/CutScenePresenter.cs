using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.Timeline;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CutScenePresenter : global::System.IDisposable
	{
		private CutSceneView _cutSceneView;

		private global::UnityEngine.Transform _avatarRoot;

		private int[] _characterUnitIds;

		private global::System.Func<global::Cysharp.Threading.Tasks.UniTask> _onEndFadeOutCallback;

		private global::System.Func<global::Cysharp.Threading.Tasks.UniTask> _onStartFadeInCallBack;

		private global::Sekai.ScreenLayerMysekaiMysekaiCutScene _screenLayerMysekaiCutScene;

		private global::UnityEngine.Camera _camera;

		private PlayerAvatarPresenter _player;

		private global::System.Collections.Generic.List<string> _bgmBundles;

		private string _backupBgm;

		private string _voiceAssetBundle;

		private global::System.Collections.Generic.List<string> _downloadBgms;

		private float _fadeDuration = 0.5f;

		private bool _restoreBgm;

		public async global::Cysharp.Threading.Tasks.UniTask<bool> FadeAndSetUpAsync(int[] characterUnitIds, int cutSceneId, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallback, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback)
		{
			_onStartFadeInCallBack = onStartFadeInCallback;
			_onEndFadeOutCallback = onEndFadeOutCallback;
			global::Sekai.ApiData.MasterMysekaiCutScene masterCutScene = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCutScene(cutSceneId);
			bool result;
			if (masterCutScene != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.SetIsNeedLowHeightDither(masterCutScene);
				CutSceneView view = await CutSceneFactory.LoadAssetAndSetUpAsync(masterCutScene.timelineAssetbundleName, parent, startTransform);
				await FadeInAsync(view.StartFadeColor, ct, _fadeDuration);
				result = await SetupInternal(view, characterUnitIds, camera, ct, showUI, useAlreadyExistCharacter, hidePlayer, masterCutScene.timelineAssetbundleName, startTransform);
			}
			else
			{
				global::CP.LogUtility.LogError("指定されたカットシーンは見つかりませんでした : " + cutSceneId);
				result = false;
			}
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> FadeAndSetUpForTutorialAsync(int[] characterUnitIds, int cutSceneId, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeCallback, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeCallback)
		{
			_onStartFadeInCallBack = onStartFadeCallback;
			_onEndFadeOutCallback = onEndFadeCallback;
			global::Sekai.ApiData.MasterMysekaiTutorialCutScene masterCutScene = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCutScene(cutSceneId);
			global::Sekai.ApiData.MasterMysekaiTutorialCutScene masterMysekaiTutorialCutScene = masterCutScene;
			bool result;
			if (masterMysekaiTutorialCutScene != null)
			{
				CutSceneView view = await CutSceneFactory.LoadAssetAndSetUpAsync(masterMysekaiTutorialCutScene.timelineAssetbundleName, parent, startTransform);
				await FadeInAsync(view.StartFadeColor, ct, _fadeDuration);
				int num = 0;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					int[] array = characterUnitIds;
					if (num2 >= array.Length)
					{
						break;
					}
					int characterUnitId = array[(nint)num3];
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId);
					if (nPCAvatarPresenter != null)
					{
						await nPCAvatarPresenter.ForceCancelFixtureAction();
					}
					int num4 = num;
					num = num4 + 1;
					num2 = num4 + 1;
					num3 = (uint)(num4 + 1);
				}
				result = await SetupInternal(view, characterUnitIds, camera, ct, showUI, useAlreadyExistCharacter, hidePlayer, masterCutScene.timelineAssetbundleName, startTransform);
			}
			else
			{
				global::CP.LogUtility.LogError("指定されたカットシーンは見つかりませんでした : " + cutSceneId);
				result = false;
			}
			return result;
		}

		public void SetupFadeParam(float duration)
		{
			_fadeDuration = duration;
		}

		private void Setup(int[] characterUnitIds, bool useAlreadyExistCharacter, bool hidePlayer)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.CutScene);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator;
			if (characterUnitIds.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					int num2 = characterUnitIds[(nint)num];
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num2);
					if (useAlreadyExistCharacter)
					{
						if (nPCAvatarPresenter.TryCancelCurrentObjective())
						{
							nPCAvatarPresenter.ForceUpdateCutSceneObjective();
						}
					}
					else
					{
						NPCAvatarPresenter nPCAvatarPresenter2 = AvatarFactory.CreateNPCAvatarForMulti(num2, global::Sekai.Utility.AvatarUtility.CreateAndSetupNPCAvatarView(num2, 1, null), 1);
					}
					if (num + 1L >= characterUnitIds.Length)
					{
						break;
					}
					num++;
				}
				enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator();
			}
			else
			{
				enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = enumerator.Current;
					if (!characterUnitIds.Contains(current.CharacterUnitId))
					{
						current.Hide();
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (hidePlayer)
			{
				Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter player) =>
				{
					player.Hide();
				});
			}
			HideNearFixtures(_cutSceneView.HideFixtureDistance);
			ShowWhiteListFixtures();
			HideBlackListFixtures();
		}

		private static void HideNearFixtures(int hideFixtureDistance)
		{
			FixtureController gate = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			FixtureController home = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
			(from fixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture()
				where gate != null && fixture.FixtureId != gate.FixtureId
				where home != null && fixture.FixtureId != home.FixtureId
				select fixture).Where((FixtureController fixture) =>
			{
				global::UnityEngine.Vector3 globalPosition = fixture.GlobalPosition;
				global::UnityEngine.Vector3 globalPosition2 = gate.GlobalPosition;
				int num = hideFixtureDistance;
				return (float)global::System.Math.Sqrt((globalPosition.z - globalPosition2.z) * (globalPosition.z - globalPosition2.z) + ((globalPosition.x - globalPosition2.x) * (globalPosition.x - globalPosition2.x) + (globalPosition.y - globalPosition2.y) * (globalPosition.y - globalPosition2.y))) < (float)num;
			}).ForEach((FixtureController fixture) =>
			{
				fixture.SetVisible(visible: false);
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> SetupInternal(CutSceneView view, int[] characterUnitIds, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, string assetBundleName, global::UnityEngine.Transform startTransform)
		{
			global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallBack = _onStartFadeInCallBack;
			if (onStartFadeInCallBack != null)
			{
				await onStartFadeInCallBack();
			}
			_player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			_characterUnitIds = characterUnitIds;
			_cutSceneView = view;
			Setup(characterUnitIds, useAlreadyExistCharacter, hidePlayer);
			bool result;
			if (!(_cutSceneView == null))
			{
				SetupCamera(camera);
				view.HideEffects();
				_screenLayerMysekaiCutScene = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMysekaiCutScene>(global::Sekai.MenuScreenType.MysekaiCutScene);
				bool flag = showUI;
				global::Sekai.ScreenLayerMysekaiMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
				if (flag)
				{
					screenLayerMysekaiCutScene.ShowUI();
				}
				else
				{
					screenLayerMysekaiCutScene.HideUI();
				}
				_screenLayerMysekaiCutScene.SetupSkipEvent(OnSkip);
				ForceCancelSomeCharacterCommunications(characterUnitIds);
				CacheCharacterBeforeParent(characterUnitIds);
				ChangeParentCharacters(characterUnitIds, _cutSceneView.CharacterRoot.transform);
				BindComopnents(startTransform);
				DisableIKCharacters(characterUnitIds);
				await LoadBgms(ct);
				LoadVoice(assetBundleName, MysekaiUtility.IsPlayVoice());
				_cutSceneView.gameObject.SetActive(value: true);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		private void DisableIKCharacters(int[] characterUnitIds)
		{
			foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPCs(characterUnitIds))
			{
				item.SetIKEnabled(isOn: false);
			}
		}

		private void ShowWhiteListFixtures()
		{
			if (_cutSceneView == null)
			{
				return;
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> allFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture();
			global::System.Collections.Generic.List<string> whiteList = _cutSceneView.WhiteListFixtureNames;
			foreach (FixtureController item in allFixture.Where((FixtureController fixture) => whiteList.Contains(fixture.AssetBundleName)))
			{
				item.SetVisible(visible: true);
			}
		}

		private void HideBlackListFixtures()
		{
			if (_cutSceneView == null)
			{
				return;
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> allFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture();
			global::System.Collections.Generic.List<string> whiteList = _cutSceneView.BlackListFixtureNames;
			foreach (FixtureController item in allFixture.Where((FixtureController fixture) => whiteList.Contains(fixture.Name)))
			{
				item.SetVisible(visible: false);
			}
		}

		private void LoadVoice(string assetName, bool isPlayVoice)
		{
			if (assetName.IsNullOrEmpty())
			{
				_voiceAssetBundle = string.Empty;
				return;
			}
			_voiceAssetBundle = (MysekaiTutorialManager.IsTutorial ? global::Sekai.AssetBundleNames.GetMysekaiTutorialVoiceBundleName(assetName) : ((!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday)) ? global::Sekai.AssetBundleNames.GetMysekaiTalkVoiceAssetBundleName(assetName) : global::Sekai.AssetBundleNames.GetMysekaiBirthdayTalkVoiceBundleName(assetName)));
			if (isPlayVoice)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(_voiceAssetBundle))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(_voiceAssetBundle);
				}
				else
				{
					_voiceAssetBundle = string.Empty;
				}
			}
		}

		private void DebugLoadVoice(string assetName)
		{
			if (assetName.IsNullOrEmpty())
			{
				_voiceAssetBundle = string.Empty;
				return;
			}
			_voiceAssetBundle = assetName;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(_voiceAssetBundle);
		}

		public void BindComopnents(global::UnityEngine.Transform gameObject = null)
		{
			BindCharacters(_characterUnitIds);
			_cutSceneView.BindScreenLayer(_screenLayerMysekaiCutScene);
			_cutSceneView.BindShaderToEffect();
			BindPlayer(_player);
			BindCinemaChineBrain(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera);
			_cutSceneView.BindCameraObject(_camera);
			if (gameObject != null)
			{
				if (!gameObject.name.Contains("gate"))
				{
					BindDoor();
					return;
				}
				global::UnityEngine.Animator component = gameObject.GetComponent<global::UnityEngine.Animator>();
				_cutSceneView.BindGateAnimator(component);
			}
			BindDoor();
		}

		private void BindDoor()
		{
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.first_floor)
			{
				RoomController room = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView.Room;
				_cutSceneView.BindDoorAnimator(room.Door);
			}
		}

		private void BindGate(global::UnityEngine.Animator animator)
		{
			_cutSceneView.BindGateAnimator(animator);
		}

		private void BindPlayer(PlayerAvatarPresenter presenter)
		{
			_cutSceneView.BindPlayerAnimator(presenter.TimelinePlayerView.Animator);
			CutSceneView cutSceneView = _cutSceneView;
			global::Sekai.Mysekai.Timeline.ITimelinePlayerView timelinePlayerView = presenter.TimelinePlayerView;
			if (cutSceneView is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (timelinePlayerView != null)
			{
				bool flag = timelinePlayerView is PlayerAvatarView;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				PlayerAvatarView playerAvatarView = timelinePlayerView as PlayerAvatarView;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			cutSceneView.BindPlayerView<PlayerAvatarView>(timelinePlayerView as PlayerAvatarView);
			_cutSceneView.BindPlayerGameObject<global::UnityEngine.GameObject>(presenter.TimelinePlayerView.ViewObject.gameObject);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> DebugSetUpAsync(PlayerAvatarPresenter player, int[] characterUnitIds, global::UnityEngine.GameObject cutScenePrefab, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, string assetBundleName)
		{
			_characterUnitIds = characterUnitIds;
			_player = player;
			_cutSceneView = await CutSceneFactory.InstantiateAndSetUpViewAsync(cutScenePrefab, parent, startTransform);
			bool result;
			if (!(_cutSceneView == null))
			{
				SetupCamera(camera);
				_screenLayerMysekaiCutScene = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMysekaiCutScene>(global::Sekai.MenuScreenType.MysekaiCutScene);
				bool flag = showUI;
				global::Sekai.ScreenLayerMysekaiMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
				if (flag)
				{
					screenLayerMysekaiCutScene.ShowUI();
				}
				else
				{
					screenLayerMysekaiCutScene.HideUI();
				}
				ForceCancelSomeCharacterCommunications(characterUnitIds);
				CacheCharacterBeforeParent(characterUnitIds);
				ChangeParentCharacters(characterUnitIds, _cutSceneView.CharacterRoot.transform);
				BindComopnents(startTransform);
				DebugLoadVoice(assetBundleName);
				await LoadBgms(ct);
				_cutSceneView.gameObject.SetActive(value: true);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		private void SetupCamera(global::UnityEngine.Camera camera)
		{
			_camera = camera;
			_camera.transform.SetParent(_cutSceneView.transform, worldPositionStays: false);
			CutSceneFovAdjustor cutSceneFovAdjustor = _camera.gameObject.AddComponent<CutSceneFovAdjustor>();
			if (_camera.GetComponent<global::UnityEngine.Animator>() == null)
			{
				global::UnityEngine.Animator animator = _camera.gameObject.AddComponent<global::UnityEngine.Animator>();
			}
			AddComponentCinemaChineBrain();
		}

		private void CleanupCamera()
		{
			_camera.gameObject.RemoveComponentIfExists<CutSceneFovAdjustor>();
			_camera.gameObject.RemoveComponentIfExists<global::UnityEngine.Animator>();
			RemoveComponentCinemaChineBrain();
		}

		private void OnSkip()
		{
			if (_cutSceneView.CurrentTime < _cutSceneView.Duration + -0.5)
			{
				Skip().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Skip()
		{
			await _screenLayerMysekaiCutScene.FadeIn(default);
			_cutSceneView.Skip();
		}

		private void AddComponentCinemaChineBrain()
		{
			_camera.gameObject.AddComponent<global::Cinemachine.CinemachineBrain>();
		}

		private void RemoveComponentCinemaChineBrain()
		{
			_camera.gameObject.RemoveComponentIfExists<global::Cinemachine.CinemachineBrain>();
		}

		private void BindCamera(global::UnityEngine.Camera camera)
		{
			_cutSceneView.BindCameraObject(camera);
		}

		private void BindShaderToEffect()
		{
			_cutSceneView.BindShaderToEffect();
		}

		private void BindCinemaChineBrain(FieldCamera instanceFieldCamera)
		{
			_cutSceneView.BindCinemaChineBrain(instanceFieldCamera.gameObject);
		}

		private void CacheCharacterBeforeParent(int[] characterUnitIds)
		{
			if (characterUnitIds.IsNullOrEmpty())
			{
				return;
			}
			using global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator();
			if (enumerator.MoveNext())
			{
				_avatarRoot = enumerator.Current.GetViewTransform().parent;
			}
		}

		private void ChangeParentCharacters(int[] characterUnitIds, global::UnityEngine.Transform parent)
		{
			if (characterUnitIds.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int characterUnitId = characterUnitIds[(nint)num];
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId).SetParent(parent, worldPositionStays: false);
				if (num + 1L >= characterUnitIds.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void ForceCancelSomeCharacterCommunications(int[] characterUnitIds)
		{
			if (characterUnitIds.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int characterUnitId = characterUnitIds[(nint)num];
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId)?.ForceCancelSomeCharacterCommunication();
				if (num + 1L >= characterUnitIds.Length)
				{
					break;
				}
				num++;
			}
		}

		private void BindCharacters(int[] characterUnitIds)
		{
			if (characterUnitIds.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int characterUnitId = characterUnitIds[(nint)num];
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId);
				NPCAvatarView nPCAvatarView = (NPCAvatarView)nPCAvatarPresenter.CollisionObject;
				_cutSceneView.BindAnimator(((global::Sekai.Mysekai.Timeline.ITimelineNPCView)nPCAvatarView).Animator, nPCAvatarPresenter.CharacterUnitId);
				NPCAvatarView nPCAvatarView2 = (NPCAvatarView)nPCAvatarPresenter.CollisionObject;
				_cutSceneView.BindCharacter<NPCAvatarView>(((global::Sekai.Mysekai.Timeline.ITimelineNPCView)nPCAvatarView2).NpcAvatarView, nPCAvatarPresenter.CharacterUnitId);
				NPCAvatarView nPCAvatarView3 = (NPCAvatarView)nPCAvatarPresenter.CollisionObject;
				_cutSceneView.BindCharacter<global::Sekai.Mysekai.Timeline.EmoticonTrack>(((global::Sekai.Mysekai.Timeline.ITimelineNPCView)nPCAvatarView3).NpcAvatarView, nPCAvatarPresenter.CharacterUnitId);
				NPCAvatarView nPCAvatarView4 = (NPCAvatarView)nPCAvatarPresenter.CollisionObject;
				_cutSceneView.BindCharacter<global::Sekai.Mysekai.Timeline.ChangeIKTargetTrack>(((global::Sekai.Mysekai.Timeline.ITimelineNPCView)nPCAvatarView4).NpcAvatarView, nPCAvatarPresenter.CharacterUnitId);
				NPCAvatarView nPCAvatarView5 = (NPCAvatarView)nPCAvatarPresenter.CollisionObject;
				_cutSceneView.BindGameObject(((global::Sekai.Mysekai.Timeline.ITimelineNPCView)nPCAvatarView5).NpcAvatarView, nPCAvatarPresenter.CharacterUnitId);
				NPCAvatarView nPCAvatarView6 = (NPCAvatarView)nPCAvatarPresenter.CollisionObject;
				_cutSceneView.BindIK(((global::Sekai.Mysekai.Timeline.ITimelineNPCView)nPCAvatarView6).NpcAvatarView);
				if (num + 1L >= characterUnitIds.Length)
				{
					break;
				}
				num++;
			}
		}

		private void BindScreenLayer(IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene)
		{
			_cutSceneView.BindScreenLayer(screenLayerMysekaiCutScene);
		}

		private void PlayPreprocess()
		{
			_backupBgm = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::System.Threading.CancellationToken ct, global::System.Action onSkip = null)
		{
			PlayPreprocess();
			await _cutSceneView.PlayAsync(ct, onSkip);
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadBgms(global::System.Threading.CancellationToken ct)
		{
			_bgmBundles = _cutSceneView.CollectBgmBundle();
			_downloadBgms = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> bgmBundles = _bgmBundles;
			if (bgmBundles == null || bgmBundles.Count <= 0)
			{
				return;
			}
			global::System.Collections.Generic.List<string>.Enumerator enumerator = bgmBundles.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string bgmBundle = ((global::System.Collections.Generic.List<string>.Enumerator)enumerator).Current;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(bgmBundle))
					{
						continue;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(bgmBundle))
					{
						bool isFinished = false;
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(bgmBundle, showDLIndicator: true, (global::Sekai.AssetManager.BundleElement element) =>
						{
							isFinished = true;
							if (element.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.Error)
							{
								global::CP.LogUtility.LogError(bgmBundle + "のDLに失敗しました");
							}
						});
						await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
						_downloadBgms.Add(bgmBundle);
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(bgmBundle);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void DisposeBgms()
		{
			global::System.Collections.Generic.List<string> bgmBundles = _bgmBundles;
			if (bgmBundles == null || bgmBundles.Count < 1 || !_restoreBgm)
			{
				return;
			}
			foreach (string item in bgmBundles)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(item))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(item);
				}
			}
			global::System.Collections.Generic.List<string> downloadBgms = _downloadBgms;
			if (downloadBgms == null || downloadBgms.Count < 1)
			{
				return;
			}
			foreach (string item2 in downloadBgms)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DeleteBundle(item2);
			}
		}

		private void DisposeVoice()
		{
			if (!_voiceAssetBundle.IsNullOrEmpty())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(_voiceAssetBundle);
			}
		}

		public void Dispose()
		{
			_cutSceneView = null;
			_onEndFadeOutCallback = null;
			_onStartFadeInCallBack = null;
			DisposeVoice();
			DisposeBgms();
		}

		public async global::Cysharp.Threading.Tasks.UniTask EndAsync(global::System.Threading.CancellationToken ct, bool restoreBgm = true)
		{
			bool restoreBgm2 = restoreBgm;
			global::Sekai.ScreenLayerMysekaiMysekaiCutScene screenLayerMysekaiCutScene = _screenLayerMysekaiCutScene;
			_restoreBgm = restoreBgm2;
			screenLayerMysekaiCutScene.OnCutSceneEndAsync();
			ResetCameraState();
			RestoreStates(_characterUnitIds);
			ChangeParentCharacters(_characterUnitIds, _avatarRoot);
			_cutSceneView.Dispose();
			global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback = _onEndFadeOutCallback;
			if (onEndFadeOutCallback != null)
			{
				await onEndFadeOutCallback();
			}
			if (restoreBgm && !string.IsNullOrEmpty(_backupBgm) && _backupBgm != global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM(_backupBgm);
			}
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (!_characterUnitIds.Contains(nPC.CharacterUnitId))
				{
					nPC.Show();
				}
			}
			ShowAllFixtures();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Show();
			}
			else
			{
				Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter player) =>
				{
					player.Show();
				});
			}
			_cutSceneView.RestoreEffects();
			await FadeOutAsync(_cutSceneView.EndFadeColor, ct);
		}

		private static void RestoreStates(int[] characterUnitIds)
		{
			if (characterUnitIds.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int characterUnitId = characterUnitIds[(nint)num];
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId).ChangeState(NPCActionStateType.Idle);
				if (num + 1L >= characterUnitIds.Length)
				{
					break;
				}
				num++;
			}
		}

		private void ResetCameraState()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			CleanupCamera();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.ResetAll();
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeOutAsync(global::UnityEngine.Color fadeColor, global::System.Threading.CancellationToken ct, float duration = 0.5f)
		{
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCutScene))
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiCutScene);
			}
			await global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMysekaiCutScene>(global::Sekai.MenuScreenType.MysekaiCutScene).FadeOut(ct, forceFadeFrom1Value: false, duration, fadeColor);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeInAsync(global::UnityEngine.Color fadeInColor, global::System.Threading.CancellationToken ct, float duration = 0.5f)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsUILayerWorking);
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCutScene))
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiCutScene);
			}
			await global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMysekaiCutScene>(global::Sekai.MenuScreenType.MysekaiCutScene).FadeIn(ct, forceFadeFrom0Value: true, duration, fadeInColor);
		}

		private static void ShowAllFixtures()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture().ForEach((FixtureController fixture) =>
			{
				fixture.SetVisible(visible: true);
			});
		}

		public void ResetTime()
		{
			_cutSceneView.ResetTime();
		}

		public void ResetCharacterPositions()
		{
			int[] characterUnitIds = _characterUnitIds;
			if (characterUnitIds.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int characterUnitId = characterUnitIds[(nint)num];
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId).ForceSetPosition(global::UnityEngine.Vector3.zero);
				if (num + 1L >= characterUnitIds.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
