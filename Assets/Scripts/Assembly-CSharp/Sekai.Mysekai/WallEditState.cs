using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class WallEditState : LayoutEditorStateBase, global::Sekai.FSM.IState
	{
		private Wall _target;

		private GridPosition _dragStart = GridPosition.INVALID_VALUE;

		private FixtureController _lastTouchFixture;

		protected GridPosition prevGridPositionForDrag = GridPosition.Zero;

		private GridPosition _adjustGridPosition = GridPosition.Zero;

		private MysekaiEventAction _eventAction;

		public WallEditState(SiteLayoutEditor controller)
			: base(controller)
		{
			global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> func = OnChangeTargetWall;
			MysekaiEventAction mysekaiEventAction = default;
			_eventAction = new MysekaiEventAction(MysekaiEventType.ChangeTargetWall, func);
		}

		public void OnEnter()
		{
			Owner.ChangeLayoutType(MysekaiLayoutType.wall_back);
			ChangeEditLayoutEventData eventData = new ChangeEditLayoutEventData(MysekaiLayoutType.wall_back);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeLayoutType, eventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(_eventAction.EventType, _eventAction.Function);
			SetFocus(MysekaiLayoutType.wall, canPlaceFixture: true);
			Owner.View.Room.HideEntrance();
		}

		public void OnExit()
		{
			SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
			ResetSelectFixture();
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Show);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(_eventAction.EventType, _eventAction.Function);
			GridPosition zero = GridPosition.Zero;
			SiteLayoutEditor owner = Owner;
			_adjustGridPosition = zero;
			owner.View.ShowFixtureAll();
			Owner.View.Room.ShowDoor();
			Owner.View.Room.ShowEntrance();
		}

		public void OnUpdate()
		{
		}

		public override void Initialize()
		{
			ResetSelectFixture();
			SetFocus(Owner.LayoutType, canPlaceFixture: true);
		}

		protected override void SetupEditAction()
		{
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
					if (component == null)
					{
						continue;
					}
					fixtureController = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(component.UniqueId);
					if (fixtureController == null)
					{
						continue;
					}
					LayoutEditData editTarget = EditTarget;
					if ((editTarget == null || editTarget.Fixture == fixtureController) && fixtureController.GetSettableLayoutType() == global::Sekai.MysekaiSettableLayoutType.wall)
					{
						MysekaiLayoutType placedLayoutType = Owner.Model.GetPlacedLayoutType(fixtureController.UId);
						if (BitUtility.HasFlag(placedLayoutType, MysekaiLayoutType.none) || BitUtility.HasAnyFlag(placedLayoutType, Owner.LayoutType))
						{
							break;
						}
					}
				}
			}
			return fixtureController;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			ResetSelectFixture();
			if (eventData.MasterFixture.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.wall_appearance)
			{
				await ChangeWallAppearance(eventData.FixtureId, eventData.TextureId, ct);
			}
			else
			{
				await PutFixture(eventData, ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PutFixture(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct)
		{
			FixtureController fixtureController = await CreateFixtureController(eventData, ct);
			if (fixtureController == null)
			{
				global::CP.LogUtility.LogError("家具を生成できなかったので配置できませんでした");
				return;
			}
			fixtureController.LayoutData.SetLayoutType(Owner.LayoutType);
			fixtureController.ForceSetRotate(SiteLayoutUtility.GetDirectionFromLayerType(Owner.LayoutType));
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			MysekaiSiteView siteView = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView;
			global::UnityEngine.Vector3 lockAt = fieldCamera.LockAt;
			global::UnityEngine.Vector3 position = siteView.transform.position;
			GridPosition placeableTile = GetPlaceableTile(FieldUtility.ConvertPositionToWallPosition(position: new FieldPosition(new global::UnityEngine.Vector3
			{
				x = lockAt.x - position.x,
				y = lockAt.y - position.y,
				z = lockAt.z - position.z
			}).ToGridPosition(), wallType: Owner.LayoutType), fixtureController);
			if (placeableTile == GridPosition.INVALID_VALUE)
			{
				CantPutFixture(fixtureController);
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
			fixtureController.SetLocatedSiteType(Owner.Model.SiteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.AddSiteLayoutedData(fixtureController);
			SiteLayoutEditor owner = Owner;
			fixtureController.SetGridPosition(FieldUtility.ConvertWallPositionToPosition(owner.LayoutType, placeableTile, owner.Model.SiteId));
			EditTarget = new LayoutEditData(fixtureController.GetGridPosition(), fixtureController.FixtureDirection, fixtureController);
			EditTarget.SetPrePlacement(isPrePlacement: true);
			EditTarget.SetCanReset(canReset: false);
			fixtureController.SetVisible(visible: true);
			fixtureController.PlayScaleAnimation();
			SetFocus(Owner.LayoutType, canPlaceFixture: true, fixtureController);
			EditTarget.SetPrePlacement(isPrePlacement: false);
			fixtureController.LayoutData.SetLayoutType(Owner.LayoutType);
			SiteLayoutEditor owner2 = Owner;
			owner2.Model.AddTileData(owner2.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
			RegisterLayoutCheckCallback();
			LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Select);
			layoutEditEventData.SetUID(fixtureController.UId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
			UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(fixtureController, ActionSelectorVisibility.FromFixture(fixtureController, isEnableDecideButton: true, isEnableCancelButton: false), isUpdatePosition: true, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
			fixtureController.ShowPutEffect();
		}

		public override void OnPushLayoutCheckButton()
		{
			ResetSelectFixture();
		}

		public override void OnClickCancelButton()
		{
			ResetSelectFixture();
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Show);
		}

		private void ResetSelectFixture()
		{
			Reset(EditTarget);
			UnSelectFixture();
			_lastTouchFixture = null;
			SetFocus(Owner.LayoutType);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Show);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangeWallAppearance(int fixtureId, int textureId, global::System.Threading.CancellationToken ct)
		{
			Owner.Model.SetSurfaceAppearanceWallId(fixtureId, textureId);
			Owner.View.Room.ChangeWallAppearance(fixtureId, textureId);
			await Owner.View.Room.ChangeDoor(fixtureId, textureId);
			RegisterLayoutCheckCallback();
		}

		private GridPosition GetPlaceableTile(GridPosition gridPosition, FixtureController fixtureController)
		{
			SiteLayoutEditor owner = Owner;
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition> enumerator = (from key in owner.Model.GetGridData(owner.LayoutType).TileList.GetTilesOnWallAsList()
				orderby (key - gridPosition).Magnitude
				select key).GetEnumerator();
			GridPosition gridPosition2;
			global::System.Exception ex2;
			int num;
			try
			{
				while (enumerator.MoveNext())
				{
					gridPosition2 = enumerator.Current;
					SiteLayoutEditor owner2 = Owner;
					fixtureController.SetGridPosition(FieldUtility.ConvertWallPositionToPosition(owner2.LayoutType, gridPosition2, owner2.Model.SiteId));
					SiteLayoutEditor owner3 = Owner;
					if (SiteLayoutUtility.CanPutWall(owner3.LayoutType, fixtureController, owner3))
					{
						goto IL_01c6;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					gridPosition2 = default;
					num = 0;
					enumerator.Dispose();
					goto IL_026a;
				}
				gridPosition2 = default;
				num = 0;
				goto IL_026a;
			}
			if (enumerator != null)
			{
				gridPosition2 = default;
				num = 5;
				ex2 = null;
				enumerator.Dispose();
				goto IL_026a;
			}
			gridPosition2 = default;
			num = 5;
			ex2 = null;
			goto IL_026a;
			IL_01c6:
			if (enumerator != null)
			{
				ex2 = null;
				num = 4;
				enumerator.Dispose();
			}
			else
			{
				ex2 = null;
				num = 4;
			}
			IL_026a:
			if (ex2 == null)
			{
				if (num == 5)
				{
					gridPosition2 = GridPosition.INVALID_VALUE;
				}
				return gridPosition2;
			}
			throw ex2;
		}

		private GridPosition GetSelectTile(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			foreach (global::UnityEngine.RaycastHit item in list)
			{
				Wall componentInParent = item.collider.gameObject.GetComponentInParent<Wall>();
				if (componentInParent != null)
				{
					SiteLayoutEditor owner = Owner;
					if (componentInParent.WallType == owner.LayoutType)
					{
						GridPosition position = FieldPosition.FromRaycastHit(ownerPosition: owner.View.transform.position, hit: item).ToGridPosition();
						SiteLayoutEditor owner2 = Owner;
						return FieldUtility.AdjustWallPosition(owner2.LayoutType, position, owner2.Model.SiteId);
					}
				}
			}
			return GridPosition.INVALID_VALUE;
		}

		public override void SelectFixture(FixtureController fixtureController)
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget == null || editTarget.Fixture != fixtureController)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_furniture");
				UnSelectFixture();
				EditTarget = new LayoutEditData(fixtureController.GetGridPosition(), fixtureController.FixtureDirection, fixtureController);
				LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Select);
				layoutEditEventData.SetUID(fixtureController.UId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
				SetFocus(Owner.LayoutType, canPlaceFixture: true, fixtureController);
				EditTarget.Fixture.PlayScaleAnimation();
				EditTarget.Fixture.PlayPutSound();
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(fixtureController, ActionSelectorVisibility.FromFixture(fixtureController, isEnableDecideButton: true, isEnableCancelButton: false), isUpdatePosition: true, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureController(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			FixtureSelectorEventData fixtureSelectorEventData = eventData;
			FixtureController result;
			if (fixtureSelectorEventData.MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.custom)
			{
				if (!fixtureSelectorEventData.IsCanvas())
				{
					global::Sekai.MysekaiCustomFixtureType mysekaiCustomFixtureType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCustomFixture x) =>
					{
						FixtureSelectorEventData fixtureSelectorEventData10 = eventData;
						return x.mysekaiFixtureId == fixtureSelectorEventData10.FixtureId;
					}).MysekaiCustomFixtureType;
					if ((uint)(mysekaiCustomFixtureType + -3) < 2u)
					{
						FixtureSelectorEventData fixtureSelectorEventData2 = eventData;
						FixtureSelectorEventData.CustomHonorFixtureEventData customHonorEventData = fixtureSelectorEventData2.CustomHonorEventData;
						if (customHonorEventData.IsBondsHonor)
						{
							result = await Owner.View.CreateCustomizedBondsHonorFixture(resourceId: fixtureSelectorEventData2.ResourceId, customFixtureId: fixtureSelectorEventData2.CustomFixtureId, level: customHonorEventData.Level, wordID: customHonorEventData.WordID, honorViewType: customHonorEventData.HonorViewType, fixtureID: fixtureSelectorEventData2.FixtureId, layoutType: Owner.LayoutType, token: token);
						}
						else
						{
							MysekaiSiteView view = Owner.View;
							int resourceId = fixtureSelectorEventData2.ResourceId;
							int customFixtureId = fixtureSelectorEventData2.CustomFixtureId;
							int level = customHonorEventData.Level;
							int missionProgress = customHonorEventData.MissionProgress;
							int fixtureId = fixtureSelectorEventData2.FixtureId;
							SiteLayoutEditor owner = Owner;
							FixtureSelectorEventData.CustomHonorFixtureEventData customHonorEventData2 = eventData.CustomHonorEventData;
							if (view is null)
							{
								throw new global::System.NullReferenceException();
							}
							result = await view.CreateCustomizedHonorFixture(customFixtureId, resourceId, level, missionProgress, fixtureId, owner.LayoutType, token, customHonorEventData2.HonorBackgroundId, customHonorEventData2.HonorWordId);
						}
					}
					else if (mysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.music_record_jacket)
					{
						SiteLayoutEditor owner2 = Owner;
						FixtureSelectorEventData fixtureSelectorEventData3 = eventData;
						MysekaiSiteView view2 = owner2.View;
						int resourceId2 = fixtureSelectorEventData3.ResourceId;
						int fixtureId2 = fixtureSelectorEventData3.FixtureId;
						FixtureSelectorEventData fixtureSelectorEventData4 = eventData;
						result = await view2.CreateCustomizedMusicRecordFixture(resourceId2, fixtureId2, fixtureSelectorEventData4.CustomFixtureId, fixtureSelectorEventData4.musicAssetVariantId, Owner.LayoutType, token);
					}
					else
					{
						SiteLayoutEditor owner3 = Owner;
						FixtureSelectorEventData fixtureSelectorEventData5 = eventData;
						MysekaiSiteView view3 = owner3.View;
						int fixtureId3 = fixtureSelectorEventData5.FixtureId;
						FixtureSelectorEventData fixtureSelectorEventData6 = eventData;
						result = await view3.CreateCustomizedFixture(fixtureId3, fixtureSelectorEventData6.ResourceId, fixtureSelectorEventData6.CustomFixtureId, Owner.LayoutType, 0, token);
					}
					return result;
				}
				fixtureSelectorEventData = eventData;
			}
			if (fixtureSelectorEventData.MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
			{
				string assetBundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(eventData.FixtureId)?.assetbundleName;
				SiteLayoutEditor owner4 = Owner;
				FixtureSelectorEventData fixtureSelectorEventData7 = eventData;
				MysekaiSiteView view4 = owner4.View;
				int fixtureId4 = fixtureSelectorEventData7.FixtureId;
				FixtureSelectorEventData fixtureSelectorEventData8 = eventData;
				result = await view4.CreateCanvasFixture(colorId: fixtureSelectorEventData8.TextureId, fixtureId: fixtureId4, cardId: fixtureSelectorEventData8.CardID, assetBundleName: assetBundleName, layoutType: Owner.LayoutType, isTraining: fixtureSelectorEventData8.IsTraining, token: token);
			}
			else
			{
				MysekaiSiteView view5 = Owner.View;
				int fixtureId5 = fixtureSelectorEventData.FixtureId;
				FixtureSelectorEventData fixtureSelectorEventData9 = eventData;
				result = await view5.CreateFixture(fixtureId5, fixtureSelectorEventData9.TextureId, Owner.LayoutType, token);
			}
			return result;
		}

		protected override void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			if (eventData.State != InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_lastTouchFixture);
				return;
			}
			FixtureController touchedFixture = GetTouchedFixture(ray);
			if (touchedFixture != null && EditTarget == null)
			{
				SiteLayoutUtility.ShowLongTouchGauge(eventData.Position, touchedFixture);
				_lastTouchFixture = touchedFixture;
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
			if (EditTarget != null && CanMoveFixture(ray))
			{
				GridPosition selectTile = GetSelectTile(ray);
				if (!(selectTile == GridPosition.INVALID_VALUE))
				{
					LockCamera(isLock: true);
					LayoutEditData editTarget = EditTarget;
					_dragStart = selectTile;
					GridPosition center = editTarget.Fixture.Center;
					LayoutEditData editTarget2 = EditTarget;
					prevGridPositionForDrag = center;
					_adjustGridPosition = selectTile - editTarget2.Fixture.Center;
				}
			}
		}

		private bool CanMoveFixture(global::UnityEngine.Ray ray)
		{
			FixtureController touchedFixture = GetTouchedFixture(ray);
			if (global::CP.GameObjectUtility.IsNull(touchedFixture))
			{
				return false;
			}
			return EditTarget.Fixture == touchedFixture;
		}

		protected override void OnDrag(global::UnityEngine.Ray ray, GestureEventData data)
		{
			if (EditTarget == null || _dragStart == GridPosition.INVALID_VALUE)
			{
				return;
			}
			GridPosition selectTile = GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE)
			{
				return;
			}
			GridPosition gridPosition = selectTile - EditTarget.Fixture.Center;
			PlayDragMoveSE(selectTile, data);
			GridPosition gridPosition2 = EditTarget.Fixture.Center + gridPosition - _adjustGridPosition;
			byte b = (byte)EditTarget.Fixture.LayoutData.GridSize.Y;
			int currentLayerMaxHeight = GetCurrentLayerMaxHeight();
			GridBound wallBound = GetWallBound(EditTarget.Fixture);
			MysekaiLayoutType layoutType = Owner.LayoutType;
			sbyte z;
			sbyte x2;
			if (layoutType <= MysekaiLayoutType.wall_back)
			{
				if (layoutType != MysekaiLayoutType.wall_front && layoutType != MysekaiLayoutType.wall_back)
				{
					sbyte x = gridPosition2.X;
					z = gridPosition2.Z;
					x2 = x;
				}
				else
				{
					byte b2 = (byte)(((wallBound.Min.X > gridPosition2.X) ? wallBound.Min.X : ((wallBound.Max.X >= gridPosition2.X) ? ((byte)gridPosition2.X | ((byte)gridPosition2.Y << 8) | ((byte)gridPosition2.Z << 16)) : wallBound.Max.X)) & 0xFF);
					z = gridPosition2.Z;
					x2 = (sbyte)b2;
				}
			}
			else if (layoutType != MysekaiLayoutType.wall_right && layoutType != MysekaiLayoutType.wall_left)
			{
				sbyte x3 = gridPosition2.X;
				z = gridPosition2.Z;
				x2 = x3;
			}
			else
			{
				sbyte x4 = gridPosition2.X;
				z = (sbyte)(byte)(((wallBound.Min.Z > gridPosition2.Z) ? wallBound.Min.Z : ((wallBound.Max.Z >= gridPosition2.Z) ? ((int)(byte)gridPosition2.Z) : ((int)wallBound.Max.Z))) & 0xFF);
				x2 = x4;
			}
			FixtureController fixture = EditTarget.Fixture;
			GridPosition gridPosition3 = gridPosition2;
			gridPosition3.X = x2;
			gridPosition3.Y = (sbyte)(byte)(((uint)((((gridPosition2.IsInvalid ? 1 : 0) | ((byte)gridPosition2.X << 8) | ((byte)gridPosition2.Y << 16)) << 8 >= 0) ? ((((gridPosition2.Y > currentLayerMaxHeight - b + 1) ? (currentLayerMaxHeight - b + 1) : gridPosition2.Y) & 0xFF) << 16) : 0) >> 16) & 0xFF);
			gridPosition3.Z = z;
			fixture.SetGridPosition(gridPosition3);
			SiteLayoutEditor owner = Owner;
			bool canPlaceFixture = SiteLayoutUtility.CanPutWall(owner.LayoutType, EditTarget.Fixture, owner);
			SiteLayoutEditor owner2 = Owner;
			SetFocus(fixture: EditTarget.Fixture, layoutType: owner2.LayoutType, canPlaceFixture: canPlaceFixture);
			LayoutEditEventData eventData = new LayoutEditEventData(EditActionType.Move);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData);
		}

		private void PlayDragMoveSE(GridPosition touchedGrid, GestureEventData data)
		{
			GridPosition gridPosition = touchedGrid - prevGridPositionForDrag;
			if ((ulong)(byte)gridPosition.X << 8 != 0L || (ulong)(byte)gridPosition.Z << 24 != 0L || (ulong)(byte)gridPosition.Y << 16 != 0L)
			{
				if (data == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot((!(global::System.Math.Abs(data.DeltaVector2.x) > global::System.Math.Abs(data.DeltaVector2.y))) ? "se_furniture_move_vertical" : "se_furniture_move_beside");
				prevGridPositionForDrag = touchedGrid;
			}
		}

		private int GetCurrentLayerMaxHeight()
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			if (gridData == null)
			{
				return 0;
			}
			return gridData.TileCount.y + -1;
		}

		private GridBound GetWallBound(FixtureController fixtureController)
		{
			GridData gridData = Owner.Model.GetGridData(MysekaiLayoutType.floor);
			GridBound gridBound2;
			if (gridData != null)
			{
				global::UnityEngine.Vector3Int gridSizeOrigin = fixtureController.GridSizeOrigin;
				GridBound gridBound = default;
				gridBound = new GridBound(gridSizeOrigin);
				GridPosition center = gridBound.GetCenter();
				MysekaiLayoutType layoutType = Owner.LayoutType;
				if (layoutType <= MysekaiLayoutType.wall_back)
				{
					if (layoutType != MysekaiLayoutType.wall_front)
					{
						if (layoutType != MysekaiLayoutType.wall_back)
						{
							gridBound2 = gridData.GridBound;
							return gridBound2;
						}
						GridPosition min = gridData.GridBound.Min;
						GridPosition gridPosition = default;
						gridPosition = new GridPosition((gridBound.Min.X - center.X < 0) ? (-(gridBound.Min.X - center.X)) : (gridBound.Min.X - center.X), 0, 0);
						GridPosition min2 = min + gridPosition;
						GridPosition max = gridData.GridBound.Max;
						int num = ((gridBound.Max.X - center.X < 0) ? (-(gridBound.Max.X - center.X)) : (gridBound.Max.X - center.X));
						int z = 0;
						int x = num;
						GridPosition gridPosition2 = default;
						GridPosition max2 = max - new GridPosition(x, 0, z);
						gridBound2 = default;
						gridBound2 = new GridBound(min2, max2);
					}
					else
					{
						GridPosition min3 = gridData.GridBound.Min;
						GridPosition gridPosition3 = default;
						gridPosition3 = new GridPosition((gridBound.Max.X - center.X < 0) ? (-(gridBound.Max.X - center.X)) : (gridBound.Max.X - center.X), 0, 0);
						GridPosition min2 = min3 + gridPosition3;
						GridPosition max3 = gridData.GridBound.Max;
						int num2 = ((gridBound.Min.X - center.X < 0) ? (-(gridBound.Min.X - center.X)) : (gridBound.Min.X - center.X));
						int z2 = 0;
						int x2 = num2;
						GridPosition gridPosition4 = default;
						GridPosition max2 = max3 - new GridPosition(x2, 0, z2);
						gridBound2 = default;
						gridBound2 = new GridBound(min2, max2);
					}
				}
				else if (layoutType != MysekaiLayoutType.wall_right)
				{
					if (layoutType != MysekaiLayoutType.wall_left)
					{
						gridBound2 = gridData.GridBound;
						return gridBound2;
					}
					GridPosition min4 = gridData.GridBound.Min;
					GridPosition gridPosition5 = default;
					gridPosition5 = new GridPosition(0, 0, (gridBound.Min.X - center.X < 0) ? (-(gridBound.Min.X - center.X)) : (gridBound.Min.X - center.X));
					GridPosition min2 = min4 + gridPosition5;
					GridPosition max = gridData.GridBound.Max;
					int z = ((gridBound.Max.X - center.X < 0) ? (-(gridBound.Max.X - center.X)) : (gridBound.Max.X - center.X));
					int x = 0;
					GridPosition gridPosition2 = default;
					GridPosition max2 = max - new GridPosition(x, 0, z);
					gridBound2 = default;
					gridBound2 = new GridBound(min2, max2);
				}
				else
				{
					GridPosition min5 = gridData.GridBound.Min;
					GridPosition gridPosition6 = default;
					gridPosition6 = new GridPosition(0, 0, (gridBound.Max.X - center.X < 0) ? (-(gridBound.Max.X - center.X)) : (gridBound.Max.X - center.X));
					GridPosition min2 = min5 + gridPosition6;
					GridPosition max3 = gridData.GridBound.Max;
					int z2 = ((gridBound.Min.X - center.X < 0) ? (-(gridBound.Min.X - center.X)) : (gridBound.Min.X - center.X));
					int x2 = 0;
					GridPosition gridPosition4 = default;
					GridPosition max2 = max3 - new GridPosition(x2, 0, z2);
					gridBound2 = default;
					gridBound2 = new GridBound(min2, max2);
				}
			}
			else
			{
				gridBound2 = default;
			}
			return gridBound2;
		}

		protected override void OnDragEnd(global::UnityEngine.Ray ray)
		{
			UpdateActionSelector();
			LockCamera(isLock: false);
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null && editTarget.Fixture != null && !(_dragStart == GridPosition.INVALID_VALUE))
			{
				_dragStart = GridPosition.INVALID_VALUE;
				LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Move);
				layoutEditEventData.SetUID(EditTarget.Fixture.UId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
			}
		}

		private void UpdateActionSelector()
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				bool flag = editTarget.Fixture.CanCleanUp();
				SiteLayoutEditor owner = Owner;
				bool isEnableDecideButton = SiteLayoutUtility.CanPutWall(owner.LayoutType, EditTarget.Fixture, owner);
				bool canReset = EditTarget.CanReset;
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(visibility: new ActionSelectorVisibility(isShowSelector: true, flag, isShowRotation: false, flag, isEnableRotation: false, isEnableDecideButton, canReset), target: EditTarget.Fixture, isUpdatePosition: true, contentListSetType: UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			}
		}

		private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, setType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		public override void OnClickDecideButton()
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				RemovePutData(editTarget);
				FixtureController fixture = EditTarget.Fixture;
				fixture.LayoutData.SetLayoutType(Owner.LayoutType);
				SiteLayoutEditor owner = Owner;
				owner.Model.AddTileData(owner.LayoutType, fixture.FixtureId, fixture.UId, fixture.LayoutData, fixture.GetAddUsingGridBoundList());
				RegisterLayoutCheckCallback();
				EditTarget.Fixture.ShowPutEffect();
				LayoutEditData editTarget2 = EditTarget;
				MysekaiSiteModel model = Owner.Model;
				editTarget2.Fixture.SetLocatedSiteType(model.SiteType);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_housing_finish");
				UnSelectFixture();
				HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.Show);
				SetFocus(Owner.LayoutType);
			}
		}

		private void Reset(LayoutEditData target)
		{
			if (target != null)
			{
				LayoutEditData editTarget = EditTarget;
				if (editTarget.IsPrePlacement)
				{
					SiteLayoutEditor owner = Owner;
					FixtureController fixture = target.Fixture;
					owner.View.RemoveFixture(fixture.UId);
					SetFocus(Owner.LayoutType, canPlaceFixture: true);
				}
				else
				{
					target.Fixture.SetGridPosition(editTarget.StartPosition);
					EditTarget = null;
				}
			}
		}

		private void RemovePutData(LayoutEditData target)
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			FixtureController fixture = target.Fixture;
			if (!global::CP.GameObjectUtility.IsNull(fixture) && gridData.FixtureUIDList.Contains(fixture.UId))
			{
				SiteLayoutEditor owner2 = Owner;
				owner2.Model.RemoveTileData(owner2.LayoutType, fixture.UId);
			}
		}

		public override void RemoveFixture()
		{
			if (!global::CP.GameObjectUtility.IsNull(EditTarget.Fixture))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(EditTarget.Fixture);
				SiteLayoutEditor owner = Owner;
				FixtureController fixture = EditTarget.Fixture;
				owner.Model.RemoveTileData(owner.LayoutType, fixture.UId);
				SiteLayoutEditor owner2 = Owner;
				FixtureController fixture2 = EditTarget.Fixture;
				owner2.View.RemoveFixture(fixture2.UId);
				UnSelectFixture();
				HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
				RegisterLayoutCheckCallback();
			}
		}

		public override void RemoveFixtureAll()
		{
			UnSelectFixture();
			SiteLayoutEditor owner = Owner;
			RemoveFixtureList(owner.Model.GetGridData(owner.LayoutType));
			SetFocus(Owner.LayoutType, canPlaceFixture: true);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			RegisterLayoutCheckCallback();
		}

		private void RemoveFixtureList(GridData targetWallData)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> fixtureUIDList = targetWallData.FixtureUIDList;
			if (fixtureUIDList.IsNullOrEmpty())
			{
				return;
			}
			MysekaiUniqueID[] array = fixtureUIDList.ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				MysekaiUniqueID mysekaiUniqueID = array[(nint)num];
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(mysekaiUniqueID);
				if (fixture != null && fixture.CanCleanUp())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(fixture);
					Owner.View.RemoveFixture(mysekaiUniqueID);
					targetWallData.RemoveTileData(mysekaiUniqueID);
				}
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private void OnChangeTargetWall(MysekaiEventDataBase dataBase)
		{
			if (dataBase != null && dataBase is ChangeTargetWallEventData)
			{
				ChangeTargetWallEventData changeTargetWallEventData = dataBase as ChangeTargetWallEventData;
				ResetSelectFixture();
				_target = changeTargetWallEventData.NextTarget;
				SetActiveAllFixture(_target.WallType);
				Wall target = _target;
				SiteLayoutEditor owner = Owner;
				MysekaiLayoutType wallType = target.WallType;
				MysekaiSiteView view = owner.View;
				owner.ChangeLayoutType(wallType);
				RoomController room = view.Room;
				if (wallType == MysekaiLayoutType.wall_back)
				{
					room.HideDoor();
				}
				else
				{
					room.ShowDoor();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeLayoutType, new ChangeEditLayoutEventData(_target.WallType));
				HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			}
		}

		private void SetActiveAllFixture(MysekaiLayoutType layoutType)
		{
			MysekaiLayoutType reverseWallLayerType = SiteLayoutUtility.GetReverseWallLayerType(layoutType);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> placedFixtureUniqueIdList = Owner.Model.GetPlacedFixtureUniqueIdList(reverseWallLayerType);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> placedFixtureUniqueIdList2 = Owner.Model.GetPlacedFixtureUniqueIdList(MysekaiLayoutType.floor);
			foreach (FixtureController fixture in Owner.View.Fixtures)
			{
				if (!placedFixtureUniqueIdList2.Contains(fixture.UId))
				{
					fixture.ViewObject.SetActive(!placedFixtureUniqueIdList.Contains(fixture.UId));
					continue;
				}
				int siteId = Owner.Model.SiteId;
				GridBound boundingBox = fixture.BoundingBox;
				bool active = SiteLayoutUtility.IsNearWall(siteId, boundingBox.Min, layoutType) || SiteLayoutUtility.IsNearWall(siteId, boundingBox.Max, layoutType);
				fixture.ViewObject.SetActive(active);
			}
		}
	}
}
