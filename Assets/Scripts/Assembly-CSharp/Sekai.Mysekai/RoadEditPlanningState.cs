using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.ContentList;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadEditPlanningState : global::Sekai.FSM.IState, IRoadEditState
	{
		private const int REQUIRED_DATA_COUNT = 2;

		private const int ROAD_GRID_SIZE = 2;

		private readonly RoadEditState _roadEditState;

		private const int VECTOR_BORDER = 5;

		private PlacedCountHeadUpDisplay _placedCountHeadUpDisplay;

		private global::System.Threading.CancellationTokenSource _tokenSource;

		private global::System.Threading.CancellationTokenSource _rotateCameraCancellationTokenSource;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> DragTileList { get; set; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();

		private GridPosition _prevDragPos = GridPosition.INVALID_VALUE;

		public RoadEditPlanningState(RoadEditState editState)
		{
			_roadEditState = editState;
		}

		public void OnEnter()
		{
			DragTileList.Clear();
			_roadEditState.EditModel.ClearSelectedTile();
			_roadEditState.RemovePlannedData();
			_roadEditState.UpdatePlacedRoadList();
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			if (layerComponent != null)
			{
				_placedCountHeadUpDisplay = layerComponent.SetupPlacedCountHeadUpDisplay();
				_placedCountHeadUpDisplay.Hide();
			}
		}

		public void OnExit()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _rotateCameraCancellationTokenSource);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _tokenSource);
			Cancel();
			if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialGuide())
			{
				((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.RemoveGuideFixture();
			}
		}

		public void OnUpdate()
		{
		}

		private void UpdateDragTileList(global::UnityEngine.Ray ray)
		{
			GridPosition selectTile = _roadEditState.GetSelectTile(ray);
			GridPosition iNVALID_VALUE = GridPosition.INVALID_VALUE;
			if (selectTile == iNVALID_VALUE)
			{
				return;
			}
			GridPosition first;
			GridPosition position = (first = DragTileList.First());
			GridBound gridBound = default;
			bool flag = new GridBound(position, new global::UnityEngine.Vector3Int(2, 1, 2)).IntersectsXZ(new global::UnityEngine.Vector2Int((int)(selectTile.X & 0xFFFFFFFFL), selectTile.Z));
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = DragTileList;
			if (flag)
			{
				list.Clear();
				list.Add(first);
				return;
			}
			if (list.Count >= 2)
			{
				GridPosition gridPosition = first;
				float length = (selectTile - gridPosition).Magnitude;
				DragTileList = DragTileList.Where((GridPosition grid) => (grid - first).Magnitude <= length).ToList();
				list = DragTileList;
			}
			if (list.Last() != selectTile && !DragTileList.Contains(selectTile))
			{
				DragTileList.Add(selectTile);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SimulateTapPutAsync(global::UnityEngine.Ray ray)
		{
			SetupSimulateEndPointInfo(ray);
			if (DragTileList.Count <= 1)
			{
				return;
			}
			_roadEditState.EditModel.ClearSelectedTile();
			GridPosition gridPosition = DragTileList.First();
			GridPosition dir = DragTileList.Last() - gridPosition;
			sbyte b;
			if ((byte)(sbyte)((uint)(byte)dir.X >> (7 & 7)) << 15 != 0)
			{
				if ((((uint)(0 - ((byte)dir.X | ((byte)dir.Y << 8) | ((byte)dir.Z << 16))) >> 7) & 1) << 7 != 0)
				{
					throw new global::System.OverflowException();
					/*Error near IL_0252: leave MoveNext - await not detected correctly*/;
				}
				if ((byte)(sbyte)((uint)(byte)dir.Z >> (7 & 7)) << 31 != 0)
				{
					b = (sbyte)((byte)0 - (byte)dir.X);
					goto IL_02ba;
				}
				b = (sbyte)((byte)0 - (byte)dir.X);
			}
			else
			{
				if ((byte)(sbyte)((uint)(byte)dir.Z >> (7 & 7)) << 31 != 0)
				{
					b = dir.X;
					goto IL_02ba;
				}
				b = dir.X;
			}
			sbyte b2 = dir.Z;
			goto IL_034c;
			IL_02ba:
			if ((((uint)(0 - (byte)dir.Z) >> 7) & 1) << 7 == 0)
			{
				b2 = (sbyte)((byte)0 - (byte)dir.Z);
			}
			else
			{
				throw new global::System.OverflowException();
				/*Error near IL_0334: leave MoveNext - await not detected correctly*/;
			}
			IL_034c:
			if (b < b2)
			{
				SimulateVertical(gridPosition, dir);
			}
			else
			{
				SimulateHorizontal(gridPosition, dir);
			}
			_tokenSource = new global::System.Threading.CancellationTokenSource();
			RoadEditState roadEditState = _roadEditState;
			RoadEditModel editModel = roadEditState.EditModel;
			await roadEditState.EditView.UpdatePlannedFixtureList(tokenSource: _tokenSource, editor: roadEditState, selectedTileList: (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList);
			UpdatePlanningUI();
		}

		private void UpdatePlanningUI()
		{
			RoadEditModel editModel = _roadEditState.EditModel;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList;
			RoadTargetData targetData = editModel.TargetData;
			int count = ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureLayoutData>)list).Count;
			SiteEditModeUtility.UpdateLayoutCountWithPlanning(global::Sekai.Mysekai.ContentList.ContentListType.Road, targetData.FixtureID, targetData.ColorID, count);
			SiteEditModeUtility.UpdateRemainCount(targetData.FixtureID, targetData.ColorID, count);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SimulateDragPutAsync(global::UnityEngine.Ray ray)
		{
			UpdateDragTileList(ray);
			if (_prevDragPos == DragTileList.Last())
			{
				return;
			}
			_roadEditState.EditModel.ClearSelectedTile();
			GridPosition gridPosition = DragTileList.First();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = DragTileList;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			GridPosition zero = GridPosition.Zero;
			sbyte b = (sbyte)((uint)(byte)zero.X >> (7 & 7));
			int num = (byte)zero.X | ((byte)zero.Y << 8) | ((byte)zero.Z << 16);
			sbyte b2 = (sbyte)((uint)(byte)zero.Z >> (7 & 7));
			sbyte z = zero.Z;
			sbyte b3 = zero.X;
			sbyte b4 = z;
			bool flag = (byte)b2 != 0;
			int num2 = num;
			bool flag2 = (byte)b != 0;
			int num3 = 0;
			while ((uint)num3 <= 4u && num3 < list.Count)
			{
				zero += list[num3] - gridPosition;
				list = DragTileList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = num3 + 1;
				sbyte b5 = (sbyte)((uint)(byte)zero.X >> (7 & 7));
				int num5 = (byte)zero.X | ((byte)zero.Y << 8) | ((byte)zero.Z << 16);
				sbyte b6 = (sbyte)((uint)(byte)zero.Z >> (7 & 7));
				sbyte z2 = zero.Z;
				b3 = zero.X;
				b4 = z2;
				flag = (byte)b6 != 0;
				num2 = num5;
				flag2 = (byte)b5 != 0;
				num3 = num4;
			}
			if (flag2)
			{
				if ((((uint)(0 - num2) >> 7) & 1) << 7 != 0)
				{
					throw new global::System.OverflowException();
					/*Error near IL_03b3: leave MoveNext - await not detected correctly*/;
				}
				b3 = (sbyte)((byte)0 - (byte)b3);
			}
			if (flag)
			{
				if ((((uint)(0 - (byte)b4) >> 7) & 1) << 7 != 0)
				{
					throw new global::System.OverflowException();
					/*Error near IL_071d: leave MoveNext - await not detected correctly*/;
				}
				b4 = (sbyte)((byte)0 - (byte)b4);
			}
			GridPosition dir = DragTileList.Last() - gridPosition;
			if (b3 < b4)
			{
				SimulateVertical(gridPosition, dir);
				SimulateHorizontal(gridPosition + new GridPosition(0, 0, dir.Z - (sbyte)((byte)dir.Z - (byte)(sbyte)((byte)(((uint)((byte)(sbyte)((uint)(byte)dir.Z >> (7 & 7)) + dir.Z) >> 1) & 0x7F) << (1 & 7)))), dir);
			}
			else
			{
				SimulateHorizontal(gridPosition, dir);
				SimulateVertical(gridPosition + new GridPosition(dir.X - (sbyte)((byte)dir.X - (byte)(sbyte)((byte)(((uint)((byte)(sbyte)((uint)(byte)dir.X >> (7 & 7)) + dir.X) >> 1) & 0x7F) << (1 & 7))), 0, 0), dir);
			}
			_tokenSource = new global::System.Threading.CancellationTokenSource();
			RoadEditState roadEditState = _roadEditState;
			RoadEditModel editModel = roadEditState.EditModel;
			await roadEditState.EditView.UpdatePlannedFixtureList(tokenSource: _tokenSource, editor: roadEditState, selectedTileList: (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList);
			UpdatePlacedCountHeadUpDisplay();
			UpdateStartEndMarker(isDrag: true);
			UpdatePlanningData();
			_roadEditState.UpdateConnectPreview();
			_prevDragPos = DragTileList.Last();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RefreshRoadMatrix();
			UpdatePlanningUI();
		}

		private void UpdatePlacedCountHeadUpDisplay()
		{
			RoadTargetData targetData = _roadEditState.EditModel.TargetData;
			int maxPlaceableFixtureCountInCurrentSite = SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID);
			int count = ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureLayoutData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)_roadEditState.EditModel.SelectedTileList).Count;
			_placedCountHeadUpDisplay.UpdateView(maxPlaceableFixtureCountInCurrentSite - count);
			FixtureLayoutData fixtureLayoutData = global::System.Linq.Enumerable.LastOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)_roadEditState.EditModel.SelectedTileList);
			if (fixtureLayoutData != null)
			{
				global::UnityEngine.Vector3 fieldPosition = fixtureLayoutData.GetFieldPosition();
				_placedCountHeadUpDisplay.UpdatePosition(fieldPosition);
			}
		}

		private void UpdateStartEndMarker(bool isDrag)
		{
			RoadEditModel editModel = _roadEditState.EditModel;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> ie = DragTileList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList;
			if (!ie.IsNullOrEmpty())
			{
				if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureLayoutData>)list).Count <= 1)
				{
					HideStartEndMarker();
					return;
				}
				UpdateSequentialFixtureMarkerEventData eventData = new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.Start, isActive: true, global::System.Linq.Enumerable.First(list).GetFieldPosition());
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateSequentialFixtureMarker, eventData);
				UpdateSequentialFixtureMarkerEventData eventData2 = ((!isDrag) ? new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.End, isActive: true, global::System.Linq.Enumerable.Last(list).GetFieldPosition()) : new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.End, isActive: false));
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateSequentialFixtureMarker, eventData2);
			}
			else
			{
				HideStartEndMarker();
			}
		}

		private void HideStartEndMarker()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateSequentialFixtureMarker, new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.Start, isActive: false));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateSequentialFixtureMarker, new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.End, isActive: false));
		}

		private void UpdatePlanningData()
		{
			_roadEditState.EditModel.ClearPlanningData();
			foreach (FixtureController plannedFixture in _roadEditState.EditView.PlannedFixtureList)
			{
				if (plannedFixture.ViewObject.activeSelf)
				{
					LayoutPlanningData data = new LayoutPlanningData(plannedFixture.GetGridPosition(), plannedFixture);
					_roadEditState.EditModel.AddPlanningData(data);
				}
			}
		}

		private void SimulateVertical(GridPosition first, GridPosition dir)
		{
			sbyte b;
			if ((byte)(sbyte)((uint)(byte)dir.Z >> (7 & 7)) << 31 == 0)
			{
				b = dir.Z;
			}
			else
			{
				if ((((uint)(0 - (byte)dir.Z) >> 7) & 1) << 7 != 0)
				{
					throw new global::System.OverflowException();
					return;
				}
				b = (sbyte)((byte)0 - (byte)dir.Z);
			}
			RoadEditModel editModel = _roadEditState.EditModel;
			if (editModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (b < 1)
			{
				return;
			}
			RoadTargetData targetData = editModel.TargetData;
			int num = 0;
			while (true)
			{
				GridPosition gridPosition = default;
				gridPosition = new GridPosition(0, 0, (dir.Z <= 0) ? (-num) : num);
				FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(first + gridPosition, layoutType: _roadEditState.EditModel.LayoutType, gridSize: targetData.GridSize, direction: Direction.Front);
				if (_roadEditState.CanPutRoad(fixtureLayoutData, targetData.FixtureID, simulate: true) && !SiteLayoutUtility.IsOverlapJointObject(_roadEditState.GetGridData(), fixtureLayoutData.Min, targetData.FixtureID, targetData.GridSize))
				{
					int maxPlaceableFixtureCountInCurrentSite = SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID);
					if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureLayoutData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList).Count >= maxPlaceableFixtureCountInCurrentSite)
					{
						break;
					}
					editModel.AddSelectedTile(fixtureLayoutData);
				}
				if (num + 2 >= b)
				{
					break;
				}
				num += 2;
			}
		}

		private void SimulateHorizontal(GridPosition first, GridPosition dir)
		{
			sbyte b;
			if ((byte)(sbyte)((uint)(byte)dir.X >> (7 & 7)) << 15 == 0)
			{
				b = dir.X;
			}
			else
			{
				if ((((uint)(0 - ((byte)dir.X | ((byte)dir.Y << 8) | ((byte)dir.Z << 16))) >> 7) & 1) << 7 != 0)
				{
					throw new global::System.OverflowException();
					return;
				}
				b = (sbyte)((byte)0 - (byte)dir.X);
			}
			RoadEditModel editModel = _roadEditState.EditModel;
			if (editModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			if ((uint)b >> 31 << 31 != 0)
			{
				return;
			}
			RoadTargetData targetData = editModel.TargetData;
			int num = 0;
			while (true)
			{
				GridPosition gridPosition = default;
				gridPosition = new GridPosition((dir.X <= 0) ? (-num) : num, 0, 0);
				FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(first + gridPosition, layoutType: _roadEditState.EditModel.LayoutType, gridSize: targetData.GridSize, direction: Direction.Front);
				if (_roadEditState.CanPutRoad(fixtureLayoutData, targetData.FixtureID, simulate: true) && !SiteLayoutUtility.IsOverlapJointObject(_roadEditState.GetGridData(), fixtureLayoutData.Min, targetData.FixtureID, targetData.GridSize))
				{
					int maxPlaceableFixtureCountInCurrentSite = SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID);
					if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureLayoutData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList).Count >= maxPlaceableFixtureCountInCurrentSite)
					{
						break;
					}
					_roadEditState.EditModel.AddSelectedTile(fixtureLayoutData);
				}
				if (num + 2 > b)
				{
					break;
				}
				num += 2;
			}
		}

		private void SetupTouchStartInfo(global::UnityEngine.Ray ray)
		{
			_roadEditState.RemovePlannedData();
			DragTileList.Clear();
			GridPosition selectTile = _roadEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE)
			{
				return;
			}
			RoadEditModel editModel = _roadEditState.EditModel;
			FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(selectTile, editModel.TargetData.GridSize, Direction.Front, editModel.LayoutType);
			RoadEditState roadEditState = _roadEditState;
			if (!roadEditState.CanPutRoad(fixtureLayoutData, roadEditState.EditModel.TargetData.FixtureID, simulate: false))
			{
				return;
			}
			if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				if (!((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.CanFinishTapNavigation(selectTile))
				{
					return;
				}
				MysekaiTutorialUtility.HideAllEditNavigation();
				((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.ShowSwipeNavigation();
			}
			_roadEditState.EditModel.SetDragStart(selectTile);
			DragTileList.Add(selectTile);
			_roadEditState.EditModel.AddSelectedTile(fixtureLayoutData);
		}

		private void SetupSimulateEndPointInfo(global::UnityEngine.Ray ray)
		{
			if (DragTileList.Count < 1)
			{
				return;
			}
			GridPosition selectTile = _roadEditState.GetSelectTile(ray);
			if (!(selectTile == GridPosition.INVALID_VALUE))
			{
				RoadEditModel editModel = _roadEditState.EditModel;
				FixtureLayoutData layout = new FixtureLayoutData(selectTile, editModel.TargetData.GridSize, Direction.Front, editModel.LayoutType);
				RoadEditState roadEditState = _roadEditState;
				if (roadEditState.CanPutRoad(layout, roadEditState.EditModel.TargetData.FixtureID, simulate: true))
				{
					DragTileList.Add(selectTile);
				}
			}
		}

		private void FinishPlanning()
		{
			_roadEditState.EditModel.ClearPlanningData();
			foreach (FixtureController item in _roadEditState.EditView.PlannedFixtureList.Where((FixtureController fixture) => fixture.ViewObject.activeSelf).ToList())
			{
				LayoutPlanningData data = new LayoutPlanningData(item.GetGridPosition(), item);
				_roadEditState.EditModel.AddPlanningData(data);
			}
		}

		private bool CanTap(GestureEventData eventData)
		{
			if (eventData.State == InputState.END)
			{
				RoadTargetData targetData = _roadEditState.EditModel.TargetData;
				if (targetData == null)
				{
					return false;
				}
				return SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID) > 0;
			}
			return false;
		}

		private bool CanDragStart(global::UnityEngine.Ray ray)
		{
			RoadEditModel editModel = _roadEditState.EditModel;
			if (editModel.TargetData != null)
			{
				if (editModel.DragStart == GridPosition.INVALID_VALUE)
				{
					return false;
				}
				FixtureController touchedFixture = _roadEditState.GetTouchedFixture(ray);
				if (touchedFixture == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = _roadEditState.EditView.PlannedFixtureList.GetEnumerator();
				bool flag;
				int num;
				while (true)
				{
					try
					{
						flag = enumerator.MoveNext();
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
					if (flag)
					{
						if (enumerator.Current != touchedFixture)
						{
							continue;
						}
						num = 7;
					}
					else
					{
						num = 8;
					}
					enumerator.Dispose();
					break;
				}
				return flag && num == 7;
			}
			return false;
		}

		private bool CanDrag()
		{
			RoadEditModel editModel = _roadEditState.EditModel;
			if (editModel.TargetData != null)
			{
				if (editModel.DragStart == GridPosition.INVALID_VALUE)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock;
			}
			return false;
		}

		private bool CanDragEnd()
		{
			RoadEditModel editModel = _roadEditState.EditModel;
			if (editModel.TargetData != null)
			{
				if (editModel.DragStart == GridPosition.INVALID_VALUE)
				{
					return false;
				}
				return global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)_roadEditState.EditModel.SelectedTileList);
			}
			return false;
		}

		public void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			if (!CanTap(eventData))
			{
				return;
			}
			if (DragTileList.IsNullOrEmpty())
			{
				OnTapFirstPoint(ray).Forget();
				return;
			}
			OnTapEndPoint(ray).Forget();
			if (_placedCountHeadUpDisplay != null)
			{
				_placedCountHeadUpDisplay.Hide();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnTapFirstPoint(global::UnityEngine.Ray ray)
		{
			SetupTouchStartInfo(ray);
			_tokenSource = new global::System.Threading.CancellationTokenSource();
			RoadEditState roadEditState = _roadEditState;
			RoadEditModel editModel = roadEditState.EditModel;
			await roadEditState.EditView.UpdatePlannedFixtureList(tokenSource: _tokenSource, editor: roadEditState, selectedTileList: (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)editModel.SelectedTileList);
			if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.FixtureLayoutData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)_roadEditState.EditModel.SelectedTileList).Count > 0)
			{
				_placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
				UpdatePlanningUI();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnTapEndPoint(global::UnityEngine.Ray ray)
		{
			await SimulateTapPutAsync(ray);
			if (!DragTileList.IsNullOrEmpty())
			{
				FinishPlanning();
				UpdateStartEndMarker(isDrag: false);
				_roadEditState.UpdateConnectPreview();
				ShowActionSelector();
				if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialGuid())
				{
					ShowTapNavigationDecideButton();
				}
			}
		}

		public void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
		}

		public void OnDragStart(global::UnityEngine.Ray ray)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.None);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			RoadEditState roadEditState = _roadEditState;
			roadEditState.EditModel.SetDragStart(roadEditState.GetSelectTile(ray));
			if (CanDragStart(ray))
			{
				_roadEditState.LockCamera(isLock: true);
				_placedCountHeadUpDisplay.Show();
				UpdateStartEndMarker(isDrag: true);
			}
			else
			{
				_roadEditState.EditModel.ClearDragStart();
				HideStartEndMarker();
			}
		}

		public void OnDrag(global::UnityEngine.Ray ray)
		{
			if (CanDrag())
			{
				SimulateDragPutAsync(ray).Forget();
			}
			else if (!DragTileList.IsNullOrEmpty())
			{
				UpdatePlacedCountHeadUpDisplay();
			}
		}

		public void OnDragEnd(global::UnityEngine.Ray ray)
		{
			if (!DragTileList.IsNullOrEmpty())
			{
				if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialGuid())
				{
					OnDragEndCaseTutorial();
				}
				else
				{
					OnDragEndCaseNormal();
				}
			}
		}

		private void OnDragEndCaseNormal()
		{
			ShowActionSelector();
			_roadEditState.LockCamera(isLock: false);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = DragTileList;
			PlacedCountHeadUpDisplay placedCountHeadUpDisplay = _placedCountHeadUpDisplay;
			if (list.Count > 1)
			{
				placedCountHeadUpDisplay.Hide();
				UpdateStartEndMarker(isDrag: false);
			}
			else
			{
				placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
			}
		}

		private void OnDragEndCaseTutorial()
		{
			ShowActionSelector();
			if (!((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				_roadEditState.LockCamera(isLock: false);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = DragTileList;
			PlacedCountHeadUpDisplay placedCountHeadUpDisplay = _placedCountHeadUpDisplay;
			if (list.Count > 1)
			{
				placedCountHeadUpDisplay.Hide();
				UpdateStartEndMarker(isDrag: false);
				ShowTapNavigationDecideButton();
			}
			else
			{
				placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
			}
		}

		public void OnPushLayoutCheckButton()
		{
			Cancel();
		}

		public void OnClickDecideButton()
		{
			PutRoad().Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialGuid())
			{
				((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.SaveNavigatedData();
				((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.RemoveNavigationData();
			}
		}

		public void OnClickCancelButton()
		{
			Cancel();
		}

		public void OnReceivePinchInOutEventData(GestureEventData data)
		{
			if (DragTileList.IsNullOrEmpty())
			{
				return;
			}
			switch (data.State)
			{
			case InputState.BEGAN:
			{
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				_placedCountHeadUpDisplay.Hide();
				HideStartEndMarker();
				break;
			}
			case InputState.END:
				ShowActionSelector();
				if (DragTileList.Count > 1)
				{
					UpdateStartEndMarker(isDrag: false);
					break;
				}
				_placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
				break;
			}
		}

		public void OnReceiveDuoDragEventData(GestureEventData data)
		{
			if (DragTileList.IsNullOrEmpty())
			{
				return;
			}
			switch (data.State)
			{
			case InputState.BEGAN:
			{
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				HideStartEndMarker();
				break;
			}
			case InputState.END:
				ShowActionSelector();
				if (DragTileList.Count > 1)
				{
					UpdateStartEndMarker(isDrag: false);
					break;
				}
				_placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
				break;
			}
		}

		public void OnReceiveDuoTapEventData(GestureEventData data)
		{
		}

		private void ShowActionSelector()
		{
			if (!((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList).IsNullOrEmpty())
			{
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = _roadEditState.EditModel.GetSelectedFixtureCenterPosition();
				bool isEnableDecideButton = IsEnableDecideButton();
				ActionSelectorVisibility actionSelectorVisibility = default;
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(selectedFixtureCenterPosition, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: false, isShowRotation: false, isEnableDeleteButton: false, isEnableRotation: false, isEnableDecideButton, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			}
		}

		private void ShowTapNavigationDecideButton()
		{
			if (IsEnableDecideButton())
			{
				global::Sekai.UI.CustomButton decideButton = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode).DecideButton;
				global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
				MysekaiUtility.EnableGestureLayer(isEnable: false);
				global::UnityEngine.Vector3 pos = _roadEditState.EditModel.GetSelectedFixtureCenterPosition();
				GridBound gridBound = _roadEditState.EditModel.CreateGridBound();
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.None);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
				HideStartEndMarker();
				FocusOnLayoutEditEventData eventData2 = new FocusOnLayoutEditEventData(pos, onFocusCompleted: () =>
				{
					global::UnityEngine.Vector3 position = pos;
					ActionSelectorVisibility actionSelectorVisibility = default;
					UpdateEditActionSelectorEventData eventData3 = new UpdateEditActionSelectorEventData(position, new ActionSelectorVisibility(isShowSelector: true, isShowDeleteButton: false, isShowRotation: false, isEnableDeleteButton: false, isEnableRotation: false, isEnableDecideButton: true, isEnableCancelButton: true), UpdateEditActionSelectorEventData.ContentListSetType.Hide);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData3);
					global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
					MysekaiUtility.EnableGestureLayer(isEnable: true);
					UpdateStartEndMarker(isDrag: false);
					SiteLayoutEditor roadEditState = ((LayoutEditorStateBase)_roadEditState).Owner;
					global::Sekai.UI.CustomButton customButton = decideButton;
					roadEditState.TutorialGuideController.ShowUITapNavigate(customButton.gameObject, decideButton);
				}, focusTargetSize: new global::UnityEngine.Vector3
				{
					x = gridBound.TileCount.x,
					y = gridBound.TileCount.y,
					z = gridBound.TileCount.z
				}, isZoomSupport: false);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnLayoutEdit, eventData2);
				MysekaiTutorialUtility.HideAllEditNavigation();
			}
		}

		private bool IsEnableDecideButton()
		{
			if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				GridPosition lastPlanningCenter = GetLastPlanningCenter();
				return ((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.CanFinishSwipeNavigation(lastPlanningCenter);
			}
			global::System.Exception ex2;
			bool result;
			if (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialGuide())
			{
				global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.LayoutPlanningData> enumerator = ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList).GetEnumerator();
				bool flag;
				try
				{
					LayoutPlanningData current;
					do
					{
						flag = enumerator.MoveNext();
						if (!flag)
						{
							break;
						}
						current = enumerator.Current;
					}
					while (((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.CanFinishTutorialGuide(current.Fixture));
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						result = true;
						enumerator.Dispose();
						goto IL_0232;
					}
					result = true;
					goto IL_0232;
				}
				if (enumerator != null)
				{
					result = !flag;
					ex2 = null;
					enumerator.Dispose();
					goto IL_0232;
				}
				result = !flag;
				ex2 = null;
			}
			else
			{
				return true;
			}
			IL_0232:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}

		private GridPosition GetLastPlanningCenter()
		{
			return global::System.Linq.Enumerable.LastOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)_roadEditState.EditModel.SelectedTileList)?.Center ?? GridPosition.INVALID_VALUE;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PutRoad()
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::Sekai.ScreenManager.Instance);
			await CreateRoad();
			_roadEditState.RemoveOverlapRoad();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
			((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.UpdateGuideStatus();
			ClearPlanningData();
			HideStartEndMarker();
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.UpdateConnectRoad();
			RoadEditState roadEditState = _roadEditState;
			roadEditState.SetFocus(roadEditState.EditModel.LayoutType);
			RoadTargetData targetData = _roadEditState.EditModel.TargetData;
			UpdateFixtureEventData eventData = new UpdateFixtureEventData(targetData.FixtureID, targetData.ColorID);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, eventData);
			RoadTargetData targetData2 = _roadEditState.EditModel.TargetData;
			SiteEditModeUtility.UpdateRemainCount(targetData2.FixtureID, targetData2.ColorID, 0);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateRoad()
		{
			if (!global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController>> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController>>();
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)_roadEditState.EditModel.PlanningDataList)
			{
				FixtureController fixture = item.Fixture;
				if (_roadEditState.CanPutRoad(fixture.LayoutData, item.Fixture.FixtureId, simulate: false))
				{
					GridData gridData = _roadEditState.GetGridData();
					FixtureLayoutData layoutData = item.Fixture.LayoutData;
					if (!SiteLayoutUtility.IsOverlapJointObject(gridData, layoutData.Min, item.Fixture.FixtureId, item.Fixture.GridSizeOrigin))
					{
						RoadEditState roadEditState = _roadEditState;
						FixtureController fixture2 = item.Fixture;
						list.Add(roadEditState.EditView.PutFixture(roadEditState, fixture2.LayoutData));
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.AddSiteLayoutedData(item.Fixture);
					}
				}
			}
			FixtureController[] fixtureControllers = await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_housing_finish");
			MysekaiFixtureUtility.ShowFieldPlacementEffect(fixtureControllers);
			_roadEditState.RemovePlannedData();
		}

		private void Cancel()
		{
			ClearPlanningData();
			HideStartEndMarker();
			_roadEditState.UpdatePlacedRoadList();
			_roadEditState.UpdateConnectPreview();
			RoadEditState roadEditState = _roadEditState;
			roadEditState.SetFocus(roadEditState.EditModel.LayoutType);
			if (_placedCountHeadUpDisplay != null)
			{
				_placedCountHeadUpDisplay.Hide();
			}
			if (!((LayoutEditorStateBase)_roadEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			}
			RoadTargetData targetData = _roadEditState.EditModel.TargetData;
			if (targetData != null)
			{
				SiteEditModeUtility.UpdateRemainCount(targetData.FixtureID, targetData.ColorID, 0);
			}
		}

		private void ClearPlanningData()
		{
			GridPosition iNVALID_VALUE = GridPosition.INVALID_VALUE;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = DragTileList;
			_prevDragPos = iNVALID_VALUE;
			list.Clear();
			_roadEditState.RemovePlannedData();
			_roadEditState.EditModel.ClearDragStart();
			_roadEditState.EditModel.ClearSelectedTile();
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.None);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		public void OnClickCameraRotationButton()
		{
			if (!DragTileList.IsNullOrEmpty())
			{
				DelayUpdateHUD().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask DelayUpdateHUD()
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			_placedCountHeadUpDisplay.Hide();
			HideStartEndMarker();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _rotateCameraCancellationTokenSource);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(SiteLayoutUtility.ROTATE_CAMERA_DURATION), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _rotateCameraCancellationTokenSource.Token);
			_rotateCameraCancellationTokenSource?.Token.ThrowIfCancellationRequested();
			ShowActionSelector();
			if (DragTileList.Count > 1)
			{
				UpdateStartEndMarker(isDrag: false);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _rotateCameraCancellationTokenSource);
			}
			else
			{
				_placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
			}
		}
	}
}
