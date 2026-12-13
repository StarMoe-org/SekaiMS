using System;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshFilter))]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer))]
	public sealed class FloatingGridFace : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer meshRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshFilter meshFilter;

		private global::UnityEngine.Mesh _mesh;

		private void Reset()
		{
			meshRenderer = GetComponent<global::UnityEngine.MeshRenderer>();
			meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
		}

		public void Refresh(global::Sekai.Mysekai.GridBound fixtureBound, global::UnityEngine.Material material, float fixtureStackHeight, GridType gridType)
		{
			global::Sekai.Mysekai.LocationData location = fixtureBound.Min.GetLocation();
			global::Sekai.Mysekai.LocationData location2 = fixtureBound.Max.GetLocation();
			float z;
			float y;
			float x;
			if ((uint)gridType >= 2u)
			{
				if ((uint)(gridType + -2) > 3u)
				{
					throw new global::System.ArgumentOutOfRangeException("gridType", gridType, null);
				}
				global::UnityEngine.Vector3 wallNormal = global::Sekai.Mysekai.WallMathUtility.GetWallNormal(gridType);
				float tILE_SCALE = global::Sekai.Mysekai.MysekaiConstants.TILE_SCALE;
				float num = (location.Min.x + location2.Max.x) * 0.5f - wallNormal.x * (tILE_SCALE * 0.5f + -0.005f);
				float num2 = (location.Min.y + location2.Max.y) * 0.5f - wallNormal.y * (tILE_SCALE * 0.5f + -0.005f);
				z = (location.Min.z + location2.Max.z) * 0.5f - wallNormal.z * (tILE_SCALE * 0.5f + -0.005f);
				y = num2;
				x = num;
			}
			else
			{
				float floatingGridOffsetY = MysekaiGridManager.Settings.FloatingGridOffsetY;
				float num3 = (location.Min.x + location2.Max.x) * 0.5f;
				float num4 = floatingGridOffsetY + fixtureStackHeight;
				z = (location.Min.z + location2.Max.z) * 0.5f;
				y = num4;
				x = num3;
			}
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			_mesh = GetOrCreateMesh(_mesh, fixtureBound, new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			}, gridType);
			meshFilter.mesh = _mesh;
			meshRenderer.material = material;
			meshRenderer.enabled = true;
		}

		private global::UnityEngine.Mesh GetOrCreateMesh(global::UnityEngine.Mesh mesh, global::Sekai.Mysekai.GridBound fixtureBound, global::UnityEngine.Vector3 gridPosition, GridType gridType)
		{
			global::UnityEngine.Mesh mesh2 = ((mesh == null) ? new global::UnityEngine.Mesh() : mesh);
			int[] array = new int[6];
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[4];
			global::UnityEngine.Vector3[] array3 = new global::UnityEngine.Vector3[4];
			global::UnityEngine.Vector2[] array4 = new global::UnityEngine.Vector2[4];
			if (gridType == GridType.Floor)
			{
				global::Sekai.Mysekai.LocationData location = fixtureBound.Min.GetLocation();
				global::Sekai.Mysekai.LocationData location2 = fixtureBound.Max.GetLocation();
				array2[0] = new global::UnityEngine.Vector3
				{
					x = location.Min.x - gridPosition.x,
					z = location.Min.z - gridPosition.z
				};
				array2[3].y = 0f;
				array2[1].y = 0f;
				array2[2].y = 0f;
				array2[3].z = location2.Max.z - gridPosition.z;
				array2[1].x = location2.Max.x - gridPosition.x;
				array2[1].z = location.Min.z - gridPosition.z;
				array2[2].x = location2.Max.x - gridPosition.x;
				array2[2].z = location2.Max.z - gridPosition.z;
				array2[3].x = location.Min.x - gridPosition.x;
				int num = array3.Length;
				array3[0] = new global::UnityEngine.Vector3
				{
					y = 1f
				};
				if (num == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[1] = new global::UnityEngine.Vector3
				{
					y = 1f
				};
				if (2u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[2] = new global::UnityEngine.Vector3
				{
					y = 1f
				};
				if (num == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = 0f;
				float y = 1f;
				float z = 0f;
				array3[3] = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
			else if ((uint)(gridType + -2) <= 3u)
			{
				global::Sekai.Mysekai.LocationData location3 = fixtureBound.Min.GetLocation();
				global::Sekai.Mysekai.LocationData location4 = fixtureBound.Max.GetLocation();
				float num2;
				if ((uint)(gridType + -2) >= 2u)
				{
					if ((uint)gridType >> 1 << 1 != 4)
					{
						_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(gridType);
						throw null;
					}
					num2 = location4.Max.z - location3.Min.z;
				}
				else
				{
					num2 = location4.Max.x - location3.Min.x;
				}
				float tILE_SCALE = global::Sekai.Mysekai.MysekaiConstants.TILE_SCALE;
				float num4;
				float num5;
				if ((byte)(fixtureBound.TileCount.y & 1) == 0)
				{
					float num3 = tILE_SCALE * (float)((int)((uint)((0 - fixtureBound.TileCount.y >= 0) ? (-fixtureBound.TileCount.y) : (1 - fixtureBound.TileCount.y)) >> 1 << 1) >> 1);
					num4 = tILE_SCALE * (float)((int)((uint)((fixtureBound.TileCount.y < 0) ? (fixtureBound.TileCount.y + 1) : fixtureBound.TileCount.y) >> 1 << 1) >> 1);
					num5 = num3;
				}
				else
				{
					float num6 = tILE_SCALE * (float)((int)((uint)((0 - fixtureBound.TileCount.y >= 0) ? (-fixtureBound.TileCount.y) : (1 - fixtureBound.TileCount.y)) >> 1 << 1) >> 1) - tILE_SCALE * 0.5f;
					num4 = tILE_SCALE * (float)((int)((uint)((fixtureBound.TileCount.y < 0) ? (fixtureBound.TileCount.y + 1) : fixtureBound.TileCount.y) >> 1 << 1) >> 1) + tILE_SCALE * 0.5f;
					num5 = num6;
				}
				(global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::UnityEngine.Vector3) wallAxisXYZ = global::Sekai.Mysekai.WallMathUtility.GetWallAxisXYZ(gridType);
				array2[0] = new global::UnityEngine.Vector3
				{
					x = num2 * -0.5f * -wallAxisXYZ.Item1.x + num5 * wallAxisXYZ.Item2.x,
					y = num2 * -0.5f * -wallAxisXYZ.Item1.y + num5 * wallAxisXYZ.Item2.y,
					z = num2 * -0.5f * -wallAxisXYZ.Item1.z + num5 * wallAxisXYZ.Item2.z
				};
				array2[3] = new global::UnityEngine.Vector3
				{
					x = num2 * -0.5f * -wallAxisXYZ.Item1.x + num4 * wallAxisXYZ.Item2.x,
					y = num2 * -0.5f * -wallAxisXYZ.Item1.y + num4 * wallAxisXYZ.Item2.y,
					z = num2 * -0.5f * -wallAxisXYZ.Item1.z + num4 * wallAxisXYZ.Item2.z
				};
				array2[1] = new global::UnityEngine.Vector3
				{
					x = num2 * 0.5f * -wallAxisXYZ.Item1.x + num5 * wallAxisXYZ.Item2.x,
					y = num2 * 0.5f * -wallAxisXYZ.Item1.y + num5 * wallAxisXYZ.Item2.y,
					z = num2 * 0.5f * -wallAxisXYZ.Item1.z + num5 * wallAxisXYZ.Item2.z
				};
				array2[2] = new global::UnityEngine.Vector3
				{
					x = num2 * 0.5f * -wallAxisXYZ.Item1.x + num4 * wallAxisXYZ.Item2.x,
					y = num2 * 0.5f * -wallAxisXYZ.Item1.y + num4 * wallAxisXYZ.Item2.y,
					z = num2 * 0.5f * -wallAxisXYZ.Item1.z + num4 * wallAxisXYZ.Item2.z
				};
				int num7 = array3.Length;
				array3[0] = wallAxisXYZ.Item3;
				if (num7 == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[1] = wallAxisXYZ.Item3;
				array3[2] = wallAxisXYZ.Item3;
				if (num7 == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x2 = wallAxisXYZ.Item3.x;
				float y2 = wallAxisXYZ.Item3.y;
				float z = wallAxisXYZ.Item3.z;
				float y = y2;
				float x = x2;
				array3[3] = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
			int num8 = array4.Length;
			array4[0] = default;
			if (num8 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[1] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			array4[2] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num8 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[3] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			int num9 = array.Length;
			array[0] = 0;
			array[1] = 3;
			array[2] = 1;
			array[3] = 1;
			array[4] = 3;
			array[5] = 2;
			mesh2.triangles = null;
			mesh2.vertices = array2;
			mesh2.normals = array3;
			mesh2.uv = array4;
			mesh2.triangles = array;
			return mesh2;
		}

		public void Dispose()
		{
			if (_mesh != null)
			{
				UnityEngine.Object.Destroy(_mesh);
			}
			_mesh = null;
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
