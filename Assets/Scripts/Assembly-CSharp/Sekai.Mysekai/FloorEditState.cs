using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FloorEditState : LayoutEditorStateBase, global::Sekai.FSM.IState
	{
		private const int MaxPlacementSearchRadius = 30;

		private GridPosition _dragStart = GridPosition.INVALID_VALUE;

		private FixtureController _lastTouchFixture;

		private GridPosition _prevGridPositionForDrag = GridPosition.Zero;

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> _tempRemoveFixtureList = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID>();

		public FloorEditState(SiteLayoutEditor controller)
			: base(controller)
		{
		}

		public void OnEnter()
		{
			ChangeEditLayoutEventData eventData = new ChangeEditLayoutEventData(MysekaiLayoutType.floor);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeLayoutType, eventData);
			SetFocus(MysekaiLayoutType.floor, canPlaceFixture: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.Instance.SetCanUpdate(flag: false);
			Owner.View.ResetAllFixturesDither();
			MysekaiTutorialUtility.SetupTutorialEditActionSelector().Forget();
		}

		public void OnExit()
		{
			SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			ResetSelectFixture();
			Owner.TutorialGuideController.Dispose();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.Instance.SetCanUpdate(flag: true);
			MysekaiTutorialUtility.ResetTutorialEditActionSelector();
		}

		public void OnUpdate()
		{
		}

		public override void Initialize()
		{
			ResetSelectFixture();
			SetFocus(MysekaiLayoutType.floor, canPlaceFixture: true);
		}

		protected override void SetupEditAction()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EditActionType, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EditActionType, global::System.Action>();
			dictionary.Add(EditActionType.Rotation, OnPushRotationButton);
			editActionList = dictionary;
		}

		public override FixtureController GetTouchedFixture(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			FixtureController fixtureController;
			using (global::System.Collections.Generic.List<global::UnityEngine.RaycastHit>.Enumerator enumerator = list.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						fixtureController = null;
						break;
					}
					FixtureView component = enumerator.Current.collider.transform.parent.gameObject.GetComponent<FixtureView>();
					if (component == null || component.UniqueId == null)
					{
						continue;
					}
					fixtureController = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(component.UniqueId);
					if (fixtureController != null && (!MysekaiTutorialManager.IsTutorial || (!MysekaiFixtureUtility.IsHomeFixture(fixtureController.FixtureId) && !MysekaiFixtureUtility.IsGateFixture(fixtureController.FixtureId))))
					{
						LayoutEditData editTarget = EditTarget;
						if ((editTarget == null || editTarget.Fixture == fixtureController) && fixtureController.GetSettableLayoutType() != global::Sekai.MysekaiSettableLayoutType.wall && !MysekaiFixtureUtility.IsFence(fixtureController.FixtureId) && !MysekaiFixtureUtility.IsRoad(fixtureController.FixtureId))
						{
							break;
						}
					}
				}
			}
			return fixtureController;
		}

		private GridPosition CalcSelectTile(global::UnityEngine.Ray ray)
		{
			global::UnityEngine.Vector3 position = Owner.View.transform.position;
			global::UnityEngine.Vector3 position2 = Owner.View.transform.position;
			return MysekaiUtility.PositionToGridPosition(new global::UnityEngine.Vector3
			{
				x = ray.origin.x + ray.direction.x * ((position.y - ray.origin.y) / ray.direction.y) - position2.x,
				y = ray.origin.y + ray.direction.y * ((position.y - ray.origin.y) / ray.direction.y) - position2.y,
				z = ray.origin.z + ray.direction.z * ((position.y - ray.origin.y) / ray.direction.y) - position2.z
			});
		}

		public override void SelectFixture(FixtureController fixtureController)
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget == null || editTarget.Fixture != fixtureController)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_furniture");
				UnSelectFixture();
				Owner.TutorialGuideController.SetupGuild(fixtureController.FixtureId, ignoreIfExists: true);
				EditTarget = new LayoutEditData(fixtureController.GetGridPosition(), fixtureController.FixtureDirection, fixtureController);
				MysekaiLayoutType putLayoutType = MysekaiFixtureUtility.GetPutLayoutType(EditTarget.Fixture.FixtureId);
				SiteLayoutEditor owner = Owner;
				TutorialGuideController tutorialGuideController = owner.TutorialGuideController;
				owner.ChangeLayoutType(putLayoutType);
				if (!tutorialGuideController.IsTutorialNavigation())
				{
					bool flag = MysekaiFixtureUtility.IsBlock(fixtureController.FixtureId);
					global::UnityEngine.Vector3 fieldPosition = fixtureController.LayoutData.GetFieldPosition();
					global::UnityEngine.Vector3 position = Owner.View.transform.position;
					global::UnityEngine.Vector3Int currentGridSize = fixtureController.LayoutData.GetCurrentGridSize();
					FocusOnLayoutEditEventData eventData = new FocusOnLayoutEditEventData(new global::UnityEngine.Vector3
					{
						x = fieldPosition.x + position.x,
						y = fieldPosition.y + position.y,
						z = fieldPosition.z + position.z
					}, new global::UnityEngine.Vector3
					{
						x = currentGridSize.x,
						y = currentGridSize.y,
						z = currentGridSize.z
					}, !flag);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnLayoutEdit, eventData);
				}
				LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Select);
				layoutEditEventData.SetUID(fixtureController.UId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
				UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(fixtureController, CalculateActionSelectorVisibility(fixtureController, isEnableDecide: true, isEnableCancel: false), isUpdatePosition: true, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
				SetFocus(Owner.LayoutType, canPlaceFixture: true, fixtureController);
				fixtureController.PlayScaleAnimation();
				fixtureController.PlayPutSound();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> stackedFixtures = SiteLayoutUtility.GetStackedFixtures(fixtureController);
				EditTarget.SetStackedFixtures(stackedFixtures);
				ShowTutorialGuide(fixtureController.FixtureId).Forget();
			}
		}

		private GridPosition GetCurrentLockAtGrid(global::UnityEngine.Vector3 lookAtPosition)
		{
			SiteLayoutEditor owner = Owner;
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition> tilesOnGroundAsList = owner.Model.GetGridData(owner.LayoutType).TileList.GetTilesOnGroundAsList();
			global::UnityEngine.Vector3 position = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView.transform.position;
			FieldPosition fieldPosition = default;
			fieldPosition = new FieldPosition(new global::UnityEngine.Vector3
			{
				x = lookAtPosition.x - position.x,
				y = lookAtPosition.y - position.y,
				z = lookAtPosition.z - position.z
			});
			GridPosition gridPosition = fieldPosition.ToGridPosition();
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition>.Enumerator enumerator = tilesOnGroundAsList.GetEnumerator();
			GridPosition result = default;
			float num = float.MaxValue;
			try
			{
				while (enumerator.MoveNext())
				{
					GridPosition current = enumerator.Current;
					float magnitude = (gridPosition - current).Magnitude;
					if (num > magnitude)
					{
						num = magnitude;
						result = current;
					}
				}
				return result;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private GridPosition GetSelectTile(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = new global::System.Collections.Generic.List<global::UnityEngine.RaycastHit>(global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity));
			int num = list.RemoveAll((global::UnityEngine.RaycastHit hit) =>
			{
				global::UnityEngine.RaycastHit raycastHit = hit;
				if ((bool)raycastHit.collider.gameObject.GetComponentInChildren<Wall>())
				{
					return true;
				}
				return !raycastHit.collider.gameObject.GetComponentInChildren<FixtureView>() && !raycastHit.collider.gameObject.CompareTag("RaycastTargetGroup");
			});
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => ((global::UnityEngine.RaycastHit)a).distance.CompareTo(((global::UnityEngine.RaycastHit)b).distance));
			GridPosition gridPosition;
			if (list.Count != 0)
			{
				foreach (global::UnityEngine.RaycastHit item in list)
				{
					gridPosition = FieldPosition.FromRaycastHit(item, Owner.View.transform.position).ToGridPosition();
					if (gridPosition == GridPosition.INVALID_VALUE)
					{
						continue;
					}
					return gridPosition;
				}
				gridPosition = GridPosition.INVALID_VALUE;
			}
			else
			{
				gridPosition = CalcSelectTile(ray);
			}
			return gridPosition;
		}

		private GridPosition GetSelectTileOnFixture(FixtureController fixtureController, global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			foreach (global::UnityEngine.RaycastHit item in list)
			{
				FixtureView component = item.collider.transform.parent.gameObject.GetComponent<FixtureView>();
				if (component == null || component.UniqueId != fixtureController.UId)
				{
					continue;
				}
				return FieldPosition.FromRaycastHit(ownerPosition: Owner.View.transform.position, hit: item).ToGridPosition();
			}
			return GridPosition.INVALID_VALUE;
		}

		private GridPosition AdjustSelectTileHeight(GridPosition targetGrid, FixtureController fixtureController)
		{
			SiteLayoutEditor owner = Owner;
			int y = owner.Model.GetGridData(owner.LayoutType).TileCount.y;
			sbyte b;
			GridPosition result2;
			if (y >= 1)
			{
				b = 0;
				while (true)
				{
					SiteLayoutEditor owner2 = Owner;
					MysekaiSiteModel model = owner2.Model;
					if (model == null)
					{
						throw new global::System.NullReferenceException();
					}
					MysekaiLayoutType layoutType = owner2.LayoutType;
					GridPosition gridPosition = targetGrid;
					gridPosition.Y = b;
					TileData tileData = model.GetTileData(layoutType, gridPosition);
					if (!tileData.IsNull)
					{
						bool flag = SiteLayoutUtility.IsExistsObj(tileData, fixtureController);
						GridPosition result = targetGrid;
						result.Y = b;
						if (!flag)
						{
							return result;
						}
						if (y <= (sbyte)((byte)b + (byte)1))
						{
							break;
						}
						b = (sbyte)((byte)b + (byte)1);
						continue;
					}
					return GridPosition.Zero;
				}
				result2 = targetGrid;
				result2.Y = b;
				return result2;
			}
			b = 0;
			result2 = targetGrid;
			result2.Y = b;
			return result2;
		}

		private void OnPushRotationButton()
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget == null)
			{
				return;
			}
			SiteLayoutEditor owner = Owner;
			if (!SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(editTarget.Fixture, owner.LayoutType, owner.Model))
			{
				FixtureController fixture = EditTarget.Fixture;
				fixture.RotationSquareToRight();
				MysekaiFixtureUtility.AdjustStackPosition(fixture.LocatedSiteType, fixture.LayoutData.LayoutType, fixture);
				GridPosition gridPosition = EditTarget.Fixture.GetGridPosition();
				if (gridPosition != GridPosition.INVALID_VALUE)
				{
					UpdateEditRotateTargetPosition(gridPosition);
				}
				RotationToRightStackedFixture(fixture, EditTarget.GetStackedFixtures());
				SiteLayoutEditor owner2 = Owner;
				SetFocus(canPlaceFixture: SiteLayoutUtility.CanPutFloor(owner2.LayoutType, EditTarget.Fixture, owner2), layoutType: Owner.LayoutType, fixture: fixture);
				RegisterLayoutCheckCallback();
				UpdateActionSelector(isUpdatePosition: false);
				if (Owner.TutorialGuideController.IsTutorialGuid())
				{
					ShowTapNavigationDecideButton();
				}
			}
		}

		public override void OnClickDecideButton()
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				RemovePutData(editTarget);
				UpdateTileData(EditTarget);
				RegisterLayoutCheckCallback();
				EditTarget.Fixture.ShowPutEffect();
				LayoutEditData editTarget2 = EditTarget;
				MysekaiSiteModel model = Owner.Model;
				editTarget2.Fixture.SetLocatedSiteType(model.SiteType);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_housing_finish");
				SetStackDataIfNeeded();
				MysekaiUniqueID uId = EditTarget.Fixture.UId;
				UnSelectFixture();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.Put, uId));
				HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Show);
				OnClickCancelButtonCaseTutorial();
			}
		}

		private void SetStackDataIfNeeded()
		{
			MysekaiUniqueID underFixtureUid = EditTarget.Fixture.GetUnderFixtureUid();
			if (underFixtureUid != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(underFixtureUid)?.RemoveStackFixtureUid(EditTarget.Fixture.UId);
				EditTarget.Fixture.ClearUnderFixtureUid();
			}
			if (EditTarget.Fixture.GetGridPosition().Y < 1)
			{
				return;
			}
			GridPosition gridPosition = EditTarget.Fixture.GetGridPosition() + GridPosition.Down;
			SiteLayoutEditor owner = Owner;
			TileData tileData = owner.Model.GetTileData(owner.LayoutType, gridPosition);
			if (!tileData.IsNull && tileData.IsExists)
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
				if (fixture != null && MysekaiFixtureUtility.IsPutBase(fixture.FixtureId))
				{
					fixture.AddStackFixtureUid(EditTarget.Fixture.UId);
					EditTarget.Fixture.SetUnderFixtureUid(fixture.UId);
				}
			}
		}

		private void OnClickCancelButtonCaseTutorial()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				return;
			}
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			global::Sekai.UI.CustomButton saveButton = layerComponent.SaveButton;
			if (layerComponent != null)
			{
				saveButton = layerComponent.SaveButton;
				if (saveButton != null)
				{
					saveButton.enabled = true;
				}
			}
			Owner.TutorialGuideController.SaveNavigatedData();
			Owner.TutorialGuideController.RemoveGuideFixture();
			if (Owner.TutorialGuideController.IsSaveButtonFocus() && saveButton != null)
			{
				Owner.TutorialGuideController.ShowUITapNavigate(saveButton.gameObject, saveButton);
			}
		}

		public override void OnClickCancelButton()
		{
			ResetSelectFixture();
			Owner.TutorialGuideController.RemoveGuideFixture();
		}

		private void RotationToRightStackedFixture(FixtureController baseObject, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.LayoutEditData> stackedEditData)
		{
			GridPosition squareMin = baseObject.LayoutData.GetSquareMin();
			global::UnityEngine.Vector3Int gridSizeOrigin = baseObject.GridSizeOrigin;
			GridPosition gridPosition = default;
			gridPosition = new GridPosition(gridSizeOrigin);
			using global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.LayoutEditData> enumerator = stackedEditData.GetEnumerator();
			GridPosition gridPosition2 = default;
			while (enumerator.MoveNext())
			{
				FixtureController fixture = enumerator.Current.Fixture;
				GridPosition gridPosition3 = SiteLayoutUtility.CalculateRotatedPosition(centerPos: fixture.LayoutData.GetSquareMin(), size: new GridPosition(fixture.GridSizeOrigin), tilePos: fixture.Center, direction: Direction.Left) - fixture.Center;
				GridPosition gridPosition4 = SiteLayoutUtility.CalculateRotatedPosition(fixture.Center, squareMin, gridPosition, Direction.Left);
				GridPosition gridPosition5 = default;
				fixture.SetGridPosition(gridPosition4 - new GridPosition(gridPosition3.X, 0, gridPosition3.Z));
				fixture.RotationSquareToRight();
				MysekaiFixtureUtility.AdjustStackPosition(fixture);
			}
		}

		public override void RemoveFixture()
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				SiteLayoutEditor owner = Owner;
				if (!SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(editTarget.Fixture, owner.LayoutType, owner.Model))
				{
					Owner.TutorialGuideController.RemoveGuideFixture();
					RemoveFixture(EditTarget.Fixture);
					UnSelectFixture();
					HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
					RegisterLayoutCheckCallback();
				}
			}
		}

		public void RemoveFixture(FixtureController fixture)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> stackFixtureUidList = fixture.GetStackFixtureUidList();
			if (!stackFixtureUidList.IsNullOrEmpty())
			{
				foreach (MysekaiUniqueID item in stackFixtureUidList)
				{
					FixtureController fixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(item);
					if (fixture2 != null)
					{
						RemoveFixture(fixture2);
					}
				}
			}
			fixture.ClearStackFixtureUidList();
			fixture.ClearUnderFixtureUid();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(fixture);
			SiteLayoutEditor owner = Owner;
			owner.Model.RemoveTileData(owner.LayoutType, fixture.UId);
			Owner.View.RemoveFixture(fixture.UId);
		}

		public override void RemoveFixtureAll()
		{
			UnSelectFixture();
			RemoveFixtureList(Owner.Model.GetGridData(MysekaiLayoutType.floor));
			RemoveFixtureList(Owner.Model.GetGridData(MysekaiLayoutType.rug));
			SetFocus(Owner.LayoutType, canPlaceFixture: true);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			RegisterLayoutCheckCallback();
		}

		private void RemoveFixtureList(GridData gridData)
		{
			_tempRemoveFixtureList.Clear();
			foreach (MysekaiUniqueID fixtureUID in gridData.FixtureUIDList)
			{
				if (IsRemoveTarget(fixtureUID))
				{
					bool flag = _tempRemoveFixtureList.Add(fixtureUID);
				}
			}
			foreach (MysekaiUniqueID tempRemoveFixture in _tempRemoveFixtureList)
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tempRemoveFixture);
				if (fixture != null)
				{
					gridData.RemoveTileData(tempRemoveFixture, fixture.BoundingBox);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(fixture);
					Owner.View.RemoveFixture(tempRemoveFixture);
				}
			}
		}

		private bool IsRemoveTarget(MysekaiUniqueID uid)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
			if (fixture != null)
			{
				if (MysekaiFixtureUtility.IsFence(fixture.FixtureId))
				{
					return false;
				}
				if (MysekaiFixtureUtility.IsRoad(fixture.FixtureId))
				{
					return false;
				}
				return fixture.CanCleanUp();
			}
			return false;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			ResetSelectFixture();
			if (eventData.MasterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor_appearance)
			{
				ChangeFloorAppearance(eventData.FixtureId, eventData.TextureId);
				return;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(eventData.MasterFixture);
			if (masterSystemFixture == null || masterSystemFixture.MysekaiSystemFixtureType != global::Sekai.MysekaiSystemFixtureType.home)
			{
				await PutFixture(eventData, ct);
			}
			else
			{
				await OnReceiveHouseSelectorEvent(eventData, ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PutFixture(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken token)
		{
			FixtureController fixtureController = await CreateFixtureController(eventData, token);
			FixtureController fixtureController2 = fixtureController;
			if (fixtureController2 != null)
			{
				MysekaiLayoutType putLayoutType = MysekaiFixtureUtility.GetPutLayoutType(fixtureController2.FixtureId);
				Owner.ChangeLayoutType(putLayoutType);
				fixtureController.ForceSetRotate(MysekaiFixtureUtility.RotationToDirection(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model.Yaw));
				fixtureController.LayoutData.SetLayoutType(Owner.LayoutType);
				global::UnityEngine.Vector3 lookAtPosition;
				if (MysekaiTutorialManager.IsTutorial)
				{
					Owner.TutorialGuideController.SetupGuild(fixtureController.FixtureId, ignoreIfExists: true);
					SiteLayoutEditor owner = Owner;
					MysekaiSiteView view = owner.View;
					lookAtPosition = owner.TutorialGuideController.GetPutPosition(view.transform.position);
				}
				else
				{
					lookAtPosition = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.LockAt;
				}
				GridPosition placeableTile = GetPlaceableTile(GetCurrentLockAtGrid(lookAtPosition), fixtureController);
				bool flag = placeableTile == GridPosition.INVALID_VALUE;
				FixtureController fixtureController3 = fixtureController;
				if (flag)
				{
					CantPutFixture(fixtureController3);
					return;
				}
				fixtureController3.SetLocatedSiteType(Owner.Model.SiteType);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.AddSiteLayoutedData(fixtureController);
				fixtureController.SetGridPosition(placeableTile);
				EditTarget = new LayoutEditData(placeableTile, fixtureController.FixtureDirection, fixtureController);
				LayoutEditData editTarget = EditTarget;
				editTarget.SetPrePlacement(isPrePlacement: true);
				editTarget.SetCanReset(canReset: false);
				fixtureController.SetVisible(visible: true);
				fixtureController.PlayScaleAnimation();
				fixtureController.ShowPutEffect();
				SiteLayoutEditor owner2 = Owner;
				bool flag2 = SiteLayoutUtility.CanPutFloor(owner2.LayoutType, EditTarget.Fixture, owner2);
				bool canPut = flag2;
				SetFocus(Owner.LayoutType, flag2, fixtureController);
				if (MysekaiTutorialManager.IsTutorial)
				{
					await ShowTutorialGuide(fixtureController.FixtureId);
				}
				ApplyPlacementIfNeeded(EditTarget, canPut);
				if (Owner.TutorialGuideController.IsTutorialNavigation())
				{
					SiteLayoutEditor owner3 = Owner;
					MysekaiSiteView view2 = owner3.View;
					owner3.TutorialGuideController.PublishNavigation(view2.transform.position, fixtureController);
				}
				else
				{
					bool flag3 = MysekaiFixtureUtility.IsBlock(fixtureController.FixtureId);
					global::UnityEngine.Vector3 fieldPosition = fixtureController.LayoutData.GetFieldPosition();
					global::UnityEngine.Vector3 position = Owner.View.transform.position;
					global::UnityEngine.Vector3Int currentGridSize = fixtureController.LayoutData.GetCurrentGridSize();
					FocusOnLayoutEditEventData eventData2 = new FocusOnLayoutEditEventData(new global::UnityEngine.Vector3
					{
						x = fieldPosition.x + position.x,
						y = fieldPosition.y + position.y,
						z = fieldPosition.z + position.z
					}, new global::UnityEngine.Vector3
					{
						x = currentGridSize.x,
						y = currentGridSize.y,
						z = currentGridSize.z
					}, !flag3);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnLayoutEdit, eventData2);
				}
				bool isEnableDecideButton = Owner.TutorialGuideController.CanFinishTutorialGuide(fixtureController);
				FixtureController target = fixtureController;
				UpdateEditActionSelectorEventData eventData3 = new UpdateEditActionSelectorEventData(target, ActionSelectorVisibility.FromFixture(target, isEnableDecideButton, isEnableCancelButton: false), isUpdatePosition: true, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData3);
				LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Select);
				layoutEditEventData.SetUID(fixtureController.UId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
			}
			else
			{
				global::CP.LogUtility.LogError("家具を生成できなかったので配置できませんでした");
			}
		}

		private void ApplyPlacementIfNeeded(LayoutEditData editTarget, bool canPutInFloor)
		{
			if (editTarget != null && canPutInFloor && IsAllowedToApplyPlacementInTutorial(editTarget.Fixture))
			{
				editTarget.SetPrePlacement(isPrePlacement: false);
				UpdateTileData(editTarget);
				RegisterLayoutCheckCallback();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowTutorialGuide(int fixtureId)
		{
			await Owner.TutorialGuideController.ShowTutorialGuideFixture(fixtureId);
			if (!Owner.TutorialGuideController.IsTutorialGuid())
			{
				return;
			}
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			if (layerComponent != null)
			{
				global::Sekai.UI.CustomButton saveButton = layerComponent.SaveButton;
				if (saveButton != null)
				{
					saveButton.enabled = false;
				}
			}
		}

		public override void OnPushLayoutCheckButton()
		{
			ResetSelectFixture();
		}

		private GridPosition GetPlaceableTile(GridPosition gridPosition, FixtureController fixtureController)
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureController.FixtureId);
			bool flag = masterFixture == null || (uint)(masterFixture.FixturePutType + -1) > 1u;
			GridPosition gridPosition2;
			if (gridData.TileList.ContainsKey(gridPosition))
			{
				fixtureController.SetGridPosition(gridPosition);
				SiteLayoutEditor owner2 = Owner;
				if (SiteLayoutUtility.CanPutFloor(owner2.LayoutType, fixtureController, owner2))
				{
					gridPosition2 = gridPosition;
					return gridPosition2;
				}
			}
			int x = gridData.TileCount.x;
			int z = gridData.TileCount.z;
			if (flag)
			{
				if (((((z >= x) ? z : x) >= 30) ? 30 : ((z >= x) ? z : x)) >= 1)
				{
					int num = 0;
					while (true)
					{
						gridPosition2 = SearchSpiralOnPlane(gridData, gridPosition, num + 1, 0, fixtureController);
						if (gridPosition2 != GridPosition.INVALID_VALUE)
						{
							break;
						}
						if (((((z >= x) ? z : x) >= 30) ? 30 : ((z >= x) ? z : x)) != num + 1)
						{
							num++;
							continue;
						}
						gridPosition2 = GridPosition.INVALID_VALUE;
						break;
					}
				}
				else
				{
					gridPosition2 = GridPosition.INVALID_VALUE;
				}
			}
			else if (((((z >= x) ? z : x) >= 30) ? 30 : ((z >= x) ? z : x)) < 1)
			{
				gridPosition2 = GridPosition.INVALID_VALUE;
			}
			else
			{
				int num2 = 1;
				while (true)
				{
					int y = gridData.TileCount.y;
					if (((gridPosition.Y - num2) & ~((int)((uint)(gridPosition.Y - num2) >> 31 << 31) >> 31)) <= ((y + -1 >= num2 + gridPosition.Y) ? (num2 + gridPosition.Y) : (y + -1)))
					{
						int num3 = (gridPosition.Y - num2) & ~((int)((uint)(gridPosition.Y - num2) >> 31 << 31) >> 31);
						while (true)
						{
							gridPosition2 = SearchSpiralOnPlane(gridData, gridPosition, num2, num3, fixtureController);
							if (gridPosition2 != GridPosition.INVALID_VALUE)
							{
								break;
							}
							if (num3 >= ((y + -1 >= num2 + gridPosition.Y) ? (num2 + gridPosition.Y) : (y + -1)))
							{
								goto IL_0589;
							}
							num3++;
						}
						break;
					}
					IL_0589:
					if (num2 != ((((z >= x) ? z : x) >= 30) ? 30 : ((z >= x) ? z : x)))
					{
						num2++;
						continue;
					}
					gridPosition2 = GridPosition.INVALID_VALUE;
					break;
				}
			}
			return gridPosition2;
		}

		private GridPosition SearchSpiralOnPlane(GridData gridData, GridPosition center, int radius, int y, FixtureController fixtureController)
		{
			if (0 - radius <= radius)
			{
				int num = 0 - radius;
				GridPosition gridPosition = default;
				while (true)
				{
					gridPosition = new GridPosition(center.X + num, y, center.Z - radius);
					if (!TryPlaceAt(gridData, gridPosition, fixtureController))
					{
						if (num + 1 > radius)
						{
							break;
						}
						num++;
						continue;
					}
					return gridPosition;
				}
			}
			if (1 - radius <= radius)
			{
				int num2 = 1 - radius;
				GridPosition gridPosition2 = default;
				while (true)
				{
					gridPosition2 = new GridPosition(radius + center.X, y, center.Z + num2);
					if (!TryPlaceAt(gridData, gridPosition2, fixtureController))
					{
						if (num2 + 1 > radius)
						{
							break;
						}
						num2++;
						continue;
					}
					return gridPosition2;
				}
			}
			int num5;
			if (radius + -1 >= 0 - radius)
			{
				int num3 = radius + -1;
				GridPosition gridPosition3 = default;
				while (true)
				{
					gridPosition3 = new GridPosition(center.X + num3, y, center.Z + radius);
					if (!TryPlaceAt(gridData, gridPosition3, fixtureController))
					{
						if (num3 + -1 < 0 - radius)
						{
							break;
						}
						num3 += -1;
						continue;
					}
					return gridPosition3;
				}
				int num4 = radius + -1;
				GridPosition gridPosition4 = default;
				num5 = num4;
			}
			else
			{
				int num6 = radius + -1;
				GridPosition gridPosition4 = default;
				num5 = num6;
			}
			while (num5 > 0 - radius)
			{
				GridPosition gridPosition4 = new GridPosition(center.X - radius, y, center.Z + num5);
				if (!TryPlaceAt(gridData, gridPosition4, fixtureController))
				{
					num5 += -1;
					continue;
				}
				return gridPosition4;
			}
			return GridPosition.INVALID_VALUE;
		}

		private bool TryPlaceAt(GridData gridData, GridPosition pos, FixtureController fixtureController)
		{
			if (gridData.TileList.ContainsKey(pos))
			{
				fixtureController.SetGridPosition(pos);
				SiteLayoutEditor owner = Owner;
				return SiteLayoutUtility.CanPutFloor(owner.LayoutType, fixtureController, owner);
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnReceiveHouseSelectorEvent(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken token)
		{
			FixtureController currentHouse = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
			FixtureController fixtureController = currentHouse;
			if (fixtureController == null)
			{
				await PutFixture(eventData, token);
				return;
			}
			bool isWaitFocus = true;
			try
			{
				global::UnityEngine.Vector3 globalPosition = fixtureController.GlobalPosition;
				global::UnityEngine.Vector3Int currentGridSize = currentHouse.CurrentGridSize;
				FocusOnLayoutEditEventData eventData2 = new FocusOnLayoutEditEventData(onFocusCompleted: () =>
				{
					isWaitFocus = false;
				}, focusTargetPos: globalPosition, focusTargetSize: new global::UnityEngine.Vector3
				{
					x = currentGridSize.x,
					y = currentGridSize.y,
					z = currentGridSize.z
				});
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnLayoutEdit, eventData2);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			finally
			{
				isWaitFocus = false;
			}
			object obj = null;
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !isWaitFocus, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			}
			catch (global::System.Exception exception2)
			{
				try
				{
					global::CP.LogUtility.LogException(exception2);
				}
				catch (global::System.Exception ex)
				{
					if (!(ex is object))
					{
						throw ex;
					}
					obj = ex;
				}
			}
			await SwitchHouse(currentHouse, eventData);
			object obj2 = obj;
			if (obj2 != null)
			{
				if (obj2 is global::System.Exception)
				{
					global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(obj2 as global::System.Exception).Throw();
					/*Error near IL_052b: leave MoveNext - await not detected correctly*/;
				}
				throw (global::System.Exception)obj2;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SwitchHouse(FixtureController currentHouse, FixtureSelectorEventData eventData)
		{
			Owner.ChangeLayoutType(MysekaiLayoutType.floor);
			RemovePutData(new LayoutEditData(currentHouse.GetGridPosition(), currentHouse.FixtureDirection, currentHouse));
			SiteLayoutEditor owner = Owner;
			MysekaiSiteView view = owner.View;
			int fixtureId = eventData.FixtureId;
			FixtureController fixtureController = await view.UpdateFixture(currentHouse, fixtureId, eventData.TextureId, Owner.LayoutType, default, false);
			EditTarget = new LayoutEditData(fixtureController.GetGridPosition(), fixtureController.FixtureDirection, fixtureController);
			SiteLayoutEditor owner2 = Owner;
			if (!SiteLayoutUtility.CanPutFloor(owner2.LayoutType, fixtureController, owner2))
			{
				GridPosition placeableTile = GetPlaceableTile(EditTarget.Fixture.GetGridPosition(), fixtureController);
				if (placeableTile == GridPosition.INVALID_VALUE)
				{
					CantPutFixture(fixtureController);
					SiteLayoutEditor owner3 = Owner;
					FixtureController fixtureController2 = await owner3.View.UpdateFixture(currentHouse, currentHouse.FixtureId, currentHouse.ColorId, Owner.LayoutType, default, putEffect: false);
					EditTarget = new LayoutEditData(currentHouse.GetGridPosition(), currentHouse.FixtureDirection, currentHouse);
					UpdateTileData(EditTarget);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, new UpdateFixtureEventData(fixtureController2.FixtureId, fixtureController2.ColorId));
					return;
				}
				EditTarget = new LayoutEditData(placeableTile, fixtureController.FixtureDirection, fixtureController);
			}
			Owner.View.ShowPutEffect(fixtureController);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, new UpdateFixtureEventData(fixtureController.FixtureId, fixtureController.ColorId));
			SetFocus(Owner.LayoutType, canPlaceFixture: true, fixtureController);
			UpdateTileData(EditTarget);
			RegisterLayoutCheckCallback();
			UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(fixtureController, ActionSelectorVisibility.FromFixture(fixtureController, isEnableDecideButton: true, isEnableCancelButton: false), isUpdatePosition: true, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
			LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Select);
			layoutEditEventData.SetUID(fixtureController.UId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
		}

		private void ChangeFloorAppearance(int fixtureId, int textureId)
		{
			Owner.Model.SetSurfaceAppearanceFloorId(fixtureId, textureId);
			Owner.View.Room.ChangeFloorAppearance(fixtureId, textureId);
			RegisterLayoutCheckCallback();
		}

		private void ResetSelectFixture()
		{
			Reset(EditTarget);
			UnSelectFixture();
			_lastTouchFixture = null;
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Show);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureController(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken token)
		{
			FixtureSelectorEventData fixtureSelectorEventData = eventData;
			FixtureController result;
			if (fixtureSelectorEventData.MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.custom)
			{
				if (!fixtureSelectorEventData.IsCanvas())
				{
					global::Sekai.MysekaiCustomFixtureType mysekaiCustomFixtureType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCustomFixture x) =>
					{
						FixtureSelectorEventData fixtureSelectorEventData12 = eventData;
						return x.mysekaiFixtureId == fixtureSelectorEventData12.FixtureId;
					}).MysekaiCustomFixtureType;
					if ((uint)(mysekaiCustomFixtureType + -3) >= 2u)
					{
						switch (mysekaiCustomFixtureType)
						{
						case global::Sekai.MysekaiCustomFixtureType.photo_frame:
						{
							SiteLayoutEditor owner4 = Owner;
							FixtureSelectorEventData fixtureSelectorEventData6 = eventData;
							MysekaiSiteView view3 = owner4.View;
							int fixtureId3 = fixtureSelectorEventData6.FixtureId;
							FixtureSelectorEventData fixtureSelectorEventData7 = eventData;
							result = await view3.CreateCustomizedPhotoFixture(fixtureId3, fixtureSelectorEventData7.CustomFixtureId, fixtureSelectorEventData7.PhotoImagePath, fixtureSelectorEventData7.PhotoSeq, fixtureSelectorEventData7.PhotoFlameID, Owner.LayoutType, token);
							break;
						}
						default:
						{
							SiteLayoutEditor owner2 = Owner;
							FixtureSelectorEventData fixtureSelectorEventData4 = eventData;
							MysekaiSiteView view2 = owner2.View;
							int fixtureId2 = fixtureSelectorEventData4.FixtureId;
							FixtureSelectorEventData fixtureSelectorEventData5 = eventData;
							SiteLayoutEditor owner3 = Owner;
							result = await view2.CreateCustomizedFixture(resourceId: fixtureSelectorEventData5.ResourceId, customFixtureId: fixtureSelectorEventData5.CustomFixtureId, token: token, attachFixtureAngle: fixtureSelectorEventData5.AttachFixtureAngle, fixtureId: fixtureId2, layoutType: owner3.LayoutType);
							break;
						}
						case global::Sekai.MysekaiCustomFixtureType.music_record_jacket:
						{
							SiteLayoutEditor owner = Owner;
							FixtureSelectorEventData fixtureSelectorEventData2 = eventData;
							MysekaiSiteView view = owner.View;
							int resourceId = fixtureSelectorEventData2.ResourceId;
							int fixtureId = fixtureSelectorEventData2.FixtureId;
							FixtureSelectorEventData fixtureSelectorEventData3 = eventData;
							result = await view.CreateCustomizedMusicRecordFixture(resourceId, fixtureId, fixtureSelectorEventData3.CustomFixtureId, fixtureSelectorEventData3.musicAssetVariantId, Owner.LayoutType, token);
							break;
						}
						}
					}
					else
					{
						FixtureSelectorEventData fixtureSelectorEventData8 = eventData;
						FixtureSelectorEventData.CustomHonorFixtureEventData customHonorEventData = fixtureSelectorEventData8.CustomHonorEventData;
						if (customHonorEventData.IsBondsHonor)
						{
							result = await Owner.View.CreateCustomizedBondsHonorFixture(resourceId: fixtureSelectorEventData8.ResourceId, customFixtureId: fixtureSelectorEventData8.CustomFixtureId, level: customHonorEventData.Level, wordID: customHonorEventData.WordID, honorViewType: customHonorEventData.HonorViewType, fixtureID: fixtureSelectorEventData8.FixtureId, layoutType: Owner.LayoutType, token: token);
						}
						else
						{
							MysekaiSiteView view4 = Owner.View;
							int resourceId2 = fixtureSelectorEventData8.ResourceId;
							int customFixtureId = fixtureSelectorEventData8.CustomFixtureId;
							int level = customHonorEventData.Level;
							int missionProgress = customHonorEventData.MissionProgress;
							int fixtureId4 = fixtureSelectorEventData8.FixtureId;
							SiteLayoutEditor owner5 = Owner;
							FixtureSelectorEventData.CustomHonorFixtureEventData customHonorEventData2 = eventData.CustomHonorEventData;
							if (view4 is null)
							{
								throw new global::System.NullReferenceException();
							}
							result = await view4.CreateCustomizedHonorFixture(customFixtureId, resourceId2, level, missionProgress, fixtureId4, owner5.LayoutType, token, customHonorEventData2.HonorBackgroundId, customHonorEventData2.HonorWordId);
						}
					}
					return result;
				}
				fixtureSelectorEventData = eventData;
			}
			if (fixtureSelectorEventData.MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(eventData.FixtureId);
				SiteLayoutEditor owner6 = Owner;
				FixtureSelectorEventData fixtureSelectorEventData9 = eventData;
				string assetbundleName = masterFixture.assetbundleName;
				MysekaiSiteView view5 = owner6.View;
				int fixtureId5 = fixtureSelectorEventData9.FixtureId;
				FixtureSelectorEventData fixtureSelectorEventData10 = eventData;
				result = await view5.CreateCanvasFixture(colorId: fixtureSelectorEventData10.TextureId, fixtureId: fixtureId5, cardId: fixtureSelectorEventData10.CardID, assetBundleName: assetbundleName, layoutType: Owner.LayoutType, isTraining: fixtureSelectorEventData10.IsTraining, token: token);
			}
			else
			{
				MysekaiSiteView view6 = Owner.View;
				int fixtureId6 = fixtureSelectorEventData.FixtureId;
				FixtureSelectorEventData fixtureSelectorEventData11 = eventData;
				result = await view6.CreateFixture(fixtureId6, fixtureSelectorEventData11.TextureId, Owner.LayoutType, token);
			}
			return result;
		}

		protected override void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			InputState state = eventData.State;
			if (state == InputState.BEGAN)
			{
				if (EditTarget != null)
				{
					return;
				}
				FixtureController touchedFixture = GetTouchedFixture(ray);
				if (touchedFixture != null)
				{
					_lastTouchFixture = touchedFixture;
					SiteLayoutUtility.ShowLongTouchGauge(eventData.Position, touchedFixture);
				}
				state = eventData.State;
			}
			if (state == InputState.END)
			{
				SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			}
		}

		protected override void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			if (eventData.State == InputState.BEGAN && EditTarget == null)
			{
				SelectFixtureIfNeeded(ray);
				SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			}
		}

		protected override void OnReceiveDuoTapEventData(GestureEventData eventData)
		{
			if (eventData.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			}
		}

		protected override void OnDragStart(global::UnityEngine.Ray ray)
		{
			SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			if (EditTarget == null || !CanMoveFixture(ray))
			{
				return;
			}
			GridPosition selectTile = GetSelectTile(ray);
			if (!(selectTile == GridPosition.INVALID_VALUE))
			{
				LockCamera(isLock: true);
				LayoutEditData editTarget = EditTarget;
				_dragStart = selectTile;
				editTarget.Fixture.SetLongPressHighlight(on: true);
				_prevGridPositionForDrag = EditTarget.Fixture.Center;
				LayoutEditEventData eventData = new LayoutEditEventData(EditActionType.Select);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData);
				if (Owner.TutorialGuideController.IsTutorialGuide())
				{
					MysekaiTutorialUtility.HideFingerNavigation();
				}
			}
		}

		private bool CanMoveFixture(global::UnityEngine.Ray ray)
		{
			FixtureController touchedFixtureController = GetTouchedFixture(ray);
			if (global::CP.GameObjectUtility.IsNull(touchedFixtureController))
			{
				return false;
			}
			LayoutEditData editTarget = EditTarget;
			if (editTarget.Fixture != touchedFixtureController)
			{
				return editTarget.GetStackedFixtures().Any((LayoutEditData data) => data.Fixture == touchedFixtureController);
			}
			return true;
		}

		protected override void OnDrag(global::UnityEngine.Ray ray, GestureEventData data)
		{
			if (EditTarget != null && !(_dragStart == GridPosition.INVALID_VALUE))
			{
				GridPosition selectTile = GetSelectTile(ray);
				if (!(selectTile == GridPosition.INVALID_VALUE))
				{
					GridPosition gridPosition = EditTarget.Fixture.GetGridPosition();
					UpdateEditTargetPosition(selectTile);
					GridPosition currentMoveValue = EditTarget.Fixture.GetGridPosition() - gridPosition;
					PlayDragSE(selectTile, data);
					UpdateEditTargetStackFixture(currentMoveValue);
					SiteLayoutEditor owner = Owner;
					bool canPlaceFixture = SiteLayoutUtility.CanPutFloor(owner.LayoutType, EditTarget.Fixture, owner);
					SiteLayoutEditor owner2 = Owner;
					SetFocus(fixture: EditTarget.Fixture, layoutType: owner2.LayoutType, canPlaceFixture: canPlaceFixture);
					LayoutEditEventData eventData = new LayoutEditEventData(EditActionType.Move);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData);
				}
			}
		}

		private void UpdateEditTargetPosition(GridPosition targetGrid)
		{
			FixtureController fixture = EditTarget.Fixture;
			FixtureLayoutData layoutData = fixture.LayoutData;
			GridPosition gridPosition = ClampPosition(targetGrid, fixture, layoutData);
			fixture.SetGridPosition(gridPosition);
			GridPosition gridPosition2 = AdjustSelectTileHeight(layoutData.Min, fixture);
			GridPosition gridPosition3 = default;
			fixture.SetGridPosition(new GridPosition(gridPosition.X, gridPosition2.Y, gridPosition.Z));
			MysekaiFixtureUtility.AdjustStackPosition(Owner.Model.SiteType, Owner.LayoutType, fixture);
		}

		private void UpdateEditRotateTargetPosition(GridPosition targetGrid)
		{
			FixtureController fixture = EditTarget.Fixture;
			FixtureLayoutData layoutData = fixture.LayoutData;
			GridPosition gridPosition = ClampPosition(targetGrid, fixture, layoutData);
			fixture.SetGridPosition(gridPosition);
			GridPosition gridPosition2 = AdjustSelectTileHeight(layoutData.Min, fixture);
			GridPosition gridPosition3 = default;
			fixture.SetGridPosition(new GridPosition(gridPosition.X, gridPosition2.Y, gridPosition.Z));
			MysekaiFixtureUtility.AdjustStackPosition(Owner.Model.SiteType, Owner.LayoutType, fixture);
			UpdateStackedFixturesPositions(gridPosition - targetGrid);
		}

		private GridPosition ClampPosition(GridPosition target, FixtureController fixture, FixtureLayoutData layoutData)
		{
			GridPosition center = fixture.Center;
			GridPosition gridPosition = layoutData.Max - center;
			GridPosition gridPosition2 = center - layoutData.Min;
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			sbyte x = gridData.GridBound.Min.X;
			sbyte x2 = gridData.GridBound.Max.X;
			sbyte z = gridData.GridBound.Max.Z;
			sbyte z2 = gridData.GridBound.Min.Z;
			GridPosition result = default;
			result = new GridPosition((target.X < x + gridPosition2.X) ? (x + gridPosition2.X) : ((target.X <= x2 - gridPosition.X) ? target.X : (x2 - gridPosition.X)), target.Y, (target.Z < z2 + gridPosition2.Z) ? (z2 + gridPosition2.Z) : ((target.Z <= z - gridPosition.Z) ? target.Z : (z - gridPosition.Z)));
			return result;
		}

		private void UpdateStackedFixturesPositions(GridPosition offset)
		{
			foreach (LayoutEditData stackedFixture in EditTarget.GetStackedFixtures())
			{
				FixtureController fixture = stackedFixture.Fixture;
				fixture.SetGridPosition(fixture.GetGridPosition() + offset);
			}
		}

		private void PlayDragSE(GridPosition targetGrid, GestureEventData data)
		{
			GridPosition gridPosition = targetGrid - _prevGridPositionForDrag;
			if ((ulong)(byte)gridPosition.X << 8 != 0L || (ulong)(byte)gridPosition.Z << 24 != 0L)
			{
				if (data == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot((!(global::System.Math.Abs(data.DeltaVector2.x) > global::System.Math.Abs(data.DeltaVector2.y))) ? "se_furniture_move_vertical" : "se_furniture_move_beside");
				_prevGridPositionForDrag = targetGrid;
			}
		}

		private void UpdateEditTargetStackFixture(GridPosition currentMoveValue)
		{
			foreach (LayoutEditData stackedFixture in EditTarget.GetStackedFixtures())
			{
				FixtureController fixture = stackedFixture.Fixture;
				fixture.SetGridPosition(fixture.GetGridPosition() + currentMoveValue);
				MysekaiFixtureUtility.AdjustStackPosition(fixture);
			}
		}

		protected override void OnDragEnd(global::UnityEngine.Ray ray)
		{
			UpdateActionSelector(isUpdatePosition: true);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock)
			{
				if (MysekaiTutorialManager.IsTutorial)
				{
					OnDragEndCaseTutorial();
				}
				else
				{
					OnDragEndCaseNormal();
				}
			}
		}

		private void OnDragEndCaseTutorial()
		{
			GridPosition iNVALID_VALUE = GridPosition.INVALID_VALUE;
			SiteLayoutEditor owner = Owner;
			_dragStart = iNVALID_VALUE;
			TutorialGuideController tutorialGuideController = owner.TutorialGuideController;
			if (tutorialGuideController.IsTutorialNavigation())
			{
				if (tutorialGuideController.IsNotAnimation())
				{
					LockCamera(isLock: false);
				}
				else if (!tutorialGuideController.CanFinishTutorialGuide(EditTarget.Fixture))
				{
					Reset(EditTarget);
					SiteLayoutEditor owner2 = Owner;
					SetFocus(fixture: EditTarget.Fixture, layoutType: owner2.LayoutType, canPlaceFixture: true);
					UpdateActionSelector(isUpdatePosition: true);
				}
			}
			else
			{
				LockCamera(isLock: false);
			}
			if (Owner.TutorialGuideController.IsTutorialGuid())
			{
				ShowTapNavigationDecideButton();
			}
		}

		private void OnDragEndCaseNormal()
		{
			LockCamera(isLock: false);
			_dragStart = GridPosition.INVALID_VALUE;
		}

		private void UpdateActionSelector(bool isUpdatePosition)
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				SiteLayoutEditor owner = Owner;
				bool isEnableDecide;
				if (SiteLayoutUtility.CanPutFloor(owner.LayoutType, editTarget.Fixture, owner))
				{
					SiteLayoutEditor owner2 = Owner;
					LayoutEditData editTarget2 = EditTarget;
					isEnableDecide = owner2.TutorialGuideController.CanFinishTutorialGuide(editTarget2.Fixture);
				}
				else
				{
					isEnableDecide = false;
				}
				bool flag = Owner.TutorialGuideController.IsTutorialGuid();
				LayoutEditData editTarget3 = EditTarget;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(visibility: CalculateActionSelectorVisibility(isEnableCancel: !flag && editTarget3.CanReset, fixture: editTarget3.Fixture, isEnableDecide: isEnableDecide), target: EditTarget.Fixture, isUpdatePosition: isUpdatePosition, contentListSetType: UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			}
		}

		private ActionSelectorVisibility CalculateActionSelectorVisibility(FixtureController fixture, bool isEnableDecide, bool isEnableCancel)
		{
			bool flag = fixture.CanCleanUp();
			bool flag2 = fixture.CanRotation();
			bool isEnableDeleteButton;
			bool isEnableRotation;
			if (!flag && !flag2)
			{
				flag = false;
				flag2 = false;
				isEnableDeleteButton = false;
				isEnableRotation = false;
			}
			else
			{
				SiteLayoutEditor owner = Owner;
				bool flag3 = SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(fixture, owner.LayoutType, owner.Model);
				bool num = flag && !flag3;
				isEnableRotation = flag2 && !flag3;
				isEnableDeleteButton = num;
			}
			ActionSelectorVisibility actionSelectorVisibility = default;
			return new ActionSelectorVisibility(isShowSelector: true, flag, flag2, isEnableDeleteButton, isEnableRotation, isEnableDecide, isEnableCancel);
		}

		private bool IsEnableDecideButton()
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				if (global::CP.GameObjectUtility.IsNull(editTarget.Fixture))
				{
					return false;
				}
				SiteLayoutEditor owner = Owner;
				LayoutEditData editTarget2 = EditTarget;
				if (!owner.TutorialGuideController.CanFinishTutorialGuide(editTarget2.Fixture))
				{
					return false;
				}
				SiteLayoutEditor owner2 = Owner;
				return SiteLayoutUtility.CanPutFloor(owner2.LayoutType, EditTarget.Fixture, owner2);
			}
			return false;
		}

		private void ShowTapNavigationDecideButton()
		{
			if (IsEnableDecideButton())
			{
				global::Sekai.UI.CustomButton decideButton = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode).DecideButton;
				global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
				MysekaiUtility.EnableGestureLayer(isEnable: false);
				HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::UnityEngine.Vector3 fieldPosition = EditTarget.Fixture.LayoutData.GetFieldPosition();
				global::UnityEngine.Vector3 position = Owner.View.transform.position;
				global::UnityEngine.Vector3Int currentGridSize = EditTarget.Fixture.LayoutData.GetCurrentGridSize();
				FocusOnLayoutEditEventData eventData = new FocusOnLayoutEditEventData(onFocusCompleted: () =>
				{
					global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
					MysekaiUtility.EnableGestureLayer(isEnable: true);
					UpdateActionSelector(isUpdatePosition: true);
					SiteLayoutEditor owner = Owner;
					global::Sekai.UI.CustomButton customButton = decideButton;
					owner.TutorialGuideController.ShowUITapNavigate(customButton.gameObject, decideButton);
				}, focusTargetPos: new global::UnityEngine.Vector3
				{
					x = fieldPosition.x + position.x,
					y = fieldPosition.y + position.y,
					z = fieldPosition.z + position.z
				}, focusTargetSize: new global::UnityEngine.Vector3
				{
					x = currentGridSize.x,
					y = currentGridSize.y,
					z = currentGridSize.z
				}, isZoomSupport: false);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnLayoutEdit, eventData);
				MysekaiTutorialUtility.HideAllEditNavigation();
			}
		}

		private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, setType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		private void Reset(LayoutEditData target)
		{
			if (target == null)
			{
				return;
			}
			if (target.IsPrePlacement)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(target.Fixture);
				SiteLayoutEditor owner = Owner;
				FixtureController fixture = target.Fixture;
				owner.View.RemoveFixture(fixture.UId);
				SetFocus(Owner.LayoutType, canPlaceFixture: true);
				return;
			}
			target.Fixture.ForceSetRotate(target.StartDirection);
			target.Fixture.SetGridPosition(target.StartPosition);
			MysekaiFixtureUtility.AdjustStackPosition(Owner.Model.SiteType, Owner.LayoutType, target.Fixture);
			foreach (LayoutEditData stackedFixture in target.GetStackedFixtures())
			{
				Reset(stackedFixture);
			}
		}

		private void RemovePutData(LayoutEditData target)
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			FixtureController fixture = target.Fixture;
			if (global::CP.GameObjectUtility.IsNull(fixture) || !gridData.FixtureUIDList.Contains(fixture.UId))
			{
				return;
			}
			SiteLayoutEditor owner2 = Owner;
			owner2.Model.RemoveTileData(owner2.LayoutType, fixture.UId);
			foreach (LayoutEditData stackedFixture in target.GetStackedFixtures())
			{
				RemovePutData(stackedFixture);
			}
		}

		private void UpdateTileData(LayoutEditData target)
		{
			SiteLayoutEditor owner = Owner;
			FixtureController fixture = target.Fixture;
			owner.Model.AddTileData(owner.LayoutType, fixture.FixtureId, fixture.UId, fixture.LayoutData, fixture.GetAddUsingGridBoundList());
			foreach (LayoutEditData stackedFixture in target.GetStackedFixtures())
			{
				UpdateTileData(stackedFixture);
			}
		}

		protected override void OnReceivePinchInOutEventData(GestureEventData data)
		{
			if (data.State == InputState.END)
			{
				UpdateActionSelector(isUpdatePosition: true);
				return;
			}
			SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Hide);
		}

		protected override void OnReceiveDuoDragEventData(GestureEventData data)
		{
			if (data.State == InputState.END)
			{
				UpdateActionSelector(isUpdatePosition: true);
				return;
			}
			SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Hide);
		}
	}
}
