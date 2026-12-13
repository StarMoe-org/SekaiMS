using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadGraphicsBufferCache
	{
		private bool _isAllocate;

		private int _allocatedSize;

		public global::UnityEngine.GraphicsBuffer RoadConnection;

		public global::UnityEngine.GraphicsBuffer AlphaTilingOffset;

		public global::UnityEngine.GraphicsBuffer RoadCenter;

		public global::UnityEngine.GraphicsBuffer UseAlphaClip;

		public int AllocatedSize => _allocatedSize;

		public bool IsAllocate => _isAllocate;

		public void Allocate(int instanceCount)
		{
			if (!_isAllocate || _allocatedSize != instanceCount)
			{
				Dispose();
				_allocatedSize = instanceCount;
				if (instanceCount != 0)
				{
					_allocatedSize = instanceCount;
					RoadConnection = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Structured, instanceCount, 16);
					AlphaTilingOffset = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Structured, instanceCount, 16);
					RoadCenter = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Structured, instanceCount, 12);
					UseAlphaClip = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Structured, instanceCount, 4);
					_isAllocate = true;
				}
			}
		}

		public void SetData(RoadNativeArrayCache array)
		{
			if (_isAllocate)
			{
				RoadConnection.SetData(array.RoadConnection);
				AlphaTilingOffset.SetData(array.AlphaTilingOffset);
				RoadCenter.SetData(array.RoadCenter);
				UseAlphaClip.SetData(array.UseAlphaClip);
			}
			else
			{
				global::CP.LogUtility.LogError("GraphicsBufferが確保されていませんが、GraphicsBufferへデータを登録しようとしました");
			}
		}

		public void SetToMaterial(global::UnityEngine.MaterialPropertyBlock m)
		{
			if (_isAllocate)
			{
				m.SetBuffer(MysekaiShaderBufferNames.Road.RoadConnection, RoadConnection);
				m.SetBuffer(MysekaiShaderBufferNames.Road.AlphaTilingOffset, AlphaTilingOffset);
				m.SetBuffer(MysekaiShaderBufferNames.Road.RoadCenter, RoadCenter);
				m.SetBuffer(MysekaiShaderBufferNames.Road.UseAlphaClip, UseAlphaClip);
				return;
			}
			global::CP.LogUtility.LogError("GraphicsBufferが確保されていませんが、マテリアルへGraphicsBufferを登録しようとしました");
		}

		public void Dispose()
		{
			if (_isAllocate)
			{
				RoadConnection?.Dispose();
				AlphaTilingOffset?.Dispose();
				RoadCenter?.Dispose();
				UseAlphaClip?.Dispose();
				_allocatedSize = 0;
				_isAllocate = false;
			}
		}
	}
}
