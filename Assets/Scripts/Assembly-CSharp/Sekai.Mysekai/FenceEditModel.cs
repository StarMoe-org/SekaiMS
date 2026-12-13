using System.Collections.Generic;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FenceEditModel
	{
		public bool IsSelectMode;

		public MysekaiLayoutType LayoutType { get; private set; } = MysekaiLayoutType.floor;

		public GridPosition DragStart { get; private set; } = GridPosition.INVALID_VALUE;

		public GridPosition DragEnd { get; private set; } = GridPosition.INVALID_VALUE;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData> _selectedTileList { get; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData> _planningDataList { get; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureLayoutData> SelectedTileList => _selectedTileList;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.LayoutPlanningData> PlanningDataList => _planningDataList;

		public FenceTargetData TargetData { get; private set; }

		public GridData PlanningGridData { get; private set; } = new GridData();

		public void ChangeLayoutType(MysekaiLayoutType layoutType)
		{
			LayoutType = layoutType;
		}

		public void SetDragStart(GridPosition dragStart)
		{
			DragStart = dragStart;
		}

		public void SetDragEnd(GridPosition dragEnd)
		{
			DragEnd = dragEnd;
		}

		public void ClearDragStart()
		{
			DragStart = GridPosition.INVALID_VALUE;
		}

		public void SetTargetData(FenceTargetData targetData)
		{
			TargetData = targetData;
		}

		public void ClearTargetData()
		{
			TargetData = null;
		}

		public void ChangeEditMode(bool isSelectMode)
		{
			IsSelectMode = isSelectMode;
		}

		public GridBound CreateGridBound()
		{
			return FieldUtility.CreateGridBound(DragStart, DragEnd);
		}

		public void AddPlanningData(LayoutPlanningData data)
		{
			_planningDataList.Add(data);
		}

		public void ClearPlanningData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData> list = _planningDataList;
			int count = list.Count;
			list.Clear();
		}

		public void AddSelectedTile(FixtureLayoutData data)
		{
			_selectedTileList.Add(data);
		}

		public void ClearSelectedTile()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData> list = _selectedTileList;
			int count = list.Count;
			list.Clear();
		}

		public bool IsSingleTarget()
		{
			if (_planningDataList.IsNullOrEmpty())
			{
				return false;
			}
			return _planningDataList.Count == 1;
		}

		public global::UnityEngine.Vector3 GetSelectedFixtureCenterPosition()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData> ie = _planningDataList;
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			float x;
			float y;
			float z;
			if (((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)ie).IsNullOrEmpty())
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)_planningDataList)
				{
					global::UnityEngine.Vector3 globalPosition = item.Fixture.GlobalPosition;
					float num4 = num + globalPosition.x;
					float num5 = num2 + globalPosition.y;
					num3 += globalPosition.z;
					num2 = num5;
					num = num4;
				}
				int count = ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.LayoutPlanningData>)_planningDataList).Count;
				x = num / (float)count;
				y = num2 / (float)count;
				z = num3 / (float)count;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void ClearPlanningGridData()
		{
			PlanningGridData.RemoveAllTileData();
		}

		public void AddJointData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
		{
			PlanningGridData.AddJointData(fixtureId, uId, layoutData);
		}

		public void RemovePreviewJointData(GridPosition min, global::UnityEngine.Vector3Int size, MysekaiUniqueID uid)
		{
			PlanningGridData.RemoveJointData(min, size, uid);
		}
	}
}
