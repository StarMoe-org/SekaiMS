using System;
using CP;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public class RoadNativeArrayCache
	{
		private bool _isAllocate;

		private int _roadCellCount;

		private int _arraySize;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Vector4> RoadConnection;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Vector4> AlphaTilingOffset;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> RoadCenter;

		public global::Unity.Collections.NativeArray<float> UseAlphaClip;

		public int ArraySize => _arraySize;

		public void Allocate(int roadCellCount)
		{
			if (roadCellCount == 0)
			{
				return;
			}
			_roadCellCount = roadCellCount;
			int num = global::System.Math.Max(roadCellCount, _arraySize);
			if (_isAllocate)
			{
				if (num > _arraySize)
				{
					global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref RoadConnection, num);
					global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref AlphaTilingOffset, num);
					global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref RoadCenter, num);
					global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref UseAlphaClip, num);
					_arraySize = num;
				}
			}
			else
			{
				global::Unity.Collections.NativeArray<global::UnityEngine.Vector4> nativeArray = default;
				RoadConnection = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector4>(num, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Vector4> nativeArray2 = default;
				AlphaTilingOffset = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector4>(num, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray3 = default;
				RoadCenter = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(num, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<float> nativeArray4 = default;
				nativeArray4 = new global::Unity.Collections.NativeArray<float>(num, global::Unity.Collections.Allocator.Persistent);
				_arraySize = num;
				UseAlphaClip = nativeArray4;
			}
			_isAllocate = true;
		}

		public void Dispose()
		{
			if (_isAllocate)
			{
				_roadCellCount = 0;
				_arraySize = 0;
				RoadConnection.Dispose();
				AlphaTilingOffset.Dispose();
				RoadCenter.Dispose();
				UseAlphaClip.Dispose();
				_isAllocate = false;
			}
		}

		public unsafe void CopyFromRoad(int roadCellIndex, RoadCell cell, int materialIndex)
		{
			if (_isAllocate)
			{
				if (_roadCellCount > roadCellIndex)
				{
					bool isConnectXPlus = cell.IsConnectXPlus;
					bool isConnectXMinus = cell.IsConnectXMinus;
					bool isConnectYPlus = cell.IsConnectYPlus;
					bool isConnectYMinus = cell.IsConnectYMinus;
					global::UnityEngine.Vector4 vector = new global::Unity.Mathematics.float4
					{
						x = (isConnectXPlus ? 1f : 0f),
						y = (isConnectXMinus ? 1f : 0f),
						z = (isConnectYPlus ? 1f : 0f),
						w = (isConnectYMinus ? 1f : 0f)
					};
					*(global::UnityEngine.Vector4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(RoadConnection) + (roadCellIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Vector4)) = vector;
					global::UnityEngine.Vector4 alphaTilingOffset = cell.GetAlphaTilingOffset(materialIndex);
					*(global::UnityEngine.Vector4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(AlphaTilingOffset) + (roadCellIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Vector4)) = alphaTilingOffset;
					global::UnityEngine.Vector3 position = cell.transform.position;
					*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(RoadCenter) + roadCellIndex * (uint)sizeof(global::UnityEngine.Vector3)) = position;
					bool flag = cell.IsAlphaClipOn(materialIndex);
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(UseAlphaClip) + (roadCellIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = ((!flag) ? 0f : 1f);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("NativeArrayが確保されていませんが、NativeArrayへの書き込みを行おうとしました");
			}
		}
	}
}
