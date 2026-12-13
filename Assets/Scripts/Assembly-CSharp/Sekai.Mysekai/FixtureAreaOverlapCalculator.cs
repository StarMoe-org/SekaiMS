using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class FixtureAreaOverlapCalculator
	{
		public static bool IsAreaOverlapping(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.GridBound> areaBounds, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.IFixtureFootprint> otherFixtures)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator = areaBounds.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (IsBoundOverlappingAny(enumerator.Current, otherFixtures))
					{
						goto IL_007e;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00b4;
			}
			ex2 = null;
			IL_00b4:
			if (enumerator != null)
			{
				flag = false;
				goto IL_00de;
			}
			flag = false;
			goto IL_00ed;
			IL_007e:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00de;
			}
			ex2 = null;
			IL_00ed:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00de:
			enumerator.Dispose();
			goto IL_00ed;
		}

		public static bool IsBoundOverlappingAny(GridBound bound, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.IFixtureFootprint> otherFixtures)
		{
			int num = bound.Min.X;
			while (num <= bound.Max.X)
			{
				for (int num2 = bound.Min.Z; num2 <= bound.Max.Z; num2++)
				{
					if (IsPositionOverlappingAny(new global::UnityEngine.Vector2Int(num, num2), otherFixtures))
					{
						goto end_IL_0022;
					}
				}
				num++;
				continue;
				end_IL_0022:
				break;
			}
			return num <= bound.Max.X;
		}

		public static bool IsPositionOverlappingAny(global::UnityEngine.Vector2Int positionXZ, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.IFixtureFootprint> otherFixtures)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.IFixtureFootprint> enumerator = otherFixtures.GetEnumerator();
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					IFixtureFootprint current = enumerator.Current;
					if (current.BoundingBox.IntersectsXZ(positionXZ) || IsInAddUsingGrid(current, positionXZ))
					{
						goto IL_00b1;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00f9;
			}
			ex2 = null;
			IL_00f9:
			bool result;
			if (enumerator != null)
			{
				result = false;
				goto IL_0123;
			}
			result = false;
			goto IL_0132;
			IL_00b1:
			if (enumerator != null)
			{
				ex2 = null;
				result = true;
				goto IL_0123;
			}
			ex2 = null;
			result = true;
			IL_0132:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0123:
			enumerator.Dispose();
			goto IL_0132;
		}

		private static bool IsInAddUsingGrid(IFixtureFootprint fixture, global::UnityEngine.Vector2Int positionXZ)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator = fixture.AddUsingGridBounds.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (enumerator.Current.IntersectsXZ(positionXZ))
					{
						goto IL_008b;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00c1;
			}
			ex2 = null;
			IL_00c1:
			if (enumerator != null)
			{
				flag = false;
				goto IL_00eb;
			}
			flag = false;
			goto IL_00fa;
			IL_008b:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00eb;
			}
			ex2 = null;
			IL_00fa:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00eb:
			enumerator.Dispose();
			goto IL_00fa;
		}
	}
}
