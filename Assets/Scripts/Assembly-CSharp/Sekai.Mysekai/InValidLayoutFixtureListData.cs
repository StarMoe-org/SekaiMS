using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class InValidLayoutFixtureListData
	{
		private global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> inValidLayoutFixtures = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController>();

		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> InValidLayoutFixtures => inValidLayoutFixtures;

		public void CreateInValidFixtureList(MysekaiSiteView view, MysekaiSiteModel model, SiteLayoutEditor editor)
		{
			foreach (FixtureController fixture in view.Fixtures)
			{
				if (global::CP.GameObjectUtility.IsNull(fixture))
				{
					continue;
				}
				if (model.GetPlacedLayoutType(fixture.UId) == MysekaiLayoutType.none)
				{
					bool flag = inValidLayoutFixtures.Add(fixture);
					AddStackFixtureToInValidFixtureList(fixture);
				}
				else if (SiteLayoutUtility.IsValidPutStatus(editor, model, fixture) != MysekaiLayoutStatus.Success)
				{
					if (!MysekaiFixtureUtility.IsHomeFixture(fixture.FixtureId) && !MysekaiFixtureUtility.IsGateFixture(fixture.FixtureId))
					{
						bool flag2 = inValidLayoutFixtures.Add(fixture);
						AddStackFixtureToInValidFixtureList(fixture);
					}
					else
					{
						AddInValidFixtureListCaseHouseOrGate(fixture, model);
					}
				}
			}
		}

		private void AddInValidFixtureListCaseHouseOrGate(FixtureController fixture, MysekaiSiteModel model)
		{
			GridBound boundingBox = fixture.BoundingBox;
			if ((byte)boundingBox.Min.Y << 16 != 0)
			{
				bool flag = inValidLayoutFixtures.Add(fixture);
			}
			global::UnityEngine.Vector3Int currentGridSize = fixture.CurrentGridSize;
			if (currentGridSize.x >= 1)
			{
				int num = 0;
				while (true)
				{
					if (currentGridSize.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							gridPosition = new GridPosition(num, 0, num2);
							AddInValidFixturesIsInHouseOrGateArea(fixture, boundingBox.Min + gridPosition, model);
							if (currentGridSize.z == num2 + 1)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 == currentGridSize.x)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound> addUsingGridBoundList = fixture.GetAddUsingGridBoundList();
			if (addUsingGridBoundList == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridBound>.Enumerator enumerator = addUsingGridBoundList.GetEnumerator();
			GridPosition grid = default;
			try
			{
				while (enumerator.MoveNext())
				{
					GridBound current = enumerator.Current;
					int num3 = 0;
					while (true)
					{
						sbyte num4 = ((current.Max.Z <= current.Min.Z) ? current.Max.Z : current.Min.Z);
						int num5 = ((current.Max.Z - current.Min.Z == 0) ? 1 : (((current.Max.Z - current.Min.Z < 0) ? (-(current.Max.Z - current.Min.Z)) : (current.Max.Z - current.Min.Z)) + 1));
						int num6 = num4;
						while (true)
						{
							grid = new GridPosition(num3 + ((current.Max.X <= current.Min.X) ? current.Max.X : current.Min.X), 0, num6);
							AddInValidFixturesIsInHouseOrGateArea(fixture, grid, model);
							if (num5 == 1)
							{
								break;
							}
							num6++;
							num5 += -1;
						}
						if (num3 + 1 == ((current.Max.X - current.Min.X == 0) ? 1 : (((current.Max.X - current.Min.X < 0) ? (-(current.Max.X - current.Min.X)) : (current.Max.X - current.Min.X)) + 1)))
						{
							break;
						}
						num3++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void AddInValidFixturesIsInHouseOrGateArea(FixtureController checkTarget, GridPosition grid, MysekaiSiteModel model)
		{
			TileData tileData = model.GetTileData(MysekaiLayoutType.floor, grid);
			if (tileData.IsNullOrEmpty)
			{
				if (tileData.IsNullOrJointEmpty)
				{
					return;
				}
				{
					foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
					{
						if (!(jointFixtureUID == checkTarget.UId))
						{
							FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(jointFixtureUID);
							if (fixture != null)
							{
								bool flag = inValidLayoutFixtures.Add(fixture);
							}
						}
					}
					return;
				}
			}
			if (!(tileData.UId == checkTarget.UId))
			{
				FixtureController fixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
				if (fixture2 != null)
				{
					bool flag2 = inValidLayoutFixtures.Add(fixture2);
					AddStackFixtureToInValidFixtureList(fixture2);
				}
			}
		}

		private void AddStackFixtureToInValidFixtureList(FixtureController fixture)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> stackFixtureUidList = fixture.GetStackFixtureUidList();
			if (stackFixtureUidList.IsNullOrEmpty())
			{
				return;
			}
			foreach (MysekaiUniqueID item in stackFixtureUidList)
			{
				FixtureController fixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(item);
				if (!global::CP.GameObjectUtility.IsNull(fixture2))
				{
					AddStackFixtureToInValidFixtureList(fixture2);
					bool flag = inValidLayoutFixtures.Add(fixture2);
				}
			}
		}
	}
}
