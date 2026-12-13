using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FootSEController
	{
		private readonly global::UnityEngine.Color[] _vertexColors;

		private readonly global::UnityEngine.Vector3[] _worldVertexPosition;

		private GridData[] _gridData;

		private readonly int _waterColorR;

		private readonly int _waterColorG;

		private readonly int _waterColorB;

		public FootSEController(global::UnityEngine.MeshFilter meshFilter, GridData[] gridData)
		{
			_gridData = gridData;
			_vertexColors = meshFilter.mesh.colors;
			global::UnityEngine.Vector3[] vertices = meshFilter.mesh.vertices;
			_worldVertexPosition = new global::UnityEngine.Vector3[_vertexColors.Length];
			global::UnityEngine.Color[] vertexColors = _vertexColors;
			for (long num = 0L; num < vertexColors.Length; num++)
			{
				global::UnityEngine.Vector3[] worldVertexPosition = _worldVertexPosition;
				global::UnityEngine.Transform transform = meshFilter.transform;
				if ((uint)num >= (uint)vertices.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				worldVertexPosition[(nint)num] = transform.TransformPoint(vertices[(nint)num]);
				vertexColors = _vertexColors;
			}
			global::Sekai.ApiData.MasterMysekaiSiteFootstep waterColor = GetWaterColor();
			int red = waterColor.red;
			int green = waterColor.green;
			_waterColorR = red;
			_waterColorG = green;
			_waterColorB = waterColor.blue;
		}

		private global::Sekai.ApiData.MasterMysekaiSiteFootstep GetWaterColor()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteFootSteps().First((global::Sekai.ApiData.MasterMysekaiSiteFootstep x) => x.walkCue == "water");
		}

		public int GetGroundFixture(global::UnityEngine.Vector3 position)
		{
			bool flag = default;
			FieldPosition fieldPosition = default;
			GridPosition gridPosition = new FieldPosition(position).ToGridPosition();
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridData> enumerator = _gridData.Where((GridData x) => x.LayoutType == MysekaiLayoutType.floor).GetEnumerator();
			int result;
			global::System.Exception ex2;
			int num;
			try
			{
				while (enumerator.MoveNext())
				{
					TileData tileData = enumerator.Current.GetTileData(gridPosition);
					if (tileData.IsNullOrEmpty || MysekaiFixtureUtility.IsTransparentBlock(tileData.FixtureId))
					{
						continue;
					}
					result = tileData.FixtureId;
					goto IL_019f;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					num = 0;
					result = 0;
					goto IL_0222;
				}
				num = 0;
				result = 0;
				goto IL_0231;
			}
			if (enumerator != null)
			{
				ex2 = null;
				num = 6;
				result = 0;
				goto IL_0222;
			}
			ex2 = null;
			num = 6;
			result = 0;
			IL_0231:
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridData> enumerator3;
			global::System.Exception ex4;
			if (ex2 == null)
			{
				if (num != 6 && num == 5)
				{
					return result;
				}
				foreach (GridData item in _gridData.Where((GridData x) => x.LayoutType == MysekaiLayoutType.rug))
				{
					TileData tileData2 = item.GetTileData(gridPosition);
					if (!tileData2.IsNotNull || !tileData2.IsExists)
					{
						continue;
					}
					result = tileData2.FixtureId;
					return result;
				}
				enumerator3 = _gridData.Where((GridData x) => x.LayoutType == MysekaiLayoutType.road).GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						TileData tileData3 = enumerator3.Current.GetTileData(gridPosition);
						if (!tileData3.IsJointExists)
						{
							continue;
						}
						MysekaiUniqueID uid = tileData3.JointFixtureUIDs.First();
						FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
						if (global::CP.GameObjectUtility.IsNull(fixture))
						{
							continue;
						}
						result = fixture.FixtureId;
						goto IL_054e;
					}
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					goto IL_0596;
				}
				ex4 = null;
				goto IL_0596;
			}
			throw ex2;
			IL_0222:
			enumerator.Dispose();
			goto IL_0231;
			IL_05cf:
			if (ex4 == null)
			{
				if (flag)
				{
					return result;
				}
				result = -1;
				return result;
			}
			throw ex4;
			IL_05c0:
			enumerator3.Dispose();
			goto IL_05cf;
			IL_019f:
			if (enumerator != null)
			{
				ex2 = null;
				num = 5;
				goto IL_0222;
			}
			ex2 = null;
			num = 5;
			goto IL_0231;
			IL_054e:
			if (enumerator3 != null)
			{
				ex4 = null;
				flag = true;
				goto IL_05c0;
			}
			ex4 = null;
			flag = true;
			goto IL_05cf;
			IL_0596:
			if (enumerator3 != null)
			{
				flag = false;
				goto IL_05c0;
			}
			flag = false;
			goto IL_05cf;
		}

		public global::UnityEngine.Color GetNearestVertexColor(global::UnityEngine.Vector3 position)
		{
			global::UnityEngine.Color[] vertexColors = _vertexColors;
			long num = 0L;
			float num2 = float.MaxValue;
			float r = 1f;
			float g = 1f;
			float b = 1f;
			float a = 1f;
			while (num < vertexColors.Length)
			{
				global::UnityEngine.Vector3[] worldVertexPosition = _worldVertexPosition;
				float x = worldVertexPosition[(nint)num].x;
				float y = worldVertexPosition[(nint)num].y;
				float z = worldVertexPosition[(nint)num].z;
				vertexColors = _vertexColors;
				if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < num2)
				{
					r = vertexColors[(nint)num].r;
					g = vertexColors[(nint)num].g;
					b = vertexColors[(nint)num].b;
					a = vertexColors[(nint)num].a;
					num2 = (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				}
				num++;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public bool IsWater(global::UnityEngine.Vector3 position)
		{
			global::UnityEngine.Color nearestVertexColor = GetNearestVertexColor(position);
			int waterColorR = _waterColorR;
			int num;
			if (nearestVertexColor.r * 255f == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = nearestVertexColor.r * 255f;
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			if (num == waterColorR)
			{
				int waterColorG = _waterColorG;
				int num3;
				if (nearestVertexColor.g * 255f == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = nearestVertexColor.g * 255f;
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				if (num3 != waterColorG)
				{
					return false;
				}
				int waterColorB = _waterColorB;
				int num5;
				if (nearestVertexColor.b * 255f == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = nearestVertexColor.b * 255f;
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				return num5 == waterColorB;
			}
			return false;
		}
	}
}
