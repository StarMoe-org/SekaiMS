using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Unity.Collections.LowLevel.Unsafe;

namespace Sekai.Mysekai.HUD
{
	public sealed class GridModel
	{
		public readonly Grid2DModel FloorGridModel;

		public readonly WallGridModel WallGridModel;

		private static readonly global::Sekai.Mysekai.MysekaiLayoutType[] TargetLayoutTypes = new global::Sekai.Mysekai.MysekaiLayoutType[6]
		{
			global::Sekai.Mysekai.MysekaiLayoutType.floor,
			global::Sekai.Mysekai.MysekaiLayoutType.rug,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_back,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_front,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_left,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_right
		};

		private static readonly global::Sekai.Mysekai.MysekaiLayoutType[] WallLayoutTypes = new global::Sekai.Mysekai.MysekaiLayoutType[4]
		{
			global::Sekai.Mysekai.MysekaiLayoutType.wall_back,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_front,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_left,
			global::Sekai.Mysekai.MysekaiLayoutType.wall_right
		};

		public GridModel(global::Sekai.Mysekai.GridBound roomBound)
		{
			FloorGridModel = new Grid2DModel(GridType.Floor, roomBound);
			WallGridModel = new WallGridModel(roomBound);
		}

		public void SetFocus(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, [global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.Mysekai.FixtureController editFixture, out global::Sekai.Mysekai.GridBound highlightBound)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> enumerable = CalculateHighlightGridBounds(editFixture, highlightBound = editFixture?.BoundingBox ?? global::Sekai.Mysekai.GridBound.Zero);
			global::Sekai.Mysekai.GridBound[] highlightGridBoundsArray = enumerable.ToArray();
			UpdateFillDataForAllLayouts(siteLayoutEditor, layoutTypeFlags, enumerable, editFixture);
			UpdateFloorGridModel(layoutTypeFlags, canPlaceFixture, editFixture, highlightGridBoundsArray);
			UpdateWallGridModels(layoutTypeFlags, canPlaceFixture, highlightGridBoundsArray);
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> CalculateHighlightGridBounds(global::Sekai.Mysekai.FixtureController editFixture, global::Sekai.Mysekai.GridBound highlightBound)
		{
			if (editFixture != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> addUsingGridBoundList = editFixture.GetAddUsingGridBoundList();
				if (addUsingGridBoundList != null)
				{
					return addUsingGridBoundList.Append(highlightBound);
				}
				return new global::Sekai.Mysekai.GridBound[1] { highlightBound };
			}
			return new global::Sekai.Mysekai.GridBound[1] { highlightBound };
		}

		private void UpdateFillDataForAllLayouts(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> highlightGridBounds, global::Sekai.Mysekai.FixtureController editFixture)
		{
			global::Sekai.Mysekai.MysekaiLayoutType[] targetLayoutTypes = TargetLayoutTypes;
			int num = targetLayoutTypes.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			int num4 = -32;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Mysekai.MysekaiLayoutType mysekaiLayoutType = targetLayoutTypes[(nint)(num4 + 32L)];
				if (((int)mysekaiLayoutType & ~(int)layoutTypeFlags) == 0)
				{
					UpdateFillDataForLayout(siteLayoutEditor, mysekaiLayoutType, highlightGridBounds, editFixture);
				}
				int num5 = targetLayoutTypes.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
				num4++;
			}
		}

		private void UpdateFillDataForLayout(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutType, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> highlightGridBounds, global::Sekai.Mysekai.FixtureController editFixture)
		{
			global::Sekai.Mysekai.MysekaiLayoutType layoutType2 = layoutType;
			Grid2DFillDataTable fillData = GetFillData(GetGridType(layoutType));
			if (fillData != null)
			{
				fillData.ResetFill();
				Grid2DTileTable tileTable = fillData.TileTable;
				global::Sekai.Mysekai.SiteLayoutUtility.GetDeadZoneBounds(tileTable, siteLayoutEditor, layoutType2);
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> highlightBounds = highlightGridBounds.Select((global::Sekai.Mysekai.GridBound x) => x.ToGrid2D(layoutType2));
				SetFillCore(tileTable, siteLayoutEditor, layoutType2, highlightBounds, editFixture);
				fillData.SetFill(highlightBounds, GridFillState.Highlight);
			}
		}

		private void UpdateFloorGridModel(global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, global::Sekai.Mysekai.FixtureController editFixture, global::Sekai.Mysekai.GridBound[] highlightGridBoundsArray)
		{
			if ((byte)((byte)((uint)layoutTypeFlags >> (1 & 7)) & (byte)1) << 1 == 0)
			{
				Grid2DModel floorGridModel = FloorGridModel;
				if ((byte)((byte)((uint)layoutTypeFlags >> (2 & 7)) & (byte)1) << 2 == 0)
				{
					floorGridModel.FloatingGridBounds = global::System.Array.Empty<global::Sekai.Mysekai.GridBound>();
				}
				else
				{
					floorGridModel.CanPlaceFixture = canPlaceFixture;
				}
			}
			else
			{
				bool flag = ShouldSetFloatingGridBounds(editFixture);
				FloorGridModel.FloatingGridBounds = ((!flag) ? global::System.Array.Empty<global::Sekai.Mysekai.GridBound>() : highlightGridBoundsArray);
				FloorGridModel.CanPlaceFixture = canPlaceFixture;
			}
		}

		private void UpdateWallGridModels(global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, global::Sekai.Mysekai.GridBound[] highlightGridBoundsArray)
		{
			global::Sekai.Mysekai.MysekaiLayoutType[] wallLayoutTypes = WallLayoutTypes;
			int num = wallLayoutTypes.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			int num4 = -32;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Mysekai.MysekaiLayoutType mysekaiLayoutType = wallLayoutTypes[(nint)(num4 + 32L)];
				GridType gridType = global::Sekai.Mysekai.SiteLayoutUtility.GetGridType(mysekaiLayoutType);
				Grid2DModel model = WallGridModel.GetModel(gridType);
				if (((int)mysekaiLayoutType & ~(int)layoutTypeFlags) == 0)
				{
					model.FloatingGridBounds = highlightGridBoundsArray;
					model.CanPlaceFixture = canPlaceFixture;
				}
				else
				{
					model.FloatingGridBounds = global::System.Array.Empty<global::Sekai.Mysekai.GridBound>();
				}
				int num5 = wallLayoutTypes.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
				num4++;
			}
		}

		private bool ShouldSetFloatingGridBounds(global::Sekai.Mysekai.FixtureController editFixture)
		{
			if (editFixture != null)
			{
				if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixture(editFixture.FixtureId))
				{
					return true;
				}
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(editFixture.CustomData.CustomFixtureId);
				if (masterCustomFixture == null)
				{
					return true;
				}
				return masterCustomFixture.CustomProfileResourceCollectionType != global::Sekai.CustomProfileResourceCollectionType.sticker;
			}
			return true;
		}

		private void SetFillCore(Grid2DTileTable tileTable, global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutType, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> highlightBounds, [global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.Mysekai.FixtureController editFixture)
		{
			global::Sekai.Mysekai.SiteLayoutUtility.GetInteractiveAreaBounds(tileTable, siteLayoutEditor, highlightBounds, layoutType, editFixture);
			foreach (Grid2DBound highlightBound in highlightBounds)
			{
				tileTable.AddState(highlightBound, GridFillState.Highlight);
			}
			CalculateMotionConflictArea(tileTable);
		}

		public void SetFocus(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> highlightBounds, global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, out global::Sekai.Mysekai.GridBound floatingGridBound)
		{
			floatingGridBound = default;
			global::Sekai.Mysekai.GridBound gridBound = global::Sekai.Mysekai.SiteLayoutUtility.GetGridBound(siteLayoutEditor.Model.SiteId);
			global::Sekai.Mysekai.MysekaiLayoutType[] targetLayoutTypes = TargetLayoutTypes;
			if (targetLayoutTypes.Length >= 1)
			{
				long num = 0L;
				int num2 = -32;
				while (true)
				{
					if ((uint)num >= (uint)targetLayoutTypes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.Mysekai.MysekaiLayoutType targetLayoutType;
					global::Sekai.Mysekai.MysekaiLayoutType mysekaiLayoutType = (targetLayoutType = targetLayoutTypes[(nint)(num2 + 32L)]);
					if (((int)mysekaiLayoutType & ~(int)layoutTypeFlags) == 0)
					{
						GridType gridType = GetGridType(mysekaiLayoutType);
						Grid2DFillDataTable fillData = GetFillData(gridType);
						if (fillData == null)
						{
							return;
						}
						fillData.ResetFill();
						Grid2DTileTable tileTable = fillData.TileTable;
						global::Sekai.Mysekai.SiteLayoutUtility.GetDeadZoneBounds(tileTable, siteLayoutEditor, targetLayoutType);
						global::Sekai.Mysekai.MysekaiLayoutType layoutType = targetLayoutType;
						if (highlightBounds == null)
						{
							SetFillCore(tileTable, siteLayoutEditor, layoutType, null, null);
							throw new global::System.NullReferenceException();
						}
						SetFillCore(tileTable, siteLayoutEditor, layoutType, highlightBounds.Select((global::Sekai.Mysekai.GridBound x) => x.ToGrid2D(targetLayoutType)), null);
						foreach (global::Sekai.Mysekai.GridBound highlightBound2 in highlightBounds)
						{
							Grid2DBound highlightBound = highlightBound2.ToGrid2D(targetLayoutType);
							GetFillData(gridType)?.SetFill(highlightBound, GridFillState.Highlight);
						}
						floatingGridBound = global::Sekai.Mysekai.GridBound.Merge(highlightBounds).ToGrid2D(targetLayoutType).ToGrid3D(gridType, gridBound);
						FloorGridModel.FloatingGridBounds = new global::Sekai.Mysekai.GridBound[1] { floatingGridBound };
					}
					if (num + 1L >= targetLayoutTypes.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			FloorGridModel.CanPlaceFixture = canPlaceFixture;
		}

		private static GridType GetGridType(global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			if ((byte)((byte)((uint)layoutType >> (1 & 7)) & (byte)3) << 1 != 0)
			{
				return GridType.Floor;
			}
			if ((byte)((byte)((uint)layoutType >> (4 & 7)) & (byte)1) << 4 == 0)
			{
				if ((byte)((byte)((uint)layoutType >> (5 & 7)) & (byte)1) << 5 == 0)
				{
					if ((byte)((uint)layoutType >> (7 & 7)) << 7 == 0)
					{
						if ((byte)((byte)((uint)layoutType >> (6 & 7)) & (byte)1) << 6 == 0)
						{
							global::CP.LogUtility.LogError($"不正なlayoutTypeを指定してグリッドのタイプを取得しようとしました : {layoutType}");
							return GridType.None;
						}
						return GridType.Right;
					}
					return GridType.Left;
				}
				return GridType.Back;
			}
			return GridType.Front;
		}

		public void SetFocus(global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, global::Sekai.Mysekai.GridBound highlightBound, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> deadZoneBounds, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> motionAreas, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> motionDisableAreas, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> motionConflictAreas, bool canPlaceFixture)
		{
			global::Sekai.Mysekai.MysekaiLayoutType[] targetLayoutTypes = TargetLayoutTypes;
			int num = targetLayoutTypes.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = -32;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.Mysekai.MysekaiLayoutType mysekaiLayoutType = targetLayoutTypes[(nint)(num4 + 32L)];
					if (((int)mysekaiLayoutType & ~(int)layoutTypeFlags) == 0)
					{
						Grid2DFillDataTable fillData = GetFillData(GetGridType(mysekaiLayoutType));
						if (fillData == null)
						{
							return;
						}
						fillData.ResetFill();
						fillData.SetFill(deadZoneBounds, GridFillState.FixtureExist);
						fillData.SetFill(motionDisableAreas, GridFillState.MotionDisableArea);
						fillData.SetFill(motionAreas, GridFillState.MotionArea);
						fillData.SetFill(motionConflictAreas, GridFillState.MotionConflictArea);
						fillData.SetFill(highlightBound.ToGrid2D(mysekaiLayoutType), GridFillState.Highlight);
					}
					int num5 = targetLayoutTypes.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
			}
			FloorGridModel.FloatingGridBounds = new global::Sekai.Mysekai.GridBound[1] { highlightBound };
			FloorGridModel.CanPlaceFixture = canPlaceFixture;
		}

		public void SetFocus(global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> highlightBounds, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> deadZoneBounds, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> motionAreas, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> motionDisableAreas, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> motionConflictAreas, bool canPlaceFixture, out global::Sekai.Mysekai.GridBound floatingGridBound)
		{
			floatingGridBound = default;
			global::Sekai.Mysekai.MysekaiLayoutType[] targetLayoutTypes = TargetLayoutTypes;
			int num = targetLayoutTypes.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			int num4 = -32;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Mysekai.MysekaiLayoutType mysekaiLayoutType = targetLayoutTypes[(nint)(num4 + 32L)];
				if (((int)mysekaiLayoutType & ~(int)layoutTypeFlags) == 0)
				{
					Grid2DFillDataTable fillData = GetFillData(GetGridType(mysekaiLayoutType));
					if (fillData == null)
					{
						floatingGridBound = default;
						break;
					}
					fillData.ResetFill();
					fillData.SetFill(deadZoneBounds, GridFillState.FixtureExist);
					fillData.SetFill(motionDisableAreas, GridFillState.MotionDisableArea);
					fillData.SetFill(motionAreas, GridFillState.MotionArea);
					fillData.SetFill(motionConflictAreas, GridFillState.MotionConflictArea);
					int num5;
					int num6;
					int num7;
					int num8;
					using (global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator = highlightBounds.GetEnumerator())
					{
						num5 = int.MaxValue;
						num6 = int.MaxValue;
						num7 = int.MinValue;
						num8 = int.MinValue;
						num5 = int.MaxValue;
						num6 = int.MaxValue;
						num7 = int.MinValue;
						num8 = int.MinValue;
						while (enumerator.MoveNext())
						{
							Grid2DBound highlightBound = enumerator.Current.ToGrid2D(mysekaiLayoutType);
							fillData.SetFill(highlightBound, GridFillState.Highlight);
							num5 = global::System.Math.Min(num5, highlightBound.Min.X);
							num6 = global::System.Math.Min(num6, highlightBound.Min.Y);
							num7 = global::System.Math.Max(num7, highlightBound.Max.X);
							num8 = global::System.Math.Max(num8, highlightBound.Max.Y);
						}
					}
					global::Sekai.Mysekai.GridPosition gridPosition = default;
					gridPosition = new global::Sekai.Mysekai.GridPosition(num5, 0, num6);
					global::Sekai.Mysekai.GridPosition gridPosition2 = default;
					gridPosition2 = new global::Sekai.Mysekai.GridPosition(num7, 0, num8);
					global::Sekai.Mysekai.GridBound gridBound = default;
					floatingGridBound = new global::Sekai.Mysekai.GridBound(gridPosition, gridPosition2);
					Grid2DModel floorGridModel = FloorGridModel;
					global::Sekai.Mysekai.GridBound[] array = new global::Sekai.Mysekai.GridBound[1];
					global::Sekai.Mysekai.GridBound gridBound2 = floatingGridBound;
					int num9 = array.Length;
					array[0] = gridBound2;
					floorGridModel.FloatingGridBounds = array;
					FloorGridModel.CanPlaceFixture = canPlaceFixture;
				}
				int num10 = targetLayoutTypes.Length;
				if (num2 + 1L >= num10)
				{
					break;
				}
				num2++;
				num3 = (uint)num10;
				num4++;
			}
		}

		public void SetFocus(global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture)
		{
			global::Sekai.Mysekai.MysekaiLayoutType[] targetLayoutTypes = TargetLayoutTypes;
			int num = targetLayoutTypes.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			int num4 = -32;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Mysekai.MysekaiLayoutType mysekaiLayoutType = targetLayoutTypes[(nint)(num4 + 32L)];
				if (((int)mysekaiLayoutType & ~(int)layoutTypeFlags) == 0)
				{
					Grid2DFillDataTable fillData = GetFillData(GetGridType(mysekaiLayoutType));
					if (fillData == null)
					{
						break;
					}
					fillData.ResetFill();
					Grid2DTileTable tileTable = fillData.TileTable;
					global::Sekai.Mysekai.SiteLayoutUtility.GetDeadZoneBounds(tileTable, siteLayoutEditor, mysekaiLayoutType);
					SetFillCore(tileTable, siteLayoutEditor, mysekaiLayoutType);
					FloorGridModel.FloatingGridBounds = global::System.Array.Empty<global::Sekai.Mysekai.GridBound>();
					FloorGridModel.CanPlaceFixture = canPlaceFixture;
				}
				int num5 = targetLayoutTypes.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
				num4++;
			}
		}

		private void SetFillCore(Grid2DTileTable outputTable, global::Sekai.Mysekai.SiteLayoutEditor siteLayoutEditor, global::Sekai.Mysekai.MysekaiLayoutType layoutType)
		{
			global::Sekai.Mysekai.SiteLayoutUtility.GetInteractiveAreaBounds(outputTable, siteLayoutEditor, layoutType);
			CalculateMotionConflictArea(outputTable);
		}

		private unsafe static void CalculateMotionConflictArea(Grid2DTileTable outputTable)
		{
			if (outputTable.TileViewStates.Length < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outputTable.TileViewStates);
				GridFillState gridFillState = (GridFillState)((byte*)unsafeBufferPointerWithoutChecks)[num * (uint)sizeof(GridFillState)];
				if (((byte)((byte)((uint)gridFillState >> (3 & 7)) & (byte)1) << 3 != 0 || (byte)((byte)((uint)gridFillState >> (4 & 7)) & (byte)1) != (byte)0) && (gridFillState & (GridFillState.Highlight | GridFillState.FixtureExist)) != 0)
				{
					((byte*)unsafeBufferPointerWithoutChecks)[num * (uint)sizeof(GridFillState)] = 32;
				}
				if (num2 + 1L >= outputTable.TileViewStates.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void DebugSetFill(Grid2DBound highlightBound, GridType gridType)
		{
			if (highlightBound.Min.Y > highlightBound.Max.Y)
			{
				return;
			}
			int num = highlightBound.Min.Y;
			while (true)
			{
				if (highlightBound.Min.X <= highlightBound.Max.X)
				{
					int num2 = highlightBound.Min.X;
					while (true)
					{
						Grid2DPosition grid2DPosition = default;
						Grid2DIndex index = new Grid2DPosition(num2, num).ToGridIndex(FloorGridModel.RoomGridBound2D);
						if (gridType == GridType.Floor)
						{
							FloorGridModel.FillDataTable.SetFill(index, GridFillState.FixtureExist);
						}
						else
						{
							global::CP.LogUtility.LogError($"壁のDebug用塗りつぶしは未実装です : gridType = {gridType}");
						}
						if (highlightBound.Max.X + 1 == num2 + 1)
						{
							break;
						}
						num2++;
					}
				}
				if (num == highlightBound.Max.Y)
				{
					break;
				}
				num++;
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private Grid2DFillDataTable GetFillData(GridType gridType)
		{
			if ((uint)(gridType + -2) < 4u)
			{
				return WallGridModel.GetModel(gridType).FillDataTable;
			}
			switch (gridType)
			{
			case GridType.Floor:
				return FloorGridModel.FillDataTable;
			default:
				global::CP.LogUtility.LogError($"Grid2DFillDataTableが取得できません gridType={gridType}");
				return null;
			case GridType.None:
				return null;
			}
		}

		public void ResetFill()
		{
			FloorGridModel.FillDataTable.ResetFill();
			WallGridModel.ResetFill();
		}
	}
}
