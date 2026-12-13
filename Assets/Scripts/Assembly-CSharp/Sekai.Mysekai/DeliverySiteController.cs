using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Service;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DeliverySiteController : global::UnityEngine.MonoBehaviour, ISiteController
	{
		private const float BUTTON_INPUT_RESUME_TIME = 0.25f;

		private const float FIRST_PROGRESS_DELTA_TIME = 0.25f;

		private DeliverySiteView _deliverySiteView;

		private DeliverySiteModel _deliverySiteModel;

		private NavMeshField _navMeshField;

		private global::UnityEngine.GameObject _fieldRoot;

		private global::System.Threading.CancellationTokenSource _siteEnableCancellationTokenSource;

		private bool _isSetupNavMeshField;

		private const int DROP_ITEM_QUANTITY = 1;

		public MysekaiSiteView SiteView => _deliverySiteView;

		public MysekaiSiteModel SiteModel => _deliverySiteModel;

		public FootSEController FootSeController { get; private set; }

		public GridData[] GetGridDataAll()
		{
			return _deliverySiteModel.GetGridDataAll();
		}

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(global::Sekai.MysekaiSiteType mysekaiSiteType)
		{
			await Initialize(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(mysekaiSiteType));
		}

		public global::Cysharp.Threading.Tasks.UniTask UpdateSite()
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnEnterSite()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _siteEnableCancellationTokenSource);
			DeliveryCollisionObjectView[] deliveryCollisionObjects = _deliverySiteView.DeliveryCollisionObjects;
			if (deliveryCollisionObjects.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					DeliveryCollisionObjectView target = deliveryCollisionObjects[(nint)num];
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(target);
					if (num + 1L >= deliveryCollisionObjects.Length)
					{
						break;
					}
					num++;
				}
			}
			_deliverySiteView.DeliveryInformationView.OnEnter();
			SetupCollisionAction();
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnChangeUILayer, new global::System.Action<global::Sekai.MenuScreenType>(OnChangeUILayer));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<global::Sekai.MenuScreenType> onChangeUILayer))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnChangeUILayer = onChangeUILayer;
				if (!(obj is global::System.Action<global::Sekai.MenuScreenType>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnChangeUILayer = null;
			}
			global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.MysekaiDelivery);
			_navMeshField.gameObject.SetActive(value: true);
			await SetupBGM();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerPlace(_deliverySiteModel.SiteType);
			global::Sekai.Mysekai.Site.SiteManager.Instance?.HideOtherSite(_deliverySiteModel.SiteType);
			ScheduleExecuteSendGatherData().Forget();
		}

		public global::Cysharp.Threading.Tasks.UniTask OnExitSite()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _siteEnableCancellationTokenSource);
			_deliverySiteView.DeliveryInformationView.OnExit();
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnChangeUILayer, new global::System.Action<global::Sekai.MenuScreenType>(OnChangeUILayer));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<global::Sekai.MenuScreenType> onChangeUILayer))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnChangeUILayer = onChangeUILayer;
				if (!(obj is global::System.Action<global::Sekai.MenuScreenType>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnChangeUILayer = null;
			}
			DeliveryCollisionObjectView[] deliveryCollisionObjects = _deliverySiteView.DeliveryCollisionObjects;
			if (deliveryCollisionObjects.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					DeliveryCollisionObjectView target = deliveryCollisionObjects[(nint)num];
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.AddRemoveTarget(target);
					if (num + 1L >= deliveryCollisionObjects.Length)
					{
						break;
					}
					num++;
				}
			}
			_deliverySiteModel.EndDeliveryExecute();
			_navMeshField.gameObject.SetActive(value: false);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public global::Cysharp.Threading.Tasks.UniTask CleanupCurrentSite(global::System.Threading.CancellationToken token)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PrepareForNextSite(global::System.Threading.CancellationToken token)
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnChangeUILayer, new global::System.Action<global::Sekai.MenuScreenType>(OnChangeUILayer));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<global::Sekai.MenuScreenType> onChangeUILayer))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnChangeUILayer = onChangeUILayer;
				if (!(obj is global::System.Action<global::Sekai.MenuScreenType>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnChangeUILayer = null;
			}
			global::Sekai.ScreenManager.Instance.RemoveScreen(global::Sekai.MenuScreenType.MysekaiDelivery);
			RefreshBirthdayParty();
			_navMeshField.gameObject.SetActive(value: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => !_isSetupNavMeshField, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			await GenerateUnclaimedDropItemsIfNeededAsync();
		}

		public global::Cysharp.Threading.Tasks.UniTask OnFinishEnterAsync()
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public void ShowSite()
		{
			try
			{
				DeliverySiteView deliverySiteView = _deliverySiteView;
				DeliverySiteView deliverySiteView2;
				if (deliverySiteView is null)
				{
					deliverySiteView2 = null;
				}
				else
				{
					deliverySiteView.ShowSite(isActiveFixtures: false);
					deliverySiteView2 = _deliverySiteView;
				}
				deliverySiteView2.DeliveryPlaceView.ResetView();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void HideSite()
		{
			_deliverySiteView?.HideSite(isDeactiveFixtures: false);
		}

		public bool IsInWater()
		{
			return false;
		}

		public void RebuildNavMeshSurface()
		{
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

		public void DestroyObject()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		public global::UnityEngine.Vector3 GetArrivePosition()
		{
			global::UnityEngine.Vector3 sitePosition = _deliverySiteModel.SitePosition;
			DeliverySiteView deliverySiteView = _deliverySiteView;
			float x = deliverySiteView.PlayerJumpOffsetPosition.x;
			float y = deliverySiteView.PlayerJumpOffsetPosition.y;
			float z = deliverySiteView.PlayerJumpOffsetPosition.z;
			return new global::UnityEngine.Vector3
			{
				x = sitePosition.x + x,
				y = sitePosition.y + y,
				z = sitePosition.z + z
			};
		}

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
			if (masterMysekaiSite != null)
			{
				await Initialize(masterMysekaiSite);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Initialize(global::Sekai.ApiData.MasterMysekaiSite master)
		{
			_deliverySiteModel = new DeliverySiteModel();
			_deliverySiteModel.Initialize(master);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.SetupDeliveryScreenLayer, PassSiteDataToScreenLayer);
			await SetupField(master.id);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupField(int siteId)
		{
			global::UnityEngine.Transform transform = this.transform;
			transform.localPosition = _deliverySiteModel.SitePosition;
			if (global::CP.GameObjectUtility.IsNull(_fieldRoot))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = "FieldRoot";
				_fieldRoot = gameObject;
				_fieldRoot.transform.SetParent(transform);
				_fieldRoot.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			global::CP.GameObjectUtility.DestroyInTransform(_fieldRoot.transform);
			global::System.Threading.CancellationToken cancellationTokenOnDestroy = this.gameObject.GetCancellationTokenOnDestroy();
			if (!cancellationTokenOnDestroy.IsCancellationRequested && !(await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HarvestSiteResourceManager>.Instance.TryLoad(siteId, cancellationTokenOnDestroy).SuppressCancellationThrow()))
			{
				global::UnityEngine.GameObject gameObject2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HarvestSiteResourceManager>.Instance.GetSiteResource(siteId)?.SitePrefab;
				if (global::CP.GameObjectUtility.IsNull(gameObject2))
				{
					global::CP.LogUtility.LogError($"土台オブジェクトのPrefabがロードできなかったため、土台オブジェクトが作成できません siteId={siteId}");
					return;
				}
				_deliverySiteView = global::CP.GameObjectUtility.Instantiate(gameObject2, _fieldRoot.transform).GetComponent<DeliverySiteView>();
				_deliverySiteView.Initialize();
				SetupNavMeshField(siteId);
			}
		}

		private void SetupNavMeshField(int siteId)
		{
			if (!global::CP.GameObjectUtility.IsNull(_navMeshField))
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.name = "NavMeshRoot";
			gameObject.transform.SetParent(transform);
			global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteLevels(siteId);
			string formatMessage;
			if (mysekaiSiteLevels.Length > 0)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = mysekaiSiteLevels.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteLevel x) => x.mysekaiSiteId == siteId);
				global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(masterMysekaiSiteLevel.id, MysekaiLayoutType.floor);
				if (masterMysekaiSiteLayout != null)
				{
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
					if (masterMysekaiSite != null)
					{
						global::Sekai.MysekaiSiteType siteType = masterMysekaiSite.SiteType;
						_navMeshField = gameObject.AddComponent<NavMeshField>();
						_navMeshField.Initialize(siteType, masterMysekaiSiteLayout.width, masterMysekaiSiteLayout.height, masterMysekaiSiteLayout.depth, () =>
						{
							_isSetupNavMeshField = true;
						});
						return;
					}
					formatMessage = $"siteId={siteId}のマスターデータが取得できませんでした";
				}
				else
				{
					formatMessage = $"siteId={siteId}のマスターデータが取得できませんでした";
				}
			}
			else
			{
				formatMessage = $"siteId={siteId}のマスターデータが取得できませんでした";
			}
			global::CP.LogUtility.LogError(formatMessage);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBGM()
		{
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(_deliverySiteModel.SiteId, global::Sekai.ClientConfig.Mysekai.DeliveryPhenomenaId, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private void RefreshBirthdayParty()
		{
			global::Sekai.ApiData.MasterBirthdayParty[] masterBirthdayParties = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartiesInSession();
			global::Sekai.ApiData.MasterBirthdayParty[] array = masterBirthdayParties;
			if (array == null || array.Length == 0)
			{
				return;
			}
			MysekaiDropItemModel[] array2 = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData>)_deliverySiteModel.BirthdayPartySiteDataList).Where((BirthdayPartySiteData data) => !masterBirthdayParties.Any((global::Sekai.ApiData.MasterBirthdayParty x) =>
			{
				BirthdayPartySiteData birthdayPartySiteData = data;
				return x.id == birthdayPartySiteData.BirthdayDeliveryId;
			})).SelectMany((BirthdayPartySiteData data) => data.DropItemModelList).ToArray();
			if (array2.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MysekaiDropItemModel mysekaiDropItemModel = array2[(nint)num];
					_deliverySiteView.RemoveDropItemView(mysekaiDropItemModel.Uid);
					if (num2 + 1 >= array2.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			DeliverySiteModel deliverySiteModel = _deliverySiteModel;
			deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Idle);
			deliverySiteModel.SetupDeliveryData(masterBirthdayParties);
			_deliverySiteModel.UpdateSynchronizedData();
		}

		private void Update()
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			DeliverySiteModel deliverySiteModel = _deliverySiteModel;
			if (instance.CurrentSiteCategory == deliverySiteModel.SiteCategory)
			{
				OnUpdateGatherDropItem();
			}
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.SetupDeliveryScreenLayer, PassSiteDataToScreenLayer);
		}

		private void OnChangeUILayer(global::Sekai.MenuScreenType screenType)
		{
			if (screenType == global::Sekai.MenuScreenType.MysekaiDelivery)
			{
				ScreenLayerMysekaiDelivery layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiDelivery>(global::Sekai.MenuScreenType.MysekaiDelivery);
				layerComponent.RegisterDeliveryStartAction(OnStartDelivery);
				layerComponent.RegisterDeliveryEndAction(OnEndDelivery);
				layerComponent.RemoveAllAndAddInformationListener(OnClickInformationButton);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.TriggerOnEnterCollisions();
			}
		}

		private void OnClickInformationButton()
		{
			_deliverySiteView.DeliveryInformationView.OnInteract();
			global::Sekai.ScreenLayerMysekaiDeliveryInformation.BootData bootData = new global::Sekai.ScreenLayerMysekaiDeliveryInformation.BootData();
			bootData.BirthdayPartyIds = _deliverySiteModel.GetBirthdayPartyIdList();
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiDeliveryInformation, bootData);
		}

		private void PassSiteDataToScreenLayer(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is SetupDeliveryScreenLayerEventData)
			{
				SetupDeliveryScreenLayerEventData setupDeliveryScreenLayerEventData = eventData as SetupDeliveryScreenLayerEventData;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData>)_deliverySiteModel.BirthdayPartySiteDataList;
				if (list != null)
				{
					setupDeliveryScreenLayerEventData.OnScreenLayerSetupActionsList?.Invoke(list);
				}
			}
		}

		private void SetupCollisionAction()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetupCollisionEvent(OnEnterCollisionObject, OnExitCollisionObject);
		}

		private void OnEnterCollisionObject(ICollisionObject collisionObject)
		{
			if (IsDeliveryCollision(collisionObject))
			{
				if (collisionObject == null)
				{
					EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
					throw new global::System.NullReferenceException();
				}
				if (!(collisionObject is DeliveryCollisionObjectView))
				{
					EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
					throw new global::System.NullReferenceException();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.OnCollisionDeliveryObject, OnCollisionDeliveryObjectEventData.CreateEnterEvent((collisionObject as DeliveryCollisionObjectView).ObjectType));
			}
			else if (collisionObject.CollisionType == MysekaiCollisionType.Harvest)
			{
				OnCollisionEnterDropItem(collisionObject as MysekaiAreaDropItemView);
			}
		}

		private void OnExitCollisionObject(ICollisionObject collisionObject)
		{
			if (IsDeliveryCollision(collisionObject))
			{
				if (collisionObject == null)
				{
					EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
					throw new global::System.NullReferenceException();
				}
				if (!(collisionObject is DeliveryCollisionObjectView))
				{
					EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
					throw new global::System.NullReferenceException();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.OnCollisionDeliveryObject, OnCollisionDeliveryObjectEventData.CreateExitEvent((collisionObject as DeliveryCollisionObjectView).ObjectType));
			}
			else if (collisionObject.CollisionType == MysekaiCollisionType.Harvest)
			{
				OnCollisionExitDropItem(collisionObject as MysekaiAreaDropItemView);
			}
		}

		private bool IsDeliveryCollision(ICollisionObject collisionObject)
		{
			if (collisionObject.CollisionType == MysekaiCollisionType.Delivery)
			{
				bool flag = collisionObject is DeliveryCollisionObjectView;
				if (!flag)
				{
					return false;
				}
				DeliveryCollisionObjectView deliveryCollisionObjectView = collisionObject as DeliveryCollisionObjectView;
				return flag;
			}
			return false;
		}

		private void OnStartDelivery(int birthdayDeliveryId)
		{
			DeliverySiteModel deliverySiteModel = _deliverySiteModel;
			if (!deliverySiteModel.IsEnableDelivery && deliverySiteModel.CurrentDeliveryActionState == DeliveryActionStateType.InDelivery)
			{
				deliverySiteModel.StartDeliveryExecute();
			}
			else if (!deliverySiteModel.IsExecuteDelivery)
			{
				global::System.Threading.CancellationToken token = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_siteEnableCancellationTokenSource.Token, this.GetCancellationTokenOnDestroy()).Token;
				BirthdayPartySiteData birthdayPartySiteData = _deliverySiteModel.GetBirthdayPartySiteData(birthdayDeliveryId);
				if (birthdayPartySiteData != null && birthdayPartySiteData.CanDelivery)
				{
					_deliverySiteModel.StartDeliveryExecute();
					ExecuteDelivery(birthdayPartySiteData, token).Forget();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteDelivery([global::JetBrains.Annotations.NotNullAttribute] BirthdayPartySiteData birthdayPartySiteData, global::System.Threading.CancellationToken ct)
		{
			try
			{
				DeliverySiteModel deliverySiteModel = _deliverySiteModel;
				deliverySiteModel.IsExecuteDelivery = true;
				deliverySiteModel.SetExecuteDeliveryData();
				await ExecuteDeliveryPreAction(birthdayPartySiteData, ct);
				float elapsedSinceLastButtonInput = 0f;
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(_deliverySiteModel.BirthdayDeliveryStartWaitTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				ExecuteDeliveryLoopAction(birthdayPartySiteData, global::UnityEngine.Time.deltaTime);
				await global::Cysharp.Threading.Tasks.UniTask.NextFrame(ct);
				while (!ct.IsCancellationRequested)
				{
					float deltaTime = global::UnityEngine.Time.deltaTime;
					DeliverySiteModel deliverySiteModel2 = _deliverySiteModel;
					float num;
					if (deliverySiteModel2.IsEnableDelivery)
					{
						num = 0f;
					}
					else
					{
						float num2 = elapsedSinceLastButtonInput;
						if (num2 >= 0.25f)
						{
							deliverySiteModel2.SetCurrentDeliveryActionState(DeliveryActionStateType.EndDeliveryLoop);
							PublishBirthdayPartyProgressView(DeliveryActionStateType.EndDeliveryLoop, birthdayPartySiteData, birthdayPartySiteData.CurrentDeliveryPoint);
							break;
						}
						num = deltaTime + num2;
					}
					elapsedSinceLastButtonInput = num;
					ExecuteDeliveryLoopAction(birthdayPartySiteData, deltaTime);
					if (birthdayPartySiteData.CanDelivery)
					{
						_deliverySiteModel.UpdateDeliveryCostCountPerSecond(deltaTime);
						await global::Cysharp.Threading.Tasks.UniTask.NextFrame(ct);
						continue;
					}
					_deliverySiteModel.EndDeliveryExecute();
					break;
				}
				await ExecuteDeliveryEndAction(birthdayPartySiteData, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "納品処理がキャンセルされました");
					PlayerAvatarView playerAvatarView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView;
					if (playerAvatarView.StepItemObject != null)
					{
						PlayerAvatarItemTimelineView component = playerAvatarView.StepItemObject.GetComponent<PlayerAvatarItemTimelineView>();
						if (component != null)
						{
							component.Stop();
							playerAvatarView.ClearStepItemObject();
						}
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
					return;
				}
				throw ex;
			}
			finally
			{
				_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Idle);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				DeliverySiteModel deliverySiteModel3 = _deliverySiteModel;
				PublishBirthdayPartyProgressView(deliverySiteModel3.CurrentDeliveryActionState, birthdayPartySiteData, birthdayPartySiteData.CurrentDeliveryPoint);
				_deliverySiteModel.IsExecuteDelivery = false;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteDeliveryPreAction([global::JetBrains.Annotations.NotNullAttribute] BirthdayPartySiteData birthdayPartySiteData, global::System.Threading.CancellationToken ct)
		{
			_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.InDelivery);
			PublishBirthdayPartyProgressView(DeliveryActionStateType.InDelivery);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Delivery);
			MysekaiUtility.ForceResetJoyStick();
			await PrePlayerHarvestMotion(ct);
			PlayAvatarDeliveryAnimation();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Delivery);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: false);
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
			global::UnityEngine.Vector3 position2 = _deliverySiteView.DeliveryPlaceView.Position;
			float x = global::UnityEngine.Vector2.right.x;
			float y = global::UnityEngine.Vector2.right.y;
			float num;
			if ((float)global::System.Math.Sqrt(((position.x - position2.x) * (position.x - position2.x) + (position.z - position2.z) * (position.z - position2.z)) * (x * x + y * y)) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!(((position.x - position2.x) * x + (position.z - position2.z) * y) / (float)global::System.Math.Sqrt(((position.x - position2.x) * (position.x - position2.x) + (position.z - position2.z) * (position.z - position2.z)) * (x * x + y * y)) < -1f))
				{
					float num2 = ((position.x - position2.x) * x + (position.z - position2.z) * y) / (float)global::System.Math.Sqrt(((position.x - position2.x) * (position.x - position2.x) + (position.z - position2.z) * (position.z - position2.z)) * (x * x + y * y));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			birthdayPartySiteData.ChangeDropItemRangeData((!(((!((position.z - position2.z) * x - (position.x - position2.x) * y >= 0f)) ? (-num) : num) / 180f * (float)3.141592653589793 < 0f)) ? (((!((position.z - position2.z) * x - (position.x - position2.x) * y >= 0f)) ? (-num) : num) / 180f * (float)3.141592653589793) : (((!((position.z - position2.z) * x - (position.x - position2.x) * y >= 0f)) ? (-num) : num) / 180f * (float)3.141592653589793 + (float)3.141592653589793 * 2f));
			PlayAvatarDeliveryAnimation();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PrePlayerHarvestMotion(global::System.Threading.CancellationToken ct)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			bool tempCanIntercept = player.ActionData.CanIntercept;
			DeliveryPlaceObjectView deliveryPlaceView = _deliverySiteView.DeliveryPlaceView;
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
			global::UnityEngine.Vector3 position2 = deliveryPlaceView.Position;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
			{
				float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
				float num2 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
				num3 = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 position3 = deliveryPlaceView.Position;
			DeliveryPlaceObjectView deliveryPlaceObjectView = deliveryPlaceView;
			PlayerStateActionData actionData = player.ActionData;
			float deliveryAnimationRadius = deliveryPlaceObjectView.DeliveryAnimationRadius;
			actionData.SetInterceptFlag(flag: true);
			player.ChangeStateAutoMove(new global::UnityEngine.Vector3
			{
				x = position3.x + num5 * deliveryAnimationRadius,
				y = position3.y + num4 * deliveryAnimationRadius,
				z = position3.z + num3 * deliveryAnimationRadius
			}, 0.3f);
			player.ActionData.SetInterceptFlag(flag: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState != PlayerActionState.AutoMove, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			player.ActionData.SetInterceptFlag(tempCanIntercept);
			player.PlayerAvatarView.transform.DOLookAt(deliveryPlaceView.Position, 0.3f).SetEase(global::DG.Tweening.Ease.Linear);
		}

		private void ExecuteDeliveryLoopAction([global::JetBrains.Annotations.NotNullAttribute] BirthdayPartySiteData birthdayPartySiteData, float deltaTime)
		{
			int currentDeliveryPoint = birthdayPartySiteData.CurrentDeliveryPoint;
			int totalDropMysekaiMaterialCount = birthdayPartySiteData.TotalDropMysekaiMaterialCount;
			_deliverySiteModel.CalculateDeliveryData(birthdayPartySiteData.BirthdayDeliveryId, deltaTime);
			PublishBirthdayPartyProgressView(_deliverySiteModel.CurrentDeliveryActionState, birthdayPartySiteData, currentDeliveryPoint, deltaTime);
			if (totalDropMysekaiMaterialCount >= birthdayPartySiteData.TotalDropMysekaiMaterialCount)
			{
				return;
			}
			_deliverySiteView.DeliveryPlaceView.PlayAnimation().Forget();
			birthdayPartySiteData.UpdateDropItemRangeData();
			if (birthdayPartySiteData.TotalDropMysekaiMaterialCount - totalDropMysekaiMaterialCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				OnDropItem(birthdayPartySiteData, withAnimation: true, isSynchronized: false).Forget();
				if (num + 1 >= birthdayPartySiteData.TotalDropMysekaiMaterialCount - totalDropMysekaiMaterialCount)
				{
					break;
				}
				num++;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteDeliveryEndAction([global::JetBrains.Annotations.NotNullAttribute] BirthdayPartySiteData birthdayPartySiteData, global::System.Threading.CancellationToken ct)
		{
			_deliverySiteModel.CurrentDeliveryCostCountPerSecond = 0f;
			PlayerAvatarView avatarView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView;
			if (avatarView.StepItemObject != null)
			{
				PlayerAvatarItemTimelineView playerAvatarTimelineView = avatarView.StepItemObject.GetComponent<PlayerAvatarItemTimelineView>();
				if (playerAvatarTimelineView != null)
				{
					playerAvatarTimelineView.ChangeLoopFlag(state: false);
					await playerAvatarTimelineView.WaitForTimelineEnd(ct);
					playerAvatarTimelineView.Stop();
				}
			}
			avatarView.ClearStepItemObject();
			global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse res = await DeliveryExecuteApiAsync(birthdayPartySiteData, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			await PlayTotalRewardAnimation(res.obtainedDeliveryTotalRewards);
			if (res.isRefreshed)
			{
				await ExecuteHarvestSiteRefresh(birthdayPartySiteData.MasterBirthdayParty);
			}
			_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Idle);
			PublishBirthdayPartyProgressView(DeliveryActionStateType.Idle, birthdayPartySiteData, birthdayPartySiteData.CurrentDeliveryPoint);
			_deliverySiteModel.IsExecuteDelivery = false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse> DeliveryExecuteApiAsync(BirthdayPartySiteData birthdayPartySiteData, global::System.Threading.CancellationToken ct)
		{
			_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Pending);
			PublishBirthdayPartyProgressView(DeliveryActionStateType.Pending, birthdayPartySiteData, birthdayPartySiteData.CurrentDeliveryPoint);
			int beforeObtainedRewardCount = birthdayPartySiteData.UserBirthdayParty?.obtainedMysekaiMaterialCount ?? 0;
			int autoGatherItemCount = birthdayPartySiteData.UnSynchronizedAutoGatherItemModelList.Count;
			int birthdayDeliveryId = birthdayPartySiteData.BirthdayDeliveryId;
			global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse res = await new global::Sekai.Service.MysekaiBirthdayPartyDeliveryService().ExecuteAPI(birthdayDeliveryId, birthdayPartySiteData.UnsynchronizedCostMaterialQuantity, ct);
			global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse userBirthdayPartyDeliveryResponse = res;
			global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse result;
			if (userBirthdayPartyDeliveryResponse != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> unSynchronizedDropItemModelList = birthdayPartySiteData.UnSynchronizedDropItemModelList;
				if (userBirthdayPartyDeliveryResponse.droppedRewardCount != unSynchronizedDropItemModelList.Count)
				{
					global::CP.LogUtility.LogError($"誕生日パーティの納品API実行後のドロップ数が一致しませんでした birthdayDeliveryId={birthdayDeliveryId}, droppedRewardCount={res.droppedRewardCount}, unsynchronizedDropItemCount={birthdayPartySiteData.UnSynchronizedDropItemModelList.Count}");
					await GenerateUnclaimedDropItemsIfNeededAsync();
				}
				birthdayPartySiteData.UpdateSynchronizedData();
				int num = birthdayPartySiteData.UserBirthdayParty?.obtainedMysekaiMaterialCount ?? 0;
				if (autoGatherItemCount != num - beforeObtainedRewardCount)
				{
					global::CP.LogUtility.LogError($"誕生日パーティの納品API実行後の自動収集アイテム数が一致しませんでした birthdayDeliveryId={birthdayDeliveryId}, autoGatherItemCount={autoGatherItemCount}, afterObtainedMysekaiMaterialCount={num}, beforeObtainedMysekaiMaterialCount={beforeObtainedRewardCount}");
				}
				result = res;
			}
			else
			{
				global::CP.LogUtility.LogError($"誕生日パーティの納品API実行に失敗しました birthdayDeliveryId={birthdayDeliveryId}");
				ShowErrorAPIDialog();
				result = res;
			}
			return result;
		}

		private void PlayAvatarDeliveryAnimation()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			DeliverySiteModel deliverySiteModel = _deliverySiteModel;
			PlayerAvatarView playerAvatarView = player.PlayerAvatarView;
			playerAvatarView.UpdateStepItemObject("mysekai/site/field/" + deliverySiteModel.AssetBundleName, "tl_site_prop_common_dewdrop01");
			PlayerAvatarItemTimelineView playerAvatarTimelineView = playerAvatarView.StepItemObject.GetComponent<PlayerAvatarItemTimelineView>();
			playerAvatarTimelineView.Setup(playerAvatarView, () =>
			{
				playerAvatarTimelineView.MoveEndTime();
			});
			if (_deliverySiteView.DeliveryAnimationSignalReceiver != null)
			{
				DeliverySiteView deliverySiteView = _deliverySiteView;
				playerAvatarTimelineView.BindSignalReceiver(deliverySiteView.DeliveryAnimationSignalReceiver);
			}
			playerAvatarTimelineView.Play();
		}

		public void PublishBirthdayPartyProgressView(DeliveryActionStateType actionState, BirthdayPartySiteData birthdayPartySiteData = null, int beforeDeliveryPoint = 0, float deltaTime = 0f)
		{
			bool isProgressUpdate;
			int addPoint;
			int num4;
			int num5;
			if (birthdayPartySiteData != null)
			{
				int currentDeliveryPoint = birthdayPartySiteData.CurrentDeliveryPoint;
				uint num = ((birthdayPartySiteData.UnsynchronizedCostMaterialQuantity == 1) ? 1u : 0u) & 1u;
				uint num2 = ((actionState == DeliveryActionStateType.InDelivery && currentDeliveryPoint - beforeDeliveryPoint > 0) ? 1u : 0u) & 1u;
				int num3 = currentDeliveryPoint - beforeDeliveryPoint;
				isProgressUpdate = actionState == DeliveryActionStateType.InDelivery && currentDeliveryPoint - beforeDeliveryPoint > 0;
				addPoint = num3;
				num4 = (int)num2;
				num5 = (int)num;
			}
			else
			{
				num5 = 0;
				num4 = 0;
				addPoint = 0;
				isProgressUpdate = false;
			}
			float deltaTime2 = (((num5 & num4) != 0) ? _deliverySiteModel.GetFirstAnimationTime() : deltaTime);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateBirthdayPartyProgressView, new UpdateBirthdayPartyProgressViewEventData(actionState, birthdayPartySiteData, addPoint, deltaTime2, isProgressUpdate));
		}

		private void OnEndDelivery()
		{
			_deliverySiteModel.EndDeliveryExecute();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteHarvestSiteRefresh([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterBirthdayParty birthdayParty)
		{
			bool isClose = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiRefreshBirthdayPlantSubWindowDialog>(null, () =>
			{
				isClose = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiRefreshBirthdayPlantSubWindowDialog, global::Sekai.DisplayLayerType.Layer_Overlay).Setup(birthdayParty);
			global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isClose, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _siteEnableCancellationTokenSource.Token);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, HarvestUtility.DestroySiteAllHarvestFixtures());
		}

		private async global::Cysharp.Threading.Tasks.UniTask ScheduleExecuteSendGatherData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData>)_deliverySiteModel.BirthdayPartySiteDataList;
			if (((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.BirthdayPartySiteData>)list).IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties = list.Select((BirthdayPartySiteData x) => x.MasterBirthdayParty).ToArray();
			while (!_siteEnableCancellationTokenSource.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(global::Sekai.ClientConfig.Mysekai.DeliveryGatherAPIInterval), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _siteEnableCancellationTokenSource.Token);
				DeliverySiteModel deliverySiteModel = _deliverySiteModel;
				if (deliverySiteModel.CurrentDeliveryActionState != DeliveryActionStateType.Gather || ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiDropItemModel>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>)deliverySiteModel.GatherDropItemStackList).IsNullOrEmpty())
				{
					continue;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> gatherItems = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>((global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>)_deliverySiteModel.GatherDropItemStackList);
				_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.InGathering);
				PublishBirthdayPartyProgressView(DeliveryActionStateType.InGathering);
				global::Sekai.ApiData.UserBirthdayPartyGatherResponse userBirthdayPartyGatherResponse = await new global::Sekai.Service.MysekaiBirthdayPartyGatherService().ExecuteGather(birthdayParties, gatherItems, _siteEnableCancellationTokenSource.Token);
				if (userBirthdayPartyGatherResponse == null)
				{
					ShowErrorAPIDialog();
					_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Idle);
					PublishBirthdayPartyProgressView(DeliveryActionStateType.Idle);
					break;
				}
				foreach (MysekaiDropItemModel item in gatherItems)
				{
					_deliverySiteModel.RemoveGatherStack(item);
				}
				_deliverySiteModel.UpdateSynchronizedData();
				await PlayTotalRewardAnimation(userBirthdayPartyGatherResponse.obtainedDeliveryTotalRewards);
				bool flag = global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>)_deliverySiteModel.GatherDropItemStackList);
				_deliverySiteModel.SetCurrentDeliveryActionState(flag ? DeliveryActionStateType.Gather : DeliveryActionStateType.Idle);
				PublishBirthdayPartyProgressView(flag ? DeliveryActionStateType.Gather : DeliveryActionStateType.Idle);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayTotalRewardAnimation(global::System.Collections.Generic.List<global::Sekai.UserResource> totalRewards)
		{
			if (!totalRewards.Any())
			{
				return;
			}
			_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.GetReward);
			PublishBirthdayPartyProgressView(DeliveryActionStateType.GetReward);
			global::Sekai.UserResource[] honorRewards = totalRewards.Where((global::Sekai.UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.honor).ToArray();
			global::Sekai.UserResource[] array = totalRewards.Where((global::Sekai.UserResource x) => x.ResourceType != global::Sekai.Constants.ResourceType.honor).ToArray();
			if (array.Any())
			{
				await global::Sekai.DialogUtility.ShowGetResourceDialogAsync(array, global::Sekai.WordingManager.Get("MSG_RECEIVED_DELIVERY_TOTAL_REWARD"), global::Sekai.DialogBase.OpenSE.MysekaiGetBlueprint);
			}
			if (honorRewards.Any())
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(500, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _siteEnableCancellationTokenSource.Token);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.DeliveryHonorReward);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: false);
				float deliveryHonorRewardDialogShowTime = global::Sekai.ClientConfig.Mysekai.DeliveryHonorRewardDialogShowTime;
				global::System.Threading.CancellationToken token = _siteEnableCancellationTokenSource.Token;
				int millisecondsDelay;
				if (deliveryHonorRewardDialogShowTime * 1000f == float.PositiveInfinity)
				{
					millisecondsDelay = int.MinValue;
				}
				else
				{
					float num = deliveryHonorRewardDialogShowTime * 1000f;
					millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				global::Sekai.ChainDialogPlayer chainDialogPlayer = global::Sekai.ScreenManager.Instance.CreateChainDialogPlayer();
				global::Sekai.UserResource[] array2 = honorRewards;
				if (array2.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::Sekai.UserResource userResource = array2[(nint)num2];
						global::Sekai.HonorRarity? rarity = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(userResource.resourceId).Rarity;
						
						if (num3 + 1 >= array2.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
				bool isChainFinish = false;
				chainDialogPlayer.Play(null, () =>
				{
					isChainFinish = true;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isChainFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _siteEnableCancellationTokenSource.Token);
				_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Idle);
				PublishBirthdayPartyProgressView(DeliveryActionStateType.Idle);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			}
			else
			{
				_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Idle);
				PublishBirthdayPartyProgressView(DeliveryActionStateType.Idle);
			}
		}

		private void ShowErrorAPIDialog()
		{
			global::Sekai.UIUtility.DestroyLiveTransition();
			MysekaiUtility.ShowSimpleMessageDialog("WORD_ERROR", "MSG_ERROR_TO_HOME", MysekaiUtility.TransitionToOutGame);
		}

		public int GetCurrentTotalPutCost()
		{
			return _deliverySiteModel.GetTotalLayoutedCost();
		}

		public global::Cysharp.Threading.Tasks.UniTask OnPreRemoveSite(global::System.Threading.CancellationToken token)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnDropItems(int birthdayPartyId, bool withAnimation, bool isSynchronized, int count)
		{
			BirthdayPartySiteData birthdayPartySiteData = _deliverySiteModel.GetBirthdayPartySiteData(birthdayPartyId);
			if (birthdayPartySiteData != null)
			{
				int i = 0;
				int num = 0;
				while (num < count)
				{
					await OnDropItem(birthdayPartySiteData, withAnimation, isSynchronized);
					int num2 = i;
					i = num2 + 1;
					num = num2 + 1;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"誕生日イベントのサイトデータが取得できませんでした birthdayDeliveryId={birthdayPartyId}");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnDropItem([global::JetBrains.Annotations.NotNullAttribute] BirthdayPartySiteData birthdayPartySiteData, bool withAnimation, bool isSynchronized)
		{
			global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = birthdayPartySiteData.MasterBirthdayParty;
			int id = masterBirthdayParty.id;
			int deliveryRewardMysekaiMaterialId = masterBirthdayParty.deliveryRewardMysekaiMaterialId;
			global::UnityEngine.GameObject dropItemPrefab = HarvestUtility.GetDropItemPrefab(global::Sekai.Constants.ResourceType.mysekai_material, deliveryRewardMysekaiMaterialId);
			if (global::CP.GameObjectUtility.IsNull(dropItemPrefab))
			{
				return;
			}
			global::Sekai.MysekaiMaterialRarityType dropRarityType = HarvestUtility.GetDropRarityType(global::Sekai.Constants.ResourceType.mysekai_material, deliveryRewardMysekaiMaterialId);
			MysekaiUniqueID uid = new MysekaiUniqueID();
			MysekaiDropItemModel dropItemModel = new MysekaiDropItemModel(uid, global::Sekai.Constants.ResourceType.mysekai_material, deliveryRewardMysekaiMaterialId, dropRarityType, _deliverySiteModel.SiteId, 1);
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(dropItemPrefab, global::UnityEngine.Vector3.zero, transform);
			MysekaiAreaDropItemView dropItemView = gameObject.GetComponent<MysekaiAreaDropItemView>();
			bool isWithinDropItemLimit = birthdayPartySiteData.IsWithinDropItemLimit;
			bool isWithinDropItemLimit2 = isWithinDropItemLimit;
			if (isWithinDropItemLimit)
			{
				_deliverySiteView.AddDropItemView(dropItemView);
				_deliverySiteModel.AddDropItem(id, dropItemModel, isSynchronized);
			}
			global::UnityEngine.Vector3 dropPosition = GetDropPosition(birthdayPartySiteData.DropRangeData);
			gameObject.transform.position = (withAnimation ? _deliverySiteView.ItemDropStartPosition.position : dropPosition);
			MysekaiAreaDropItemView mysekaiAreaDropItemView = dropItemView;
			float tempRadius = mysekaiAreaDropItemView.Radius;
			mysekaiAreaDropItemView.Radius = 0f;
			mysekaiAreaDropItemView.Init(uid);
			dropItemView.ShowRareDropEffect(dropRarityType);
			if (withAnimation)
			{
				PlayDropItemSE(dropRarityType);
				DeliverySiteModel deliverySiteModel = _deliverySiteModel;
				await dropItemView.PlayDropAnimationAsync(dropPosition, deliverySiteModel.SiteId);
			}
			MysekaiAreaDropItemView mysekaiAreaDropItemView2 = dropItemView;
			mysekaiAreaDropItemView2.Radius = tempRadius;
			if (!isWithinDropItemLimit2)
			{
				mysekaiAreaDropItemView2.Radius = 0f;
				await mysekaiAreaDropItemView2.MoveItemTowardsPlayerAsync(() =>
				{
					HarvestUtility.NoticeCollectItem(dropItemModel);
					birthdayPartySiteData.UnSynchronizedAutoGatherItemModelList.Add(dropItemModel);
					UnityEngine.Object.Destroy(dropItemView.gameObject);
				}, _siteEnableCancellationTokenSource.Token);
			}
		}

		private global::UnityEngine.Vector3 GetDropPosition(DeliverySiteDropRangeData rangeData)
		{
			global::UnityEngine.Vector3 position = _deliverySiteView.DeliveryPlaceView.Position;
			float baseAngle = rangeData.BaseAngle;
			float angleRange = rangeData.AngleRange;
			float value = UnityEngine.Random.Range((!(baseAngle + angleRange < baseAngle - angleRange)) ? (baseAngle - angleRange) : (baseAngle + angleRange), (!(baseAngle + angleRange > baseAngle - angleRange)) ? (baseAngle - angleRange) : (baseAngle + angleRange));
			float num = UnityEngine.Random.Range(rangeData.MinDistanceRange, rangeData.MaxDistanceRange);
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(value, ref sine, ref cosine);
			float z;
			float y2;
			float x2;
			if ((global::System.BitConverter.SingleToInt32Bits(position.x + cosine * num) & 0x7FFFFFFF) != 2139095040 && (global::System.BitConverter.SingleToInt32Bits(position.z + sine * num) & 0x7FFFFFFF) != 2139095040)
			{
				global::UnityEngine.Vector3 vector = MoveUtility.TryGetCanNavmeshTargetPosition(GetArrivePosition(), new global::UnityEngine.Vector3
				{
					x = position.x + cosine * num,
					z = position.z + sine * num
				});
				float x = vector.x;
				float y = vector.y;
				z = vector.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format("無効な座標が指定されました。{0}", new global::UnityEngine.Vector3
				{
					x = position.x + cosine * num,
					z = position.z + sine * num
				}));
				float num2 = position.x + cosine * num;
				z = position.z + sine * num;
				y2 = 0f;
				x2 = num2;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private void PlayDropItemSE(global::Sekai.MysekaiMaterialRarityType rarityType)
		{
			if ((uint)(rarityType + -1) >= 2u)
			{
				if (rarityType != global::Sekai.MysekaiMaterialRarityType.rarity_1 && rarityType != global::Sekai.MysekaiMaterialRarityType.rarity_4)
				{
					throw new global::System.ArgumentOutOfRangeException("rarityType", rarityType, null);
				}
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_drop_rare_material");
			}
		}

		private void OnCollisionEnterDropItem(MysekaiAreaDropItemView collisionItemView)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> collisionDropItemUidList = _deliverySiteModel.CollisionDropItemUidList;
			if (collisionDropItemUidList == null)
			{
				throw new global::System.NullReferenceException();
			}
			collisionDropItemUidList.Add(collisionItemView.UniqueId);
			_deliverySiteModel.SetCurrentDeliveryActionState(DeliveryActionStateType.Gather);
			PublishBirthdayPartyProgressView(DeliveryActionStateType.Gather);
		}

		private void OnCollisionExitDropItem(MysekaiAreaDropItemView collisionItemView)
		{
			_deliverySiteModel.CollisionDropItemUidList.Remove(collisionItemView.UniqueId);
		}

		private void OnUpdateGatherDropItem()
		{
			if (!_deliverySiteModel.CollisionDropItemUidList.Any())
			{
				return;
			}
			foreach (MysekaiUniqueID collisionDropItemUid in _deliverySiteModel.CollisionDropItemUidList)
			{
				MysekaiDropItemModel dropItem = _deliverySiteModel.GetDropItem(collisionDropItemUid);
				if (dropItem != null)
				{
					if (HarvestUserDataManager.Instance.CanCollectResource(dropItem))
					{
						OnGatherDropItemAsync(dropItem).Forget();
					}
					else
					{
						HarvestUtility.NoticeCollectItem(dropItem);
					}
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> collisionDropItemUidList = _deliverySiteModel.CollisionDropItemUidList;
			int count = collisionDropItemUidList.Count;
			collisionDropItemUidList.Clear();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnGatherDropItemAsync(MysekaiDropItemModel itemModel)
		{
			MysekaiUniqueID uid = itemModel.Uid;
			MysekaiAreaDropItemView dropItemView = _deliverySiteView.GetDropItemView(uid);
			if (dropItemView == null)
			{
				return;
			}
			try
			{
				await dropItemView.MoveItemTowardsPlayerAsync(() =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_item");
					HarvestUtility.NoticeCollectItem(itemModel);
					RemoveDropItem(uid);
					_deliverySiteModel.AddGatherStack(itemModel);
				}, _siteEnableCancellationTokenSource.Token);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		private void RemoveSynchronizedDropItems(BirthdayPartySiteData birthdayPartySiteData, int removeCount)
		{
			if (removeCount < 1)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>();
			int num;
			if (!birthdayPartySiteData.UnSynchronizedDropItemModelList.Any())
			{
				num = removeCount;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> unSynchronizedDropItemModelList = birthdayPartySiteData.UnSynchronizedDropItemModelList;
				int count = unSynchronizedDropItemModelList.Count;
				list.AddRange(unSynchronizedDropItemModelList.Take((count <= removeCount) ? count : removeCount));
				if (removeCount - ((count <= removeCount) ? count : removeCount) < 1)
				{
					goto IL_01a9;
				}
				num = removeCount - ((count <= removeCount) ? count : removeCount);
			}
			if (birthdayPartySiteData.DropItemModelList.Any())
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> dropItemModelList = birthdayPartySiteData.DropItemModelList;
				int count2 = dropItemModelList.Count;
				list.AddRange(dropItemModelList.Take((num >= count2) ? count2 : num));
			}
			IL_01a9:
			foreach (MysekaiDropItemModel item in list)
			{
				RemoveDropItem(item.Uid);
			}
		}

		private void RemoveDropItem(MysekaiUniqueID uid)
		{
			_deliverySiteModel.RemoveDropItem(uid);
			_deliverySiteView.RemoveDropItemView(uid);
		}

		private async global::Cysharp.Threading.Tasks.UniTask GenerateUnclaimedDropItemsIfNeededAsync()
		{
			using (global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.BirthdayPartySiteData> enumerator = ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.BirthdayPartySiteData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData>)_deliverySiteModel.BirthdayPartySiteDataList).GetEnumerator())
			{
				while (true)
				{
					IL_00d9:
					global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.BirthdayPartySiteData> enumerator2 = enumerator;
					while (enumerator2.MoveNext())
					{
						BirthdayPartySiteData current = enumerator.Current;
						int dropCount = current.DropCount;
						int num = current.UserBirthdayParty?.droppedMysekaiMaterialCount ?? 0;
						if (dropCount < num)
						{
							int maxDropItemCount = current.MaxDropItemCount;
							if (((num - dropCount >= maxDropItemCount - dropCount) ? (maxDropItemCount - dropCount) : (num - dropCount)) >= 1)
							{
								await OnDropItems(current.MasterBirthdayParty.id, withAnimation: false, isSynchronized: true, (num - dropCount >= maxDropItemCount - dropCount) ? (maxDropItemCount - dropCount) : (num - dropCount));
								goto IL_00d9;
							}
						}
						else if (dropCount > num)
						{
							RemoveSynchronizedDropItems(current, dropCount - num);
						}
						enumerator2 = enumerator;
					}
					break;
				}
			}
		}
	}
}
