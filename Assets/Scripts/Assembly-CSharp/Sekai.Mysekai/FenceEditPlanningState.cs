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
	public class FenceEditPlanningState : global::Sekai.FSM.IState, IFenceEditState
	{
		private const int REQUIRED_DATA_COUNT = 2;

		private const int FENCE_GRID_SIZE = 2;

		private readonly FenceEditState _fenceEditState;

		private PlacedCountHeadUpDisplay _placedCountHeadUpDisplay;

		private global::System.Threading.CancellationTokenSource _ct;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> DragTileList { get; set; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();

		private GridPosition _prevDragPos = GridPosition.INVALID_VALUE;

		public FenceEditPlanningState(FenceEditState editState)
		{
			_fenceEditState = editState;
		}

		public void OnEnter()
		{
			DragTileList.Clear();
			_fenceEditState.EditorModel.ClearSelectedTile();
			_fenceEditState.RemovePlannedData();
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
			ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
			if (layerComponent != null)
			{
				_placedCountHeadUpDisplay = layerComponent.SetupPlacedCountHeadUpDisplay();
				_placedCountHeadUpDisplay.Hide();
			}
		}

		public void OnExit()
		{
			Cancel();
			if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialGuide())
			{
				((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.RemoveGuideFixture();
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _ct);
		}

		public void OnUpdate()
		{
		}

		private void UpdateDragTileList(global::UnityEngine.Ray ray)
		{
			GridPosition selectTile = _fenceEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE || DragTileList.First() == selectTile)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = DragTileList;
			if (list.Count >= 2)
			{
				GridPosition first;
				float length = (selectTile - (first = DragTileList.First())).Magnitude;
				DragTileList = DragTileList.Where((GridPosition grid) => (grid - first).Magnitude <= length).ToList();
				list = DragTileList;
			}
			if (list.Last() != selectTile)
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
			_fenceEditState.EditorModel.ClearSelectedTile();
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
			FenceEditState fenceEditState = _fenceEditState;
			FenceEditModel editorModel = fenceEditState.EditorModel;
			await fenceEditState.EditorView.UpdatePlannedFixtureList(fenceEditState, editorModel.SelectedTileList);
			UpdatePlanningUI();
		}

		private void UpdatePlanningUI()
		{
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			FenceTargetData targetData = editorModel.TargetData;
			int count = editorModel.SelectedTileList.Count;
			SiteEditModeUtility.UpdateLayoutCountWithPlanning(global::Sekai.Mysekai.ContentList.ContentListType.Fence, targetData.FixtureID, targetData.ColorID, count);
			SiteEditModeUtility.UpdateRemainCount(targetData.FixtureID, targetData.ColorID, count);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SimulateDragPutAsync(global::UnityEngine.Ray ray)
		{
			UpdateDragTileList(ray);
			if (_prevDragPos == DragTileList.Last())
			{
				return;
			}
			_fenceEditState.EditorModel.ClearSelectedTile();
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
					/*Error near IL_06f1: leave MoveNext - await not detected correctly*/;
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
			FenceEditState fenceEditState = _fenceEditState;
			FenceEditModel editorModel = fenceEditState.EditorModel;
			await fenceEditState.EditorView.UpdatePlannedFixtureList(fenceEditState, editorModel.SelectedTileList);
			UpdatePlacedCountHeadUpDisplay();
			UpdateStartEndMarker(isDrag: true);
			UpdatePlanningData();
			_fenceEditState.UpdateConnectPreview();
			_prevDragPos = DragTileList.Last();
			UpdatePlanningUI();
		}

		private void UpdatePlacedCountHeadUpDisplay()
		{
			FenceTargetData targetData = _fenceEditState.EditorModel.TargetData;
			int maxPlaceableFixtureCountInCurrentSite = SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID);
			int count = _fenceEditState.EditorModel.SelectedTileList.Count;
			_placedCountHeadUpDisplay.UpdateView(maxPlaceableFixtureCountInCurrentSite - count);
			FixtureLayoutData fixtureLayoutData = _fenceEditState.EditorModel.SelectedTileList.LastOrDefault();
			if (fixtureLayoutData != null)
			{
				global::UnityEngine.Vector3 fieldPosition = fixtureLayoutData.GetFieldPosition();
				_placedCountHeadUpDisplay.UpdatePosition(fieldPosition);
			}
		}

		private void UpdateStartEndMarker(bool isDrag)
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureLayoutData> selectedTileList = _fenceEditState.EditorModel.SelectedTileList;
			if (!DragTileList.IsNullOrEmpty())
			{
				if (selectedTileList.Count <= 1)
				{
					HideStartEndMarker();
					return;
				}
				UpdateSequentialFixtureMarkerEventData eventData = new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.Start, isActive: true, selectedTileList.First().GetFieldPosition());
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateSequentialFixtureMarker, eventData);
				UpdateSequentialFixtureMarkerEventData eventData2 = ((!isDrag) ? new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.End, isActive: true, selectedTileList.Last().GetFieldPosition()) : new UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType.End, isActive: false));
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
			_fenceEditState.EditorModel.ClearPlanningData();
			foreach (FixtureController plannedFixture in _fenceEditState.EditorView.PlannedFixtureList)
			{
				if (plannedFixture.ViewObject.activeSelf)
				{
					LayoutPlanningData data = new LayoutPlanningData(plannedFixture.GetGridPosition(), plannedFixture);
					_fenceEditState.EditorModel.AddPlanningData(data);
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
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			if (editorModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (b < 1)
			{
				return;
			}
			FenceTargetData targetData = editorModel.TargetData;
			int num = 0;
			while (true)
			{
				GridPosition gridPosition = default;
				gridPosition = new GridPosition(0, 0, (dir.Z <= 0) ? (-num) : num);
				FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(first + gridPosition, layoutType: _fenceEditState.EditorModel.LayoutType, gridSize: targetData.GridSize, direction: Direction.Right);
				if (_fenceEditState.CanPutFence(fixtureLayoutData, targetData.FixtureID, simulate: true) && !SiteLayoutUtility.IsOverlapJointObject(_fenceEditState.GetGridData(), fixtureLayoutData.Min, targetData.FixtureID, targetData.GridSize))
				{
					int maxPlaceableFixtureCountInCurrentSite = SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID);
					if (editorModel.SelectedTileList.Count >= maxPlaceableFixtureCountInCurrentSite)
					{
						break;
					}
					editorModel.AddSelectedTile(fixtureLayoutData);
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
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			if (editorModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			if ((uint)b >> 31 << 31 != 0)
			{
				return;
			}
			FenceTargetData targetData = editorModel.TargetData;
			int num = 0;
			while (true)
			{
				GridPosition gridPosition = default;
				gridPosition = new GridPosition((dir.X <= 0) ? (-num) : num, 0, 0);
				FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(first + gridPosition, layoutType: _fenceEditState.EditorModel.LayoutType, gridSize: targetData.GridSize, direction: Direction.Front);
				if (CanPutFence(fixtureLayoutData, targetData.FixtureID) && !SiteLayoutUtility.IsOverlapJointObject(_fenceEditState.GetGridData(), fixtureLayoutData.Min, targetData.FixtureID, targetData.GridSize))
				{
					int maxPlaceableFixtureCountInCurrentSite = SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(targetData.FixtureID, targetData.ColorID);
					if (editorModel.SelectedTileList.Count >= maxPlaceableFixtureCountInCurrentSite)
					{
						break;
					}
					_fenceEditState.EditorModel.AddSelectedTile(fixtureLayoutData);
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
			_fenceEditState.RemovePlannedData();
			DragTileList.Clear();
			GridPosition selectTile = _fenceEditState.GetSelectTile(ray);
			if (selectTile == GridPosition.INVALID_VALUE)
			{
				return;
			}
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			FixtureLayoutData fixtureLayoutData = new FixtureLayoutData(selectTile, editorModel.TargetData.GridSize, Direction.Front, editorModel.LayoutType);
			if (!CanPutFence(fixtureLayoutData, _fenceEditState.EditorModel.TargetData.FixtureID))
			{
				return;
			}
			if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				if (!((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.CanFinishTapNavigation(selectTile))
				{
					return;
				}
				MysekaiTutorialUtility.HideAllEditNavigation();
				((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.ShowSwipeNavigation();
			}
			_fenceEditState.EditorModel.SetDragStart(selectTile);
			DragTileList.Add(selectTile);
			_fenceEditState.EditorModel.AddSelectedTile(fixtureLayoutData);
		}

		private void SetupSimulateEndPointInfo(global::UnityEngine.Ray ray)
		{
			if (DragTileList.Count < 1)
			{
				return;
			}
			GridPosition selectTile = _fenceEditState.GetSelectTile(ray);
			if (!(selectTile == GridPosition.INVALID_VALUE))
			{
				FenceEditModel editorModel = _fenceEditState.EditorModel;
				if (CanPutFence(new FixtureLayoutData(selectTile, editorModel.TargetData.GridSize, Direction.Front, editorModel.LayoutType), _fenceEditState.EditorModel.TargetData.FixtureID))
				{
					DragTileList.Add(selectTile);
				}
			}
		}

		private bool CanTap(GestureEventData eventData)
		{
			if (eventData.State == InputState.END)
			{
				FenceTargetData targetData = _fenceEditState.EditorModel.TargetData;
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
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			if (editorModel.TargetData != null)
			{
				if (editorModel.DragStart == GridPosition.INVALID_VALUE)
				{
					return false;
				}
				FixtureController touchedFixture = _fenceEditState.GetTouchedFixture(ray);
				if (touchedFixture == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = _fenceEditState.EditorView.PlannedFixtureList.GetEnumerator();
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
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			if (editorModel.TargetData != null)
			{
				if (editorModel.DragStart == GridPosition.INVALID_VALUE)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.IsLock;
			}
			return false;
		}

		private bool CanDragEnd()
		{
			FenceEditModel editorModel = _fenceEditState.EditorModel;
			if (editorModel.TargetData != null)
			{
				if (editorModel.DragStart == GridPosition.INVALID_VALUE)
				{
					return false;
				}
				return _fenceEditState.EditorModel.SelectedTileList.Any();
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
			FenceEditState fenceEditState = _fenceEditState;
			FenceEditModel editorModel = fenceEditState.EditorModel;
			await fenceEditState.EditorView.UpdatePlannedFixtureList(fenceEditState, editorModel.SelectedTileList);
			if (_fenceEditState.EditorModel.SelectedTileList.Count > 0)
			{
				_placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
				UpdatePlanningData();
				_fenceEditState.UpdateConnectPreview();
				UpdatePlanningUI();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnTapEndPoint(global::UnityEngine.Ray ray)
		{
			await SimulateTapPutAsync(ray);
			if (!DragTileList.IsNullOrEmpty())
			{
				UpdatePlanningData();
				UpdateStartEndMarker(isDrag: false);
				_fenceEditState.UpdateConnectPreview();
				ShowActionSelector();
				if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialGuid())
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
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.EditorModel.SetDragStart(fenceEditState.GetSelectTile(ray));
			bool flag = CanDragStart(ray);
			FenceEditState fenceEditState2 = _fenceEditState;
			if (flag)
			{
				fenceEditState2.LockCamera(isLock: true);
				_placedCountHeadUpDisplay.Show();
				UpdateStartEndMarker(isDrag: true);
			}
			else
			{
				fenceEditState2.EditorModel.ClearDragStart();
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
				if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialGuid())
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
			_fenceEditState.LockCamera(isLock: false);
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
			if (!((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				_fenceEditState.LockCamera(isLock: false);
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
			PutFence().Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialGuid())
			{
				((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.SaveNavigatedData();
				((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.RemoveNavigationData();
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

		public void OnReceiveDuoTapEventData(GestureEventData data)
		{
		}

		private async global::Cysharp.Threading.Tasks.UniTask PutFence()
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::Sekai.ScreenManager.Instance);
			await CreateFence();
			_fenceEditState.RemoveOverlapFence();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
			((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.UpdateGuideStatus();
			ClearPlanningData();
			HideStartEndMarker();
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(fenceEditState.EditorModel.LayoutType);
			FenceTargetData targetData = _fenceEditState.EditorModel.TargetData;
			UpdateFixtureEventData eventData = new UpdateFixtureEventData(targetData.FixtureID, targetData.ColorID);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, eventData);
			FenceTargetData targetData2 = _fenceEditState.EditorModel.TargetData;
			SiteEditModeUtility.UpdateRemainCount(targetData2.FixtureID, targetData2.ColorID, 0);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateFence()
		{
			if (!_fenceEditState.EditorModel.PlanningDataList.Any())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController>> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController>>();
			foreach (LayoutPlanningData planningData in _fenceEditState.EditorModel.PlanningDataList)
			{
				FixtureController fixture = planningData.Fixture;
				if (_fenceEditState.CanPutFence(fixture.LayoutData, planningData.Fixture.FixtureId, simulate: false))
				{
					GridData gridData = _fenceEditState.GetGridData();
					FixtureLayoutData layoutData = planningData.Fixture.LayoutData;
					if (!SiteLayoutUtility.IsOverlapJointObject(gridData, layoutData.Min, planningData.Fixture.FixtureId, planningData.Fixture.GridSizeOrigin))
					{
						FenceEditState fenceEditState = _fenceEditState;
						FixtureController fixture2 = planningData.Fixture;
						list.Add(fenceEditState.EditorView.PutFixture(fenceEditState, fixture2.LayoutData));
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.AddSiteLayoutedData(planningData.Fixture);
					}
				}
			}
			FixtureController[] fixtureControllers = await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_housing_finish");
			MysekaiFixtureUtility.ShowFieldPlacementEffect(fixtureControllers);
			_fenceEditState.RemovePlannedData();
		}

		private void ShowActionSelector()
		{
			if (!_fenceEditState.EditorModel.PlanningDataList.IsNullOrEmpty())
			{
				global::UnityEngine.Vector3 selectedFixtureCenterPosition = _fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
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
				global::UnityEngine.Vector3 pos = _fenceEditState.EditorModel.GetSelectedFixtureCenterPosition();
				GridBound gridBound = _fenceEditState.EditorModel.CreateGridBound();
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
					SiteLayoutEditor fenceEditState = ((LayoutEditorStateBase)_fenceEditState).Owner;
					global::Sekai.UI.CustomButton customButton = decideButton;
					fenceEditState.TutorialGuideController.ShowUITapNavigate(customButton.gameObject, decideButton);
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
			if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				GridPosition lastPlanningCenter = GetLastPlanningCenter();
				return ((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.CanFinishSwipeNavigation(lastPlanningCenter);
			}
			global::System.Exception ex2;
			bool result;
			if (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialGuide())
			{
				global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.LayoutPlanningData> enumerator = _fenceEditState.EditorModel.PlanningDataList.GetEnumerator();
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
					while (((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.CanFinishTutorialGuide(current.Fixture));
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						result = true;
						enumerator.Dispose();
						goto IL_022d;
					}
					result = true;
					goto IL_022d;
				}
				if (enumerator != null)
				{
					result = !flag;
					ex2 = null;
					enumerator.Dispose();
					goto IL_022d;
				}
				result = !flag;
				ex2 = null;
			}
			else
			{
				return true;
			}
			IL_022d:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}

		private GridPosition GetLastPlanningCenter()
		{
			return _fenceEditState.EditorModel.SelectedTileList.LastOrDefault()?.Center ?? GridPosition.INVALID_VALUE;
		}

		private void Cancel()
		{
			ClearPlanningData();
			HideStartEndMarker();
			_fenceEditState.UpdatePlacedFenceList();
			_fenceEditState.UpdateConnectFence();
			FenceEditState fenceEditState = _fenceEditState;
			fenceEditState.SetFocus(fenceEditState.EditorModel.LayoutType);
			_placedCountHeadUpDisplay.Hide();
			if (!((LayoutEditorStateBase)_fenceEditState).Owner.TutorialGuideController.IsTutorialNavigation())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			}
			FenceTargetData targetData = _fenceEditState.EditorModel.TargetData;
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
			_fenceEditState.RemovePlannedData();
			_fenceEditState.EditorModel.ClearDragStart();
			_fenceEditState.EditorModel.ClearSelectedTile();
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
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(SiteLayoutUtility.ROTATE_CAMERA_DURATION), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct.Token);
			_ct?.Token.ThrowIfCancellationRequested();
			ShowActionSelector();
			if (DragTileList.Count > 1)
			{
				UpdateStartEndMarker(isDrag: false);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _ct);
			}
			else
			{
				_placedCountHeadUpDisplay.Show();
				UpdatePlacedCountHeadUpDisplay();
			}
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
							GridPosition target;
							GridPosition gridPosition2 = (target = min + new GridPosition(num, 0, num2));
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
									if (fixture != null)
									{
										if (fixture.FixtureId != fixtureId)
										{
											return false;
										}
										if (_fenceEditState.EditorModel.SelectedTileList.Any((FixtureLayoutData data) => data.IsInGrid(target)))
										{
											return false;
										}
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
	}
}
