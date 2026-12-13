using System;
using CP;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer))]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshFilter))]
	public class Grid2DFaceUber : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CopyColorJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.Color32> targetColors;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState> tileStates;

			public int textureSizeX;

			public unsafe void Execute(int y)
			{
				int num = textureSizeX;
				if (num < 1)
				{
					return;
				}
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Color32 color = PackGridFillState((GridFillState)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileStates))[(num * y + num2) * (uint)sizeof(GridFillState)]);
					*(global::UnityEngine.Color32*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(targetColors) + ((num * y + num2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Color32)) = color;
					if (num2 + 1 >= textureSizeX)
					{
						break;
					}
					num2++;
				}
			}
		}

		private static class PropertyId
		{
			public static readonly int MainTex = global::UnityEngine.Shader.PropertyToID("_MainTex");

			public static readonly int TileSize = global::UnityEngine.Shader.PropertyToID("_TileSize");

			public static readonly int HighlightColor = global::UnityEngine.Shader.PropertyToID("_HighlightColor");

			public static readonly int FixtureExistColor = global::UnityEngine.Shader.PropertyToID("_FixtureExistColor");

			public static readonly int HidedFixtureColor = global::UnityEngine.Shader.PropertyToID("_HidedFixtureColor");

			public static readonly int HidedFixtureColor2 = global::UnityEngine.Shader.PropertyToID("_HidedFixtureColor2");

			public static readonly int MotionAreaColor = global::UnityEngine.Shader.PropertyToID("_MotionAreaColor");

			public static readonly int MotionAreaColor2 = global::UnityEngine.Shader.PropertyToID("_MotionAreaColor2");

			public static readonly int MotionDisableAreaColor = global::UnityEngine.Shader.PropertyToID("_MotionDisableAreaColor");

			public static readonly int MotionDisableAreaColor2 = global::UnityEngine.Shader.PropertyToID("_MotionDisableAreaColor2");

			public static readonly int MotionConflictArea = global::UnityEngine.Shader.PropertyToID("_MotionConflictArea");

			public static readonly int MotionConflictArea2 = global::UnityEngine.Shader.PropertyToID("_MotionConflictArea2");
		}

		private const int VERTEX_COUNT = 4;

		private const int TRIANGLE_COUNT = 6;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer _meshRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshFilter _meshFilter;

		private global::UnityEngine.Texture2D _mainTexture;

		private global::UnityEngine.Vector2Int _textureSize;

		private global::UnityEngine.Mesh _mesh;

		private global::UnityEngine.Vector3[] _vertices = new global::UnityEngine.Vector3[4];

		private global::UnityEngine.Vector3[] _normals = new global::UnityEngine.Vector3[4];

		private int[] _triangles = new int[6];

		private global::UnityEngine.Vector2[] _uv = new global::UnityEngine.Vector2[4];

		private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;

		private Grid2DModel _model;

		private static readonly GridFillState[] GridStateTable = new GridFillState[6]
		{
			GridFillState.Highlight,
			GridFillState.MotionConflictArea,
			GridFillState.MotionArea,
			GridFillState.MotionDisableArea,
			GridFillState.FixtureExist,
			GridFillState.HidedFixture
		};

		private void Reset()
		{
			_meshRenderer = GetComponent<global::UnityEngine.MeshRenderer>();
			_meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
		}

		public void Setup(Grid2DModel gridModel, GridType gridType, global::UnityEngine.Material uberMaterial)
		{
			_model = gridModel;
			SetupRenderer(gridModel.RoomGridBound3D, gridModel.FillDataTable.TileTable, gridType, uberMaterial);
		}

		public void Setup(global::Sekai.Mysekai.GridBound bound, Grid2DTileTable tileTable, GridType gridType, global::UnityEngine.Material uberMaterial)
		{
			SetupRenderer(bound, tileTable, gridType, uberMaterial);
		}

		private void SetupRenderer(global::Sekai.Mysekai.GridBound roomBound, Grid2DTileTable tileTable, GridType gridType, global::UnityEngine.Material uberMaterial)
		{
			if (_materialPropertyBlock == null)
			{
				_materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			global::UnityEngine.Vector2Int textureSize = roomBound.ToGrid2D(gridType).TileCount.ToVector();
			global::UnityEngine.MeshRenderer meshRenderer = _meshRenderer;
			_textureSize = textureSize;
			if (meshRenderer == null)
			{
				global::CP.LogUtility.LogError("MeshRendererがnullです。Inspectorを確認してください");
				_meshRenderer = GetComponent<global::UnityEngine.MeshRenderer>();
				if (_meshRenderer == null)
				{
					_meshRenderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
				}
			}
			if (_meshFilter == null)
			{
				global::CP.LogUtility.LogError("MeshFilterがnullです。Inspectorを確認してください");
				_meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
				if (_meshFilter == null)
				{
					_meshFilter = gameObject.AddComponent<global::UnityEngine.MeshFilter>();
				}
			}
			if (uberMaterial != null)
			{
				_meshRenderer.sharedMaterial = uberMaterial;
			}
			global::UnityEngine.Vector2Int textureSize2 = _textureSize;
			try
			{
				CreateTextureIfNeeded(textureSize2);
				UpdateTextureColor(tileTable);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogError($"テクスチャ作成時に例外が発生しました\u3000_textureSize={_textureSize}");
				global::CP.LogUtility.LogException(exception);
			}
			global::UnityEngine.Mesh mesh = _mesh;
			try
			{
				_mesh = GetOrCreateMesh(mesh, gridType, roomBound);
				_meshFilter.sharedMesh = _mesh;
			}
			catch (global::System.Exception exception2)
			{
				global::CP.LogUtility.LogError($"メッシュ作成時に例外が発生しました gridType={gridType}");
				global::CP.LogUtility.LogException(exception2);
			}
			RefreshMaterial();
		}

		private void RefreshMaterial()
		{
			try
			{
				_meshRenderer.GetPropertyBlock(_materialPropertyBlock);
				_materialPropertyBlock.SetTexture(PropertyId.MainTex, _mainTexture);
				_materialPropertyBlock.SetFloat(PropertyId.TileSize, global::Sekai.Mysekai.MysekaiConstants.TILE_SCALE);
				RefreshGridColor(_materialPropertyBlock);
				_meshRenderer.SetPropertyBlock(_materialPropertyBlock);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogError("マテリアル更新時に例外が発生しました");
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void RefreshGridColor(global::UnityEngine.MaterialPropertyBlock matProps)
		{
			if (_model != null && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.ExistsInstance)
			{
				GridColorProfile currentProfile = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance.CurrentProfile;
				if (!(currentProfile == null))
				{
					matProps.SetColor(PropertyId.HighlightColor, ((!_model.CanPlaceFixture) ? currentProfile.MovingFixtureTileAlert : currentProfile.MovingFixtureTileSafe).color);
					matProps.SetColor(PropertyId.FixtureExistColor, currentProfile.PlacedFixtureTile.color);
					matProps.SetColor(PropertyId.HidedFixtureColor, currentProfile.HidedFixtureTile.color);
					matProps.SetColor(PropertyId.HidedFixtureColor2, currentProfile.HidedFixtureTile.color2);
					matProps.SetColor(PropertyId.MotionAreaColor, currentProfile.MotionAreaTileMaterial.color);
					matProps.SetColor(PropertyId.MotionAreaColor2, currentProfile.MotionAreaTileMaterial.color2);
					matProps.SetColor(PropertyId.MotionDisableAreaColor, currentProfile.MotionDisableAreaTileMaterial.color);
					matProps.SetColor(PropertyId.MotionDisableAreaColor2, currentProfile.MotionDisableAreaTileMaterial.color2);
					matProps.SetColor(PropertyId.MotionConflictArea, currentProfile.MotionDisableAreaTileMaterial.color);
					matProps.SetColor(PropertyId.MotionConflictArea2, currentProfile.MotionDisableAreaTileMaterial.color);
				}
			}
		}

		public void Dispose()
		{
			if (_mesh != null)
			{
				UnityEngine.Object.Destroy(_mesh);
			}
			_mesh = null;
			if (_mainTexture != null)
			{
				UnityEngine.Object.Destroy(_mainTexture);
			}
			_mainTexture = null;
		}

		private global::UnityEngine.Vector3 GetGridNormal(GridType gridType)
		{
			int value;
			int value2;
			int value3;
			if ((uint)(gridType + -1) < 5u)
			{
				int num = ((gridType + -1 != GridType.None) ? ((gridType + -1 != GridType.Floor) ? ((gridType + -1 != GridType.Front) ? ((gridType + -1 != GridType.Back) ? 1065353216 : (-1082130432)) : 0) : 0) : 0);
				int num2 = ((gridType + -1 == GridType.None) ? 1065353216 : 0);
				value = ((gridType + -1 != GridType.None) ? ((gridType + -1 == GridType.Floor) ? 1065353216 : ((gridType + -1 == GridType.Front) ? (-1082130432) : 0)) : 0);
				value2 = num2;
				value3 = num;
			}
			else
			{
				global::CP.LogUtility.LogError($"不正なgridTypeが指定されました {gridType}");
				value3 = 0;
				value2 = 1065353216;
				value = 0;
			}
			return new global::UnityEngine.Vector3
			{
				x = global::System.BitConverter.Int32BitsToSingle(value3),
				y = global::System.BitConverter.Int32BitsToSingle(value2),
				z = global::System.BitConverter.Int32BitsToSingle(value)
			};
		}

		private global::UnityEngine.Mesh GetOrCreateMesh(global::UnityEngine.Mesh mesh, GridType gridType, global::Sekai.Mysekai.GridBound bound)
		{
			global::UnityEngine.Mesh mesh2 = ((mesh == null) ? new global::UnityEngine.Mesh() : mesh);
			global::Sekai.Mysekai.LocationData location = bound.Min.GetLocation();
			global::Sekai.Mysekai.LocationData location2 = bound.Max.GetLocation();
			global::UnityEngine.Vector3 gridNormal = GetGridNormal(gridType);
			Grid2DBound grid2DBound = bound.ToGrid2D(gridType);
			if ((uint)(gridType + -1) <= 4u)
			{
				float x = global::UnityEngine.Vector2.zero.x;
				global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
				float y = global::UnityEngine.Vector2.zero.y;
				global::UnityEngine.Vector3[] vertices;
				global::UnityEngine.Vector2[] uv;
				int num;
				switch (gridType + -1)
				{
				case GridType.Right:
					_vertices[0] = location.Min;
					_vertices[1] = new global::UnityEngine.Vector3
					{
						x = location.Min.x,
						y = location.Min.y,
						z = location2.Max.z
					};
					_vertices[3] = new global::UnityEngine.Vector3
					{
						x = location.Min.x,
						y = location2.Max.y,
						z = location.Min.z
					};
					_vertices[2] = new global::UnityEngine.Vector3
					{
						x = location.Min.x,
						y = location2.Max.y,
						z = location2.Max.z
					};
					goto IL_0923;
				case GridType.Back:
					_vertices[0] = new global::UnityEngine.Vector3
					{
						x = location2.Max.x,
						y = location.Min.y,
						z = location2.Max.z
					};
					_vertices[1] = new global::UnityEngine.Vector3
					{
						x = location2.Max.x,
						y = location.Min.y,
						z = location.Min.z
					};
					_vertices[3] = location2.Max;
					vertices = _vertices;
					vertices[2].x = location2.Max.x;
					vertices[2].y = location2.Max.y;
					goto IL_0684;
				case GridType.Front:
					_vertices[0] = new global::UnityEngine.Vector3
					{
						x = location.Min.x,
						y = location.Min.y,
						z = location2.Max.z
					};
					_vertices[1] = new global::UnityEngine.Vector3
					{
						x = location2.Max.x,
						y = location.Min.y,
						z = location2.Max.z
					};
					_vertices[3] = new global::UnityEngine.Vector3
					{
						x = location.Min.x,
						y = location2.Max.y,
						z = location2.Max.z
					};
					_vertices[2] = location2.Max;
					goto IL_0923;
				case GridType.Floor:
					_vertices[0] = new global::UnityEngine.Vector3
					{
						x = location2.Max.x,
						y = location.Min.y,
						z = location.Min.z
					};
					_vertices[1] = location.Min;
					_vertices[3] = new global::UnityEngine.Vector3
					{
						x = location2.Max.x,
						y = location2.Max.y,
						z = location.Min.z
					};
					vertices = _vertices;
					vertices[2].x = location.Min.x;
					vertices[2].y = location2.Max.y;
					goto IL_0684;
				default:
					{
						_vertices[0] = location.Min;
						_vertices[1] = new global::UnityEngine.Vector3
						{
							x = location2.Max.x,
							y = location.Min.y,
							z = location.Min.z
						};
						_vertices[3] = new global::UnityEngine.Vector3
						{
							x = location.Min.x,
							y = location.Min.y,
							z = location2.Max.z
						};
						_vertices[2] = new global::UnityEngine.Vector3
						{
							x = location2.Max.x,
							y = location.Min.y,
							z = location2.Max.z
						};
						goto IL_0923;
					}
					IL_0684:
					vertices[2].z = location.Min.z;
					_uv[0] = new global::UnityEngine.Vector2
					{
						x = grid2DBound.TileCount.X,
						y = y
					};
					_uv[2] = new global::UnityEngine.Vector2
					{
						x = x,
						y = grid2DBound.TileCount.Y
					};
					_uv[3] = new global::UnityEngine.Vector2
					{
						x = grid2DBound.TileCount.X,
						y = grid2DBound.TileCount.Y
					};
					uv = _uv;
					num = uv.Length;
					break;
					IL_0923:
					_uv[0] = zero;
					_uv[2] = new global::UnityEngine.Vector2
					{
						x = grid2DBound.TileCount.X,
						y = grid2DBound.TileCount.Y
					};
					_uv[3] = new global::UnityEngine.Vector2
					{
						x = x,
						y = grid2DBound.TileCount.Y
					};
					uv = _uv;
					num = uv.Length;
					x = grid2DBound.TileCount.X;
					break;
				}
				if (1u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				uv[1] = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				int[] triangles = _triangles;
				int num2 = triangles.Length;
				triangles[0] = 0;
				triangles[1] = 3;
				triangles[2] = 1;
				triangles[3] = 1;
				triangles[4] = 3;
				triangles[5] = 2;
				_normals[0] = gridNormal;
				_normals[1] = gridNormal;
				_normals[2] = gridNormal;
				_normals[3] = gridNormal;
				mesh2.triangles = null;
				mesh2.vertices = _vertices;
				mesh2.uv = _uv;
				mesh2.normals = _normals;
				mesh2.triangles = _triangles;
				return mesh2;
			}
			throw new global::System.ArgumentOutOfRangeException("gridType", gridType, null);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void CreateTextureIfNeeded(global::UnityEngine.Vector2Int textureSize)
		{
			if (_mainTexture != null)
			{
				if (_mainTexture.width == textureSize.x)
				{
					if (_mainTexture.height == textureSize.y)
					{
						return;
					}
					UnityEngine.Object.Destroy(_mainTexture);
				}
				else
				{
					UnityEngine.Object.Destroy(_mainTexture);
				}
			}
			_mainTexture = new global::UnityEngine.Texture2D(textureSize.x, textureSize.y, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			_mainTexture.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
		}

		private void UpdateTextureColor(Grid2DTileTable tileTable)
		{
			global::Unity.Collections.NativeArray<global::UnityEngine.Color32> pixelData = _mainTexture.GetPixelData<global::UnityEngine.Color32>(0);
			int x = ((global::UnityEngine.Vector2Int)_textureSize).x;
			int y = ((global::UnityEngine.Vector2Int)_textureSize).y;
			global::Unity.Collections.NativeArray<global::Sekai.Mysekai.HUD.GridFillState> tileViewStates = tileTable.TileViewStates;
			new CopyColorJob
			{
				targetColors = pixelData,
				tileStates = tileViewStates,
				textureSizeX = x
			}.Schedule(y, 1).Complete();
			_mainTexture.Apply();
		}

		private static global::UnityEngine.Color32 PackGridFillState(GridFillState state)
		{
			int num = 0;
			long num2 = 0L;
			byte b5;
			byte b6;
			byte b7;
			byte b8;
			byte b9;
			byte b10;
			byte b11;
			byte b12;
			byte b13;
			byte b14;
			byte b15;
			byte b16;
			byte b17;
			byte b18;
			byte b19;
			byte b20;
			while (true)
			{
				int num10;
				int num9;
				int num8;
				int num7;
				if (num < GridStateTable.Length)
				{
					if ((state & GridStateTable[(nint)num2]) == 0)
					{
						num2 = (uint)(num + 1);
						num++;
						continue;
					}
					global::UnityEngine.Color32 color = ConvertToColor(GridStateTable[(nint)num2]);
					uint num3 = (((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 16) & 0xFF) << 16;
					uint num4 = (uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 24 << 24;
					uint num5 = (((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 8) & 0xFF) << 8;
					int num6 = (color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) & 0xFF;
					byte b = (byte)((color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) & 0xFF);
					byte b2 = (byte)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 8) & 0xFF);
					byte b3 = (byte)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 16) & 0xFF);
					byte b4 = (byte)((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 24);
					b5 = 0;
					b6 = 0;
					b7 = b4;
					b8 = 0;
					b9 = 0;
					b10 = 0;
					b11 = 0;
					b12 = b3;
					b13 = 0;
					b14 = b2;
					b15 = 0;
					b16 = 0;
					b17 = b;
					b18 = 0;
					b19 = 0;
					b20 = 0;
					num7 = num6;
					num8 = (int)num5;
					num9 = (int)num4;
					num10 = (int)num3;
					break;
				}
				num10 = 0;
				num9 = -16777216;
				num8 = 0;
				num7 = 0;
				b20 = 0;
				b19 = 0;
				b18 = 0;
				b17 = 0;
				b16 = 0;
				b15 = 0;
				b14 = 0;
				b13 = 0;
				b12 = 0;
				b11 = 0;
				b10 = 0;
				b9 = 0;
				b8 = 0;
				b7 = byte.MaxValue;
				b6 = 0;
				b5 = 0;
				break;
			}
			return new global::UnityEngine.Color32
			{
				r = (byte)((byte)((byte)(b20 | b19) | b18) | b17),
				g = (byte)((byte)((byte)(b16 | b15) | b14) | b13),
				b = (byte)((byte)((byte)(b12 | b11) | b10) | b9),
				a = (byte)((byte)((byte)(b8 | b7) | b6) | b5)
			};
			static global::UnityEngine.Color32 ConvertToColor(GridFillState s)
			{
				bool flag4;
				int num16;
				bool flag5;
				bool flag6;
				if (s != GridFillState.Empty)
				{
					int num11 = 0;
					long num12 = (long)s;
					bool flag = false;
					while (true)
					{
						int num13 = (int)(((uint)(num11 + 1) >> 1) & 1);
						int num14 = (int)(((uint)(num11 + 1) >> 2) & 1);
						if ((uint)num11 > 6u)
						{
							bool flag2 = num14 != 0;
							bool flag3 = num13 != 0;
							int num15 = num11 + 1;
							flag4 = !flag;
							num16 = num15;
							flag5 = flag3;
							flag6 = flag2;
							break;
						}
						if ((int)(((ulong)num12 >> 1) & 0x7FFFFFFFL) == 0)
						{
							bool flag7 = num14 != 0;
							bool flag8 = num13 != 0;
							int num17 = num11 + 1;
							flag4 = !flag;
							num16 = num17;
							flag5 = flag8;
							flag6 = flag7;
							break;
						}
						int num18 = num11 + 1;
						ulong num19 = ((ulong)num12 >> 1) & 0x7FFFFFFFL;
						flag = !flag;
						num12 = (long)num19;
						num11 = num18;
					}
				}
				else
				{
					flag6 = false;
					flag5 = false;
					num16 = 0;
					flag4 = false;
				}
				return new global::UnityEngine.Color32
				{
					r = (byte)(0u - (flag6 ? 1u : 0u)),
					g = (byte)(0u - (flag5 ? 1u : 0u)),
					b = (byte)(0u - (flag4 ? 1u : 0u)),
					a = (byte)((byte)(((uint)(((byte)(sbyte)(0 - (flag5 ? 1 : 0)) - ((num16 & 1) << 8)) & 0xFFFFFF) >> 16) & 0xFF) | (byte)0xFF)
				};
			}
		}
	}
}
