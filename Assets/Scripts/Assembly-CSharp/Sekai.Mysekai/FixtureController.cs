using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class FixtureController : IFixtureFootprint, global::System.IDisposable
	{
		internal FixtureModel _model;

		private FixtureView _view;

		private FixtureCharacterBehavior _fixtureCharacterBehavior;

		private NPCAvatarPresenter _reservedBy;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> _motionAreaBoundList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> _cutsceneAreaBoundList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> _addUsingGridBoundList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>();

		private global::System.Collections.Generic.List<string> resourceAssetbundleNames;

		private global::System.Collections.Generic.List<global::UnityEngine.RenderTexture> _useRenderTextures;

		private global::System.Collections.Generic.List<global::UnityEngine.Texture2D> _useTextures;

		private static global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig;

		private ManagedEffect _activeEffect;

		public MysekaiUniqueID UId => _model.UId;

		public int FixtureId => _model.FixtureId;

		public int ColorId => _model.ColorId;

		public Direction FixtureDirection => _model.LayoutData.Direction;

		public global::Sekai.MysekaiFixtureType FixtureType => _model.FixtureType;

		public global::Sekai.MysekaiFixtureHandleType FixtureHandleType => _model.FixtureHandleType;

		public int PutSoundId => _model.PutSoundId;

		public global::UnityEngine.Animator ForTimelineAnimator => _view.Animator;

		public FixtureCustomData CustomData => new FixtureCustomData(_model.CustomData);

		public bool IsMotionAreaOverlap => _model.IsMotionAreaOverlap;

		public bool IsCutsceneAreaOverlap => _model.IsCutsceneAreaOverlap;

		public bool IsCutsceneAreaWithinGrid => _model.IsCutsceneAreaWithinGrid;

		public CustomFixtureAttachBondsHonorData CustomFixtureAttachBondsHonorData { get; private set; }

		public FixtureCanvasData CanvasData { get; private set; }

		public GridBound BoundingBox => _model.GetBoundingBox();

		global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.GridBound> IFixtureFootprint.AddUsingGridBounds => _addUsingGridBoundList;

		public global::UnityEngine.Vector3Int GridSizeOrigin => _model.LayoutData.GridSize;

		public global::UnityEngine.Vector3Int CurrentGridSize => _model.GetCurrentGridSize();

		public GridPosition Center => _model.LayoutData.Center;

		public global::UnityEngine.Vector3 GlobalPosition => _view.Position;

		public bool IsReserved => _reservedBy != null;

		public float Height
		{
			get
			{
				global::UnityEngine.Vector3Int gridSizeOrigin = GridSizeOrigin;
				return MysekaiConstants.TILE_SIZE.y * (float)gridSizeOrigin.y;
			}
		}

		public int MaxY => _model.LayoutData.MaxY;

		public global::UnityEngine.GameObject ViewObject
		{
			get
			{
				if (_view != null)
				{
					return _view.gameObject;
				}
				return null;
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> ActionPoints => (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints;

		public ICollisionObject CollisionObject => _view;

		public global::Sekai.Mysekai.Timeline.IFixtureTimelineView FixtureTimelineView => _view;

		public global::Sekai.ApiData.MasterMysekaiFixtureTag Tag { get; private set; }

		public FixtureLayoutData LayoutData => _model.LayoutData;

		public MysekaiCollisionBox2D CollisionBox => _view.CollisionBox2D;

		public bool NPCOnlyTalkUsingFlag => _view.IsUsingNPC;

		public bool IsDisposed => ViewObject == null;

		public MysekaiPlayerActionType PlayerActionType => _view.PlayerActionType;

		public float StackHeight
		{
			get
			{
				FixtureModel model = _model;
				if (model.LayoutData != null)
				{
					if (!(model.StackHeight > 0f))
					{
						return Height;
					}
					global::UnityEngine.Vector3 localPosition = _view.transform.localPosition;
					float stackHeight = _model.StackHeight;
					return localPosition.y + stackHeight;
				}
				return Height;
			}
		}

		public float RawStackHeight => _model.StackHeight;

		public global::Sekai.MysekaiSiteType LocatedSiteType => _model.LocatedSiteType;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.StackEnableData> StackEnableData => _model.StackEnableData;

		public global::Sekai.MysekaiSystemFixtureType? SystemFixtureType => _model.SystemFixtureType;

		public string Name { get; private set; }

		public string AssetBundleName => _model.AssetBundleName;

		public global::Sekai.MysekaiFixturePutType PutType => _model.FixturePutType;

		public event global::System.Action FixtureTimelineDispose;

		public bool TryReserve(NPCAvatarPresenter npc)
		{
			if (npc != null)
			{
				NPCAvatarPresenter reservedBy = _reservedBy;
				if (reservedBy != null && reservedBy != npc)
				{
					return false;
				}
				_reservedBy = npc;
				return true;
			}
			return false;
		}

		public void Unreserve(NPCAvatarPresenter npc)
		{
			if (_reservedBy == npc)
			{
				_reservedBy = null;
			}
		}

		public static FixtureController CreateDummy()
		{
			FixtureController fixtureController;
			try
			{
				fixtureController = new FixtureController();
				global::UnityEngine.GameObject obj = new global::UnityEngine.GameObject();
				FixtureBundleMeta fixtureBundleMeta = global::UnityEngine.ScriptableObject.CreateInstance<FixtureBundleMeta>();
				fixtureBundleMeta.stackEnables = new global::CP.D2Array<bool>(0, 0);
				fixtureBundleMeta.motionArea = new global::CP.D2Array<bool>(0, 0);
				fixtureBundleMeta.AddUsingGrid = new global::CP.D2Array<bool>(0, 0);
				fixtureController.Initialize(obj, fixtureBundleMeta, new FixtureColorDataCollection(global::System.Array.Empty<FixtureColorData>()), string.Empty, duplicateMaterial: false);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				global::CP.LogUtility.LogError("例外が発生したためダミー家具の生成に失敗しました.");
				fixtureController = null;
			}
			return fixtureController;
		}

		public void Initialize(global::UnityEngine.GameObject obj, FixtureBundleMeta fixtureBundleMeta, FixtureColorDataCollection fixtureColorDataCollection, string assetBundleName, bool duplicateMaterial, bool destroyMeshRenderer = false)
		{
			_view = obj.GetComponent<FixtureView>();
			if (_view == null)
			{
				AddComponentsFixture(obj);
				_view = obj.GetComponent<FixtureView>();
				if (_view.GetComponentsInChildren<global::UnityEngine.MeshCollider>().FirstOrDefault() == null)
				{
					global::UnityEngine.Renderer renderer = _view.GetComponentsInChildren<global::UnityEngine.Renderer>().FirstOrDefault();
					if (renderer != null)
					{
						_view._collider = renderer.gameObject.AddComponent<global::UnityEngine.MeshCollider>();
						_view._collider.convex = true;
						global::UnityEngine.AI.NavMeshModifier navMeshModifier = renderer.gameObject.AddComponent<global::UnityEngine.AI.NavMeshModifier>();
					}
					global::UnityEngine.GameObject gameObject = _view.transform.Find("NavMeshObstacle")?.gameObject;
					if (!(gameObject != null))
					{
						global::CP.LogUtility.LogError(assetBundleName + "にFixtureViewがAttachされていません。モデルの状態を確認してください。");
					}
					else
					{
						UnityEngine.Object.Destroy(gameObject);
						global::CP.LogUtility.LogError(assetBundleName + "にFixtureViewがAttachされていません。モデルの状態を確認してください。");
					}
				}
				else
				{
					global::CP.LogUtility.LogError(assetBundleName + "にFixtureViewがAttachされていません。モデルの状態を確認してください。");
				}
			}
			global::System.Collections.Generic.List<string> list = (resourceAssetbundleNames = new global::System.Collections.Generic.List<string>());
			global::System.Collections.Generic.List<string> list2 = resourceAssetbundleNames;
			list.Add(assetBundleName);
			_useRenderTextures = new global::System.Collections.Generic.List<global::UnityEngine.RenderTexture>();
			_useTextures = new global::System.Collections.Generic.List<global::UnityEngine.Texture2D>();
			_model = new FixtureModel();
			_model.AttachMeta(fixtureBundleMeta, fixtureColorDataCollection);
			_view.CacheMaterials(duplicateMaterial, destroyMeshRenderer);
			if (_view.TryGetComponent<FenceView>(out var component))
			{
				component.CacheMeshFilters();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FixtureEffectEvent, OnFixtureEffectEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.FixtureEffectEvent, OnFixtureEffectEvent);
		}

		public void AddUseAssetBundle(string assetBundleName)
		{
			resourceAssetbundleNames.Add(assetBundleName);
		}

		public void AddUseRenderTexture(global::UnityEngine.RenderTexture renderTexture)
		{
			_useRenderTextures.Add(renderTexture);
		}

		public void AddUseTexture(global::UnityEngine.Texture2D texture)
		{
			_useTextures.Add(texture);
		}

		public void Setup(int fixtureId, int colorId, MysekaiUniqueID uId, MysekaiLayoutType layoutType)
		{
			FixtureView view = _view;
			_model.Setup(fixtureId, colorId, uId, layoutType, (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)view.ActionPoints);
			_view.SetupRenderer(layoutType);
			Tag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(fixtureId);
			Name = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId)?.name;
			bool flag = MysekaiFixtureUtility.IsSystemFixture(fixtureId, global::Sekai.MysekaiSystemFixtureType.home);
			FixtureView view2 = _view;
			if (flag)
			{
				HouseView component = view2.GetComponent<HouseView>();
				FixtureView view3 = _view;
				float x = HouseView.BOXCOLLIDER_CENTER.x;
				float y = HouseView.BOXCOLLIDER_CENTER.y;
				float z = HouseView.BOXCOLLIDER_CENTER.z;
				global::UnityEngine.Vector3 position = view3.transform.position;
				float x2 = HouseView.BOXCOLLIDER_SIZE.x;
				float y2 = HouseView.BOXCOLLIDER_SIZE.y;
				float z2;
				float y4;
				float x4;
				if (component != null)
				{
					global::UnityEngine.Vector3 boxCollider2DCenter = component.GetBoxCollider2DCenter();
					x2 = HouseView.BOXCOLLIDER_SIZE.x;
					y2 = HouseView.BOXCOLLIDER_SIZE.y;
					float x3 = boxCollider2DCenter.x;
					float y3 = boxCollider2DCenter.y;
					z2 = boxCollider2DCenter.z;
					y4 = y3;
					x4 = x3;
				}
				else
				{
					float num = x + position.x;
					float num2 = y + position.y;
					z2 = z + position.z;
					y4 = num2;
					x4 = num;
				}
				GridSize gridSize = _model.LayoutData.GridSize;
				_view.SetupForHomeFixture(gridSize: gridSize, layoutType: _model.SettableLayoutType, onFinishOneShotGimmick: OnFinishOneShotGimmick, uid: uId, collisionCenter: new global::UnityEngine.Vector3
				{
					x = x4,
					y = y4,
					z = z2
				}, collisionSize: new global::UnityEngine.Vector2
				{
					x = x2,
					y = y2
				});
			}
			else
			{
				view2.Setup(uId, _model.LayoutData.GridSize, _model.SettableLayoutType, OnFinishOneShotGimmick);
			}
			SetupGimmickFixture();
			SetupSystemFixture();
			SetupFixtureIdleAnimation();
		}

		public bool IsPlayableActionPoints()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureAttachPoint> enumerator = ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (!IsUsingActionSlot(enumerator.Current))
					{
						goto IL_0094;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00ca;
			}
			ex2 = null;
			IL_00ca:
			if (enumerator != null)
			{
				flag = false;
				goto IL_00f4;
			}
			flag = false;
			goto IL_0103;
			IL_0094:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00f4;
			}
			ex2 = null;
			IL_0103:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00f4:
			enumerator.Dispose();
			goto IL_0103;
		}

		public bool IsAnyActionSlotUsing()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureAttachPoint> enumerator = ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (IsUsingActionSlot(enumerator.Current))
					{
						goto IL_0097;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00cd;
			}
			ex2 = null;
			IL_00cd:
			if (enumerator != null)
			{
				flag = false;
				goto IL_00f7;
			}
			flag = false;
			goto IL_0106;
			IL_0097:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00f7;
			}
			ex2 = null;
			IL_0106:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00f7:
			enumerator.Dispose();
			goto IL_0106;
		}

		public bool IsPlayableActionPoints(int actionPoint)
		{
			global::Sekai.MysekaiSiteType locatedSiteType = _model.LocatedSiteType;
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(locatedSiteType);
			if (!global::CP.GameObjectUtility.IsNull(site))
			{
				MysekaiSiteModel siteModel = site.SiteModel;
				GridData gridData = siteModel.GetGridData(MysekaiLayoutType.floor);
				global::UnityEngine.Vector3 position = site.SiteView.transform.position;
				FixtureAttachPoint fixtureAttachPoint = global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints, (FixtureAttachPoint ap) => ap.StartLoc.name.Contains(actionPoint.ToString()));
				if (fixtureAttachPoint != null)
				{
					global::UnityEngine.Vector3 sitePosition = siteModel.SitePosition;
					global::UnityEngine.Vector3 position2 = fixtureAttachPoint.StartLoc.transform.position;
					if (global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
					{
						x = position2.x,
						y = sitePosition.y,
						z = position2.z
					}, out var hit, 0.3f, -1))
					{
						global::UnityEngine.Vector3 position3 = ((global::UnityEngine.AI.NavMeshHit)hit).position;
						global::UnityEngine.Vector3 hALF_TILE_SIZE = MysekaiConstants.HALF_TILE_SIZE;
						if (!((float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (sitePosition.y - position3.y) * (sitePosition.y - position3.y))) > hALF_TILE_SIZE.x))
						{
							global::UnityEngine.Vector3 position4 = fixtureAttachPoint.StartLoc.transform.position;
							GridPosition gridPosition = new global::UnityEngine.Vector3
							{
								x = position4.x - position.x,
								y = position4.y - position.y,
								z = position4.z - position.z
							}.ToGridPosition();
							TileData tileData = gridData.GetTileData(gridPosition);
							if (!tileData.IsNull && (_model.IsWithInGridPosition(gridPosition) || !tileData.IsExists))
							{
								global::UnityEngine.Vector3 position5 = fixtureAttachPoint.EndLoc.transform.position;
								if (!gridData.GetTileData(new global::UnityEngine.Vector3
								{
									x = position5.x - position.x,
									y = position5.y - position.y,
									z = position5.z - position.z
								}.ToGridPosition()).IsNull)
								{
									return !IsUsingActionSlot(actionPoint);
								}
							}
						}
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"アクションポイントが使えるか確認しましたが、アクションポイントが見つかりませんでした。 {Name}, action point: {actionPoint}");
				}
			}
			return false;
		}

		public void SetupCustom(int id, int customFixtureId, MysekaiUniqueID uId, MysekaiLayoutType layoutType)
		{
			_model.SetupCustom(id, customFixtureId, uId, layoutType);
			Tag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(id);
			GridSize gridSize = _model.LayoutData.GridSize;
			_view.Setup(uId, gridSize, _model.SettableLayoutType, OnFinishOneShotGimmick);
			SetupGimmickFixture();
			SetupSystemFixture();
			_view.SetupRenderer(layoutType);
		}

		public void SetupCustomFixtureView(global::UnityEngine.GameObject attachObject, global::UnityEngine.Transform rotateTransform)
		{
			_view.SetupCustomFixture(attachObject, rotateTransform);
		}

		public void SetupCustomFixtureResourceId(int resourceId)
		{
			_model.CustomData.ResourceId = resourceId;
		}

		public void SetupCustomFixtureHonorCustomize(int honorBackgroundId, int honorWordId)
		{
			FixtureCustomData customData = _model.CustomData;
			customData.HonorBackgroundId = honorBackgroundId;
			customData.HonorWordId = honorWordId;
		}

		public void SetupCustomFixtureTraining(bool isTraining)
		{
			_model.CustomData.IsTraining = isTraining;
		}

		public void SetupCustomFixtureAttachBondsHonorData(int bondsHonorId, bool isFullSize, int bondsHonorWordId, bool isInverse, bool isUnitVirtualSinger)
		{
			CustomFixtureAttachBondsHonorData = new CustomFixtureAttachBondsHonorData(bondsHonorId, isFullSize, bondsHonorWordId, isInverse, isUnitVirtualSinger);
		}

		public void SetupCanvasData(int cardID, bool isTraining)
		{
			CanvasData = new FixtureCanvasData(cardID, isTraining);
		}

		public void SetLocatedSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			_model.SetLocatedSiteType(siteType);
		}

		public void SetupDummy(int id, int colorId)
		{
			_model.SetupDummy(id, colorId);
			FixtureModel model = _model;
			_view.SetupCollisionBox2D(model.GetCurrentGridSize());
			FixtureModel model2 = _model;
			_view.SetupTouchCollider(model2.GetCurrentGridSize(), global::Sekai.MysekaiSettableLayoutType.floor);
			FixtureModel model3 = _model;
			_view.SetUniqueID(model3.UId);
			SetupFixtureIdleAnimation();
		}

		public void SetupCharacterFixturePreview(int id, int colorId)
		{
			_model.SetupDummy(id, colorId);
			FixtureModel model = _model;
			_view.SetupFixtureIdleAnimation(model.FixtureId);
		}

		private void SetupGimmickFixture()
		{
			if (MysekaiFixtureUtility.IsGimmickFixture(_model.FixtureId))
			{
				_view.SetActionSensorType(MysekaiPlayerActionType.Furniture);
				_model.SetGimmickFixtureStateType(GimmickFixtureStateType.Off);
			}
		}

		private void SetupFixtureIdleAnimation()
		{
			FixtureModel model = _model;
			if (model.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.idle_timeline)
			{
				_view.SetupFixtureIdleAnimation(model.FixtureId);
				_fixtureCharacterBehavior = new FixtureCharacterBehavior(fixtureModel: _model, fixtureView: _view);
				_fixtureCharacterBehavior.StartUpdate().Forget();
			}
		}

		private void SetupSystemFixture()
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_model.FixtureId);
			if (masterFixture == null)
			{
				return;
			}
			FixtureView view;
			global::System.Action effectAction;
			if (masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.gate)
			{
				_view.SetActionSensorType(MysekaiPlayerActionType.Gate);
				view = _view;
				effectAction = UpdateGate;
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
				if (masterSystemFixture == null)
				{
					return;
				}
				global::Sekai.MysekaiSystemFixtureType mysekaiSystemFixtureType = masterSystemFixture.MysekaiSystemFixtureType;
				if ((uint)mysekaiSystemFixtureType > 7u)
				{
					return;
				}
				FixtureView view2;
				MysekaiPlayerActionType actionSensorType;
				switch (mysekaiSystemFixtureType)
				{
				case global::Sekai.MysekaiSystemFixtureType.avatar_dress_up:
					view2 = _view;
					actionSensorType = MysekaiPlayerActionType.AvatarDressUp;
					goto IL_0282;
				case global::Sekai.MysekaiSystemFixtureType.music_play:
					_view.SetActionSensorType(MysekaiPlayerActionType.MusicPlay);
					view = _view;
					effectAction = UpdateMusicPlay;
					break;
				case global::Sekai.MysekaiSystemFixtureType.mysekai_information:
					view2 = _view;
					actionSensorType = MysekaiPlayerActionType.MysekaiInfo;
					goto IL_0282;
				case global::Sekai.MysekaiSystemFixtureType.convert:
					_view.SetActionSensorType(MysekaiPlayerActionType.Convert);
					view = _view;
					effectAction = UpdateConvert;
					break;
				case global::Sekai.MysekaiSystemFixtureType.blueprint_shop:
					view2 = _view;
					actionSensorType = MysekaiPlayerActionType.SecretShop;
					goto IL_0282;
				case global::Sekai.MysekaiSystemFixtureType.home:
					view2 = _view;
					actionSensorType = MysekaiPlayerActionType.Home;
					goto IL_0282;
				case global::Sekai.MysekaiSystemFixtureType.chest:
					view2 = _view;
					actionSensorType = MysekaiPlayerActionType.Chest;
					goto IL_0282;
				default:
					{
						view2 = _view;
						actionSensorType = MysekaiPlayerActionType.CraftTool;
						goto IL_0282;
					}
					IL_0282:
					view2.SetActionSensorType(actionSensorType);
					return;
				}
			}
			view.SetEffectAction(effectAction);
		}

		private void UpdateGate()
		{
			bool flag = MysekaiUtility.IsMysekaiGateActivateTime();
			FixtureView view = _view;
			if (flag)
			{
				view.PlayFixtureActivateEffect();
			}
			else
			{
				view.StopFixtureActivateEffect();
			}
		}

		private void UpdateMusicPlay()
		{
			MysekaiBGMManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance;
			FixtureModel model = _model;
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixtureView view = _view;
			global::Sekai.MysekaiSiteType? playingMusicPlaySettingSiteType = instance.PlayingMusicPlaySettingSiteType;
			if (playingMusicPlaySettingSiteType.HasValue)
			{
				if (model.LocatedSiteType != playingMusicPlaySettingSiteType.GetValueOrDefault())
				{
					view.StopFixtureActivateEffect();
				}
				else
				{
					view.PlayFixtureActivateEffect();
				}
			}
			else
			{
				view.StopFixtureActivateEffect();
			}
		}

		private void UpdateConvert()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiConvertSlotStateDetector>.Instance.HasProcessingSlot)
				{
					_view.StopFixtureActivateEffect();
				}
				else
				{
					_view.PlayFixtureActivateEffect();
				}
			}
			else
			{
				_view.StopFixtureActivateEffect();
			}
		}

		public void PlayScaleAnimation()
		{
			_view.PlayScaleAnimation();
		}

		public void ShowPutEffect()
		{
			if (BitUtility.HasAnyFlag(_model.LayoutData.LayoutType, MysekaiLayoutType.wall))
			{
				global::UnityEngine.Vector3Int gridSizeOrigin = GridSizeOrigin;
				global::UnityEngine.Vector3 position = _view.Position;
				FixtureModel model = _model;
				MysekaiFixtureUtility.ShowWallPutEffect(gridSizeOrigin, position, model.LayoutData.Direction, model.PutSoundId);
			}
			else if (BitUtility.HasAnyFlag(_model.LayoutData.LayoutType, MysekaiLayoutType.field))
			{
				MysekaiFixtureUtility.ShowFieldPutEffect(CurrentGridSize, _view.Position, _model.PutSoundId);
			}
		}

		public void PlayPutSound()
		{
			global::Sekai.ApiData.MasterMysekaiFixturePutSound mysekaiFixturePutSound = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixturePutSound(_model.PutSoundId);
			if (mysekaiFixturePutSound != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(mysekaiFixturePutSound.assetbundleName);
			}
		}

		public void RotationSquareToRight()
		{
			_model.RotationSquareToRight();
			FixtureLayoutData layoutData = _model.LayoutData;
			_view.RotationToRight(layoutData.Direction, () =>
			{
				UpdateCollisionBox2DCenter();
			});
			FixtureModel model = _model;
			_view.SetPosition(model.GetFieldPosition().ToVector3());
			UpdateBoundLists();
		}

		private void UpdateBoundLists()
		{
			UpdateMotionAreaBoundList();
			UpdateCutsceneAreaBoundList();
			UpdateAddUsingGridBoundList();
		}

		public void Destroy()
		{
			foreach (string resourceAssetbundleName in resourceAssetbundleNames)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(resourceAssetbundleName, unloadLoadedAssets: true);
			}
			global::System.Collections.Generic.List<string> list = resourceAssetbundleNames;
			int count = list.Count;
			list.Clear();
			foreach (global::UnityEngine.RenderTexture useRenderTexture in _useRenderTextures)
			{
				useRenderTexture.Release();
			}
			global::System.Collections.Generic.List<global::UnityEngine.RenderTexture> useRenderTextures = _useRenderTextures;
			int count2 = useRenderTextures.Count;
			useRenderTextures.Clear();
			foreach (global::UnityEngine.Texture2D useTexture in _useTextures)
			{
				global::UnityEngine.Resources.UnloadAsset(useTexture);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Texture2D> useTextures = _useTextures;
			int count3 = useTextures.Count;
			useTextures.Clear();
			if (!(_view == null) && _view.gameObject != null)
			{
				UnityEngine.Object.Destroy(_view.gameObject);
			}
		}

		public void SetGridPosition(GridPosition grid)
		{
			_model.SetCenter(grid);
			FixtureModel model = _model;
			_view.SetPosition(model.GetFieldPosition().ToVector3());
			UpdateCollisionBox2DCenter();
			UpdateBoundLists();
		}

		public void ForceSetPosition(global::UnityEngine.Vector3 vector3)
		{
			GridPosition center = vector3.ToGridPosition();
			_model.SetCenter(center);
			_view.SetPosition(vector3);
			UpdateCollisionBox2DCenter();
			UpdateBoundLists();
		}

		private void UpdateCollisionBox2DCenter()
		{
			bool flag = MysekaiFixtureUtility.IsSystemFixture(_model.FixtureId, global::Sekai.MysekaiSystemFixtureType.home);
			FixtureView view = _view;
			float x;
			float y;
			float z;
			MysekaiCollisionBox2D collisionBox2D;
			if (flag)
			{
				HouseView component = view.GetComponent<HouseView>();
				x = HouseView.BOXCOLLIDER_CENTER.x;
				y = HouseView.BOXCOLLIDER_CENTER.y;
				z = HouseView.BOXCOLLIDER_CENTER.z;
				if (component != null)
				{
					global::UnityEngine.Vector3 boxCollider2DCenter = component.GetBoxCollider2DCenter();
					float x2 = boxCollider2DCenter.x;
					float y2 = boxCollider2DCenter.y;
					z = boxCollider2DCenter.z;
					y = y2;
					x = x2;
				}
				collisionBox2D = _view.CollisionBox2D;
				if (collisionBox2D == null)
				{
					return;
				}
			}
			else
			{
				collisionBox2D = view.CollisionBox2D;
				if (collisionBox2D == null)
				{
					return;
				}
				global::UnityEngine.Vector3 position = view.Position;
				float x3 = position.x;
				float y3 = position.y;
				z = position.z;
				y = y3;
				x = x3;
			}
			collisionBox2D.SetCenter(new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			});
		}

		public void AdjustStackPosition(float posY)
		{
			global::UnityEngine.Vector3 vector = _model.GetFieldPosition().ToVector3();
			_view.SetPosition(new global::UnityEngine.Vector3
			{
				x = vector.x,
				y = posY,
				z = vector.z
			});
		}

		public void SetRotate(Direction dir)
		{
			_model.SetRotate(dir);
			_view.SetRotation(dir, UpdateCollisionBox2DCenter);
			UpdateBoundLists();
		}

		public void SetupLayout(global::Sekai.MysekaiSiteType modelSiteType, MysekaiLayoutType layoutDataLayoutType, GridPosition gridPosition, Direction dir)
		{
			_model.SetLocatedSiteType(modelSiteType);
			ForceSetRotate(dir);
			SetGridPosition(gridPosition);
			MysekaiFixtureUtility.AdjustStackPosition(modelSiteType, layoutDataLayoutType, this);
		}

		public void ForceSetRotate(Direction dir)
		{
			_model.SetRotate(dir);
			_view.ForceSetRotation(dir);
			UpdateCollisionBox2DCenter();
			UpdateBoundLists();
		}

		public void SetParent(global::UnityEngine.Transform parent)
		{
			_view.transform.SetParent(parent);
		}

		public GridPosition GetGridPosition()
		{
			return _model.LayoutData.Center;
		}

		public global::Sekai.MysekaiSettableLayoutType GetSettableLayoutType()
		{
			return _model.SettableLayoutType;
		}

		public bool IsCharacterActionFixture()
		{
			return _model.IsGameCharacterAction;
		}

		public bool CanPlayerTimelineAction()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData> playerTimelineLocates = _model.PlayerTimelineLocates;
			if (playerTimelineLocates != null)
			{
				if (playerTimelineLocates.Count < 1)
				{
					return false;
				}
				float radius = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.NavMeshAgent.radius;
				return global::System.Linq.Enumerable.Any(_model.PlayerTimelineLocates, (global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData locate) =>
				{
					FixtureController fixtureController = this;
					FixtureModel model = fixtureController._model;
					return fixtureController.CanMoveToLocator(radius: radius, fixtureUId: model.UId, index: locate.index);
				});
			}
			return false;
		}

		public bool CanCleanUp()
		{
			return MysekaiFixtureUtility.CanCleanUp(_model.FixtureId);
		}

		public bool CanRotation()
		{
			if (MysekaiFixtureUtility.IsRoad(_model.FixtureId))
			{
				return false;
			}
			return !MysekaiFixtureUtility.IsWallSettableType(_model.FixtureId);
		}

		public void SwitchGimmickFixtureState()
		{
			FixtureModel model = _model;
			GimmickFixtureStateType gimmickFixtureStateType = model.GimmickFixtureStateType;
			model.SetGimmickFixtureStateType((gimmickFixtureStateType != GimmickFixtureStateType.Off) ? GimmickFixtureStateType.Off : GimmickFixtureStateType.On);
			_view.SwitchGimmickFixtureAnimation((gimmickFixtureStateType != GimmickFixtureStateType.Off) ? GimmickFixtureStateType.Off : GimmickFixtureStateType.On);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room?.SendPlayerGimmickFixtureOccuredMessage(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId, _model.UId, ((gimmickFixtureStateType != GimmickFixtureStateType.Off) ? GimmickFixtureStateType.Off : GimmickFixtureStateType.On).ToString());
		}

		public void SetAnimationTrigger(string trigger)
		{
			_view.SetAnimationTrigger(trigger);
		}

		public void AddObjectCollisionTarget()
		{
			_view.AddObjectCollisionTarget();
		}

		public void RemoveObjectCollisionTarget()
		{
			_view.RemoveObjectCollisionTarget();
		}

		public void SetColorId(int coloId)
		{
			FixtureColorDataCollection fixtureColorDataCollection = _model.FixtureColorDataCollection;
			if (fixtureColorDataCollection == null)
			{
				return;
			}
			FixtureColorData fixtureColorData = fixtureColorDataCollection.Get((global::Sekai.MysekaiFixtureColorId)coloId);
			if (fixtureColorData != null)
			{
				if (_view == null)
				{
					global::CP.LogUtility.LogError("家具の色を設定しようとしましたが、_viewがnullです");
				}
				else
				{
					_view.SetColor(fixtureColorData);
				}
			}
		}

		public FixtureColorData[] GetColors()
		{
			return _model.FixtureColorDataCollection?.Colors;
		}

		public void SetDither(float alpha)
		{
			_view.SetDither(alpha);
		}

		public void SetLongPressHighlight(bool on)
		{
			if (_graphicsConfig is null)
			{
				_graphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
			}
			if (!(_graphicsConfig == null))
			{
				float r;
				float g;
				float b;
				float a;
				if (on)
				{
					global::Sekai.Mysekai.Data.MysekaiGraphicsConfig.FixtureSettingsData fixtureSettings = _graphicsConfig.FixtureSettings;
					r = fixtureSettings.LongPressAdditiveColor.r;
					g = fixtureSettings.LongPressAdditiveColor.g;
					b = fixtureSettings.LongPressAdditiveColor.b;
					a = fixtureSettings.LongPressAdditiveColor.a;
				}
				else
				{
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
				}
				_view.SetAdditiveColor(new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				});
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> FadeInByDither(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await _view.FadeInByDither(ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> FadeOutByDither(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await _view.FadeOutByDither(ct);
		}

		public void RotateCustomFixtureAttach(float angle)
		{
			FixtureModel model = _model;
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = model.SettableLayoutType;
			if ((uint)settableLayoutType <= 5u)
			{
				FixtureView view;
				float y;
				float z;
				switch (settableLayoutType)
				{
				case global::Sekai.MysekaiSettableLayoutType.rug:
					return;
				case global::Sekai.MysekaiSettableLayoutType.road:
					return;
				case global::Sekai.MysekaiSettableLayoutType.floor:
				case global::Sekai.MysekaiSettableLayoutType.floor_appearance:
					model.SetCustomFixtureRotation(angle);
					view = _view;
					y = angle * (-(float)3.141592653589793 / 180f);
					z = 0f;
					break;
				default:
					model.SetCustomFixtureRotation(angle);
					view = _view;
					y = 0f;
					z = angle * ((float)3.141592653589793 / 180f);
					break;
				}
				view.SetCustomFixtureRotation(global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
				{
					y = y,
					z = z
				} * 57.29578f));
			}
		}

		public void SetVisible(bool visible)
		{
			ViewObject.SetActive(visible);
		}

		public void SetRendererActive(bool visible)
		{
			_view.SetRendererActive(visible);
		}

		public void ShowFixture()
		{
			SetVisible(visible: true);
			global::UnityEngine.ParticleSystem[] componentsInChildren = ViewObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.ParticleSystem.MainModule main = componentsInChildren[(nint)num].main;
				main.playOnAwake = true;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void HideFixture()
		{
			SetVisible(visible: false);
			global::UnityEngine.ParticleSystem[] componentsInChildren = ViewObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.ParticleSystem.MainModule main = componentsInChildren[(nint)num].main;
				main.playOnAwake = false;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Dispose()
		{
			NPCAvatarPresenter reservedBy = _reservedBy;
			if (reservedBy != null)
			{
				try
				{
					reservedBy.OnReservedFixtureDestroyed(this);
				}
				catch (global::System.Exception)
				{
				}
				finally
				{
					_reservedBy = null;
				}
			}
			this.FixtureTimelineDispose?.Invoke();
			_fixtureCharacterBehavior?.StopUpdate();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FixtureEffectEvent, OnFixtureEffectEvent);
			Destroy();
		}

		public void SetMusicAssetVariantId(int? musicAssetVariantId)
		{
			FixtureModel model = _model;
			FixtureCustomData customData = model.CustomData;
			if (customData != null)
			{
				customData.MusicAssetVariantId = musicAssetVariantId;
			}
			else
			{
				global::CP.LogUtility.LogError($"CustomData is null. UId: {model.UId}");
			}
		}

		private void OnFixtureEffectEvent(MysekaiEventDataBase obj)
		{
			PlayerStateActionData actionData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData;
			FixtureModel model = _model;
			if (actionData.TargetUID != model.UId || obj == null || !(obj is FixtureEffectEventData))
			{
				return;
			}
			switch ((obj as FixtureEffectEventData).Type)
			{
			case FixtureEffectEventData.FixtureEffectEventType.Play:
			{
				ManagedEffect managedEffect = EmitEffectAsset(_model.FixtureId);
				if (!(managedEffect == null))
				{
					_activeEffect = managedEffect;
				}
				break;
			}
			case FixtureEffectEventData.FixtureEffectEventType.End:
				if (_activeEffect != null)
				{
					_activeEffect.Stop();
					_activeEffect = null;
				}
				break;
			}
		}

		private ManagedEffect EmitEffectAsset(int fixtureId)
		{
			ManagedEffect managedEffect;
			if (!MysekaiFixtureUtility.IsCraftTool(fixtureId))
			{
				managedEffect = null;
			}
			else
			{
				managedEffect = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.Craft, _view.transform.position);
				global::UnityEngine.Vector3 position = _view.transform.position;
				managedEffect.transform.localPosition = new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position.y + 0.22f,
					z = position.z
				};
			}
			return managedEffect;
		}

		public global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData GetNearestPlayerLocatorIndex(global::UnityEngine.Vector3 playerPosition, MysekaiUniqueID fixtureUId)
		{
			float radius = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.NavMeshAgent.radius;
			int num = default;
			int num2 = default;
			string text = default;
			int num4;
			int num5;
			string text2;
			try
			{
				FixtureModel model = _model;
				num = 0;
				num2 = 0;
				text = null;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData> playerTimelineLocates = model.PlayerTimelineLocates;
				num = 0;
				num2 = 0;
				text = null;
				num = 0;
				num2 = 0;
				text = null;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData>.Enumerator enumerator = playerTimelineLocates.GetEnumerator();
				float num3 = float.MaxValue;
				num4 = 0;
				num5 = 0;
				text2 = null;
				global::System.Exception ex2;
				while (true)
				{
					float num8;
					try
					{
						if (enumerator.MoveNext())
						{
							global::UnityEngine.Transform transform = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[enumerator.Current.index].StartLoc.transform;
							if (IsUsingActionSlot(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[enumerator.Current.index]) || !CanMoveToLocator(enumerator.Current.index, radius, fixtureUId))
							{
								continue;
							}
							global::UnityEngine.AI.NavMeshPath navMeshPath = new global::UnityEngine.AI.NavMeshPath();
							bool flag = global::UnityEngine.AI.NavMesh.CalculatePath(playerPosition, transform.position, -1, navMeshPath);
							long num6 = 0L;
							int num7 = 0;
							num8 = 0f;
							while (num6 < navMeshPath.corners.Length + -1)
							{
								global::UnityEngine.Vector3[] corners = navMeshPath.corners;
								float x = corners[(nint)num6].x;
								float y = corners[(nint)num6].y;
								float z = corners[(nint)num6].z;
								global::UnityEngine.Vector3[] corners2 = navMeshPath.corners;
								if ((uint)(num6 + 1L) >= (uint)corners2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								float x2 = corners2[num7 + 1].x;
								float y2 = corners2[num7 + 1].y;
								float z2 = corners2[num7 + 1].z;
								long num9 = num6 + 1L;
								int num10 = num7 + 1;
								num8 += (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
								num7 = num10;
								num6 = num9;
							}
							goto IL_03ed;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						break;
					}
					ex2 = null;
					break;
					IL_03ed:
					if (!(num8 >= num3))
					{
						float num11 = num8;
						int index = enumerator.Current.index;
						int slotId = enumerator.Current.slotId;
						text2 = enumerator.Current.assetName;
						num5 = slotId;
						num4 = index;
						num3 = num11;
					}
				}
				num = num4;
				num2 = num5;
				text = text2;
				enumerator.Dispose();
				if (ex2 != null)
				{
					num = num4;
					num2 = num5;
					text = text2;
					throw ex2;
				}
				object obj = new global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData
				{
					index = num4,
					slotId = num5,
					assetName = text2
				};
				num = num4;
				num2 = num5;
				text = text2;
				if (((global::System.ValueType)obj).Equals((object)null))
				{
					num = num4;
					num2 = num5;
					text = text2;
					num = num4;
					num2 = num5;
					text = text2;
					num = num4;
					num2 = num5;
					text = text2;
					num = num4;
					num2 = num5;
					text = text2;
					global::System.Exception ex3 = new global::System.Exception("プレイヤー用のロケーターの見つかりませんでした");
					num = num4;
					num2 = num5;
					text = text2;
					num = num4;
					num2 = num5;
					text = text2;
					throw ex3;
				}
			}
			catch (global::System.Exception ex4)
			{
				bool flag2 = new global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData
				{
					index = num,
					slotId = num2,
					assetName = text
				}.Equals(null);
				global::CP.LogUtility.LogError(string.Concat((!flag2) ? "プレイヤー用のロケーターの取得に失敗しました。\n" : "プレイヤー用のロケーターの取得中にエラーが出ました。取得できた値を返します。\n", ex4.Message, "\n", ex4.StackTrace));
				num4 = num;
				num5 = num2;
				text2 = text;
			}
			return new global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData
			{
				index = num4,
				slotId = num5,
				assetName = text2
			};
		}

		private bool CanMoveToLocator(int index, float radius, MysekaiUniqueID fixtureUId)
		{
			if (!IsUsingActionSlot(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index]))
			{
				if (!CanMoveToLocatorWithFallback(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].StartLoc.transform, radius, fixtureUId))
				{
					return false;
				}
				return CanMoveToLocatorWithFallback(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].EndLoc.transform, radius, fixtureUId);
			}
			return false;
		}

		private bool CanMoveToLocatorWithFallback(global::UnityEngine.Transform locator, float radius, MysekaiUniqueID fixtureUId)
		{
			if (CanMoveToLocator(locator, radius))
			{
				return true;
			}
			bool flag = CanMoveToLocatorByFixture(locator, fixtureUId);
			bool flag2 = CanReachLocatorByNavMeshPath(locator);
			return flag && flag2;
		}

		private bool IsUsingActionSlot(FixtureAttachPoint actionPoint)
		{
			if (MysekaiTalkUtility.TryParseActionPointNameToSlotId(actionPoint, out var slotId))
			{
				if (!_model.ActionSlots.ContainsKey(slotId))
				{
					return false;
				}
				return _model.ActionSlots[slotId];
			}
			return false;
		}

		public bool IsUsingActionSlot(int slot)
		{
			if (_model.ActionSlots.ContainsKey(slot))
			{
				return _model.ActionSlots[slot];
			}
			return false;
		}

		public bool IsUsingActionSlotFromLocateIndex(int index)
		{
			if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints).Count > index)
			{
				if (!MysekaiTalkUtility.TryParseActionPointNameToSlotId(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index], out var slotId))
				{
					return false;
				}
				if (!_model.ActionSlots.ContainsKey(slotId))
				{
					return false;
				}
				return _model.ActionSlots[slotId];
			}
			return false;
		}

		public void SetActionSlot(int slot, bool flag)
		{
			if (_model.ActionSlots.ContainsKey(slot))
			{
				_model.ActionSlots[slot] = flag;
			}
		}

		public void SetActionSlotFromLocateIndex(int locateIndex, bool flag)
		{
			if (MysekaiTalkUtility.TryParseActionPointNameToSlotId(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[locateIndex], out var slotId))
			{
				SetActionSlot(slotId, flag);
			}
		}

		private bool CanMoveToLocator(global::UnityEngine.Transform locator, float radius)
		{
			MysekaiSiteModel siteModel = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel;
			MysekaiSiteView siteView = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView;
			global::UnityEngine.Vector3 position = locator.transform.position;
			global::UnityEngine.Vector3 position2 = siteView.transform.position;
			if (!siteModel.GetTileData(MysekaiLayoutType.floor, new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				z = position.z - position2.z
			}.ToGridPosition()).IsNull)
			{
				if (!global::UnityEngine.AI.NavMesh.SamplePosition(locator.position, out var hit, radius, -1))
				{
					return false;
				}
				return MoveUtility.CanNavmeshMoveTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position, ((global::UnityEngine.AI.NavMeshHit)hit).position);
			}
			return false;
		}

		private bool CanMoveToLocatorByFixture(global::UnityEngine.Transform locator, MysekaiUniqueID fixtureUId)
		{
			MysekaiSiteModel siteModel = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel;
			MysekaiSiteView siteView = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView;
			global::UnityEngine.Vector3 position = locator.transform.position;
			global::UnityEngine.Vector3 position2 = siteView.transform.position;
			TileData tileData = siteModel.GetTileData(MysekaiLayoutType.floor, new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				z = position.z - position2.z
			}.ToGridPosition());
			if (!tileData.IsNull)
			{
				if (tileData.IsExists)
				{
					if (tileData.UId != fixtureUId)
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private bool CanReachLocatorByNavMeshPath(global::UnityEngine.Transform locator)
		{
			global::UnityEngine.Vector3 position = locator.position;
			float tILE_SCALE = MysekaiConstants.TILE_SCALE;
			if (global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, tILE_SCALE + tILE_SCALE, -1))
			{
				return MoveUtility.CanNavmeshMoveTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position, ((global::UnityEngine.AI.NavMeshHit)hit).position);
			}
			return false;
		}

		public bool IsOtherCharacterUsing(global::System.Collections.Generic.List<int> characterIds)
		{
			return global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints, (FixtureAttachPoint slot) => !characterIds.Contains(slot.CharacterId) && slot.IsUsing);
		}

		public void ShowEffect(string name)
		{
			foreach (global::UnityEngine.ParticleSystem item in from particle in _view.transform.GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true)
				where particle.name == name
				select particle)
			{
				item.gameObject.SetActive(value: true);
				item.Play();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideEffect(string name, global::System.Threading.CancellationToken ct)
		{
			foreach (global::UnityEngine.ParticleSystem particle in from particleSystem in _view.transform.GetComponentsInChildren<global::UnityEngine.ParticleSystem>()
				where particleSystem.name == name
				select particleSystem)
			{
				particle.Stop();
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => particle.IsAlive(withChildren: false), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				particle.gameObject.SetActive(value: false);
			}
		}

		public int GetColorCount()
		{
			return _model.FixtureColorDataCollection?.Colors.Length ?? 1;
		}

		public void ShowPreviewObject()
		{
			_view.VisiblePreviewObject(visible: true);
		}

		public void HidePreviewObject()
		{
			_view.VisiblePreviewObject(visible: false);
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			_view.SetPosition(position);
		}

		private void AddComponentsFixture(global::UnityEngine.GameObject gameObject)
		{
			global::UnityEngine.Animator animator = WaitAddComponent<global::UnityEngine.Animator>(gameObject);
			WaitAddComponent<FixtureView>(gameObject).AttachComponents(animator);
		}

		private T WaitAddComponent<T>(global::UnityEngine.GameObject gameObject) where T : global::UnityEngine.Component
		{
			if (gameObject.TryGetComponent<T>(out var component))
			{
				return component;
			}
			return gameObject.AddComponent<T>();
		}

		private void OnReceiveChangeAdjustTouchBoxSize(MysekaiEventDataBase eventDataBase)
		{
		}

		public void SetActionPointUsingState(int characterId, int index, bool isUsing)
		{
			if ((uint)index >> 31 << 31 == 0 && ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints).Count > index)
			{
				((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].IsUsing = isUsing;
				((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].CharacterId = characterId;
				SetActionSlotFromLocateIndex(index, isUsing);
				if (!isUsing)
				{
					((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].CharacterId = 0;
				}
			}
		}

		public void SetPlayerActionPointUsingState(int index, bool isUsing)
		{
			if ((uint)index >> 31 << 31 == 0 && ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints).Count > index)
			{
				((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].IsUsing = isUsing;
				((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].CharacterId = 0;
				SetActionSlotFromLocateIndex(index, isUsing);
				if (!isUsing)
				{
					((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[index].CharacterId = 0;
				}
			}
		}

		public void SetNPCOnlyTalkUsingFlag(bool isUsing, int talkCharacterCharacterUnitId, NPCAvatarAITalkType type)
		{
			_view.SetIsUsingNPC(isUsing, talkCharacterCharacterUnitId, type);
		}

		public bool HasColors()
		{
			FixtureColorData[] array = _model.FixtureColorDataCollection?.Colors;
			if (array.IsNullOrEmpty())
			{
				return false;
			}
			return array.Length > 1;
		}

		public void UpdateMotionAreaAndCutsceneArea(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureController> otherFixtureList)
		{
			_model.UpdateMotionAreaOverlap(this, otherFixtureList);
			_model.UpdateCutsceneAreaOverlap(this, otherFixtureList);
		}

		public void UpdateCutsceneAreaWithinGrid(GridData gridData)
		{
			_model.UpdateCutsceneAreaWithinGrid(gridData);
		}

		public GridAreaData GetMotionArea()
		{
			return _model.GetCurrentMotionAreaGridList();
		}

		public GridAreaData GetCutsceneArea()
		{
			return _model.GetCurrentCutsceneAreaGridList();
		}

		public bool IsPlayOneShotGimmick()
		{
			if (MysekaiFixtureUtility.IsOneShotGimmickFixture(_model.FixtureId))
			{
				return _model.GimmickFixtureStateType == GimmickFixtureStateType.On;
			}
			return false;
		}

		private void OnFinishOneShotGimmick()
		{
			_model.SetGimmickFixtureStateType(GimmickFixtureStateType.Off);
			_view.SwitchGimmickFixtureAnimation(GimmickFixtureStateType.Off);
		}

		public void ReleaseActionSlot(int characterUnitId)
		{
			FixtureView view = _view;
			int num = 0;
			while (true)
			{
				if (num >= ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)view.ActionPoints).Count)
				{
					return;
				}
				if (((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>)_view.ActionPoints)[num].CharacterId == characterUnitId)
				{
					SetActionPointUsingState(0, num, isUsing: false);
				}
				view = _view;
				if (view is null)
				{
					break;
				}
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		public bool IsBookCharacter(int characterUnitId)
		{
			return _view.FixtureUsingCharacterDataList.Any((FixtureUsingCharacterData data) => data.UsingCharacterID == characterUnitId);
		}

		private void UpdateMotionAreaBoundList()
		{
			_motionAreaBoundList.Clear();
			GridPosition rotatedCenterGrid = GetRotatedCenterGrid();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell>.Enumerator enumerator = _model.GetCurrentMotionAreaGridList().EnableTileList.GetEnumerator();
			GridBound gridBound = default;
			try
			{
				while (enumerator.MoveNext())
				{
					gridBound = new GridBound(rotatedCenterGrid + enumerator.Current.TilePosition, global::UnityEngine.Vector3Int.one);
					_motionAreaBoundList.Add(gridBound);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void UpdateCutsceneAreaBoundList()
		{
			_cutsceneAreaBoundList.Clear();
			GridPosition rotatedCenterGrid = GetRotatedCenterGrid();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell>.Enumerator enumerator = _model.GetCurrentCutsceneAreaGridList().EnableTileList.GetEnumerator();
			GridBound gridBound = default;
			try
			{
				while (enumerator.MoveNext())
				{
					gridBound = new GridBound(rotatedCenterGrid + enumerator.Current.TilePosition, global::UnityEngine.Vector3Int.one);
					_cutsceneAreaBoundList.Add(gridBound);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void UpdateAddUsingGridBoundList()
		{
			_addUsingGridBoundList.Clear();
			GridPosition rotatedCenterGrid = GetRotatedCenterGrid();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell>.Enumerator enumerator = _model.GetCurrentAddUsingGridList().EnableTileList.GetEnumerator();
			GridBound gridBound = default;
			try
			{
				while (enumerator.MoveNext())
				{
					gridBound = new GridBound(rotatedCenterGrid + enumerator.Current.TilePosition, global::UnityEngine.Vector3Int.one);
					_addUsingGridBoundList.Add(gridBound);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private GridPosition GetRotatedCenterGrid()
		{
			GridPosition squareMin = _model.LayoutData.GetSquareMin();
			FixtureLayoutData layoutData = _model.LayoutData;
			return SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(layoutData.Center, squareMin, layoutData.Direction), layoutData.GridSize, _model.LayoutData.Direction);
		}

		public bool IsMotionAreaOverlapWith(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureController> otherFixtureList)
		{
			return FixtureAreaOverlapCalculator.IsAreaOverlapping(_motionAreaBoundList, otherFixtureList);
		}

		public bool IsCutsceneAreaOverlapWith(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureController> otherFixtureList)
		{
			return FixtureAreaOverlapCalculator.IsAreaOverlapping(_cutsceneAreaBoundList, otherFixtureList);
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> GetMotionAreaBoundList()
		{
			return _motionAreaBoundList;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> GetCutsceneAreaBoundList()
		{
			if (!MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(_model.FixtureId))
			{
				return null;
			}
			return _cutsceneAreaBoundList;
		}

		public bool HasCutsceneArea()
		{
			if (MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(_model.FixtureId))
			{
				return _cutsceneAreaBoundList.Count > 0;
			}
			return false;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> GetAddUsingGridBoundList()
		{
			return _addUsingGridBoundList;
		}

		public bool IsInAddUsingGridXZ(global::UnityEngine.Vector2Int targetGrid)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>.Enumerator enumerator = _addUsingGridBoundList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!enumerator.Current.IntersectsXZ(targetGrid))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public void DisableGuideCollider()
		{
			_view.DisableGuideCollider();
		}

		public void AddStackFixtureUid(MysekaiUniqueID uid)
		{
			_model?.AddStackFixtureUid(uid);
		}

		public void SetUnderFixtureUid(MysekaiUniqueID uid)
		{
			_model?.SetUnderFixtureUid(uid);
		}

		public void RemoveStackFixtureUid(MysekaiUniqueID uid)
		{
			_model?.RemoveStackFixtureUid(uid);
		}

		public void ClearStackFixtureUidList()
		{
			_model?.ClearStackFixtureUidList();
		}

		public void ClearUnderFixtureUid()
		{
			_model?.ClearUnderFixtureUid();
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> GetStackFixtureUidList()
		{
			return _model?.GetStackFixtureUidList();
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MysekaiUniqueID GetUnderFixtureUid()
		{
			return _model?.GetUnderFixtureUid();
		}

		public void ChangeFixtureCharacterEyePattern(string pattern)
		{
			_view.ChangeFixtureCharacterEyePattern(pattern);
		}

		public void ChangeFixtureCharacterMouthPattern(string pattern)
		{
			_view.ChangeFixtureCharacterMouthPattern(pattern);
		}

		public void ChangeFixtureCharacterTalkTimeline(string actionName)
		{
			_view.ChangeFixtureCharacterTalkTimeline(actionName);
		}

		public void ShowEmoticon(string emoticonName, bool isPlaySe, global::UnityEngine.Camera camera = null)
		{
			if (!(_view == null))
			{
				_view.ShowEmoticonAsync(emoticonName, isPlaySe, camera).Forget();
			}
		}

		public void HideEmoticon()
		{
			if (!(_view == null))
			{
				_view.DeleteEmoticon();
			}
		}

		public void StartLipSync(global::CriWare.CriAtomExOutputAnalyzer analyzer)
		{
			_view.StartLipSync(analyzer);
		}

		public void StopLipSync()
		{
			_view.StopLipSync();
		}

		public void LookAtToPlayer(float deltaTime)
		{
			_view.LookAtToPlayer(deltaTime);
		}

		public void LookAtToNpc(int npcCharacterUnitId, float deltaTime)
		{
			_view.LookAtToNpc(npcCharacterUnitId, deltaTime);
		}

		public void ResetDirection(float deltaTime)
		{
			FixtureLayoutData layoutData = _model.LayoutData;
			_view.LookAtToDirection(layoutData.Direction, deltaTime);
		}

		public bool GetEnableCutSceneArea()
		{
			FixtureModel model = _model;
			if (model.HasCutsceneArea)
			{
				return MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(model.FixtureId);
			}
			return false;
		}
	}
}
