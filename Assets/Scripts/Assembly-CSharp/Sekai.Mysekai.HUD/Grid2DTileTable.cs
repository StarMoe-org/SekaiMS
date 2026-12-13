using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Rendering;

namespace Sekai.Mysekai.HUD
{
	public class Grid2DTileTable
	{
		private int _arraySize;

		private global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState> _tileViewStates;

		private Grid2DBound _roomBound;

		private Grid2DTileCount TileCount => _roomBound.TileCount;

		public global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState> TileViewStates => _tileViewStates;

		public Grid2DTileTable(Grid2DBound bound2d)
		{
			_roomBound = bound2d;
			_arraySize = bound2d.TileCount.Y * bound2d.TileCount.X;
			global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState> nativeArray = default;
			_tileViewStates = new global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState>(bound2d.TileCount.Y * bound2d.TileCount.X, global::Unity.Collections.Allocator.Persistent);
		}

		public void Resize(Grid2DBound bound2d)
		{
			int arraySize = _arraySize;
			_roomBound = bound2d;
			_arraySize = bound2d.TileCount.Y * bound2d.TileCount.X;
			if (arraySize < bound2d.TileCount.Y * bound2d.TileCount.X)
			{
				global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref _tileViewStates, bound2d.TileCount.Y * bound2d.TileCount.X);
			}
		}

		public void Dispose()
		{
			((global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState>)_tileViewStates).Dispose();
		}

		public unsafe void AddState(Grid2DBound targetBound, GridFillState value)
		{
			if (targetBound.Min.Y > targetBound.Max.Y)
			{
				return;
			}
			sbyte num = targetBound.Min.Y;
			Grid2DPosition grid2DPosition = default;
			int num2 = num;
			while (true)
			{
				if (targetBound.Min.X <= targetBound.Max.X)
				{
					int num3 = targetBound.Min.X;
					while (true)
					{
						grid2DPosition = new Grid2DPosition(num3, num2);
						if (!_roomBound.IsOutSide(grid2DPosition))
						{
							Grid2DIndex grid2DIndex = default;
							grid2DIndex = new Grid2DIndex(num3, num2);
							int num4 = grid2DPosition.ToGridIndex(_roomBound).ToArrayIndex(_roomBound.TileCount);
							void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_tileViewStates);
							((byte*)unsafeBufferPointerWithoutChecks)[num4 * (uint)sizeof(GridFillState)] = (byte)((uint)((byte*)unsafeBufferPointerWithoutChecks)[num4 * (uint)sizeof(GridFillState)] | (uint)value);
						}
						if (targetBound.Max.X + 1 == num3 + 1)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 == targetBound.Max.Y)
				{
					break;
				}
				num2++;
			}
		}

		public unsafe void Reset(Grid2DIndex index2d)
		{
			int num = index2d.ToArrayIndex(_roomBound.TileCount);
			((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_tileViewStates))[num * (uint)sizeof(GridFillState)] = 0;
		}

		public unsafe void AddState(Grid2DIndex index2d, GridFillState value)
		{
			int num = index2d.ToArrayIndex(_roomBound.TileCount);
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_tileViewStates);
			((byte*)unsafeBufferPointerWithoutChecks)[num * (uint)sizeof(GridFillState)] = (byte)((uint)((byte*)unsafeBufferPointerWithoutChecks)[num * (uint)sizeof(GridFillState)] | (uint)value);
		}

		public unsafe void AddState(int index, GridFillState value)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_tileViewStates);
			((byte*)unsafeBufferPointerWithoutChecks)[index * (uint)sizeof(GridFillState)] = (byte)((uint)((byte*)unsafeBufferPointerWithoutChecks)[index * (uint)sizeof(GridFillState)] | (uint)value);
		}

		public unsafe void OverwriteState(int index, GridFillState value)
		{
			((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_tileViewStates))[index * (uint)sizeof(GridFillState)] = (byte)value;
		}
	}
}
