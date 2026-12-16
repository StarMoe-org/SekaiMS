using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Edit;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HomeSiteController : global::UnityEngine.MonoBehaviour, ISiteController
	{
		private SiteLayoutEditor _editor;

		// SekaiMS: the remote control's layout tool (MSLayout).
		internal SiteLayoutEditor Editor => _editor;

		private NavMeshField _navMeshField;

		private global::UnityEngine.GameObject _fieldRoot;

		private HomeSiteObstacleController _obstacleController;

		public MysekaiSiteView SiteView { get; private set; }

		public MysekaiSiteModel SiteModel { get; private set; }

		public FootSEController FootSeController { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(global::Sekai.MysekaiSiteType mysekaiSiteType)
		{
			SiteModel = new MysekaiSiteModel();
			global::Sekai.ApiData.MasterMysekaiSite siteModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(mysekaiSiteType);
			SiteModel.Initialize(siteModel);
			await SetupField();
			GridData[] gridDataAll = global::Sekai.Mysekai.Site.SiteManager.Instance.GetGridDataAll(siteModel.id);
			SiteModel.UpdateWalkableGridPositionList();
			ExecuteNPCRandomFixtureAction().Forget();
			FootSeController = new FootSEController(SiteView.SoundWaveMesh, gridDataAll);
		}

		private void SetupNavMeshField()
		{
			if (global::CP.GameObjectUtility.IsNull(_navMeshField))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = "NavMeshRoot";
				gameObject.transform.SetParent(transform);
				_navMeshField = gameObject.AddComponent<NavMeshField>();
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				_navMeshField.Initialize(mysekaiSiteModel.SiteId);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupField()
		{
			global::UnityEngine.Transform transform = this.transform;
			transform.localPosition = SiteModel.SitePosition;
			if (global::CP.GameObjectUtility.IsNull(_fieldRoot))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = "FieldRoot";
				_fieldRoot = gameObject;
				_fieldRoot.transform.SetParent(transform);
				_fieldRoot.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			global::CP.GameObjectUtility.DestroyInTransform(_fieldRoot.transform);
			global::UnityEngine.GameObject gameObject2 = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.GameObject>("mysekai/site/field/" + SiteModel.AssetBundleName, SiteModel.AssetBundleName);
			if (!(gameObject2 == null))
			{
				SiteView = global::CP.GameObjectUtility.Instantiate(gameObject2, _fieldRoot.transform).GetComponent<MysekaiSiteView>();
				SiteView.Initialize(OnReceivePutFixtureEvent, OnReceiveRemoveFixtureEvent);
				_obstacleController = new HomeSiteObstacleController(SiteView, SiteModel);
				await _obstacleController.Setup();
				await SetupSiteLayoutEditor();
				SetupNavMeshField();
				RefreshSite();
				SiteView?.HideSite();
			}
		}

		public void SetupLockAtCameraBounds()
		{
			global::UnityEngine.Vector3 position = _navMeshField.transform.position;
			int invisibleGridCount = global::Sekai.ClientConfig.Mysekai.InvisibleGridCount;
			float x = _navMeshField.Bounds.extents.x;
			float z = _navMeshField.Bounds.extents.z;
			float x2 = MysekaiConstants.TILE_SIZE.x;
			float z2 = MysekaiConstants.TILE_SIZE.z;
			FieldCameraModel model = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model;
			global::UnityEngine.Bounds lookAtBounds = model.LookAtBounds;
			lookAtBounds.center = position;
			model.LookAtBounds = lookAtBounds;
			global::UnityEngine.Bounds lookAtBounds2 = model.LookAtBounds;
			global::UnityEngine.Vector3 extents = default;
			float num = x + x - x2 * (float)invisibleGridCount;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			extents.x = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) * 0.5f;
			float num6 = z + z - z2 * (float)invisibleGridCount;
			float num7 = 0f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			extents.z = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8)))))) * 0.5f;
			lookAtBounds2.extents = extents;
			model.LookAtBounds = lookAtBounds2;
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			NavMeshField navMeshField = _navMeshField;
			FieldCameraModel model2 = fieldCamera.Model;
			float z3 = navMeshField.Bounds.extents.z;
			float x3 = navMeshField.Bounds.extents.x;
			global::UnityEngine.Bounds maxLookAtBounds = model2.MaxLookAtBounds;
			maxLookAtBounds.center = position;
			model2.MaxLookAtBounds = maxLookAtBounds;
			global::UnityEngine.Bounds maxLookAtBounds2 = model2.MaxLookAtBounds;
			maxLookAtBounds2.extents = new global::UnityEngine.Vector3
			{
				x = (x3 + x3) * 0.5f,
				z = (z3 + z3) * 0.5f
			};
			model2.MaxLookAtBounds = maxLookAtBounds2;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupSiteLayoutEditor()
		{
			_editor = new SiteLayoutEditor();
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			await _editor.Setup(mysekaiRank, SiteView, SiteModel);
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnEnterSite()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			await SetupBGM();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTweets, new ShowTweetsEvent());
			if (!MysekaiTutorialManager.IsTutorial)
			{
				try
				{
					NPCAvatarChangeSiteController.LotteryChangeSiteCharacters(SiteModel.SiteType);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "エラーが発生したのでNPCの屋内外移動を停止します");
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerPlace(SiteModel.SiteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowOtherPlayers(SiteModel.SiteType);
			RegisterEvent();
			SetupFixtureCollisionEvent();
			global::Sekai.Mysekai.Site.SiteManager.Instance?.HideOtherSite(SiteModel.SiteType);
		}

		public global::Cysharp.Threading.Tasks.UniTask OnExitSite()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetTargetUniqueID(null);
			RemoveEvent();
			RemoveFixtureCollisionEvent();
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public global::Cysharp.Threading.Tasks.UniTask CleanupCurrentSite(global::System.Threading.CancellationToken token)
		{
			global::Sekai.ScreenLayerMysekaiHome layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome);
			if (layerComponent != null)
			{
				layerComponent.gameObject.SetActive(value: false);
			}
			MysekaiUtility.HideMysekaiMultiplayUI();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HideTweets, new HideTweetsEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.LayoutSyncStarted = false;
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public global::Cysharp.Threading.Tasks.UniTask PrepareForNextSite(global::System.Threading.CancellationToken token)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public global::Cysharp.Threading.Tasks.UniTask OnFinishEnterAsync()
		{
			SetupScreenLayerMysekaiHome();
			SetupLockAtCameraBounds();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.Normal);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.LayoutSyncStarted = true;
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateSite()
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			if (instance.CurrentSiteType == mysekaiSiteModel.SiteType)
			{
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().ResetAnimation();
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			this.RemoveUnusedShowActionButtonStack();
			foreach (PlayerAvatarPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)
			{
				global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType> place = item.AudienceAvatarInfo.Place;
				MysekaiSiteModel mysekaiSiteModel2 = SiteModel;
				if (place.Value == mysekaiSiteModel2.SiteType)
				{
					item.PlayerAvatarView.SetParent(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.transform);
				}
			}
			SiteView.RemoveFixtureAll();
			SiteModel.ClearAllTileData();
			foreach (FixtureController cachedFixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetCachedFixtureList())
			{
				cachedFixture.Dispose();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ClearCachedFixtureData();
			await SetupSiteLayoutEditor();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideAllTransparentBlock(SiteModel.SiteType);
			SetupFixtureCollisionEvent();
			MysekaiSiteModel mysekaiSiteModel3 = SiteModel;
			await _navMeshField.SetUpAsync(mysekaiSiteModel3.SiteId);
			global::Sekai.ApiData.MasterMysekaiRankRelease unlockedMasterMysekaiRankRelease = MysekaiRankUtility.GetUnlockedMasterMysekaiRankRelease(MysekaiUtility.GetMysekaiRank(), SiteModel.SiteId);
			if (unlockedMasterMysekaiRankRelease != null)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(unlockedMasterMysekaiRankRelease.externalId);
				_obstacleController.UpdateView(masterMysekaiSiteLevel.level);
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::Sekai.Mysekai.Site.SiteManager instance2 = global::Sekai.Mysekai.Site.SiteManager.Instance;
			MysekaiSiteModel mysekaiSiteModel4 = SiteModel;
			if (instance2.CurrentSiteType == mysekaiSiteModel4.SiteType)
			{
				SetupLockAtCameraBounds();
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.TeleportIfCurrentPositionIsNotMovable();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
			}
			else
			{
				RebuildNavMeshSurface();
			}
			EnvironmentCrossFieldParam environmentCrossFieldParam = new EnvironmentCrossFieldParam(nextPhenomenaId: SiteEnvironmentUtility.GetSiteEnvironmentId(SiteModel.SiteId), prevSiteId: global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId(), prevPhenomenaId: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId, nextSiteId: global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId(), fadeAnimationDuration: 0.25f);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CrossFade(environmentCrossFieldParam);
		}

		private void RemoveUnusedShowActionButtonStack()
		{
			global::Sekai.ScreenLayerMysekaiHome layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome);
			if (layerComponent != null)
			{
				layerComponent.RemoveUnusedShowActionButtonStack();
			}
		}

		private void RefreshSite()
		{
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			_editor.Refresh(mysekaiSiteModel.SiteId);
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(SiteModel.SiteId, MysekaiLayoutType.floor, mysekaiRank);
			int x;
			int z;
			if (masterMysekaiSiteLayout != null)
			{
				x = masterMysekaiSiteLayout.SiteGridCount.x;
				int y = masterMysekaiSiteLayout.SiteGridCount.y;
				z = masterMysekaiSiteLayout.SiteGridCount.z;
			}
			else
			{
				x = global::UnityEngine.Vector3Int.zero.x;
				int y2 = global::UnityEngine.Vector3Int.zero.y;
				z = global::UnityEngine.Vector3Int.zero.z;
			}
			NavMeshField navMeshField = _navMeshField;
			float x2 = MysekaiConstants.TILE_SIZE.x;
			navMeshField.SetUp(height: MysekaiConstants.NAVMESH_DATA_AREA_HEIGHT, width: x2 * (float)x, onCompleted: () =>
			{
				SiteModel.UpdateWalkableGridPositionList();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
				{
					npc.ClearUnmovableFixtureList();
				});
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId() == SiteModel.SiteId)
				{
					SetupLockAtCameraBounds();
				}
			}, depth: MysekaiConstants.TILE_SIZE.z * (float)z);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBGM()
		{
			if (!MysekaiTutorialManager.IsTutorial || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId != 1 || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 1)
			{
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(SiteModel.SiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(SiteModel.SiteId), this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			}
		}

		private void RegisterEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.MysekaiRankUp, OnReceiveMysekaiRankUpEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.DebugUpdateMysekaiGameData, OnReceiveUpdateMysekaiGameData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.RotateCamera, OnReceiveCameraRotationEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSiteEditState, OnReceiveChangeSiteEditStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeGameState, OnReceiveChangeGameStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSiteEnvironment, OnReceiveChangeSiteEnvironmentEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.LayoutEdit, OnLayoutUpdate);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnHousingEditLayoutResponse, OnReceiveHousingEditLayoutResponse);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteNPCRandomFixtureAction()
		{
			if (CanExecuteNPCRandomFixtureAction())
			{
				await WaitForNPCInitialization();
				global::System.Collections.Generic.List<int> visibleHomeSiteCharacterIds = GetVisibleHomeSiteCharacterIds();
				if (visibleHomeSiteCharacterIds.Count != 0)
				{
					ShuffleCharacterIds(visibleHomeSiteCharacterIds);
					ExecuteFixtureActionsWithRetry(visibleHomeSiteCharacterIds, CalculateTargetActionCount(visibleHomeSiteCharacterIds.Count));
				}
			}
		}

		private void ExecuteFixtureActionsWithRetry(global::System.Collections.Generic.List<int> characterIds, int targetActionCount)
		{
			int num = ExecuteFixtureActionsForCharacters(characterIds, targetActionCount);
			if (num < targetActionCount)
			{
				ExecuteFixtureActionsForCharacters(characterIds, targetActionCount - num);
			}
		}

		private bool CanExecuteNPCRandomFixtureAction()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.IsSoloPlayer)
			{
				if (MysekaiTutorialManager.IsTutorial)
				{
					return false;
				}
				return global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForNPCInitialization()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Any());
		}

		private global::System.Collections.Generic.List<int> GetVisibleHomeSiteCharacterIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList;
			if (nPCList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					NPCAvatarPresenter nPCAvatarPresenter = nPCList[num];
					if (nPCAvatarPresenter.IsVisible && nPCAvatarPresenter.CurrentSiteType == global::Sekai.MysekaiSiteType.home_site)
					{
						list.Add(nPCAvatarPresenter.CharacterUnitId);
					}
					if (num + 1 >= nPCList.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private void ShuffleCharacterIds(global::System.Collections.Generic.List<int> characterIds)
		{
			int num = characterIds.Count;
			if (num + -1 < 1)
			{
				return;
			}
			while (true)
			{
				int index = UnityEngine.Random.Range(0, num);
				int value = characterIds[index];
				int value2 = characterIds[num + -1];
				characterIds[num + -1] = value;
				characterIds[index] = value2;
				if (num + -1 <= 1)
				{
					break;
				}
				num += -1;
			}
		}

		private int CalculateTargetActionCount(int totalCharacterCount)
		{
			int result;
			if ((float)global::System.Math.Ceiling((float)totalCharacterCount * 0.3f) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Ceiling((float)totalCharacterCount * 0.3f);
				result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			return result;
		}

		private int ExecuteFixtureActionsForCharacters(global::System.Collections.Generic.List<int> characterIds, int targetActionCount)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			if (characterIds == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (targetActionCount < 1)
			{
				return 0;
			}
			if (characterIds.Count < 1)
			{
				return 0;
			}
			int num = 1;
			int num2 = 0;
			while (true)
			{
				int num3 = characterIds[num + -1];
				if (!hashSet.Contains(num3))
				{
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num3);
					if (nPCAvatarPresenter != null)
					{
						num2 += (TryExecuteFixtureActionForCharacter(nPCAvatarPresenter, hashSet) ? 1 : 0);
					}
				}
				if (num2 >= targetActionCount)
				{
					return num2;
				}
				if (num >= characterIds.Count)
				{
					break;
				}
				num++;
			}
			return num2;
		}

		private bool TryExecuteFixtureActionForCharacter(NPCAvatarPresenter character, global::System.Collections.Generic.HashSet<int> excludedCharacterIds)
		{
			global::System.Collections.Generic.IEnumerator<int> enumerator;
			global::System.Exception ex2;
			if (character.ExecuteRandomFixtureAction())
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				list.Add(character.CharacterUnitId);
				global::System.Collections.Generic.List<int> list2 = RemoveSomeCharacterFixtureActionCharacterList(character, list);
				if (list2.Count < list.Count)
				{
					if (!list2.Contains(character.CharacterUnitId))
					{
						bool flag = excludedCharacterIds.Add(character.CharacterUnitId);
					}
					NPCAvatarAITalkData talkData = character.TalkData;
					if (talkData == null)
					{
						return true;
					}
					if (talkData.NpcAvatarAITalkType != NPCAvatarAITalkType.MultipleCharacterFixture)
					{
						return true;
					}
					if (character.TalkData.NPCAvatarCharacters.IsNullOrEmpty())
					{
						return true;
					}
					enumerator = (from npc in character.TalkData.NPCAvatarCharacters
						select npc.CharacterUnitId into id
						where character.CharacterUnitId != id
						select id).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							bool flag2 = excludedCharacterIds.Add(enumerator.Current);
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						goto IL_0335;
					}
					ex2 = null;
					goto IL_0335;
				}
				return true;
			}
			return false;
			IL_0335:
			enumerator?.Dispose();
			if (ex2 == null)
			{
				return true;
			}
			throw ex2;
		}

		private static global::System.Collections.Generic.List<int> RemoveSomeCharacterFixtureActionCharacterList(NPCAvatarPresenter character, global::System.Collections.Generic.List<int> allCharacterIds)
		{
			global::System.Collections.Generic.List<int> list;
			if (character.TalkData != null)
			{
				if (character.TalkData.NpcAvatarAITalkType != NPCAvatarAITalkType.MultipleCharacterFixture)
				{
					list = allCharacterIds;
				}
				else
				{
					list = new global::System.Collections.Generic.List<int>();
					global::System.Collections.Generic.List<int> list2 = character.TalkData.NPCAvatarCharacters.Select((NPCAvatarPresenter npc) => npc.CharacterUnitId).ToList();
					foreach (int allCharacterId in allCharacterIds)
					{
						if (!list2.Contains(allCharacterId))
						{
							list.Add(allCharacterId);
						}
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "対象キャラクターのTalkDataがありませんでした");
				list = allCharacterIds;
			}
			return list;
		}

		private void SetupScreenLayerMysekaiHome()
		{
			ScreenLayerMysekaiHomeBootData bootArg = new ScreenLayerMysekaiHomeBootData(OpenScreenLayerSiteEditMode);
			global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.MysekaiHome, bootArg);
			MysekaiUtility.ShowMysekaiMultiplayUI();
		}

		private void OpenScreenLayerSiteEditMode()
		{
			if (MysekaiGateUtility.IsVisitingCharacterFromGate())
			{
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_NOT_EDIT_LAYOUT_VISITING_CHARACTER_FROM_GATE"));
			}
			else if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded())
			{
				SiteEditModeUtility.OpenScreenLayerSiteEditMode(_editor, this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		public void UpdateObstacle(int siteLevel)
		{
			_obstacleController.UpdateView(siteLevel);
		}

		public void SetDitherObstacle(int siteLevel, float value)
		{
			_obstacleController.SetDither(siteLevel, value);
		}

		private void RemoveEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.RotateCamera, OnReceiveCameraRotationEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSiteEditState, OnReceiveChangeSiteEditStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeGameState, OnReceiveChangeGameStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSiteEnvironment, OnReceiveChangeSiteEnvironmentEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.MysekaiRankUp, OnReceiveMysekaiRankUpEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.DebugUpdateMysekaiGameData, OnReceiveUpdateMysekaiGameData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnLayoutUpdate);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnHousingEditLayoutResponse, OnReceiveHousingEditLayoutResponse);
		}

		private void SetupFixtureCollisionEvent()
		{
			foreach (FixtureController fixture in SiteView.Fixtures)
			{
				fixture.AddObjectCollisionTarget();
			}
		}

		private void RemoveFixtureCollisionEvent()
		{
			foreach (FixtureController fixture in SiteView.Fixtures)
			{
				fixture.RemoveObjectCollisionTarget();
			}
		}

		public GridData[] GetGridDataAll()
		{
			return SiteModel.GetGridDataAll();
		}

		private void OnReceiveHousingEditLayoutResponse(MysekaiEventDataBase dataBase)
		{
			if (dataBase == null || !(dataBase is OnHousingEditLayoutResponseEventData) || !(dataBase is OnHousingEditLayoutResponseEventData onHousingEditLayoutResponseEventData))
			{
				return;
			}
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			if (onHousingEditLayoutResponseEventData.SiteId == mysekaiSiteModel.SiteId)
			{
				SetupBGM().Forget();
				MysekaiUniqueID[] uids = SiteModel.GetPlacedFixtureUniqueIdList(MysekaiLayoutType.all).Except((MysekaiUniqueID[])_editor.PrevEditFixtureUIds).ToArray();
				MysekaiAfterEditNPCUtility.OnEdit(updateFixtures: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(uids).ToArray(), response: onHousingEditLayoutResponseEventData.Response, ct: this.GetCancellationTokenOnDestroy(), editedSiteType: global::Sekai.MysekaiSiteType.home_site).Forget();
				SiteModel.UpdateWalkableGridPositionList();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
				{
					npc.ClearUnmovableFixtureList();
				});
				SetupFixtureCollisionEvent();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
				MysekaiUtility.NoticeSaveLayout();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SaveLayout, new SaveLayoutEventData());
			}
		}

		public void ShowSite()
		{
			SiteView?.ShowSite();
		}

		public void HideSite()
		{
			SiteView?.HideSite();
		}

		public bool IsInWater()
		{
			return false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask TutorialDeployFixture(GridPosition position, MysekaiLayoutType layoutType, int fixtureId, int colorId, Direction direction, global::System.Threading.CancellationToken ct)
		{
			await _editor.TutorialDeployFixture(position, layoutType, fixtureId, colorId, direction, ct);
			_navMeshField.RebuildNavMesh();
		}

		public void TutorialMoveFixture(int fixtureId, GridPosition position)
		{
			_editor.TutorialMoveFixture(fixtureId, position);
		}

		public void TutorialRotateFixture(int fixtureId, Direction dir)
		{
			_editor.TutorialRotationFixture(fixtureId, dir);
		}

		private void OnReceiveChangeGameStateEvent(MysekaiEventDataBase dataBase)
		{
			if (dataBase != null && dataBase is ChangeGameStateEventData && dataBase is ChangeGameStateEventData changeGameStateEventData)
			{
				SiteLayoutEditor editor = _editor;
				if (changeGameStateEventData.NextState == GameStateType.Edit)
				{
					editor.SetupEvent();
					_editor.ChangeState(global::Sekai.Mysekai.Edit.EditTarget.Floor);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.FloorEdit);
				}
				else
				{
					editor.Finish();
				}
			}
		}

		private void OnReceiveChangeSiteEditStateEvent(MysekaiEventDataBase data)
		{
			if (data != null && data is ChangeSiteEditStateEventData)
			{
				global::Sekai.Mysekai.ContentList.ContentListType nextTabType = (data as ChangeSiteEditStateEventData).NextTabType;
				global::Sekai.Mysekai.Edit.EditTarget target;
				int num;
				switch (nextTabType)
				{
				case global::Sekai.Mysekai.ContentList.ContentListType.Fence:
					target = global::Sekai.Mysekai.Edit.EditTarget.Fence;
					num = 0;
					break;
				default:
				{
					int num2 = (((nextTabType == global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment) ? 1 : 0) & 1) << 2;
					num = ((nextTabType == global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment) ? 1 : 0) & 1;
					target = (global::Sekai.Mysekai.Edit.EditTarget)num2;
					break;
				}
				case global::Sekai.Mysekai.ContentList.ContentListType.Floor:
					target = global::Sekai.Mysekai.Edit.EditTarget.Floor;
					num = 0;
					break;
				case global::Sekai.Mysekai.ContentList.ContentListType.Road:
					target = global::Sekai.Mysekai.Edit.EditTarget.Road;
					num = 0;
					break;
				}
				_editor.ChangeState(target);
				global::Sekai.Mysekai.Site.SiteObjectManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance;
				if (num != 0)
				{
					instance.HideObstacleListIfNeeded(global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.EditPhenomena);
				}
				else
				{
					instance.ShowAll();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState((num == 0) ? CameraStateType.FloorEdit : CameraStateType.SiteEnvironmentEdit);
			}
		}

		private void OnReceiveCameraRotationEvent(MysekaiEventDataBase database)
		{
			if (database != null && database is global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData)
			{
				global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData onPushCameraRotationButtonEventData = database as global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.RotateCamera));
			}
		}

		private void OnReceiveChangeSiteEnvironmentEvent(MysekaiEventDataBase database)
		{
			if (database != null && database is global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData && database is global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData changeSiteEnvironmentEventData)
			{
				_editor.SetSiteEnvironment(changeSiteEnvironmentEventData);
				int nextPhenomenaId = ((!changeSiteEnvironmentEventData.PhenomenaId.HasValue) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId : changeSiteEnvironmentEventData.PhenomenaId.GetValueOrDefault());
				int siteId = SiteModel.SiteId;
				SiteEnvironmentManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance;
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				int currentPhenomenaId = instance.CurrentPhenomenaId;
				int siteId2 = mysekaiSiteModel.SiteId;
				EnvironmentCrossFieldParam environmentCrossFieldParam = default;
				environmentCrossFieldParam = new EnvironmentCrossFieldParam(siteId, currentPhenomenaId, siteId2, nextPhenomenaId, 0.25f);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CrossFade(environmentCrossFieldParam).Forget();
			}
		}

		private void OnLayoutUpdate(MysekaiEventDataBase mysekaiEventDataBase)
		{
			if (mysekaiEventDataBase != null && mysekaiEventDataBase is LayoutEditEventData && (mysekaiEventDataBase as LayoutEditEventData).ActionType == EditActionType.Save)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateMotionAreaOverlapState(SiteModel.SiteType);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateCutsceneAreaWithinGridAll(SiteModel.SiteType);
				_navMeshField.RebuildNavMesh();
			}
		}

		private void OnReceiveUpdateMysekaiGameData(MysekaiEventDataBase data)
		{
			if (data != null && data is DebugUpdateMysekaiGameData)
			{
				DebugUpdateMysekaiGameData debugUpdateMysekaiGameData = data as DebugUpdateMysekaiGameData;
				RefreshSite();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGridSettings, ChangeGridSettingsEventData.Default);
			}
		}

		private void OnReceiveMysekaiRankUpEvent(MysekaiEventDataBase data)
		{
			if (data != null && data is MysekaiRankUpEventData)
			{
				MysekaiRankUpEventData mysekaiRankUpEventData = data as MysekaiRankUpEventData;
				RefreshSite();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGridSettings, ChangeGridSettingsEventData.Default);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateGateModelAsync(global::System.Threading.CancellationToken ct)
		{
			FixtureController fixtureController = SiteView.Fixtures.FirstOrDefault((FixtureController x) => MysekaiFixtureUtility.IsGateFixture(x.FixtureId));
			if (fixtureController != null)
			{
				RemovePutData(fixtureController);
				FixtureController fixtureController2 = await SiteView.UpdateFixture(fixtureController, fixtureController.FixtureId, fixtureController.ColorId, MysekaiLayoutType.floor, ct);
				SiteModel.AddTileData(MysekaiLayoutType.floor, fixtureController2.FixtureId, fixtureController2.UId, fixtureController2.LayoutData, fixtureController2.GetAddUsingGridBoundList());
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_gate_change");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUpdateMysekaiSiteLayout(SiteModel.SiteId);
			}
		}

		private void RemovePutData(FixtureController target)
		{
			if (SiteModel.GetGridData(MysekaiLayoutType.floor).FixtureUIDList.Contains(target.UId))
			{
				SiteModel.RemoveTileData(MysekaiLayoutType.floor, target.UId);
			}
		}

		public void RebuildNavMeshSurface()
		{
			if (!(_navMeshField == null))
			{
				SiteView.ShowSite();
				SiteView.ShowFixtureAll();
				_navMeshField.RebuildNavMesh().Forget();
				global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				if (instance.CurrentSiteType != mysekaiSiteModel.SiteType)
				{
					SiteView?.HideSite();
				}
			}
		}

		private void OnReceivePutFixtureEvent(FixtureController fixture)
		{
			SiteModel.AddLayoutedPutCostData(fixture.FixtureId, fixture.ColorId, fixture.UId.ToString());
		}

		private void OnReceiveRemoveFixtureEvent(FixtureController fixture)
		{
			SiteModel.RemoveLayoutedPutCostData(fixture.FixtureId, fixture.ColorId, fixture.UId.ToString());
		}

		public int GetCurrentTotalPutCost()
		{
			return SiteModel.GetTotalLayoutedCost();
		}

		public void DestroyObject()
		{
			SiteModel.RemoveAllLayoutedPutCostData();
			UnityEngine.Object.Destroy(gameObject);
		}

		public global::Cysharp.Threading.Tasks.UniTask OnPreRemoveSite(global::System.Threading.CancellationToken token)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}
	}
}
