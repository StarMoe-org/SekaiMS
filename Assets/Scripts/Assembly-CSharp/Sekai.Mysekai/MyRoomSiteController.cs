using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Edit;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MyRoomSiteController : global::UnityEngine.MonoBehaviour, ISiteController
	{
		private float INDOOR_FAR_CLIP_PlANE = 100f;

		private SiteLayoutEditor _editor;

		// SekaiMS: the remote control's layout tool (MSLayout).
		internal SiteLayoutEditor Editor => _editor;

		private NavMeshField _navMeshField;

		private global::UnityEngine.GameObject _fieldRoot;

		private global::System.Threading.CancellationTokenSource _updateCts;

		private global::System.Threading.CancellationTokenSource _navMeshUpdateCts;

		private float _prevCameraFarClipPlane = 1000f;

		public MysekaiSiteView SiteView { get; private set; }

		public MysekaiSiteModel SiteModel { get; private set; }

		public FootSEController FootSeController { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(global::Sekai.MysekaiSiteType mysekaiSiteType)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			SiteModel = new MysekaiSiteModel();
			global::Sekai.ApiData.MasterMysekaiSite siteModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(mysekaiSiteType);
			SiteModel.Initialize(siteModel);
			await SetupField();
			await SetupNavMeshField();
			await SetupSiteLayoutEditor();
			GridData[] gridDataAll = global::Sekai.Mysekai.Site.SiteManager.Instance.GetGridDataAll(siteModel.id);
			if (gridDataAll.Any())
			{
				SiteModel.UpdateWalkableGridPositionList();
			}
			FootSeController = new FootSEController(SiteView.SoundWaveMesh, gridDataAll);
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateSite()
		{
			RemoveUnusedShowActionButtonStack();
			foreach (PlayerAvatarPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)
			{
				global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType> place = item.AudienceAvatarInfo.Place;
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				if (place.Value == mysekaiSiteModel.SiteType)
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
			SiteView.Room.RemoveCollisionSensorEvent();
			await SetupRoomView();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideAllTransparentBlock(SiteModel.SiteType);
			MysekaiSiteModel mysekaiSiteModel2 = SiteModel;
			_editor.Refresh(mysekaiSiteModel2.SiteId);
			await SetupNavMeshField();
			SiteView.Room.AddCollisionSensorEvent();
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			MysekaiSiteModel mysekaiSiteModel3 = SiteModel;
			if (instance.CurrentSiteType == mysekaiSiteModel3.SiteType)
			{
				SetupLockAtCameraBounds();
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.TeleportIfCurrentPositionIsNotMovable();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
			}
			else
			{
				RebuildNavMeshSurface();
			}
		}

		private void RemoveUnusedShowActionButtonStack()
		{
			ScreenLayerMysekaiMyRoom layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom);
			if (layerComponent != null)
			{
				layerComponent.RemoveUnusedShowActionButtonStack();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupNavMeshField()
		{
			if (global::CP.GameObjectUtility.IsNull(_navMeshField))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = "NavMeshRoot";
				gameObject.transform.SetParent(transform);
				_navMeshField = gameObject.AddComponent<NavMeshField>();
			}
			else
			{
				global::CP.GameObjectUtility.DestroyInTransform(_navMeshField.transform);
			}
			bool isFinish = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync("mysekai/site/house/navigation_mesh", (global::Sekai.AssetBundleLoader loader) =>
			{
				global::UnityEngine.GameObject gameObject2 = UnityEngine.Object.Instantiate(loader.LoadResource<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetMysekaiHouseNavigationMeshName(global::System.Math.Max(MysekaiUtility.GetMysekaiSiteLevel(SiteModel.SiteId), 1))), _navMeshField.transform);
				isFinish = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish);
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			await _navMeshField.InitializeAsync(mysekaiSiteModel.SiteId);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _navMeshUpdateCts);
			MysekaiSiteModel mysekaiSiteModel2 = SiteModel;
			await _navMeshField.SetUpMyRoomField(mysekaiSiteModel2.SiteId, _navMeshUpdateCts.Token);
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
				SiteView.HideSite();
				SiteView.SetupRoom();
				await SetupRoomView();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupRoomView()
		{
			try
			{
				int mysekaiRank = MysekaiUtility.GetMysekaiRank();
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(SiteModel.SiteId, mysekaiRank);
				if (masterMysekaiSiteLevel != null)
				{
					int num = masterMysekaiSiteLevel.level;
					if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(MysekaiTopicEnum.SiteExpansion))
					{
						num = global::System.Math.Min(num, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetSiteUnlockedLevel(SiteModel.SiteId));
					}
					await UpdateRoomView(num);
				}
				else
				{
					if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSites().Any((global::Sekai.ApiData.MasterMysekaiSite master) =>
					{
						MysekaiSiteModel mysekaiSiteModel = SiteModel;
						return master.id == mysekaiSiteModel.SiteId;
					}))
					{
						global::CP.LogUtility.LogError("マイルームのマスターデータが存在しません");
					}
					await SiteView.SetupRoom(1, 0, 0, 1, 1);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				throw;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateRoomView(int siteLevel)
		{
			SetCurrentFloorAppearanceId();
			SetCurrentWallAppearanceId();
			MysekaiSiteDataModel dataModel = SiteModel._dataModel;
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData surfaceAppearanceFloorData = dataModel.SurfaceAppearanceFloorData;
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData surfaceAppearanceWallData = dataModel.SurfaceAppearanceWallData;
			await SiteView.SetupRoom(siteLevel, surfaceAppearanceFloorData.mysekaiFixtureId, surfaceAppearanceWallData.mysekaiFixtureId, surfaceAppearanceFloorData.textureId, surfaceAppearanceWallData.textureId);
		}

		private void SetCurrentFloorAppearanceId()
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(SiteModel.SiteId);
			if (userMysekaiSiteHousingLayout != null)
			{
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData floorAppearanceData = userMysekaiSiteHousingLayout.GetFloorAppearanceData();
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				if (floorAppearanceData != null)
				{
					mysekaiSiteModel.SetSurfaceAppearanceFloorId(floorAppearanceData.mysekaiFixtureId, floorAppearanceData.textureId);
				}
				else
				{
					SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor(mysekaiSiteModel);
				}
			}
			else
			{
				global::Sekai.MysekaiSiteType siteType = SiteModel.SiteType;
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				if (siteType != global::Sekai.MysekaiSiteType.first_floor)
				{
					SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor(mysekaiSiteModel);
				}
				else
				{
					SiteLayoutUtility.SetDefaultFloorAppearanceId(mysekaiSiteModel);
				}
			}
		}

		private void SetCurrentWallAppearanceId()
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(SiteModel.SiteId);
			if (userMysekaiSiteHousingLayout != null)
			{
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData wallAppearanceData = userMysekaiSiteHousingLayout.GetWallAppearanceData();
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				if (wallAppearanceData != null)
				{
					mysekaiSiteModel.SetSurfaceAppearanceWallId(wallAppearanceData.mysekaiFixtureId, wallAppearanceData.textureId);
				}
				else
				{
					SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor(mysekaiSiteModel);
				}
			}
			else
			{
				global::Sekai.MysekaiSiteType siteType = SiteModel.SiteType;
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				if (siteType != global::Sekai.MysekaiSiteType.first_floor)
				{
					SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor(mysekaiSiteModel);
				}
				else
				{
					SiteLayoutUtility.SetDefaultWallAppearanceId(mysekaiSiteModel);
				}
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

		public async global::Cysharp.Threading.Tasks.UniTask OnEnterSite()
		{
			_prevCameraFarClipPlane = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.farClipPlane;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.SetFarClipPlane(INDOOR_FAR_CLIP_PlANE);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.RotateCamera, OnReceiveCameraRotationEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSiteEditState, OnReceiveChangeSiteEditStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeGameState, OnReceiveChangeGameStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.LayoutEdit, OnLayoutUpdate);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.DebugUpdateMysekaiGameData, OnReceiveUpdateMysekaiGameData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnHousingEditLayoutResponse, OnReceiveHousingEditLayoutResponse);
			await SetupBGM();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerPlace(SiteModel.SiteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTweets, new ShowTweetsEvent());
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _navMeshUpdateCts);
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			await _navMeshField.SetUpMyRoomField(mysekaiSiteModel.SiteId, _navMeshUpdateCts.Token);
			SetupLockAtCameraBounds();
			SiteView.Room.AddCollisionSensorEvent();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowOtherPlayers(SiteModel.SiteType);
			SetupFixtureCollisionEvent();
			if (!MysekaiTutorialManager.IsTutorial)
			{
				NPCAvatarChangeSiteController.LotteryChangeSiteCharacters(SiteModel.SiteType);
			}
			UpdateRoomSite().Forget();
			global::Sekai.Mysekai.Site.SiteManager.Instance?.HideOtherSite(SiteModel.SiteType);
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnExitSite()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.SetFarClipPlane(_prevCameraFarClipPlane);
			SiteView.Room.RemoveCollisionSensorEvent();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetTargetUniqueID(null);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.RotateCamera, OnReceiveCameraRotationEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSiteEditState, OnReceiveChangeSiteEditStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeGameState, OnReceiveChangeGameStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnLayoutUpdate);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.DebugUpdateMysekaiGameData, OnReceiveUpdateMysekaiGameData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnHousingEditLayoutResponse, OnReceiveHousingEditLayoutResponse);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _updateCts);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _navMeshUpdateCts);
			RemoveFixtureCollisionEvent();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ForceChangeSiteNPC(global::System.Threading.CancellationToken token)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.GetNPCsBySiteType(SiteModel.SiteType);
				if (!npcList.IsNullOrEmpty())
				{
					await HideNPCsFromCurrentSite(npcList);
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(MysekaiConstants.WARP_DELAY_TIME + 0.5f), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
					await ShowNPCsInHomeSite(npcList, token);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask HideNPCsFromCurrentSite(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = npcList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter npc = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator)enumerator).Current;
					await npc.ForceCancelFixtureAction();
					npc.HideAndCancelObjective();
					npc.UpdateCurrentSiteType(global::Sekai.MysekaiSiteType.home_site);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagPayload(npc.CharacterUnitId, npcSpawnFlag: false);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowNPCsInHomeSite(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList, global::System.Threading.CancellationToken token)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = npcList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter npc = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator)enumerator).Current;
					await NPCAvatarUtility.CreateCharacterRandomPosition(npc.CharacterUnitId, token, 0);
					npc.Show();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagPayload(npc.CharacterUnitId, npcSpawnFlag: true);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CleanupCurrentSite(global::System.Threading.CancellationToken token)
		{
			ScreenLayerMysekaiMyRoom layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom);
			if (layerComponent != null)
			{
				layerComponent.gameObject.SetActive(value: false);
			}
			MysekaiUtility.HideMysekaiMultiplayUI();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HideTweets, new HideTweetsEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.LayoutSyncStarted = false;
		}

		public global::Cysharp.Threading.Tasks.UniTask PrepareForNextSite(global::System.Threading.CancellationToken token)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(5, 2);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.LayoutSyncStarted = true;
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnFinishEnterAsync()
		{
			SetupScreenLayerMysekaiMyRoom();
			if (!RoomSitePerformExecutor.IsExecuting)
			{
				await RoomSitePerformExecutor.PlayRoomSiteExpansionPerformAsync();
			}
			SetupLockAtCameraBounds();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlaySiteExpansionAnimationIfNeed()
		{
			if (!global::Sekai.Mysekai.Site.SiteActionExecutor.IsNeedSiteExpansionAction(SiteModel.SiteId))
			{
				return;
			}
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.ApiData.MasterMysekaiSiteLevel unlockMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetUnlockMasterMysekaiSiteLevel(mysekaiRank, SiteModel.SiteId);
			if (unlockMysekaiSiteLevel == null)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.SaveUnlockSiteLevel(unlockMysekaiSiteLevel.id);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.RemoveSiteExpansionTopic();
			global::System.Threading.CancellationTokenSource ct = new global::System.Threading.CancellationTokenSource();
			try
			{
				await global::Sekai.Mysekai.Site.SiteActionExecutor.FadeOutMyRoomAsync(ct.Token);
				await global::Sekai.Mysekai.Site.SiteActionExecutor.RankUpMyRoomAction(SiteModel.SiteId, unlockMysekaiSiteLevel.level, ct.Token);
				await MysekaiRankUtility.OpenCurrentMysekaiSiteLevelReleaseDialogAsync(SiteModel.SiteId, mysekaiRank, ct.Token);
				await SetupNavMeshField();
				MysekaiSiteModel mysekaiSiteModel = SiteModel;
				_editor.Refresh(mysekaiSiteModel.SiteId);
			}
			finally
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUpdateMysekaiSiteLayout(SiteModel.SiteId);
				MysekaiMissionUtility.ExpansionToMissionScreen();
				ct.Dispose();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> PlayOtherSiteExpansionAnimationIfNeed()
		{
			bool result;
			if (global::Sekai.Mysekai.Site.SiteActionExecutor.IsNeedSiteExpansionAction(SiteModel.SiteId))
			{
				int mysekaiRank = MysekaiUtility.GetMysekaiRank();
				global::Sekai.ApiData.MasterMysekaiSiteLevel unlockMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetUnlockMasterMysekaiSiteLevel(mysekaiRank, SiteModel.SiteId);
				if (unlockMysekaiSiteLevel != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.SaveUnlockSiteLevel(unlockMysekaiSiteLevel.id);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.RemoveSiteExpansionTopic();
					global::System.Threading.CancellationTokenSource ct = new global::System.Threading.CancellationTokenSource();
					object obj = null;
					try
					{
						SiteView?.ShowSite();
						await global::Sekai.Mysekai.Site.SiteActionExecutor.FadeOutMyRoomAsync(ct.Token);
						await global::Sekai.Mysekai.Site.SiteActionExecutor.RankUpMyRoomAction(SiteModel.SiteId, unlockMysekaiSiteLevel.level, ct.Token);
						await MysekaiRankUtility.OpenCurrentMysekaiSiteLevelReleaseDialogAsync(SiteModel.SiteId, mysekaiRank, ct.Token);
						await SetupNavMeshField();
						MysekaiSiteModel mysekaiSiteModel = SiteModel;
						_editor.Refresh(mysekaiSiteModel.SiteId);
					}
					catch (global::System.Exception ex)
					{
						if (!(ex is object))
						{
							throw ex;
						}
						obj = ex;
					}
					await global::Sekai.Mysekai.Site.SiteActionExecutor.FadeOutMyRoomAsync(ct.Token);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUpdateMysekaiSiteLayout(SiteModel.SiteId);
					MysekaiMissionUtility.ExpansionToMissionScreen();
					SiteView?.HideSite();
					ct.Dispose();
					object obj2 = obj;
					if (obj2 != null)
					{
						if (obj2 is global::System.Exception)
						{
							global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(obj2 as global::System.Exception).Throw();
							/*Error near IL_07a0: leave MoveNext - await not detected correctly*/;
						}
						throw (global::System.Exception)obj2;
					}
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}

		public void AddCollisionSensorEvent()
		{
			SiteView.Room.AddCollisionSensorEvent();
		}

		public void RemoveCollisionSensorEvent()
		{
			SiteView.Room.RemoveCollisionSensorEvent();
		}

		private void CancelAndDisposeCts()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _updateCts);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _navMeshUpdateCts);
		}

		private void SetupScreenLayerMysekaiMyRoom()
		{
			global::Sekai.ScreenLayerMysekaiMyRoomBootData bootArg = new global::Sekai.ScreenLayerMysekaiMyRoomBootData(OpenScreenLayerSiteEditMode, null);
			global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.MysekaiMyRoom, bootArg);
			MysekaiUtility.ShowMysekaiMultiplayUI();
		}

		private void OpenScreenLayerSiteEditMode()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded())
			{
				SiteEditModeUtility.OpenScreenLayerSiteEditMode(_editor, this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask TutorialDeployFixture(GridPosition position, MysekaiLayoutType layoutType, int fixtureId, int colorId, Direction direction, global::System.Threading.CancellationToken ct)
		{
			await _editor.TutorialDeployFixture(position, layoutType, fixtureId, colorId, direction, ct);
			RebuildNavMeshSurface();
		}

		public void TutorialMoveFixture(int fixtureId, GridPosition position)
		{
			_editor.TutorialMoveFixture(fixtureId, position);
		}

		public void TutorialRotateFixture(int fixtureId, Direction dir)
		{
			_editor.TutorialRotationFixture(fixtureId, dir);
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
				MysekaiAfterEditNPCUtility.OnEdit(updateFixtures: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(uids).ToArray(), response: onHousingEditLayoutResponseEventData.Response, editedSiteType: SiteModel.SiteType, ct: this.GetCancellationTokenOnDestroy()).Forget();
				SetupFixtureCollisionEvent();
				SiteModel.UpdateWalkableGridPositionList();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
				{
					npc.ClearUnmovableFixtureList();
				});
				MysekaiUtility.NoticeSaveLayout();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SaveLayout, new SaveLayoutEventData());
			}
		}

		private void OnReceiveChangeGameStateEvent(MysekaiEventDataBase dataBase)
		{
			if (dataBase != null && dataBase is ChangeGameStateEventData)
			{
				GameStateType nextState = (dataBase as ChangeGameStateEventData).NextState;
				SiteLayoutEditor editor = _editor;
				if (nextState == GameStateType.Edit)
				{
					editor.SetupEvent();
					_editor.ChangeState(global::Sekai.Mysekai.Edit.EditTarget.Floor);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.FloorEdit);
				}
				else if (!global::CP.GameObjectUtility.IsNull(editor))
				{
					_editor.Finish();
				}
			}
		}

		private void OnReceiveChangeSiteEditStateEvent(MysekaiEventDataBase data)
		{
			if (data != null && data is ChangeSiteEditStateEventData)
			{
				ChangeSiteEditStateEventData changeSiteEditStateEventData = data as ChangeSiteEditStateEventData;
				SiteLayoutEditor editor = _editor;
				global::Sekai.Mysekai.ContentList.ContentListType nextTabType = changeSiteEditStateEventData.NextTabType;
				editor.ChangeState((global::Sekai.Mysekai.Edit.EditTarget)(((nextTabType == global::Sekai.Mysekai.ContentList.ContentListType.Wall) ? 1 : 0) & 1));
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState((nextTabType == global::Sekai.Mysekai.ContentList.ContentListType.Wall) ? CameraStateType.WallEdit : CameraStateType.FloorEdit);
				if (nextTabType == global::Sekai.Mysekai.ContentList.ContentListType.Wall)
				{
					ChangeTargetWall(SiteModel.GetFirstEditWallType());
				}
				else
				{
					_editor.ChangeLayoutType(MysekaiLayoutType.floor);
				}
			}
		}

		private void OnReceiveCameraRotationEvent(MysekaiEventDataBase database)
		{
			if ((global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.first_floor || global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.second_floor || global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.third_floor) && database != null && database is global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData)
			{
				global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData onPushCameraRotationButtonEventData = database as global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData;
				if (_editor.EditMode != global::Sekai.Mysekai.Edit.EditTarget.Floor)
				{
					SiteLayoutEditor editor = _editor;
					ChangeTargetWall(SiteModel.GetNextEditWallType(editor.LayoutType));
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.RotateCamera));
				}
			}
		}

		private void OnLayoutUpdate(MysekaiEventDataBase mysekaiEventDataBase)
		{
			if (mysekaiEventDataBase != null && mysekaiEventDataBase is LayoutEditEventData && (mysekaiEventDataBase as LayoutEditEventData).ActionType == EditActionType.Save)
			{
				SiteView.ShowFixtureAll();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateMotionAreaOverlapState(SiteModel.SiteType);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateCutsceneAreaWithinGridAll(SiteModel.SiteType);
				RebuildNavMeshSurface();
			}
		}

		private void ChangeTargetWall(MysekaiLayoutType next)
		{
			_editor.ChangeLayoutType(next);
			ChangeTargetWallEventData eventData = new ChangeTargetWallEventData(SiteView.GetWall(next));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeTargetWall, eventData);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBGM()
		{
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(SiteModel.SiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(SiteModel.SiteId), this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private void OnReceiveUpdateMysekaiGameData(MysekaiEventDataBase data)
		{
			if (data != null && data is DebugUpdateMysekaiGameData)
			{
				DebugUpdateMysekaiGameData debugUpdateMysekaiGameData = data as DebugUpdateMysekaiGameData;
				Refresh().Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGridSettings, ChangeGridSettingsEventData.Default);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Refresh()
		{
			SiteView.Room.RemoveCollisionSensorEvent();
			await SetupRoomView();
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			_editor.Refresh(mysekaiSiteModel.SiteId);
			await SetupNavMeshField();
			SiteView.Room.AddCollisionSensorEvent();
			SetupLockAtCameraBounds();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
			{
				npc.ClearUnmovableFixtureList();
			});
			SiteModel.UpdateWalkableGridPositionList();
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _updateCts);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _navMeshUpdateCts);
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateRoomSite()
		{
			_updateCts = new global::System.Threading.CancellationTokenSource();
			while (!_updateCts.IsCancellationRequested)
			{
				CullingWallFixture();
				await global::Cysharp.Threading.Tasks.UniTask.Yield(_updateCts.Token);
			}
		}

		public void CullingWallFixture()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.ExistsInstance || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera == null)
			{
				return;
			}
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			MysekaiSiteModel mysekaiSiteModel = SiteModel;
			global::UnityEngine.Camera viewCamera = fieldCamera.ViewCamera;
			foreach (GridData gridData in mysekaiSiteModel.GridDataList)
			{
				if (!BitUtility.HasAnyFlag(gridData.LayoutType, MysekaiLayoutType.wall))
				{
					continue;
				}
				foreach (MysekaiUniqueID fixtureUID in gridData.FixtureUIDList)
				{
					FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureUID);
					global::UnityEngine.Vector3 forward = fixture.ViewObject.transform.forward;
					global::UnityEngine.Vector3 position = fixture.ViewObject.transform.position;
					global::UnityEngine.Vector3 position2 = viewCamera.transform.position;
					float num3;
					float num4;
					float num5;
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
					{
						float num = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						float num2 = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						num3 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						num4 = num2;
						num5 = num;
					}
					else
					{
						num4 = global::UnityEngine.Vector3.zero.x;
						num3 = global::UnityEngine.Vector3.zero.y;
						num5 = global::UnityEngine.Vector3.zero.z;
					}
					if (forward.z * num5 + (forward.x * num4 + forward.y * num3) < 0f)
					{
						fixture.SetRendererActive(visible: false);
					}
					else
					{
						fixture.SetRendererActive(visible: true);
					}
				}
			}
		}

		public void RebuildNavMeshSurface()
		{
			if (!(_navMeshField == null))
			{
				SiteView.ShowSite();
				SiteView.ShowFixtureAll();
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _navMeshUpdateCts);
				global::System.Threading.CancellationTokenSource navMeshUpdateCts = _navMeshUpdateCts;
				_navMeshField.RebuildNavMesh(navMeshUpdateCts.Token).Forget();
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
			UnityEngine.Object.Destroy(gameObject);
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnPreRemoveSite(global::System.Threading.CancellationToken token)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance.RemoveGridController(SiteModel.SiteType);
			await ForceChangeSiteNPC(token);
			SiteView.RemoveFixtureAll();
		}
	}
}
