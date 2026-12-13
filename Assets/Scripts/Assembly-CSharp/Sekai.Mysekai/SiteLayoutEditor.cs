using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Edit;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.Site;
using Sekai.Service;
using Sekai.UI;

namespace Sekai.Mysekai
{
	public class SiteLayoutEditor
	{
		private MysekaiUniqueID[] _prevEditFixtureUIds = new MysekaiUniqueID[0];

		private global::Sekai.Mysekai.HUD.MysekaiGridController _gridController;

		private global::Sekai.Mysekai.Edit.LayoutEditorStateMachine _stateMachine;

		private MysekaiLayoutType _layoutType;

		private int? _phenomenaId;

		public MysekaiSiteView View { get; private set; }

		public MysekaiSiteModel Model { get; private set; }

		public TutorialGuideController TutorialGuideController { get; private set; }

		public MysekaiLayoutType LayoutType => _layoutType;

		public global::Sekai.Mysekai.HUD.MysekaiGridController GridController => _gridController;

		public global::Sekai.Mysekai.Edit.EditTarget EditMode => _stateMachine.CurrentKey;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiUniqueID> PrevEditFixtureUIds => _prevEditFixtureUIds;

		public int? PhenomenaId => _phenomenaId;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int level, MysekaiSiteView view, MysekaiSiteModel model)
		{
			View = view;
			Model = model;
			_stateMachine = new global::Sekai.Mysekai.Edit.LayoutEditorStateMachine(this);
			TutorialGuideController = new TutorialGuideController(this);
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(model.SiteId);
			int? phenomenaId;
			if (masterMysekaiSite != null && masterMysekaiSite.SiteCategory == global::Sekai.MysekaiSiteCategory.housing_home)
			{
				int fixedHomesitePhenomenaId = SiteEnvironmentUtility.GetFixedHomesitePhenomenaId();
				if (fixedHomesitePhenomenaId != 0)
				{
					global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(fixedHomesitePhenomenaId);
					if (mysekaiPhenomena != null)
					{
						phenomenaId = mysekaiPhenomena.id;
						goto IL_01b0;
					}
				}
			}
			phenomenaId = null;
			IL_01b0:
			_phenomenaId = phenomenaId;
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(model.SiteId, level);
			if (masterMysekaiSiteLevel == null)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiSiteLayout[] masterMysekaiSiteLayouts = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayouts(masterMysekaiSiteLevel.id);
			if (masterMysekaiSiteLayouts.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = masterMysekaiSiteLayouts[(nint)num];
					MysekaiSiteModel mysekaiSiteModel = Model;
					if (mysekaiSiteModel == null)
					{
						throw new global::System.NullReferenceException();
					}
					mysekaiSiteModel.CreateGridData(size: masterMysekaiSiteLayout.SiteGridCount, layoutType: masterMysekaiSiteLayout.LayoutType);
					if (num2 + 1 >= masterMysekaiSiteLayouts.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			TryCreateGrid(model.SiteType);
			await SiteLayoutLoader.LoadPlayerLayoutDataAsync(View, Model);
		}

		private void TryCreateGrid(global::Sekai.MysekaiSiteType siteType)
		{
			if (_gridController != null)
			{
				return;
			}
			GridData gridData = Model.GetGridData(MysekaiLayoutType.floor);
			if (gridData != null)
			{
				GridBound gridBound = gridData.GridBound;
				bool flag = View == null;
				global::Sekai.Mysekai.HUD.MysekaiGridManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance;
				if (flag)
				{
					_gridController = instance.GetOrCreateController(siteType, null, gridBound);
				}
				else
				{
					_gridController = instance.GetOrCreateController(siteType, View.transform, gridBound);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("グリッドデータが取得できなかったため、グリッドが作成できませんでした");
			}
		}

		public void Refresh(int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(siteId, MysekaiUtility.GetMysekaiRank());
			if (masterMysekaiSiteLevel == null)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiSiteLayout[] masterMysekaiSiteLayouts = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayouts(masterMysekaiSiteLevel.id);
			if (masterMysekaiSiteLayouts.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = masterMysekaiSiteLayouts[(nint)num];
					MysekaiSiteModel mysekaiSiteModel = Model;
					if (mysekaiSiteModel == null)
					{
						throw new global::System.NullReferenceException();
					}
					mysekaiSiteModel.RefreshGridData(size: masterMysekaiSiteLayout.SiteGridCount, layoutType: masterMysekaiSiteLayout.LayoutType);
					if (num2 + 1 >= masterMysekaiSiteLayouts.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (_gridController == null)
			{
				TryCreateGrid(Model.SiteType);
			}
			if (_gridController != null)
			{
				GridBound gridBound = Model.GetGridData(MysekaiLayoutType.floor).GridBound;
				_gridController.ReAllocate(gridBound);
				_gridController.RefreshGridView(updateTile: false, updateLine: true);
			}
		}

		public void SetupEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.Gesture, OnReceiveGesture);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.LayoutEdit, OnReceiveLayoutEditAction);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.RequestSaveLayout, OnReceiveRequestSaveLayoutEvent);
			_prevEditFixtureUIds = Model.GetPlacedFixtureUniqueIdList(MysekaiLayoutType.all).ToArray();
		}

		public void RemoveEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.Gesture, OnReceiveGesture);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnReceiveLayoutEditAction);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.RequestSaveLayout, OnReceiveRequestSaveLayoutEvent);
		}

		public void ChangeState(global::Sekai.Mysekai.Edit.EditTarget target)
		{
			_stateMachine.ChangeTo(target);
		}

		public void ChangeLayoutType(MysekaiLayoutType type)
		{
			_layoutType = type;
		}

		public void RemoveFixture()
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is LayoutEditorStateBase)
			{
				(currentState as LayoutEditorStateBase).RemoveFixture();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask TutorialDeployFixture(GridPosition position, MysekaiLayoutType layoutType, int fixtureId, int colorId, Direction direction, global::System.Threading.CancellationToken ct)
		{
			FixtureController fixtureController = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixturesBy(fixtureId).FirstOrDefault();
			if (fixtureController == null)
			{
				fixtureController = await View.CreateFixture(fixtureId, colorId, layoutType, ct);
				if (fixtureController == null)
				{
					global::CP.LogUtility.LogError("家具の作成に失敗しました:id = {0}", fixtureId);
					return;
				}
			}
			fixtureController.SetVisible(visible: true);
			fixtureController.ForceSetRotate(direction);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
			if (BitUtility.HasAnyFlag(layoutType, MysekaiLayoutType.wall))
			{
				fixtureController.SetGridPosition(FieldUtility.ConvertWallPositionToPosition(layoutType, position, Model.SiteId));
			}
			else
			{
				fixtureController.SetGridPosition(position);
			}
			Model.AddTileData(layoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.AddSiteLayoutedData(fixtureController);
		}

		public void TutorialMoveFixture(int fixtureId, GridPosition position)
		{
			FixtureController fixtureController = View.Fixtures.FirstOrDefault((FixtureController x) => x.FixtureId == fixtureId);
			if (fixtureController != null)
			{
				Model.RemoveTileData(fixtureController.LayoutData.LayoutType, fixtureController.UId);
				GridPosition gridPosition;
				if (!BitUtility.HasAnyFlag(fixtureController.LayoutData.LayoutType, MysekaiLayoutType.wall))
				{
					gridPosition = position;
				}
				else
				{
					FixtureLayoutData layoutData = fixtureController.LayoutData;
					gridPosition = FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, position, Model.SiteId);
				}
				fixtureController.SetGridPosition(gridPosition);
				Model.AddTileData(fixtureController.LayoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
			}
			else
			{
				object[] array = new object[1];
				object obj = fixtureId;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("家具が見つかりませんでした:id = {0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("家具が見つかりませんでした:id = {0}", array);
				}
			}
		}

		public void TutorialRotationFixture(int fixtureId, Direction direction)
		{
			FixtureController fixtureController = View.Fixtures.FirstOrDefault((FixtureController x) => x.FixtureId == fixtureId);
			if (fixtureController != null)
			{
				Model.RemoveTileData(fixtureController.LayoutData.LayoutType, fixtureController.UId);
				fixtureController.ForceSetRotate(direction);
				Model.AddTileData(fixtureController.LayoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
				return;
			}
			object[] array = new object[1];
			object obj = fixtureId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("家具が見つかりませんでした:id = {0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("家具が見つかりませんでした:id = {0}", array);
			}
		}

		public void OnClickDecideButton()
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is LayoutEditorStateBase)
			{
				(currentState as LayoutEditorStateBase).OnClickDecideButton();
			}
		}

		public void OnClickCancelButton()
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is LayoutEditorStateBase)
			{
				(currentState as LayoutEditorStateBase).OnClickCancelButton();
			}
		}

		public void CleanUpLayout()
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is LayoutEditorStateBase)
			{
				LayoutEditorStateBase layoutEditorStateBase = currentState as LayoutEditorStateBase;
				layoutEditorStateBase.OnPushLayoutCheckButton();
				layoutEditorStateBase.RemoveFixtureAll();
				layoutEditorStateBase.Initialize();
			}
		}

		public void RemoveFixtureAll()
		{
			View.RemoveFixtureAll();
			Model.RemoveTileDataAll();
		}

		public void Finish()
		{
			if (!global::CP.GameObjectUtility.IsNull(_stateMachine))
			{
				_stateMachine.OnExit();
			}
			RemoveEvent();
		}

		public void SetSiteEnvironment(global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData data)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Edit)
			{
				ChangeSiteEnvironment(data.PhenomenaId);
			}
			if (data.ChangedByPreset)
			{
				_phenomenaId = data.PhenomenaId;
			}
		}

		private void ChangeSiteEnvironment(int? phenomenaId)
		{
			if (SiteEnvironmentUtility.GetFixedHomesitePhenomenaId() != phenomenaId.GetValueOrDefault())
			{
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.LayoutCheck));
				};
			}
			_phenomenaId = phenomenaId;
		}

		private void RevertSiteEnvironment()
		{
			if (!Model.IsIndoor)
			{
				int fixedHomesitePhenomenaId = SiteEnvironmentUtility.GetFixedHomesitePhenomenaId();
				if (fixedHomesitePhenomenaId != 0)
				{
					int? num = null;
					_phenomenaId = fixedHomesitePhenomenaId;
				}
				else
				{
					_phenomenaId = null;
				}
				int siteEnvironmentId = SiteEnvironmentUtility.GetSiteEnvironmentId(Model.SiteId);
				int siteId = Model.SiteId;
				SiteEnvironmentManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance;
				MysekaiSiteModel mysekaiSiteModel = Model;
				int currentPhenomenaId = instance.CurrentPhenomenaId;
				int siteId2 = mysekaiSiteModel.SiteId;
				EnvironmentCrossFieldParam environmentCrossFieldParam = default;
				environmentCrossFieldParam = new EnvironmentCrossFieldParam(siteId, currentPhenomenaId, siteId2, siteEnvironmentId, 0.25f);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CrossFade(environmentCrossFieldParam).Forget();
			}
		}

		public bool CheckErrorAnimationSpace(FixtureController fixture, MysekaiLayoutType layoutType)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>.Enumerator enumerator = fixture.GetMotionAreaBoundList().GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (HasAnimationSpace(fixture, enumerator.Current, layoutType))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool HasBoundBoxListOtherFixture(FixtureController fixture, MysekaiLayoutType layoutType, global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> boundList)
		{
			if (boundList.IsNullOrEmpty())
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>.Enumerator enumerator = boundList.GetEnumerator();
			bool flag;
			int num;
			while (true)
			{
				bool flag2;
				try
				{
					flag = enumerator.MoveNext();
					if (flag)
					{
						flag2 = HasBoundBoxOtherFixture(fixture, enumerator.Current, layoutType);
						goto IL_00d6;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						flag = false;
						num = 0;
						break;
					}
					throw;
				}
				num = 6;
				IL_0109:
				enumerator.Dispose();
				break;
				IL_00d6:
				if (flag2)
				{
					continue;
				}
				num = 5;
				goto IL_0109;
			}
			return flag && num == 5;
		}

		private bool HasAnimationSpace(FixtureController fixtureController, GridBound boundBox, MysekaiLayoutType layoutType)
		{
			if (boundBox.TileCount.x >= 1)
			{
				int num = 0;
				while (true)
				{
					if (boundBox.TileCount.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							gridPosition = new GridPosition(num, 0, num2);
							GridPosition gridPosition2 = boundBox.Min + gridPosition;
							TileData tileData = Model.GetTileData(layoutType, gridPosition2);
							if (!tileData.IsNull)
							{
								if (!(tileData.UId == fixtureController.UId) && tileData.IsExists && !MysekaiFixtureUtility.IsHomeFixture(tileData.FixtureId))
								{
									return false;
								}
								if (num2 + 1 >= boundBox.TileCount.z)
								{
									break;
								}
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 >= boundBox.TileCount.x)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		private bool HasBoundBoxOtherFixture(FixtureController fixtureController, GridBound boundBox, MysekaiLayoutType layoutType)
		{
			if (boundBox.TileCount.x >= 1)
			{
				int num = 0;
				while (true)
				{
					if (boundBox.TileCount.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							gridPosition = new GridPosition(num, 0, num2);
							GridPosition gridPosition2 = boundBox.Min + gridPosition;
							TileData tileData = Model.GetTileData(layoutType, gridPosition2);
							if (!tileData.IsNull)
							{
								if (!(tileData.UId == fixtureController.UId) && tileData.IsExists)
								{
									return false;
								}
								if (num2 + 1 >= boundBox.TileCount.z)
								{
									break;
								}
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 >= boundBox.TileCount.x)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		public async global::Cysharp.Threading.Tasks.UniTask EditDiscardAsync()
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::Sekai.ScreenManager.Instance);
			global::Sekai.ScreenManager.Instance.ShowNetworkIndicatorScreen(global::Sekai.ScreenManager.Instance);
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is LayoutEditorStateBase)
			{
				(currentState as LayoutEditorStateBase).UnSelectFixture();
			}
			await SiteLayoutLoader.ReloadPlayerLayoutDataAsync(View, Model);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.SyncByUserData();
			_gridController.SetFocus(this, _layoutType, canPlaceFixture: true);
			RevertSiteEnvironment();
			View.ShowFixtureAll();
			global::Sekai.ScreenManager.Instance.ReleaseNetworkIndicatorScreen(global::Sekai.ScreenManager.Instance);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
			global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(Model.SiteType)?.RebuildNavMeshSurface();
		}

		private void OnReceiveGesture(MysekaiEventDataBase data)
		{
			if (data != null && data is GestureEventData && data is GestureEventData data2)
			{
				global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
				if (currentState != null && currentState is LayoutEditorStateBase)
				{
					(currentState as LayoutEditorStateBase).OnReceiveGesture(data2);
				}
			}
		}

		private void OnReceiveLayoutEditAction(MysekaiEventDataBase data)
		{
			if (data == null || !(data is LayoutEditEventData) || !(data is LayoutEditEventData { ActionType: var actionType } layoutEditEventData))
			{
				return;
			}
			if (actionType == EditActionType.LayoutCheck)
			{
				OnPushLayoutCheckButton();
				return;
			}
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is LayoutEditorStateBase)
			{
				(currentState as LayoutEditorStateBase).OnReceiveLayoutEditAction(layoutEditEventData);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(MysekaiEventDataBase data, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (data != null && data is FixtureSelectorEventData)
			{
				FixtureSelectorEventData eventData = data as FixtureSelectorEventData;
				global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
				if (currentState != null && currentState is LayoutEditorStateBase)
				{
					await (currentState as LayoutEditorStateBase).OnClickFixtureSelectCell(eventData, ct);
				}
			}
		}

		private void OnPushLayoutCheckButton()
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null)
			{
				if (!(currentState is LayoutEditorStateBase))
				{
					OpenCheckBackScreenDialog();
					return;
				}
				(currentState as LayoutEditorStateBase).OnPushLayoutCheckButton();
			}
			OpenCheckBackScreenDialog();
		}

		public MysekaiLayoutStatus CheckSaveLayout(bool shouldValidateCutsceneArea = true)
		{
			MysekaiLayoutStatus mysekaiLayoutStatus;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator;
			if (shouldValidateCutsceneArea && !TryValidateCutsceneArea())
			{
				mysekaiLayoutStatus = MysekaiLayoutStatus.CutsceneAreaOverridden;
			}
			else
			{
				_stateMachine.CurrentState?.OnExit();
				if (Model.SiteType != global::Sekai.MysekaiSiteType.home_site)
				{
					enumerator = View.Fixtures.GetEnumerator();
					goto IL_0241;
				}
				if (View.Fixtures.Any((FixtureController fixture) => MysekaiFixtureUtility.IsHomeFixture(fixture.FixtureId)))
				{
					if (View.Fixtures.Any((FixtureController fixture) => MysekaiFixtureUtility.IsGateFixture(fixture.FixtureId)))
					{
						enumerator = View.Fixtures.GetEnumerator();
						goto IL_0241;
					}
					global::CP.LogUtility.LogError("ゲートが置かれていない");
					mysekaiLayoutStatus = MysekaiLayoutStatus.Error_Layout;
				}
				else
				{
					global::CP.LogUtility.LogError("家が置かれていない");
					mysekaiLayoutStatus = MysekaiLayoutStatus.Error_Layout;
				}
			}
			return mysekaiLayoutStatus;
			IL_0241:
			try
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						mysekaiLayoutStatus = MysekaiLayoutStatus.Success;
						break;
					}
					FixtureController current = enumerator.Current;
					if (!global::CP.GameObjectUtility.IsNull(current))
					{
						if (Model.GetPlacedLayoutType(current.UId) != MysekaiLayoutType.none)
						{
							mysekaiLayoutStatus = SiteLayoutUtility.IsValidPutStatus(this, Model, current);
							if (mysekaiLayoutStatus == MysekaiLayoutStatus.Success)
							{
								continue;
							}
							global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(current.FixtureId);
							object[] array = new object[5];
							string text;
							if (masterFixture != null)
							{
								text = masterFixture.name;
								if (text == null)
								{
									text = null;
								}
							}
							else
							{
								text = null;
							}
							array[0] = text;
							array[1] = current.FixtureId;
							array[2] = current.ColorId;
							array[3] = current.AssetBundleName;
							array[4] = mysekaiLayoutStatus;
							global::CP.LogUtility.LogError(string.Format("家具の配置が不正です:家具名={0}, FixtureId={1}, ColorId={2}, AssetBundleName={3}, status={4}", array));
							break;
						}
						global::CP.LogUtility.LogError("レイアウトタイプがどこにも属していないものが置かれています");
						mysekaiLayoutStatus = MysekaiLayoutStatus.Error_Layout;
						break;
					}
					global::CP.LogUtility.LogError("家具がnullです");
					mysekaiLayoutStatus = MysekaiLayoutStatus.Error_Layout;
					break;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return mysekaiLayoutStatus;
		}

		public void ShowErrorDialog(MysekaiLayoutStatus status)
		{
			if (status == MysekaiLayoutStatus.Error_Layout)
			{
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
				}, null);
				common2ButtonDialog.SetMessageBodyText(global::Sekai.WordingManager.Get("WORD_MYSEKAI_INVALID_LAYOUT"));
				common2ButtonDialog.OnClose += OnCloseDialog;
			}
		}

		public void ShowErrorGoToHomeDialog()
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
			}, null);
			common2ButtonDialog.SetMessageBodyText(global::Sekai.WordingManager.Get("WORD_MYSEKAI_INVALID_LAYOUT"));
			common2ButtonDialog.OnClose += OnCloseDialog;
		}

		private void ShowConfirmRemoveInValidFixtureDialog(global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> inValidFixtureList, global::System.Action onClickOk, global::System.Action onClickCancel)
		{
			global::Sekai.InValidLayoutFixtureListDialog inValidLayoutFixtureListDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.InValidLayoutFixtureListDialog>(global::Sekai.DialogType.InValidLayoutFixtureListDialog, "MSG_MYSEKAI_CONFIRM_REMOVE_FIXTURE_INVALID_LAYOUT", "WORD_MYSEKAI_INVALID_FIXTURE_LIST_OK_BUTTON", "WORD_CANCEL", onClickOk, onClickCancel);
			inValidLayoutFixtureListDialog.OnClose += OnCloseDialog;
			inValidLayoutFixtureListDialog.Setup(CreateInValidFixtureListDialogViewData(inValidFixtureList));
		}

		private global::System.Collections.Generic.List<global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData> CreateInValidFixtureListDialogViewData(global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> inValidFixtureList)
		{
			global::System.Collections.Generic.Dictionary<(int, int), global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData> dictionary = new global::System.Collections.Generic.Dictionary<(int, int), global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData>();
			foreach (FixtureController inValidFixture in inValidFixtureList)
			{
				int fixtureId = inValidFixture.FixtureId;
				int colorId = inValidFixture.ColorId;
				(int, int) tuple = default;
				if (!dictionary.ContainsKey((fixtureId, colorId)))
				{
					int fixtureId2 = inValidFixture.FixtureId;
					int colorId2 = inValidFixture.ColorId;
					(int, int) tuple2 = default;
					dictionary.Add((fixtureId2, colorId2), new global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData(inValidFixture.FixtureId, inValidFixture.ColorId));
				}
				int fixtureId3 = inValidFixture.FixtureId;
				int colorId3 = inValidFixture.ColorId;
				(int, int) tuple3 = default;
				dictionary[(fixtureId3, colorId3)].AddQuantity(1);
			}
			return dictionary.Values.ToList();
		}

		private void OpenCheckBackScreenDialog()
		{
			global::Sekai.CommonMultiButtonDialog dialog = null;
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add("Cancel", () =>
			{
				Cancel(dialog);
			});
			dictionary.Add("Save", () =>
			{
				Save(dialog);
			});
			dictionary.Add("Discard", () =>
			{
				DiscardAsync(dialog).Forget();
			});
			dialog = instance.ShowMultiButtonDialog<MysekaiEditSaveConfirmationDialog>(global::Sekai.DialogType.MysekaiEditSaveConfirmationDialog, dictionary, global::Sekai.DisplayLayerType.Layer_Overlay);
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			if (layerComponent != null)
			{
				global::Sekai.UI.CustomButton saveButton = layerComponent.SaveButton;
				if (saveButton != null && !saveButton.enabled)
				{
					global::Sekai.CommonMultiButtonDialogObjects button = dialog.GetButton("Save");
					if (button != null)
					{
						button.DialogButton.enabled = false;
					}
				}
			}
			dialog.OnClose += OnCloseDialog;
		}

		private void Cancel(global::Sekai.CommonMultiButtonDialog dialog)
		{
			dialog.OnClose -= OnCloseDialog;
			dialog.Close();
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				OpenCheckBackScreenDialog();
			};
		}

		private void Save(global::Sekai.CommonMultiButtonDialog dialog)
		{
			dialog.OnClose -= OnCloseDialog;
			dialog.Close();
			SaveLayoutWithValidation();
		}

		public void SaveLayoutWithValidation(bool shouldValidateCutsceneArea = true)
		{
			switch (CheckSaveLayout(shouldValidateCutsceneArea))
			{
			case MysekaiLayoutStatus.Success:
				DispatchRequestSaveLayoutEvent();
				return;
			case MysekaiLayoutStatus.CutsceneAreaOverridden:
				ShowCutsceneAreaConfirmDialog(() =>
				{
					SaveLayoutWithValidation(shouldValidateCutsceneArea: false);
				}, null);
				return;
			}
			InValidLayoutFixtureListData inValidLayoutFixtureListData = new InValidLayoutFixtureListData();
			inValidLayoutFixtureListData.CreateInValidFixtureList(View, Model, this);
			if (InValidFixtureHasHouseOrGate(inValidLayoutFixtureListData.InValidLayoutFixtures))
			{
				ShowErrorGoToHomeDialog();
				return;
			}
			ShowConfirmRemoveInValidFixtureDialog(inValidLayoutFixtureListData.InValidLayoutFixtures, () =>
			{
				InValidLayoutFixtureListData inValidLayoutFixtureListData2 = inValidLayoutFixtureListData;
				RemoveInValidFixture(inValidLayoutFixtureListData2.InValidLayoutFixtures);
				ReplaceHouseAndGate();
				this.DispatchRequestSaveLayoutEvent();
			}, null);
		}

		private bool InValidFixtureHasHouseOrGate(global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> inValidFixtures)
		{
			if (!global::CP.GameObjectUtility.IsNull(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture()))
			{
				if (global::CP.GameObjectUtility.IsNull(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture()))
				{
					return true;
				}
				global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = inValidFixtures.GetEnumerator();
				bool flag2;
				int num;
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							if (MysekaiFixtureUtility.IsHomeFixture(enumerator.Current.FixtureId))
							{
								goto IL_0174;
							}
							flag = MysekaiFixtureUtility.IsGateFixture(enumerator.Current.FixtureId);
							goto IL_015c;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag2 = false;
							num = 0;
							break;
						}
						throw;
					}
					flag2 = false;
					num = 8;
					IL_01a4:
					enumerator.Dispose();
					break;
					IL_015c:
					if (!flag)
					{
						continue;
					}
					IL_0174:
					flag2 = true;
					num = 7;
					goto IL_01a4;
				}
				return flag2 && num == 7;
			}
			return true;
		}

		private bool IsCutsceneAreaFixturesOverridden()
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = View.Fixtures.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						flag = false;
						num = 6;
						break;
					}
					FixtureController current = enumerator.Current;
					if (current.GetEnableCutSceneArea())
					{
						if (current.IsCutsceneAreaOverlap)
						{
							flag = true;
							num = 5;
							break;
						}
						if (!current.IsCutsceneAreaWithinGrid)
						{
							flag = true;
							num = 5;
							break;
						}
					}
				}
			}
			return flag && num == 5;
		}

		public void ShowCutsceneAreaConfirmDialog(global::System.Action onClickOk, global::System.Action onCancel)
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_MYSEKAI_BIRTHDAY_PARTY_SAVE_CONFIRMATION", "WORD_OK", "WORD_CANCEL", onClickOk, onCancel);
		}

		private void RemoveInValidFixture(global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> inValidFixtures)
		{
			foreach (FixtureController inValidFixture in inValidFixtures)
			{
				bool flag = MysekaiFixtureUtility.IsJoint(inValidFixture.FixtureId);
				MysekaiSiteModel mysekaiSiteModel = Model;
				if (flag)
				{
					mysekaiSiteModel.RemoveJointData(inValidFixture.LayoutData.LayoutType, inValidFixture.LayoutData.Min, inValidFixture.LayoutData.GridSize, inValidFixture.UId);
				}
				else
				{
					mysekaiSiteModel.RemoveTileData(inValidFixture.LayoutData.LayoutType, inValidFixture.UId);
				}
				View.RemoveFixture(inValidFixture.UId);
				inValidFixture.Dispose();
			}
			SiteLayoutUtility.UpdateConnectFence(Model.SiteId);
			SiteLayoutUtility.UpdateConnectRoad(Model.SiteId);
		}

		private void ReplaceHouseAndGate()
		{
			FixtureController homeFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
			Model.RemoveTileData(homeFixture.LayoutData.LayoutType, homeFixture.UId);
			Model.AddTileData(homeFixture.LayoutData.LayoutType, homeFixture.FixtureId, homeFixture.UId, homeFixture.LayoutData, homeFixture.GetAddUsingGridBoundList());
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			Model.RemoveTileData(gateFixture.LayoutData.LayoutType, gateFixture.UId);
			Model.AddTileData(gateFixture.LayoutData.LayoutType, gateFixture.FixtureId, gateFixture.UId, gateFixture.LayoutData, gateFixture.GetAddUsingGridBoundList());
		}

		public bool TryValidateCutsceneArea()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateMotionAreaOverlapState(Model.SiteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateCutsceneAreaWithinGridAll(Model.SiteType);
			return !IsCutsceneAreaFixturesOverridden();
		}

		private void DispatchRequestSaveLayoutEvent()
		{
			RequestSaveLayoutEventData eventData = new RequestSaveLayoutEventData(isNextBackScreen: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.RequestSaveLayout, eventData);
		}

		private void OnReceiveRequestSaveLayoutEvent(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is RequestSaveLayoutEventData)
			{
				SaveLayoutAsync(eventData as RequestSaveLayoutEventData).Forget();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> SaveLayoutAsync(RequestSaveLayoutEventData eventData)
		{
			bool result;
			try
			{
				int siteId = Model.SiteId;
				MysekaiSiteModel mysekaiSiteModel = Model;
				if (mysekaiSiteModel.SiteType != global::Sekai.MysekaiSiteType.home_site)
				{
				}
				global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse response = await SiteLayoutUtility.SaveLayoutAsync(siteId, mysekaiSiteModel, null);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(Model.SiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(Model.SiteId)).Forget();
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
				OnHousingEditLayoutResponseEventData eventData2 = new OnHousingEditLayoutResponseEventData(Model.SiteId, response);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.OnHousingEditLayoutResponse, eventData2);
				_prevEditFixtureUIds = Model.GetPlacedFixtureUniqueIdList(MysekaiLayoutType.all).ToArray();
				if (eventData.IsNextBackScreen)
				{
					global::Sekai.ScreenManager.Instance.BackUIScreen();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.Save));
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, string.Empty, "WORD_CLOSE", null).SetMessageBodyText("保存に失敗しました。");
					global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
					{
						OpenCheckBackScreenDialog();
					};
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask DiscardAsync(global::Sekai.CommonMultiButtonDialog dialog)
		{
			dialog.OnClose -= OnCloseDialog;
			dialog.Close();
			if (MysekaiTutorialManager.IsTutorial)
			{
				TutorialGuideController?.Dispose();
			}
			await EditDiscardAsync();
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			global::Sekai.ScreenManager.Instance.OnExecuteBackKeyProcess = null;
			global::Sekai.ScreenManager.Instance.BackUIScreen();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
		}

		private void OnCloseDialog()
		{
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.LayoutCheck));
			};
		}

		public void ShowAllFixture()
		{
			_gridController.ResetFill();
			_gridController.RefreshGridView(updateTile: false);
			foreach (FixtureController fixture in View.Fixtures)
			{
				if (!fixture.ViewObject.activeSelf)
				{
					fixture.ShowFixture();
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.Show();
		}

		public void FillHidedFixtureGrid(MysekaiLayoutType layoutType)
		{
			_gridController.FillHidedFixtureGrid(this, layoutType);
		}

		public void ToggleOnShowFixture(global::Sekai.MysekaiFixtureHandleType type)
		{
			SetFloorFocus();
			if (type != global::Sekai.MysekaiFixtureHandleType.fence)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.Show();
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> fixturesWithoutByType = View.GetFixturesWithoutByType(type);
			if (fixturesWithoutByType == null)
			{
				return;
			}
			foreach (FixtureController item in fixturesWithoutByType)
			{
				item.SetRendererActive(visible: true);
			}
		}

		private void SetFloorFocus()
		{
			foreach (global::Sekai.FSM.IState state in _stateMachine.StateList)
			{
				if (state == null || !(state is FloorEditState))
				{
					continue;
				}
				(state as FloorEditState).SetFocus(MysekaiLayoutType.floor);
				break;
			}
		}

		public void ToggleOffShowFixture(global::Sekai.MysekaiFixtureHandleType type)
		{
			if (type != global::Sekai.MysekaiFixtureHandleType.fence)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.Hide();
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> fixturesWithoutByType = View.GetFixturesWithoutByType(type);
			if (fixturesWithoutByType == null)
			{
				return;
			}
			foreach (FixtureController item in fixturesWithoutByType)
			{
				item.SetRendererActive(visible: false);
			}
			FillHidedFixtureGrid(MysekaiLayoutType.floor);
		}
	}
}
