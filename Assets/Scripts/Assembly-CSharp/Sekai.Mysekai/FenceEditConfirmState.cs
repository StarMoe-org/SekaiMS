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
	public class FenceEditConfirmState : global::Sekai.FSM.IState, IFenceEditState
	{
		private readonly FenceEditState _fenceEditState;

		private GridPosition _prevDragPos = GridPosition.INVALID_VALUE;

		private global::System.Threading.CancellationTokenSource _ct;

		public FenceEditConfirmState(FenceEditState editState)
		{
			_fenceEditState = editState;
		}

		public void OnEnter()
		{
			_fenceEditState.EditorModel.ClearDragStart();
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
		}

		public void OnExit()
		{
			ResetCore();
			_fenceEditState.RemovePlannedData();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _ct);
		}

		public void OnUpdate()
		{
		}

		private bool CanPutFence(FixtureLayoutData layout, int fixtureId)
		{
			global::UnityEngine.Vector3Int vector3Int = layout.GridSize;
			if (vector3Int.x >= 1)
			{
				GridPosition min = layout.Min;
				int num = 0;
				while (true)
				{
					if (vector3Int.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							GridPosition gridPosition2 = min + new GridPosition(num, 0, num2);
							TileData tileData = _fenceEditState.GetTileData(gridPosition2);
							if (!tileData.IsNull)
							{
								if (tileData.IsExists && !MysekaiFixtureUtility.IsFence(tileData.FixtureId))
								{
									return false;
								}
								if (tileData.IsJointExists)
								{
									MysekaiUniqueID uid = tileData.JointFixtureUIDs.First();
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
									if (fixture != null && fixture.FixtureId != fixtureId)
									{
										return false;
									}
								}
								if (vector3Int.z == num2 + 1)
								{
									break;
								}
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == vector3Int.x)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		private void ReplaceFence()
		{
			foreach (LayoutPlanningData planningData in _fenceEditState.EditorModel.PlanningDataList)
			{
				FixtureController fixture = planningData.Fixture;
				_fenceEditState.RemovePutData(planningData.StartPosition, fixture.LayoutData.GridSize, fixture.UId);
			}
			foreach (LayoutPlanningData planningData2 in _fenceEditState.EditorModel.PlanningDataList)
			{
				_fenceEditState.RemoveOldFence(planningData2.Fixture);
				_fenceEditState.UpdateTileData(planningData2.Fixture);
			}
			_fenceEditState.RemovePlannedData();
		}

		private void SetFocusMultiTarget()
		{
			bool canPlaceFixture = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData planningData) => CanPutFence(planningData.Fixture.LayoutData, planningData.Fixture.FixtureId));
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> highlightBounds = _fenceEditState.EditorModel.PlanningDataList.Select((LayoutPlanningData planningData) => planningData.Fixture.BoundingBox).ToList();
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(highlightBounds, fenceEditState.EditorModel.LayoutType, canPlaceFixture);
		}

		private bool CanDragStart(global::UnityEngine.Ray ray)
		{
			FenceEditState fenceEditState = _fenceEditState;
			if (fenceEditState.EditorModel.IsSelectMode)
			{
				return fenceEditState.GetTouchedFixture(ray) != null;
			}
			return false;
		}

		private bool CanDrag()
		{
			return !(_fenceEditState.EditorModel.DragStart == GridPosition.INVALID_VALUE);
		}

		private bool CanDragEnd()
		{
			return !(_fenceEditState.EditorModel.DragStart == GridPosition.INVALID_VALUE);
		}

		public void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			if (eventData.State != InputState.END)
			{
				return;
			}
			FenceEditState fenceEditState = _fenceEditState;
			if (!fenceEditState.EditorModel.IsSelectMode)
			{
				return;
			}
			GridPosition selectTile = fenceEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE)
			{
				return;
			}
			global::UnityEngine.Vector3 selectedFixtureCenterPosition = _fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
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
			foreach (LayoutPlanningData planningData in _fenceEditState.EditorModel.PlanningDataList)
			{
				GridPosition gridPosition2 = planningData.MoveToPosition + gridPosition;
				planningData.Fixture.SetGridPosition(gridPosition2);
				planningData.UpdateMoveToPosition();
			}
			bool isEnableDecideButton = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData data) => CanPutFence(data.Fixture.LayoutData, data.Fixture.FixtureId));
			bool flag = _fenceEditState.EditorModel.IsSingleTarget();
			FenceEditState fenceEditState2 = _fenceEditState;
			bool flag2 = flag && fenceEditState2.EditorModel.IsSelectMode;
			global::UnityEngine.Vector3 selectedFixtureCenterPosition2 = fenceEditState2.EditorModel.GetSelectedFixtureCenterPosition();
			ActionSelectorVisibility actionSelectorVisibility = default;
			UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition2, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag2, isEnableDeleteButton: true, flag2, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
			SetFocusMultiTarget();
			_fenceEditState.UpdateConnectPreview();
		}

		public void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
		}

		public void OnDragStart(global::UnityEngine.Ray ray)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			if (CanDragStart(ray))
			{
				GridPosition selectTile = _fenceEditState.GetSelectTile(ray);
				if (!(selectTile == GridPosition.INVALID_VALUE))
				{
					_fenceEditState.LockCamera(isLock: true);
					_fenceEditState.EditorModel.SetDragStart(selectTile);
					LayoutEditEventData eventData2 = new LayoutEditEventData(EditActionType.Select);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData2);
				}
			}
		}

		public void OnDrag(global::UnityEngine.Ray ray)
		{
			if (!CanDrag())
			{
				return;
			}
			GridPosition selectTile = _fenceEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE || _prevDragPos == selectTile)
			{
				return;
			}
			GridPosition gridPosition = selectTile - _fenceEditState.EditorModel.DragStart;
			foreach (LayoutPlanningData planningData in _fenceEditState.EditorModel.PlanningDataList)
			{
				GridPosition gridPosition2 = planningData.MoveToPosition + gridPosition;
				planningData.Fixture.SetGridPosition(gridPosition2);
			}
			SetFocusMultiTarget();
			_fenceEditState.UpdateConnectPreview();
			_prevDragPos = selectTile;
		}

		public void OnDragEnd(global::UnityEngine.Ray ray)
		{
			_fenceEditState.LockCamera(isLock: false);
			bool isEnableDecideButton = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData data) => CanPutFence(data.Fixture.LayoutData, data.Fixture.FixtureId));
			bool flag = _fenceEditState.EditorModel.IsSingleTarget();
			FenceEditState fenceEditState = _fenceEditState;
			bool flag2 = flag && fenceEditState.EditorModel.IsSelectMode;
			global::UnityEngine.Vector3 selectedFixtureCenterPosition = fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
			ActionSelectorVisibility actionSelectorVisibility = default;
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag2, isEnableDeleteButton: true, flag2, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			if (!CanDragEnd())
			{
				return;
			}
			_fenceEditState.EditorModel.ClearDragStart();
			LayoutEditEventData eventData2 = new LayoutEditEventData(EditActionType.Move);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData2);
			foreach (LayoutPlanningData planningData in _fenceEditState.EditorModel.PlanningDataList)
			{
				planningData.UpdateMoveToPosition();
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
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Show);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(fenceEditState.EditorModel.LayoutType);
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
				bool isEnableDecideButton = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData planningData) => CanPutFence(planningData.Fixture.LayoutData, planningData.Fixture.FixtureId));
				bool flag = _fenceEditState.EditorModel.IsSingleTarget();
				FenceEditState fenceEditState = _fenceEditState;
				bool flag2 = flag && fenceEditState.EditorModel.IsSelectMode;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag2, isEnableDeleteButton: true, flag2, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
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
				bool isEnableDecideButton = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData planningData) => CanPutFence(planningData.Fixture.LayoutData, planningData.Fixture.FixtureId));
				bool flag = _fenceEditState.EditorModel.IsSingleTarget();
				FenceEditState fenceEditState = _fenceEditState;
				bool flag2 = flag && fenceEditState.EditorModel.IsSelectMode;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag2, isEnableDeleteButton: true, flag2, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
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
				bool isEnableDecideButton = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData layoutPlanningData) => CanPutFence(layoutPlanningData.Fixture.LayoutData, layoutPlanningData.Fixture.FixtureId));
				FenceEditModel editorModel = _fenceEditState.EditorModel;
				bool isSelectMode = editorModel.IsSelectMode;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = editorModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton, isSelectMode), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				break;
			}
			}
		}

		private void Replace()
		{
			ReplaceFence();
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.RemoveOverlapFence();
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
			_fenceEditState.UnSelectFixture();
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(fenceEditState.EditorModel.LayoutType, canPlaceFixture: true);
			_fenceEditState.ChangeSubState(SubEditType.Select);
		}

		private void ResetToSelectMode()
		{
			ResetCore();
			_fenceEditState.ChangeSubState(SubEditType.Select);
		}

		private void ResetCore()
		{
			foreach (LayoutPlanningData planningData in _fenceEditState.EditorModel.PlanningDataList)
			{
				FixtureController fixture = planningData.Fixture;
				if (fixture == null)
				{
					throw new global::System.NullReferenceException();
				}
				fixture.SetGridPosition(planningData.StartPosition);
			}
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
			_fenceEditState.RemovePlannedData();
			_fenceEditState.UnSelectFixture();
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(fenceEditState.EditorModel.LayoutType, canPlaceFixture: true);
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
			bool isEnableDecideButton = _fenceEditState.EditorModel.PlanningDataList.All((LayoutPlanningData planningData) => CanPutFence(planningData.Fixture.LayoutData, planningData.Fixture.FixtureId));
			bool flag = _fenceEditState.EditorModel.IsSingleTarget();
			FenceEditState fenceEditState = _fenceEditState;
			bool flag2 = flag && fenceEditState.EditorModel.IsSelectMode;
			UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(fenceEditState.EditorModel.GetSelectedFixtureCenterPosition(), new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag2, isEnableDeleteButton: true, flag2, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _ct);
		}
	}
}
