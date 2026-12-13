using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadEditSelectState : global::Sekai.FSM.IState, IRoadEditState
	{
		private readonly GridPosition ADJUST_MULTI_SELECT_MIN;

		private readonly GridPosition ADJUST_MULTI_SELECT_MAX;

		private readonly RoadEditState _roadEditState;

		public RoadEditSelectState(RoadEditState editState)
		{
			GridPosition gridPosition = default;
			ADJUST_MULTI_SELECT_MIN = new GridPosition(-1, 0, -2);
			GridPosition gridPosition2 = default;
			ADJUST_MULTI_SELECT_MAX = new GridPosition(2, 0, 1);
			_roadEditState = editState;
		}

		public void OnEnter()
		{
			_roadEditState.RemovePlannedData();
			_roadEditState.EditModel.SetTargetData(null);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}

		private void CreatePlannedLayoutDataList()
		{
			_roadEditState.EditModel.ClearPlanningData();
			GridBound gridBound = _roadEditState.EditModel.CreateGridBound();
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
						TileData tileData = _roadEditState.GetTileData(gridPosition);
						if (!tileData.IsNull && tileData.IsJointExists)
						{
							foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
							{
								MysekaiUniqueID uid = jointFixtureUID;
								if (!global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList, (LayoutPlanningData layoutPlanningData) => layoutPlanningData.Fixture.UId == uid))
								{
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
									if (!global::CP.GameObjectUtility.IsNull(fixture) && MysekaiFixtureUtility.IsRoad(fixture.FixtureId))
									{
										LayoutPlanningData data = new LayoutPlanningData(fixture.GetGridPosition(), fixture);
										_roadEditState.EditModel.AddPlanningData(data);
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
				FixtureController touchedFixture = _roadEditState.GetTouchedFixture(ray);
				LayoutEditData selectedTarget = _roadEditState.SelectedTarget;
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
				SiteLayoutUtility.HideLongTouchGauge(_roadEditState.SelectedTarget?.Fixture);
				break;
			}
		}

		public void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			switch (eventData.State)
			{
			case InputState.END:
				_roadEditState.LockCamera(isLock: false);
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode).SwitchRectangleSprite(isShow: false);
				SelectMultiTile();
				break;
			case InputState.BEGAN:
			{
				SiteLayoutUtility.HideLongTouchGauge(_roadEditState.SelectedTarget?.Fixture);
				_roadEditState.SelectFixtureIfNeeded(ray);
				RoadEditState roadEditState = _roadEditState;
				LayoutEditData selectedTarget = roadEditState.SelectedTarget;
				if (selectedTarget != null)
				{
					LayoutPlanningData layoutPlanningData = new LayoutPlanningData(selectedTarget.Fixture.GetGridPosition(), _roadEditState.SelectedTarget.Fixture);
					_roadEditState.EditModel.ClearPlanningData();
					_roadEditState.EditModel.AddPlanningData(layoutPlanningData);
					_roadEditState.ChangeSubState(SubEditType.Confirm);
					FixtureController fixture = layoutPlanningData.Fixture;
					UpdateEditActionSelectorEventData eventData2 = new UpdateEditActionSelectorEventData(fixture, ActionSelectorVisibility.FromFixture(fixture, isEnableDecideButton: true, isEnableCancelButton: false), isUpdatePosition: true, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData2);
				}
				else
				{
					roadEditState.LockCamera(isLock: true);
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_furniture_gauge");
					ShowMultiSelectArea(ray);
				}
				break;
			}
			}
		}

		public void OnDragStart(global::UnityEngine.Ray ray)
		{
			SiteLayoutUtility.HideLongTouchGauge(_roadEditState.SelectedTarget?.Fixture);
		}

		private void ShowMultiSelectArea(global::UnityEngine.Ray ray)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock)
			{
				GridPosition touchedTile = SiteLayoutUtility.GetTouchedTile(ray);
				if (!(touchedTile == GridPosition.INVALID_VALUE))
				{
					_roadEditState.EditModel.SetDragStart(touchedTile + ADJUST_MULTI_SELECT_MIN);
					RoadEditState roadEditState = _roadEditState;
					GridPosition aDJUST_MULTI_SELECT_MAX = ADJUST_MULTI_SELECT_MAX;
					roadEditState.EditModel.SetDragEnd(touchedTile + aDJUST_MULTI_SELECT_MAX);
					ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
					layerComponent.InitializeMultiSelectArea();
					layerComponent.SwitchRectangleSprite(isShow: true);
					RoadEditModel editModel = _roadEditState.EditModel;
					layerComponent.DrawMultiSelectArea(editModel.DragStart, editModel.DragEnd, animation: true);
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
					_roadEditState.EditModel.SetDragEnd(touchedTile + ADJUST_MULTI_SELECT_MAX);
					ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
					RoadEditModel editModel = _roadEditState.EditModel;
					layerComponent.DrawMultiSelectArea(end: editModel.DragEnd, start: editModel.DragStart, animation: false);
				}
			}
		}

		public void OnDragEnd(global::UnityEngine.Ray ray)
		{
			FieldCameraManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance;
			if (instance.FieldCamera.IsLock)
			{
				if (_roadEditState == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Runtime.CompilerServices.Unsafe.As<LayoutEditorStateBase>(instance).LockCamera(false);
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode).SwitchRectangleSprite(isShow: false);
				SelectMultiTile();
			}
		}

		private void SelectMultiTile()
		{
			CreatePlannedLayoutDataList();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList;
			if (list != null && global::System.Linq.Enumerable.Any(list))
			{
				_roadEditState.ChangeSubState(SubEditType.Confirm);
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = _roadEditState.EditModel.GetSelectedFixtureCenterPosition();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: true, isShowRotation: false, isEnableDeleteButton: true, isEnableRotation: false, isEnableDecideButton: true, isEnableCancelButton: false), UpdateEditActionSelectorEventData.ContentListSetType.None);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			}
		}

		public void OnReceivePinchInOutEventData(GestureEventData data)
		{
			if (data.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_roadEditState.SelectedTarget?.Fixture);
			}
		}

		public void OnReceiveDuoDragEventData(GestureEventData data)
		{
			if (data.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_roadEditState.SelectedTarget?.Fixture);
			}
		}

		public void OnReceiveDuoTapEventData(GestureEventData data)
		{
			if (data.State == InputState.BEGAN)
			{
				SiteLayoutUtility.HideLongTouchGauge(_roadEditState.SelectedTarget?.Fixture);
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
