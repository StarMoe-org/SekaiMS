using System;
using System.Collections.Generic;
using CP;
using NaughtyAttributes;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiRoadInstancingDrawer : global::UnityEngine.MonoBehaviour
	{
		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private bool _isSetup;

		private global::UnityEngine.Vector3 CULLING_BOUNDS_CENTER;

		private global::UnityEngine.Vector3 CULLING_BOUNDS_SIZE;

		private const int ROAD_SUBMESH_COUNT = 4;

		private const int INSTANCE_COUNT_PER_DRAW = 511;

		[global::UnityEngine.SerializeField]
		private bool _isActive;

		private bool _isAllocateBuffer;

		private readonly global::UnityEngine.RenderParams[] _renderParams;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Mesh _mesh;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Texture2D _texture;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> _allRoadList;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> _visibleRoadList;

		private bool _isRequestUpdateRoadMatrix;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> _roadMatrices;

		// SekaiMS: the matrices of each submesh with the tile's data in them (ReSekaiBundlePatcher.RoadWithoutBuffers).
		private readonly global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>[] _packedMatrices = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>[ROAD_SUBMESH_COUNT];

		private readonly RoadNativeArrayCache[] _nativeArrayCaches;

		private readonly RoadGraphicsBufferCache[] _graphicsBufferCaches;

		public global::Sekai.MysekaiFixtureId FixtureId { get; private set; }

		public global::Sekai.MysekaiFixtureColorId FixtureColorId { get; private set; }

		public void Setup(global::Sekai.MysekaiFixtureId fixtureId, global::Sekai.MysekaiFixtureColorId colorId, global::UnityEngine.Texture2D texture2D, global::UnityEngine.Material material, global::UnityEngine.Mesh mesh)
		{
			FixtureId = fixtureId;
			FixtureColorId = colorId;
			_mesh = mesh;
			_texture = texture2D;
			if (_isSetup)
			{
				long num = 0L;
				while (true)
				{
					((global::UnityEngine.RenderParams)_renderParams[(nint)num]).matProps.SetTexture(ShaderPropertyId.MainTex, texture2D);
					if (num + 1L == 4L)
					{
						break;
					}
					num++;
				}
				return;
			}
			_isSetup = true;
			long num2 = 0L;
			global::UnityEngine.RenderParams renderParams = default;
			while (true)
			{
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
				materialPropertyBlock.SetTexture(ShaderPropertyId.MainTex, texture2D);
				global::UnityEngine.RenderParams[] renderParams2 = _renderParams;
				renderParams = new global::UnityEngine.RenderParams(material);
				float x = CULLING_BOUNDS_SIZE.x;
				float y = CULLING_BOUNDS_SIZE.y;
				float z = CULLING_BOUNDS_SIZE.z;
				global::UnityEngine.Vector3 cULLING_BOUNDS_CENTER = CULLING_BOUNDS_CENTER;
				if ((uint)num2 >= (uint)renderParams2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Bounds worldBounds = new global::UnityEngine.Bounds
				{
					center = cULLING_BOUNDS_CENTER,
					extents = new global::UnityEngine.Vector3
					{
						x = x * 0.5f,
						y = y * 0.5f,
						z = z * 0.5f
					}
				};
				global::UnityEngine.RenderParams renderParams3 = renderParams;
				renderParams3.worldBounds = worldBounds;
				renderParams3.matProps = materialPropertyBlock;
				renderParams3.receiveShadows = true;
				renderParams2[(nint)num2] = renderParams3;
				global::UnityEngine.Bounds worldBounds2 = new global::UnityEngine.Bounds
				{
					center = cULLING_BOUNDS_CENTER,
					extents = new global::UnityEngine.Vector3
					{
						x = x * 0.5f,
						y = y * 0.5f,
						z = z * 0.5f
					}
				};
				global::UnityEngine.RenderParams renderParams4 = renderParams;
				renderParams4.worldBounds = worldBounds2;
				renderParams4.matProps = materialPropertyBlock;
				renderParams4.receiveShadows = true;
				if (num2 + 1L == 4L)
				{
					break;
				}
				renderParams = renderParams4;
				num2++;
			}
		}

		public void RefreshRendering()
		{
			ReAllocateBuffer();
		}

		public void RegisterRoad(RoadView roadView)
		{
			if (roadView == null)
			{
				return;
			}
			foreach (RoadViewData roadViewData in roadView.RoadViewDataList)
			{
				if (_mesh == null)
				{
					_mesh = roadViewData.Cell.Mesh;
				}
				RegisterRoad(roadViewData.Cell);
			}
		}

		public void RegisterRoad(RoadCell roadCell)
		{
			if (!(roadCell == null))
			{
				_allRoadList.Add(roadCell);
			}
		}

		public void BindMaterialGraphicsBuffer()
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RoadGraphicsBufferCache[] graphicsBufferCaches = _graphicsBufferCaches;
				object[] args;
				string formatMessage;
				if (graphicsBufferCaches != null && graphicsBufferCaches[(nint)num] != null)
				{
					RoadGraphicsBufferCache roadGraphicsBufferCache = graphicsBufferCaches[(nint)num];
					if (roadGraphicsBufferCache.IsAllocate)
					{
						if (roadGraphicsBufferCache.AllocatedSize != 0)
						{
							roadGraphicsBufferCache.SetToMaterial(((global::UnityEngine.RenderParams)_renderParams[(nint)num]).matProps);
						}
						goto IL_0163;
					}
					args = global::System.Array.Empty<object>();
					formatMessage = "GraphicsBufferがメモリ確保されていません";
				}
				else
				{
					formatMessage = $"GraphicsBufferが作成されていません materialIndex={num2}";
					args = global::System.Array.Empty<object>();
				}
				global::CP.LogUtility.LogError(formatMessage, args);
				IL_0163:
				if (num + 1L == 4L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		internal void ReAllocateBuffer()
		{
			int num = _allRoadList.RemoveAll((RoadCell x) => x == null);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> visibleRoadList = _visibleRoadList;
			int count = visibleRoadList.Count;
			visibleRoadList.Clear();
			foreach (RoadCell allRoad in _allRoadList)
			{
				if (allRoad.gameObject.activeInHierarchy)
				{
					_visibleRoadList.Add(allRoad);
				}
			}
			int num2 = _visibleRoadList.Count();
			_roadMatrices.Clear();
			long num3;
			int num4;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell>.Enumerator enumerator2 = _visibleRoadList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					RoadCell current2 = enumerator2.Current;
					_roadMatrices.Add(current2.transform.localToWorldMatrix);
				}
				num3 = 0L;
				num4 = 0;
			}
			while (true)
			{
				RoadNativeArrayCache[] nativeArrayCaches = _nativeArrayCaches;
				if (nativeArrayCaches[(nint)num3] == null)
				{
					RoadNativeArrayCache roadNativeArrayCache = new RoadNativeArrayCache();
					if (roadNativeArrayCache != null)
					{
						object obj = roadNativeArrayCache;
						if (((!nativeArrayCaches.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					nativeArrayCaches[(nint)num3] = roadNativeArrayCache;
					nativeArrayCaches = _nativeArrayCaches;
				}
				nativeArrayCaches[(nint)num3].Allocate(num2);
				RoadNativeArrayCache roadNativeArrayCache2 = _nativeArrayCaches[(nint)num3];
				RoadGraphicsBufferCache[] graphicsBufferCaches = _graphicsBufferCaches;
				int arraySize = roadNativeArrayCache2.ArraySize;
				if (graphicsBufferCaches[(nint)num3] == null)
				{
					RoadGraphicsBufferCache roadGraphicsBufferCache = new RoadGraphicsBufferCache();
					if (roadGraphicsBufferCache != null)
					{
						object obj2 = roadGraphicsBufferCache;
						if (((!graphicsBufferCaches.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					graphicsBufferCaches[(nint)num3] = roadGraphicsBufferCache;
					graphicsBufferCaches = _graphicsBufferCaches;
				}
				graphicsBufferCaches[(nint)num3].Allocate(arraySize);
				if (num4 + 1 == 4)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				RoadNativeArrayCache[] nativeArrayCaches2 = _nativeArrayCaches;
				if ((uint)num5 >= (uint)nativeArrayCaches2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				RoadGraphicsBufferCache[] graphicsBufferCaches2 = _graphicsBufferCaches;
				if ((uint)num5 >= (uint)graphicsBufferCaches2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				RoadNativeArrayCache roadNativeArrayCache3 = nativeArrayCaches2[(nint)num5];
				object arg;
				string format;
				if (roadNativeArrayCache3 != null)
				{
					if (roadNativeArrayCache3.ArraySize != 0)
					{
						RoadGraphicsBufferCache roadGraphicsBufferCache2 = graphicsBufferCaches2[(nint)num5];
						if (roadGraphicsBufferCache2 == null)
						{
							arg = num6;
							format = "GraphicsBufferが作成されていません materialIndexV={0}";
							global::CP.LogUtility.LogError(string.Format(format, arg));
							goto IL_06bb;
						}
						if (num2 >= 1)
						{
							int num7 = 0;
							while (true)
							{
								roadNativeArrayCache3.CopyFromRoad(num7, _visibleRoadList[num7], num6);
								if (num2 == num7 + 1)
								{
									break;
								}
								num7++;
							}
						}
						roadGraphicsBufferCache2.SetData(roadNativeArrayCache3);
					}
				}
				else
				{
					arg = num6;
					format = "NativeArrayが作成されていません materialIndexV={0}";
					global::CP.LogUtility.LogError(string.Format(format, arg));
				}
				IL_06bb:
				if (num5 + 1L == 4L)
				{
					break;
				}
				num5++;
				num6++;
			}
			BindMaterialGraphicsBuffer();
			PackMatrices();
			_isAllocateBuffer = true;
		}

		private void PackMatrices()
		{
			if (!global::ReSekai.ReSekaiBundlePatcher.RoadWithoutBuffers)
			{
				return;
			}
			for (int submesh = 0; submesh < ROAD_SUBMESH_COUNT; submesh++)
			{
				var packed = _packedMatrices[submesh] ?? (_packedMatrices[submesh] = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>());
				packed.Clear();
				for (int i = 0; i < _visibleRoadList.Count; i++)
				{
					RoadCell cell = _visibleRoadList[i];
					global::UnityEngine.Matrix4x4 matrix = _roadMatrices[i];
					matrix.m01 = global::ReSekai.ReSekaiBundlePatcher.PackRoad(cell.GetAlphaTilingOffset(submesh), cell.IsAlphaClipOn(submesh), cell.IsConnectXPlus, cell.IsConnectXMinus, cell.IsConnectYPlus, cell.IsConnectYMinus);
					packed.Add(matrix);
				}
			}
		}

		public unsafe void OnUpdate()
		{
			if (!_isActive || !_isAllocateBuffer || _mesh == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> visibleRoadList = _visibleRoadList;
			int count = visibleRoadList.Count;
			if (count < 1)
			{
				return;
			}
			if (_isRequestUpdateRoadMatrix)
			{
				int num = 0;
				while (true)
				{
					_roadMatrices[num] = visibleRoadList[num].transform.localToWorldMatrix;
					if (count + -1 == num)
					{
						break;
					}
					visibleRoadList = _visibleRoadList;
					num++;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					RoadNativeArrayCache roadNativeArrayCache = _nativeArrayCaches[(nint)num2];
					int num4 = 0;
					int num5 = 0;
					long num6 = 0L;
					while (true)
					{
						global::UnityEngine.Vector3 position = _roadMatrices[num4].GetPosition();
						*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(roadNativeArrayCache.RoadCenter) + num5 * (uint)sizeof(global::UnityEngine.Vector3)) = position;
						if ((long)(uint)count * 12L == num6 + 12L)
						{
							break;
						}
						num4++;
						num5++;
						num6 += 12L;
					}
					_graphicsBufferCaches[(nint)num2].RoadCenter.SetData(roadNativeArrayCache.RoadCenter);
					if (num3 + 1 == 4)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				PackMatrices();
				_isRequestUpdateRoadMatrix = false;
			}
			long num7 = 0L;
			int num8 = 0;
			while (true)
			{
				int num9 = 0;
				int num10 = count;
				while (true)
				{
					((global::UnityEngine.RenderParams)_renderParams[(nint)num7]).matProps.SetInteger(ShaderPropertyId.ObjectShader.InstanceStartIndex, num9);
					global::UnityEngine.RenderParams[] renderParams = _renderParams;
					if (renderParams == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Mesh mesh = _mesh;
					global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> roadMatrices = global::ReSekai.ReSekaiBundlePatcher.RoadWithoutBuffers ? _packedMatrices[num8] : _roadMatrices;
					int instanceCount = global::System.Math.Min(511, num10);
					if ((uint)num7 >= (uint)renderParams.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Graphics.RenderMeshInstanced(in renderParams[(nint)num7], mesh, num8, roadMatrices, instanceCount, num9);
					if (count <= num9 + 511)
					{
						break;
					}
					num9 += 511;
					num10 += -511;
				}
				if (num7 + 1L == 4L)
				{
					break;
				}
				num7++;
				num8++;
			}
		}

		public void Dispose()
		{
			long num = 4L;
			while (true)
			{
				RoadGraphicsBufferCache[] graphicsBufferCaches = _graphicsBufferCaches;
				if (graphicsBufferCaches != null)
				{
					graphicsBufferCaches[(nint)(num + -4L)].Dispose();
				}
				RoadNativeArrayCache[] nativeArrayCaches = _nativeArrayCaches;
				if (nativeArrayCaches != null)
				{
					nativeArrayCaches[(nint)(num + -4L)].Dispose();
				}
				if (num + 1L == 8L)
				{
					break;
				}
				num++;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> allRoadList = _allRoadList;
			int count = allRoadList.Count;
			allRoadList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> visibleRoadList = _visibleRoadList;
			int count2 = visibleRoadList.Count;
			visibleRoadList.Clear();
			_roadMatrices?.Clear();
		}

		public void RefreshRoadMatrix()
		{
			_isRequestUpdateRoadMatrix = true;
		}

		public void ClearRoadCache()
		{
			_roadMatrices.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> visibleRoadList = _visibleRoadList;
			int count = visibleRoadList.Count;
			visibleRoadList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell> allRoadList = _allRoadList;
			int count2 = allRoadList.Count;
			allRoadList.Clear();
		}

		public MysekaiRoadInstancingDrawer()
		{
			CULLING_BOUNDS_SIZE.y = 10000f;
			CULLING_BOUNDS_SIZE.z = 10000f;
			CULLING_BOUNDS_CENTER.x = 0f;
			CULLING_BOUNDS_CENTER.y = 0f;
			CULLING_BOUNDS_CENTER.z = 0f;
			CULLING_BOUNDS_SIZE.x = 10000f;
			_isActive = true;
			_renderParams = new global::UnityEngine.RenderParams[4];
			_allRoadList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell>();
			_visibleRoadList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadCell>();
			_roadMatrices = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
			_nativeArrayCaches = new RoadNativeArrayCache[4];
			_graphicsBufferCaches = new RoadGraphicsBufferCache[4];
		}
	}
}
