using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadEditConfirmState : global::Sekai.FSM.IState, IRoadEditState
	{
		private readonly RoadEditState _roadEditState;

		private GridPosition _prevDragPos = GridPosition.INVALID_VALUE;

		private global::System.Threading.CancellationTokenSource _ct;

		public RoadEditConfirmState(RoadEditState editState)
		{
			_roadEditState = editState;
		}

		public void OnEnter()
		{
			_roadEditState.EditModel.ClearDragStart();
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.UpdateConnectPreview();
		}

		public void OnExit()
		{
			ResetCore();
			_roadEditState.RemovePlannedData();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _ct);
		}

		public void OnUpdate()
		{
		}

		private bool CanPutRoad(FixtureLayoutData layout)
		{
			global::UnityEngine.Vector3Int vector3Int = layout.GridSize;
			byte b = (byte)vector3Int.z;
			byte b2 = (byte)vector3Int.x;
			byte b3 = (byte)vector3Int.y;
			if (b2 != 0)
			{
				GridPosition min = layout.Min;
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (b != 0)
					{
						sbyte num2 = min.Z;
						int num3 = b;
						int num4 = num2;
						while (true)
						{
							gridPosition = new GridPosition(num + min.X, 0, num4);
							TileData tileData = _roadEditState.GetTileData(gridPosition);
							if (!tileData.IsNull)
							{
								if (!tileData.IsExists)
								{
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
									if (!global::CP.GameObjectUtility.IsNull(fixture) && !MysekaiFixtureUtility.IsRoad(fixture.FixtureId))
									{
										return false;
									}
								}
								if (num3 == 1)
								{
									break;
								}
								num4++;
								num3 += -1;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == b2)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		private void ReplaceRoad()
		{
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				FixtureController fixture = item.Fixture;
				RoadEditState roadEditState = _roadEditState;
				GridPosition startPosition = item.StartPosition;
				global::UnityEngine.Vector3Int size = fixture.LayoutData.GridSize;
				MysekaiUniqueID uId = fixture.UId;
				int fixtureId = fixture.FixtureId;
				roadEditState.RemovePutData(startPosition, size, uId, 0);
			}
			foreach (LayoutPlanningData item2 in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				_roadEditState.RemoveOldRoad(item2.Fixture);
				_roadEditState.UpdateTileData(item2.Fixture);
			}
			_roadEditState.RemovePlannedData();
		}

		private void SetFocusMultiTarget()
		{
			bool canPlaceFixture = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData planningData) => CanPutRoad(planningData.Fixture.LayoutData));
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> highlightBounds = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList).Select((LayoutPlanningData planningData) => planningData.Fixture.BoundingBox).ToList();
			RoadEditState roadEditState = _roadEditState;
			roadEditState.SetFocus(highlightBounds, roadEditState.EditModel.LayoutType, canPlaceFixture);
		}

		public void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			if (eventData.State != InputState.END)
			{
				return;
			}
			RoadEditState roadEditState = _roadEditState;
			if (!roadEditState.EditModel.IsSelectMode)
			{
				return;
			}
			GridPosition selectTile = roadEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE)
			{
				return;
			}
			global::UnityEngine.Vector3 selectedFixtureCenterPosition = _roadEditState.EditModel.GetSelectedFixtureCenterPosition();
			float x = MysekaiConstants.TILE_SIZE.x;
			float z = MysekaiConstants.TILE_SIZE.z;
			FieldPosition fieldPosition = default;
			fieldPosition = new FieldPosition(new global::UnityEngine.Vector3
			{
				x = selectedFixtureCenterPosition.x - x * 0.5f,
				y = selectedFixtureCenterPosition.y,
				z = selectedFixtureCenterPosition.z - z * 0.5f
			});
			GridPosition gridPosition = selectTile - fieldPosition.ToGridPosition();
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				GridPosition gridPosition2 = item.MoveToPosition + gridPosition;
				item.Fixture.SetGridPosition(gridPosition2);
				item.UpdateMoveToPosition();
			}
			bool isEnableDecideButton = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData data) => CanPutRoad(data.Fixture.LayoutData));
			RoadEditModel editModel = _roadEditState.EditModel;
			bool isSelectMode = editModel.IsSelectMode;
			global::UnityEngine.Vector3 selectedFixtureCenterPosition2 = editModel.GetSelectedFixtureCenterPosition();
			ActionSelectorVisibility actionSelectorVisibility = default;
			UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition2, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton, isSelectMode), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
			SetFocusMultiTarget();
			_roadEditState.UpdateConnectPreview();
		}

		public void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
		}

		public void OnDragStart(global::UnityEngine.Ray ray)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			RoadEditState roadEditState = _roadEditState;
			if (roadEditState.EditModel.IsSelectMode)
			{
				GridPosition selectTile = roadEditState.GetSelectTile(ray);
				if (!(selectTile == GridPosition.INVALID_VALUE) && _roadEditState.GetTouchedFixture(ray) != null)
				{
					_roadEditState.LockCamera(isLock: true);
					_roadEditState.EditModel.SetDragStart(selectTile);
				}
			}
		}

		public void OnDrag(global::UnityEngine.Ray ray)
		{
			if (!_roadEditState.EditModel.IsSelectMode || !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock)
			{
				return;
			}
			GridPosition selectTile = _roadEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE || _prevDragPos == selectTile)
			{
				return;
			}
			GridPosition gridPosition = selectTile - _roadEditState.EditModel.DragStart;
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				GridPosition gridPosition2 = item.MoveToPosition + gridPosition;
				item.Fixture.SetGridPosition(gridPosition2);
			}
			SetFocusMultiTarget();
			_roadEditState.UpdateConnectPreview();
			_prevDragPos = selectTile;
		}

		public void OnDragEnd(global::UnityEngine.Ray ray)
		{
			bool isEnableDecideButton = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData data) => CanPutRoad(data.Fixture.LayoutData));
			RoadEditModel editModel = _roadEditState.EditModel;
			bool isSelectMode = editModel.IsSelectMode;
			global::UnityEngine.Vector3 selectedFixtureCenterPosition = editModel.GetSelectedFixtureCenterPosition();
			ActionSelectorVisibility actionSelectorVisibility = default;
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton, isSelectMode), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			if (!_roadEditState.EditModel.IsSelectMode)
			{
				return;
			}
			FieldCameraManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance;
			if (!instance.FieldCamera.IsLock)
			{
				return;
			}
			if (_roadEditState == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Runtime.CompilerServices.Unsafe.As<LayoutEditorStateBase>(instance).LockCamera(false);
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				item.UpdateMoveToPosition();
			}
		}

		public void OnPushLayoutCheckButton()
		{
			ResetToSelectMode();
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.None);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		public void OnClickDecideButton()
		{
			Replace();
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.UpdateConnectRoad();
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Show);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		public void OnClickCancelButton()
		{
			ResetToSelectMode();
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Show);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		public void OnReceivePinchInOutEventData(GestureEventData data)
		{
			switch (data.State)
			{
			case InputState.BEGAN:
			{
				UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
				break;
			}
			case InputState.END:
			{
				bool isEnableDecideButton = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData layoutPlanningData) => CanPutRoad(layoutPlanningData.Fixture.LayoutData));
				RoadEditModel editModel = _roadEditState.EditModel;
				bool isSelectMode = editModel.IsSelectMode;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = editModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton, isSelectMode), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				break;
			}
			}
		}

		public void OnReceiveDuoDragEventData(GestureEventData data)
		{
			switch (data.State)
			{
			case InputState.BEGAN:
			{
				UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
				break;
			}
			case InputState.END:
			{
				bool isEnableDecideButton = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData layoutPlanningData) => CanPutRoad(layoutPlanningData.Fixture.LayoutData));
				RoadEditModel editModel = _roadEditState.EditModel;
				bool isSelectMode = editModel.IsSelectMode;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = editModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton, isSelectMode), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				break;
			}
			}
		}

		public void OnReceiveDuoTapEventData(GestureEventData data)
		{
			switch (data.State)
			{
			case InputState.BEGAN:
			{
				UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
				break;
			}
			case InputState.END:
			{
				bool isEnableDecideButton = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData layoutPlanningData) => CanPutRoad(layoutPlanningData.Fixture.LayoutData));
				RoadEditModel editModel = _roadEditState.EditModel;
				bool isSelectMode = editModel.IsSelectMode;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = editModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton, isSelectMode), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				break;
			}
			}
		}

		private void Replace()
		{
			ReplaceRoad();
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.RemoveOverlapRoad();
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.UpdateConnectRoad();
			_roadEditState.UnSelectFixture();
			RoadEditState roadEditState = _roadEditState;
			roadEditState.SetFocus(roadEditState.EditModel.LayoutType, canPlaceFixture: true);
			_roadEditState.ChangeSubState(SubEditType.Select);
		}

		private void ResetToSelectMode()
		{
			ResetCore();
			_roadEditState.ChangeSubState(SubEditType.Select);
		}

		private void ResetCore()
		{
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				FixtureController fixture = item.Fixture;
				if (fixture == null)
				{
					throw new global::System.NullReferenceException();
				}
				fixture.SetGridPosition(item.StartPosition);
			}
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.UpdateConnectRoad();
			_roadEditState.RemovePlannedData();
			_roadEditState.UnSelectFixture();
			RoadEditState roadEditState = _roadEditState;
			roadEditState.SetFocus(roadEditState.EditModel.LayoutType, canPlaceFixture: true);
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Show);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		public void OnClickCameraRotationButton()
		{
			DelayUpdateHUD().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask DelayUpdateHUD()
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(SiteLayoutUtility.ROTATE_CAMERA_DURATION), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct.Token);
			_ct?.Token.ThrowIfCancellationRequested();
			bool isEnableDecideButton = global::System.Linq.Enumerable.All((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData planningData) => CanPutRoad(planningData.Fixture.LayoutData));
			bool flag = _roadEditState.EditModel.IsSingleTarget();
			RoadEditState roadEditState = _roadEditState;
			bool flag2 = flag && roadEditState.EditModel.IsSelectMode;
			UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(roadEditState.EditModel.GetSelectedFixtureCenterPosition(), new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag2, isEnableDeleteButton: true, flag2, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _ct);
		}
	}
}
