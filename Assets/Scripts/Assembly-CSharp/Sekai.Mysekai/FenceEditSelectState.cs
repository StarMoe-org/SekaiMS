using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FenceEditSelectState : global::Sekai.FSM.IState, IFenceEditState
	{
		private readonly GridPosition ADJUST_MULTI_SELECT_MIN;

		private readonly GridPosition ADJUST_MULTI_SELECT_MAX;

		private readonly FenceEditState _fenceEditState;

		public FenceEditSelectState(FenceEditState editState)
		{
			GridPosition gridPosition = default;
			ADJUST_MULTI_SELECT_MIN = new GridPosition(-1, 0, -2);
			GridPosition gridPosition2 = default;
			ADJUST_MULTI_SELECT_MAX = new GridPosition(2, 0, 1);
			_fenceEditState = editState;
		}

		public void OnEnter()
		{
			_fenceEditState.RemovePlannedData();
			_fenceEditState.EditorModel.ClearTargetData();
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}

		private void SetFocusMultiTarget()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> highlightBounds = _fenceEditState.EditorModel.PlanningDataList.Select((LayoutPlanningData planningData) => planningData.Fixture.BoundingBox).ToList();
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(highlightBounds, fenceEditState.EditorModel.LayoutType, canPlaceFixture: true);
		}

		private void CreatePlannedLayoutDataList()
		{
			_fenceEditState.EditorModel.ClearPlanningData();
			GridBound gridBound = _fenceEditState.EditorModel.CreateGridBound();
			if (gridBound.TileCount.x < 1)
			{
				return;
			}
			GridPosition gridPosition = default;
			int num = 0;
			while (true)
			{
				if (gridBound.TileCount.z >= 1)
				{
					int num2 = 0;
					while (true)
					{
						gridPosition = new GridPosition(num + gridBound.Min.X, 0, num2 + gridBound.Min.Z);
						TileData tileData = _fenceEditState.GetTileData(gridPosition);
						if (!tileData.IsNull && tileData.IsJointExists)
						{
							foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
							{
								MysekaiUniqueID uid = jointFixtureUID;
								if (!_fenceEditState.EditorModel.PlanningDataList.Any((LayoutPlanningData layoutPlanningData) => layoutPlanningData.Fixture.UId == uid))
								{
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
									if (!global::CP.GameObjectUtility.IsNull(fixture) && MysekaiFixtureUtility.IsFence(fixture.FixtureId))
									{
										LayoutPlanningData data = new LayoutPlanningData(fixture.GetGridPosition(), fixture);
										_fenceEditState.EditorModel.AddPlanningData(data);
									}
								}
							}
						}
						if (num2 + 1 == gridBound.TileCount.z)
						{
							break;
						}
						num2++;
					}
				}
				if (num + 1 == gridBound.TileCount.x)
				{
					break;
				}
				num++;
			}
		}

		public void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			switch (eventData.State)
			{
			case InputState.BEGAN:
			{
				FixtureController touchedFixture = _fenceEditState.GetTouchedFixture(ray);
				LayoutEditData selectedTarget = _fenceEditState.SelectedTarget;
				if (selectedTarget != null)
				{
					if (touchedFixture == null || selectedTarget.Fixture == touchedFixture)
					{
						break;
					}
				}
				else if (touchedFixture == null)
				{
					break;
				}
				SiteLayoutUtility.ShowLongTouchGauge(eventData.Position, touchedFixture);
				break;
			}
			case InputState.END:
				SiteLayoutUtility.HideLongTouchGauge(_fenceEditState.SelectedTarget?.Fixture);
				break;
			}
		}

		public void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			switch (eventData.State)
			{
			case InputState.END:
				_fenceEditState.LockCamera(isLock: false);
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode).SwitchRectangleSprite(isShow: false);
				SelectMultiTile();
				break;
			case InputState.BEGAN:
			{
				SiteLayoutUtility.HideLongTouchGauge(_fenceEditState.SelectedTarget?.Fixture);
				_fenceEditState.SelectFixtureIfNeeded(ray);
				FenceEditState fenceEditState = _fenceEditState;
				LayoutEditData selectedTarget = fenceEditState.SelectedTarget;
				if (selectedTarget != null)
				{
					LayoutPlanningData data = new LayoutPlanningData(selectedTarget.Fixture.GetGridPosition(), _fenceEditState.SelectedTarget.Fixture);
					_fenceEditState.EditorModel.ClearPlanningData();
					_fenceEditState.EditorModel.AddPlanningData(data);
					_fenceEditState.ChangeSubState(SubEditType.Confirm);
					bool flag = _fenceEditState.EditorModel.IsSingleTarget();
					global::UnityEngine.Vector3 selectedFixtureCenterPosition = _fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
					ActionSelectorVisibility actionSelectorVisibility = default;
					UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, flag, isEnableDeleteButton: true, flag, isEnableDecideButton: true, isEnableCancelButton: false), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
				}
				else
				{
					fenceEditState.LockCamera(isLock: true);
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_furniture_gauge");
					ShowMultiSelectArea(ray);
				}
				break;
			}
			}
		}

		public void OnDragStart(global::UnityEngine.Ray ray)
		{
			SiteLayoutUtility.HideLongTouchGauge(_fenceEditState.SelectedTarget?.Fixture);
		}

		private void ShowMultiSelectArea(global::UnityEngine.Ray ray)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock)
			{
				GridPosition touchedTile = SiteLayoutUtility.GetTouchedTile(ray);
				if (!(touchedTile == GridPosition.INVALID_VALUE))
				{
					_fenceEditState.EditorModel.SetDragStart(touchedTile + ADJUST_MULTI_SELECT_MIN);
					FenceEditState fenceEditState = _fenceEditState;
					GridPosition aDJUST_MULTI_SELECT_MAX = ADJUST_MULTI_SELECT_MAX;
					fenceEditState.EditorModel.SetDragEnd(touchedTile + aDJUST_MULTI_SELECT_MAX);
					ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
					layerComponent.InitializeMultiSelectArea();
					layerComponent.SwitchRectangleSprite(isShow: true);
					FenceEditModel editorModel = _fenceEditState.EditorModel;
					layerComponent.DrawMultiSelectArea(editorModel.DragStart, editorModel.DragEnd, animation: true);
				}
			}
		}

		public void OnDrag(global::UnityEngine.Ray ray)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock)
			{
				GridPosition touchedTile = SiteLayoutUtility.GetTouchedTile(ray);
				if (!(touchedTile == GridPosition.INVALID_VALUE))
				{
					_fenceEditState.EditorModel.SetDragEnd(touchedTile + ADJUST_MULTI_SELECT_MAX);
					ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
					FenceEditModel editorModel = _fenceEditState.EditorModel;
					layerComponent.DrawMultiSelectArea(end: editorModel.DragEnd, start: editorModel.DragStart, animation: false);
				}
			}
		}

		public void OnDragEnd(global::UnityEngine.Ray ray)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock)
			{
				_fenceEditState.LockCamera(isLock: false);
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode).SwitchRectangleSprite(isShow: false);
				SelectMultiTile();
			}
		}

		private void SelectMultiTile()
		{
			CreatePlannedLayoutDataList();
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.LayoutPlanningData> planningDataList = _fenceEditState.EditorModel.PlanningDataList;
			if (planningDataList != null && planningDataList.Any())
			{
				SetFocusMultiTarget();
				if (_fenceEditState.EditorModel.IsSingleTarget())
				{
					FenceEditState fenceEditState = _fenceEditState;
					fenceEditState.SetEditTarget(fenceEditState.EditorModel.PlanningDataList.First().Fixture);
				}
				_fenceEditState.ChangeSubState(SubEditType.Confirm);
				int count = planningDataList.Count;
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = _fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, count == 1, isEnableDeleteButton: true, count == 1, isEnableDecideButton: true, isEnableCancelButton: false), UpdateEditActionSelectorEventData.ContentListSetType.None);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				LayoutEditEventData eventData2 = new LayoutEditEventData(EditActionType.Move);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData2);
			}
		}

		public void OnReceivePinchInOutEventData(GestureEventData data)
		{
			if (data.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_fenceEditState.SelectedTarget?.Fixture);
			}
		}

		public void OnReceiveDuoDragEventData(GestureEventData data)
		{
			if (data.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_fenceEditState.SelectedTarget?.Fixture);
			}
		}

		public void OnReceiveDuoTapEventData(GestureEventData data)
		{
			if (data.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_fenceEditState.SelectedTarget?.Fixture);
			}
		}

		public void OnPushLayoutCheckButton()
		{
		}

		public void OnClickDecideButton()
		{
		}

		public void OnClickCancelButton()
		{
		}

		public void OnClickCameraRotationButton()
		{
		}
	}
}
